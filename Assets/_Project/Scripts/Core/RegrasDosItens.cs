using System;
using System.Collections.Generic;

namespace ALotOfDamage.Core
{
    public enum SlotDeItem { Arma, Elmo, Peitoral, Luvas, Botas, Cinto, Anel, Colar }

    public enum Raridade { Comum, Incomum, Raro, Epico, Lendario }

    // Um item que o jogador tem (no inventário ou equipado). O tipo (nome, slot, refino) vem da DefinicaoDeItem do catálogo.
    [Serializable]
    public class ItemDoJogador
    {
        public int Id;
        public string TipoId;
        public SlotDeItem Slot;
        public Raridade Raridade;
        public int Estagio = 1;   // estágio em que caiu ou foi fabricado: itens de estágios altos são mais fortes
        public int Nivel;         // refino (+N), começa em +0
    }

    // Balanceamento dos itens (asset BalanceamentoDaForja)
    [Serializable]
    public class ParametrosDosItens
    {
        public double ChanceDeDrop = 0.25;
        // peso de cada raridade no sorteio, na ordem do enum Raridade
        public double[] PesosDaRaridade = { 60, 25, 10, 4, 1 };
        public Raridade RaridadeMinimaDoChefe = Raridade.Incomum;
        // bônus de dano do item no estágio 1, por raridade (0,25 = +25%)
        public double[] BonusDaRaridade = { 0.1, 0.25, 0.5, 1, 2 };
        public double CrescimentoPorEstagio = 1.05;
        public double CrescimentoDoPreco = 1.15;
        public int LimiteDoInventario = 48;
        public double CustoDeFabricarEmOuro = 200;
        public int MaterialParaFabricar = 5;
        public double[] PrecoDeVenda = { 10, 30, 90, 300, 1000 };
        public int[] MaterialAoDesmontar = { 1, 2, 4, 8, 16 };
    }

    public static class RegrasDosItens
    {
        public static readonly string[] NomesDasRaridades = { "Comum", "Incomum", "Raro", "Épico", "Lendário" };

        // Cor de cada raridade, a mesma nas molduras do inventário e no brilho da arma do herói
        static readonly string[] CoresDasRaridades =
        {
            PaletaDoJogo.Hex(PaletaDoJogo.Pedra), PaletaDoJogo.Hex(PaletaDoJogo.Musgo), PaletaDoJogo.Hex(PaletaDoJogo.Ceu),
            PaletaDoJogo.Hex(PaletaDoJogo.Lavanda), PaletaDoJogo.Hex(PaletaDoJogo.Cobre),
        };

        public static string CorDaRaridade(Raridade r) => CoresDasRaridades[(int)r];

        static T Da<T>(T[] tabela, Raridade r) => tabela[Math.Min((int)r, tabela.Length - 1)];

        // sorteio em [0, 1)
        public static bool CaiItem(ParametrosDosItens p, double sorteio, bool chefe) => chefe || sorteio < p.ChanceDeDrop;

        public static Raridade SortearRaridade(ParametrosDosItens p, double sorteio, bool chefe)
        {
            double total = 0;
            foreach (var peso in p.PesosDaRaridade) total += peso;
            double alvo = sorteio * total, acumulado = 0;
            var r = (Raridade)(p.PesosDaRaridade.Length - 1);
            for (int i = 0; i < p.PesosDaRaridade.Length; i++)
            {
                acumulado += p.PesosDaRaridade[i];
                if (alvo < acumulado) { r = (Raridade)i; break; }
            }
            return chefe && r < p.RaridadeMinimaDoChefe ? p.RaridadeMinimaDoChefe : r;
        }

        public static int SortearTipo(int quantidade, double sorteio) =>
            Math.Max(0, Math.Min(quantidade - 1, (int)(sorteio * quantidade)));

        // Raridade e estágio dão o bônus base; o refino multiplica por cima, como a forja antiga
        public static double Multiplicador(ParametrosDosItens p, DefinicaoDeItem tipo, ItemDoJogador item)
        {
            double baseDoItem = 1 + Da(p.BonusDaRaridade, item.Raridade) * Math.Pow(p.CrescimentoPorEstagio, Math.Max(0, item.Estagio - 1));
            return baseDoItem * RegrasDaForja.Multiplicador(tipo, item.Nivel);
        }

        // O mesmo item depois de mais um refino (o que a forja mostra como próximo efeito)
        public static double MultiplicadorDepoisDoRefino(ParametrosDosItens p, DefinicaoDeItem tipo, ItemDoJogador item) =>
            Multiplicador(p, tipo, item) * RegrasDaForja.Multiplicador(tipo, item.Nivel + 1) / RegrasDaForja.Multiplicador(tipo, item.Nivel);

        public static double PrecoDeVenda(ParametrosDosItens p, ItemDoJogador item) =>
            Da(p.PrecoDeVenda, item.Raridade) * Math.Pow(p.CrescimentoDoPreco, Math.Max(0, item.Estagio - 1)) * (1 + 0.5 * item.Nivel);

        public static int MaterialAoDesmontar(ParametrosDosItens p, ItemDoJogador item) =>
            Da(p.MaterialAoDesmontar, item.Raridade) + item.Nivel;

        public static double CustoDeFabricar(ParametrosDosItens p, int estagio) =>
            p.CustoDeFabricarEmOuro * Math.Pow(p.CrescimentoDoPreco, Math.Max(0, estagio - 1));

        public static string Nome(Raridade r) => NomesDasRaridades[(int)r];
    }

    // Tela de equipamento: comparação com o item equipado, barras de atributo, encaixes e itens de cada slot
    public static class RegrasDaTelaDeEquipamento
    {
        // Ganho relativo de trocar o item equipado pelo novo (slot vazio vale ×1)
        public static double Ganho(double multiplicadorNovo, double multiplicadorEquipado) =>
            multiplicadorNovo / (multiplicadorEquipado > 0 ? multiplicadorEquipado : 1) - 1;

        // +38%, -12% ou ×4 (a partir de dobrar); vazio quando não muda
        public static string TextoDoGanho(double ganho)
        {
            if (Math.Abs(ganho) < 0.005) return "";
            if (ganho >= 1) return "×" + FormatadorDeNumeros.Formatar(Math.Round((ganho + 1) * 10) / 10);
            return (ganho > 0 ? "+" : "-") + Math.Round(Math.Abs(ganho) * 100) + "%";
        }

        // Números gigantes em escala logarítmica: a barra cheia é o maior dos atributos mostrados
        public static float FracaoDaBarra(double valor, double maior)
        {
            if (valor <= 0 || maior <= 0) return 0;
            double f = Math.Log10(valor + 1) / Math.Log10(maior + 1);
            return (float)Math.Max(0, Math.Min(1, f));
        }

        // Encaixes que o item mostra: um por raridade acima do Comum, no máximo 3
        public static int Encaixes(Raridade r) => Math.Min(3, (int)r);

        // Ids dos itens guardados de um slot, na ordem do inventário (a lista é reaproveitada)
        public static void ItensDoSlot(IReadOnlyList<ItemDoJogador> inventario, SlotDeItem slot, List<int> saida)
        {
            saida.Clear();
            foreach (var i in inventario) if (i.Slot == slot) saida.Add(i.Id);
        }

        public static string Descricao(SlotDeItem slot, AlvoDoItem alvo)
        {
            string onde = alvo == AlvoDoItem.Click ? "cada golpe do click" : "o ataque automático";
            return slot == SlotDeItem.Arma ? $"Arma do herói. Multiplica {onde}." : $"Multiplica {onde} enquanto vestida.";
        }
    }
}
