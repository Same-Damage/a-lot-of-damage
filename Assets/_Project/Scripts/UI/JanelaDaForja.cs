using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

namespace ALotOfDamage.UI
{
    // Um cartão por tipo de item: refina o equipado no slot dele ou fabrica um novo; o detalhe mostra o próximo refino
    public class JanelaDaForja : JanelaDeCartoes
    {
        protected override string Titulo => "Forja";
        protected override Key Tecla => Key.J;
        protected override CategoriaDoMenu Categoria => CategoriaDoMenu.Equipamento;
        protected override int Ordem => 2;
        protected override IconeDoHud Icone => IconeDoHud.Forja;
        protected override SistemaDoJogo? Sistema => SistemaDoJogo.Forja;
        protected override TipoDePendencia? Pendencia => TipoDePendencia.Forja;

        RefinarItem refinarItem;
        FabricarItem fabricarItem;
        MelhorarPicareta melhorarPicareta;

        [Inject]
        public void Construir(RefinarItem refinarItem, FabricarItem fabricarItem, MelhorarPicareta melhorarPicareta)
        {
            this.refinarItem = refinarItem;
            this.fabricarItem = fabricarItem;
            this.melhorarPicareta = melhorarPicareta;
        }

        // o último cartão é a picareta da mineração
        bool EPicareta(int i) => i == catalogo.Itens.Count;
        string Ferro => catalogo.NomeDoMaterial(RegrasDaMineracao.MinerioDaPicaretaId) ?? "Minério de ferro";

        bool PodeMelhorarPicareta(out int nivel, out double ouro, out int minerio)
        {
            var p = Progresso;
            nivel = p.NivelDaPicareta;
            ouro = RegrasDaMineracao.OuroDaPicareta(nivel);
            minerio = RegrasDaMineracao.MinerioDaPicareta(nivel);
            return RegrasDaMineracao.PodeMelhorar(nivel) && ouro <= p.Ouro && minerio <= p.Material(RegrasDaMineracao.MinerioDaPicaretaId);
        }

        static readonly Color CorComum = Cor(Raridade.Comum);

        static Color Cor(Raridade r)
        {
            ColorUtility.TryParseHtmlString(RegrasDosItens.CorDaRaridade(r), out var c);
            return c;
        }

        protected override int Cartoes => catalogo.Itens.Count + 1;
        protected override Sprite IconeDoCartao(int i) => EPicareta(i) ? IconesDosItens.Do("picareta", SlotDeItem.Arma, CorComum)
            : IconesDosItens.Do(catalogo.Itens[i].Id, catalogo.Itens[i].Slot, CorComum);
        protected override string RotuloExtra(int i) => "Fabricar";

        protected override void Agir(int i)
        {
            if (EPicareta(i))
            {
                if (melhorarPicareta.Executar()) faixa.Mostrar($"Picareta nível {Progresso.NivelDaPicareta}!", 1.2f);
                return;
            }
            var d = catalogo.Itens[i];
            var item = Progresso.Equipado(d.Slot);
            if (item == null) return;
            var r = refinarItem.Executar(item.Id);
            if (!r.Forjou) return;
            faixa.Mostrar(r.SucessoCritico ? $"SUCESSO CRÍTICO! {d.Nome} +{r.NovoNivel}" : $"{d.Nome} +{r.NovoNivel}", r.SucessoCritico ? 2.5f : 1.2f);
        }

        protected override void AgirExtra(int i)
        {
            if (EPicareta(i)) return;
            var d = catalogo.Itens[i];
            var r = fabricarItem.Executar(d.Id);
            if (r.Fabricou) faixa.Mostrar($"{d.Nome} {RegrasDosItens.Nome(r.Item.Raridade)} fabricado!", 1.5f);
        }

        bool PodeFabricar(DefinicaoDeItem d, out double custo)
        {
            var p = Progresso;
            var regras = catalogo.ParametrosDosItens;
            custo = RegrasDosItens.CustoDeFabricar(regras, p.Estagio);
            return custo <= p.Ouro && regras.MaterialParaFabricar <= p.Material(d.MaterialId) && p.Inventario.Count < regras.LimiteDoInventario;
        }

        string Alvo(DefinicaoDeItem d) => d.Alvo == AlvoDoItem.Click ? "dano do click" : "dano automático";

