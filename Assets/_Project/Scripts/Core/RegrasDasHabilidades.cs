using System;
using System.Collections.Generic;

namespace ALotOfDamage.Core
{
    public enum TipoDeHabilidade { Golpe, ReforcoDeDano, Critico, GolpeDuplo, Veneno }

    [Serializable]
    public class DefinicaoDeHabilidade
    {
        public string Id;      // único na árvore da classe; vazio nas que vêm do balanceamento antigo
        public string Nome;
        public TipoDeHabilidade Tipo;
        public float Recarga = 6;
        public float Duracao;
        // Golpe e Veneno: vezes o dano base (o veneno, a cada segundo); reforço, crítico e golpe duplo: o bônus somado
        public double Valor;
        // Quanto do recurso da classe (mana, energia ou fúria) gasta; 0 é de graça
        public double Custo;
    }

    public static class RegrasDasHabilidades
    {
        internal static DefinicaoDeHabilidade H(string id, string nome, TipoDeHabilidade tipo, float recarga, double valor, float duracao = 0) =>
            new DefinicaoDeHabilidade { Id = id, Nome = nome, Tipo = tipo, Recarga = recarga, Valor = valor, Duracao = duracao, Custo = RegrasDoRecurso.CustoPadrao(recarga) };

        static DefinicaoDeHabilidade F(string nome, TipoDeHabilidade tipo, float recarga, double valor, float duracao = 0) =>
            new DefinicaoDeHabilidade { Nome = nome, Tipo = tipo, Recarga = recarga, Valor = valor, Duracao = duracao };

        static readonly Dictionary<string, DefinicaoDeHabilidade[]> padrao = new Dictionary<string, DefinicaoDeHabilidade[]>
        {
            [Progresso.ClassePadrao] = new[]
            {
                H("golpe_pesado", "Golpe Pesado", TipoDeHabilidade.Golpe, 6, 8),
                H("grito_de_guerra", "Grito de Guerra", TipoDeHabilidade.ReforcoDeDano, 10, 0.5, 5),
                H("investida", "Investida", TipoDeHabilidade.Golpe, 15, 20),
            },
            ["mago"] = new[]
            {
                H("bola_de_fogo", "Bola de Fogo", TipoDeHabilidade.Golpe, 6, 9),
                H("raio_arcano", "Raio Arcano", TipoDeHabilidade.Golpe, 10, 15),
                H("concentracao", "Concentração", TipoDeHabilidade.Critico, 15, 0.3, 6),
            },
            ["arqueira"] = new[]
            {
                H("tiro_certeiro", "Tiro Certeiro", TipoDeHabilidade.Golpe, 6, 8),
                H("rajada", "Rajada", TipoDeHabilidade.Golpe, 10, 14),
                H("marca_do_cacador", "Marca do Caçador", TipoDeHabilidade.ReforcoDeDano, 15, 0.4, 8),
            },
            ["ladino"] = new[]
            {
                H("punhalada", "Punhalada", TipoDeHabilidade.Golpe, 6, 8),
                H("veneno", "Veneno", TipoDeHabilidade.Veneno, 10, 3, 6),
                H("sombras", "Sombras", TipoDeHabilidade.GolpeDuplo, 15, 0.6, 6),
            },
            ["lanceiro"] = new[]
            {
                H("estocada", "Estocada", TipoDeHabilidade.Golpe, 6, 8),
                H("giro_de_lanca", "Giro de Lança", TipoDeHabilidade.Golpe, 10, 14),
                H("perfurar_armadura", "Perfurar Armadura", TipoDeHabilidade.ReforcoDeDano, 15, 0.5, 6),
            },
        };

        // Duas habilidades do follower ativo (Z e X), pela família dele; o valor é em vezes o dano do follower
        static readonly Dictionary<FamiliaDoFollower, DefinicaoDeHabilidade[]> doFollower = new Dictionary<FamiliaDoFollower, DefinicaoDeHabilidade[]>
        {
            [FamiliaDoFollower.Humanoide] = new[] { F("Golpe Treinado", TipoDeHabilidade.Golpe, 8, 6), F("Grito de Apoio", TipoDeHabilidade.ReforcoDeDano, 18, 0.25, 6) },
            [FamiliaDoFollower.Besta] = new[] { F("Mordida", TipoDeHabilidade.Golpe, 7, 6), F("Uivo", TipoDeHabilidade.ReforcoDeDano, 18, 0.3, 5) },
            [FamiliaDoFollower.Ave] = new[] { F("Mergulho", TipoDeHabilidade.Golpe, 8, 7), F("Olhar Afiado", TipoDeHabilidade.Critico, 18, 0.15, 6) },
            [FamiliaDoFollower.Dragao] = new[] { F("Sopro", TipoDeHabilidade.Golpe, 10, 10), F("Brasas", TipoDeHabilidade.Veneno, 18, 2, 6) },
            [FamiliaDoFollower.Mitico] = new[] { F("Investida Lendária", TipoDeHabilidade.Golpe, 9, 8), F("Bênção", TipoDeHabilidade.ReforcoDeDano, 18, 0.35, 5) },
            [FamiliaDoFollower.Espirito] = new[] { F("Toque Etéreo", TipoDeHabilidade.Golpe, 8, 6), F("Eco", TipoDeHabilidade.GolpeDuplo, 18, 0.3, 6) },
            [FamiliaDoFollower.Constructo] = new[] { F("Soco de Pedra", TipoDeHabilidade.Golpe, 9, 8), F("Rachadura", TipoDeHabilidade.ReforcoDeDano, 20, 0.3, 6) },
        };