        protected override void PreencherCartao(int i, Cartao c)
        {
            if (EPicareta(i))
            {
                bool podeP = PodeMelhorarPicareta(out int nivel, out double ouroP, out int minerio);
                c.AcaoExtra("Fabricar", false);
                c.BarraDoMarco(-1, "");
                c.Titulo("PICARETA", $"· nível {nivel}");
                c.Valor($"Mineração ×{RegrasDaMineracao.SegundosPorCiclo(new DefinicaoDeRecurso { SegundosPorCiclo = 1 }, 1) / RegrasDaMineracao.SegundosPorCiclo(new DefinicaoDeRecurso { SegundosPorCiclo = 1 }, nivel):0.##} mais rápida");
                if (RegrasDaMineracao.PodeMelhorar(nivel)) c.Proximo($"Melhorar: {FormatadorDeNumeros.Formatar(ouroP)} ouro + {minerio} {Ferro}", podeP);
                else c.ProximoNeutro("Nível máximo");
                c.Acao("Melhorar", podeP);
                return;
            }
            var d = catalogo.Itens[i];
            var p = Progresso;
            var item = p.Equipado(d.Slot);
            string material = catalogo.NomeDoMaterial(d.MaterialId);
            c.AcaoExtra("Fabricar", PodeFabricar(d, out double custoFabricar));
            c.BarraDoMarco(-1, "");

            if (item == null)
            {
                c.Titulo(d.Nome.ToUpperInvariant(), "· nada equipado");
                c.Valor($"Fabricar: {FormatadorDeNumeros.Formatar(custoFabricar)} ouro + {catalogo.ParametrosDosItens.MaterialParaFabricar} {material}");
                c.ProximoNeutro($"Tem {p.Material(d.MaterialId)} {material}");
                c.Acao("Refinar", false);
                return;
            }
            double ouro = RegrasDaForja.CustoEmOuro(d, item.Nivel);
            int custoMaterial = RegrasDaForja.CustoEmMaterial(d, item.Nivel);
            bool pode = ouro <= p.Ouro && custoMaterial <= p.Material(d.MaterialId);
            c.Titulo(d.Nome.ToUpperInvariant(), $"· {RegrasDosItens.Nome(item.Raridade)} +{item.Nivel}");
            c.Valor($"{Alvo(d)}: ×{FormatadorDeNumeros.Formatar(RegrasDosItens.Multiplicador(catalogo.ParametrosDosItens, d, item))}");
            c.Proximo($"Refinar: {FormatadorDeNumeros.Formatar(ouro)} ouro + {custoMaterial} {material}", pode);
            c.Acao("Refinar", pode);
        }

        protected override void PreencherDetalhe(int i, Detalhe d)
        {
            if (EPicareta(i))
            {
                bool podeP = PodeMelhorarPicareta(out int nivel, out double ouroP, out int minerio);
                d.Nome("PICARETA", "Pica os veios do mapa sozinha. Cada nível deixa o ciclo da mineração 15% mais rápido.");
                d.Atual("Efeito Atual", $"Nível {nivel}");
                d.Proximo("Efeito Próximo", RegrasDaMineracao.PodeMelhorar(nivel) ? $"Nível {nivel + 1}" : "Nível máximo");
                d.Custo($"{FormatadorDeNumeros.Formatar(ouroP)} Ouro + {minerio} {Ferro}");
                d.Acao("MELHORAR", podeP);
                return;
            }
            var t = catalogo.Itens[i];
            var p = Progresso;
            var regras = catalogo.ParametrosDosItens;
            var item = p.Equipado(t.Slot);
            string material = catalogo.NomeDoMaterial(t.MaterialId);
            d.Nome(t.Nome.ToUpperInvariant(), $"{t.Descricao}. Cada refino ×{1 + t.BonusPorNivel:0.##}, com {t.ChanceDeSucessoCritico * 100:0}% de sucesso crítico.");

            if (item == null)
            {
                d.Atual("Efeito Atual", "Nada equipado neste slot.");
                d.Proximo("Fabricar", $"Item novo do slot, raridade sorteada (tem {p.Material(t.MaterialId)} {material}).");
                d.Custo($"{FormatadorDeNumeros.Formatar(RegrasDosItens.CustoDeFabricar(regras, p.Estagio))} Ouro + {regras.MaterialParaFabricar} {material}");
                d.Acao(null, false);
                return;
            }
            double agora = RegrasDosItens.Multiplicador(regras, t, item);
            double depois = RegrasDosItens.MultiplicadorDepoisDoRefino(regras, t, item);
            double ouro = RegrasDaForja.CustoEmOuro(t, item.Nivel);
            int custoMaterial = RegrasDaForja.CustoEmMaterial(t, item.Nivel);
            d.Atual("Efeito Atual", $"{RegrasDosItens.Nome(item.Raridade)} +{item.Nivel}: ×{FormatadorDeNumeros.Formatar(agora)} no {Alvo(t)}");
            d.Proximo("Efeito Próximo", $"+{item.Nivel + 1}: ×{FormatadorDeNumeros.Formatar(depois)}  <color={TemaVisual.HexPositivo}>► {RegrasDePoder.TextoDoGanho(agora, depois)}</color>");
            d.Custo($"{FormatadorDeNumeros.Formatar(ouro)} Ouro + {custoMaterial} {material}");
            d.Acao("REFINAR", ouro <= p.Ouro && custoMaterial <= p.Material(t.MaterialId));
        }
    }
}