        public static IReadOnlyList<DefinicaoDeHabilidade> DoFollower(FamiliaDoFollower familia) => doFollower[familia];

        // O balanceamento da classe manda; vazio, vale o padrão dela
        public static IReadOnlyList<DefinicaoDeHabilidade> Da(DefinicaoDeClasse c)
        {
            if (c?.Habilidades != null && c.Habilidades.Count > 0) return c.Habilidades;
            return c?.Id != null && padrao.TryGetValue(c.Id, out var h) ? h : padrao[Progresso.ClassePadrao];
        }
    }

    // Estado de uma luta por habilidades: recargas, efeitos ativos e barra de ultimate. O tempo entra por parâmetro
    public sealed class CombateDeHabilidades
    {
        public const float UltimateCheia = 100;

        readonly IReadOnlyList<DefinicaoDeHabilidade> habilidades;
        readonly float[] recarga, ativa;
        float desdeOVeneno;

        readonly RecursoDeCombate recurso;

        // sem recurso, as habilidades não custam nada (follower e testes)
        public CombateDeHabilidades(IReadOnlyList<DefinicaoDeHabilidade> habilidades, RecursoDeCombate recurso = null)
        {
            this.habilidades = habilidades;
            this.recurso = recurso;
            recarga = new float[habilidades.Count];
            ativa = new float[habilidades.Count];
        }

        public int Quantidade => habilidades.Count;
        public float Ultimate { get; private set; }

        public bool Pronta(int i) => i >= 0 && i < Quantidade && recarga[i] <= 0;

        public bool PodeUsar(int i) => Pronta(i) && (recurso == null || recurso.Pode(habilidades[i].Custo));

        // 1 acabou de usar, 0 pronta
        public float FracaoDaRecarga(int i) => habilidades[i].Recarga <= 0 ? 0 : Math.Max(0, recarga[i] / habilidades[i].Recarga);

        public int PrimeiraPronta()
        {
            for (int i = 0; i < Quantidade; i++)
                if (PodeUsar(i)) return i;
            return -1;
        }

        // golpe: vezes o dano base que a habilidade causa na hora (0 para as que só deixam um efeito)
        public bool Usar(int i, out double golpe)
        {
            golpe = 0;
            if (!PodeUsar(i)) return false;
            var h = habilidades[i];
            recurso?.Gastar(h.Custo);
            recarga[i] = h.Recarga;
            ativa[i] = h.Duracao;
            if (h.Tipo == TipoDeHabilidade.Golpe) golpe = h.Valor;
            if (h.Tipo == TipoDeHabilidade.Veneno) desdeOVeneno = 0;
            return true;
        }

        // Passa o tempo e devolve o dano de veneno que venceu, em vezes o dano base
        public double Avancar(float dt)
        {
            double veneno = 0;
            recurso?.Avancar(dt);
            for (int i = 0; i < Quantidade; i++)
            {
                if (recarga[i] > 0) recarga[i] = Zerar(recarga[i] - dt);
                if (ativa[i] <= 0) continue;
                if (habilidades[i].Tipo == TipoDeHabilidade.Veneno)
                {
                    desdeOVeneno += Math.Min(dt, ativa[i]);
                    while (desdeOVeneno >= 0.999f) { desdeOVeneno -= 1; veneno += habilidades[i].Valor; }
                }
                ativa[i] = Zerar(ativa[i] - dt);
            }
            return veneno;
        }

        // sobra de arredondamento conta como zero
        static float Zerar(float t) => t < 0.001f ? 0 : t;

        double Somar(TipoDeHabilidade tipo)
        {
            double soma = 0;
            for (int i = 0; i < Quantidade; i++)
                if (ativa[i] > 0 && habilidades[i].Tipo == tipo) soma += habilidades[i].Valor;
            return soma;
        }

        public double MultiplicadorDeDano => 1 + Somar(TipoDeHabilidade.ReforcoDeDano);
        public double CriticoExtra => Somar(TipoDeHabilidade.Critico);
        public double ChanceDeGolpeDuplo => Somar(TipoDeHabilidade.GolpeDuplo);

        public void Carregar(float carga) => Ultimate = Math.Min(UltimateCheia, Ultimate + carga);

        public bool GastarUltimate()
        {
            if (Ultimate < UltimateCheia) return false;
            Ultimate = 0;
            return true;
        }
    }
}
