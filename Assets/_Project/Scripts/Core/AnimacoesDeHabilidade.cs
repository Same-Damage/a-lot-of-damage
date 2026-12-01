using System.Collections.Generic;

namespace ALotOfDamage.Core
{
    // Onde uma etapa da animação acontece na arena
    public enum LugarDoEfeito
    {
        Inimigo,        // no corpo do inimigo
        ChaoDoInimigo,  // no chão, sob o inimigo
        Heroi,          // no corpo de quem lançou
        ChaoDoHeroi,    // no chão, sob quem lançou
        Trajeto,        // voa de quem lançou até o inimigo
        Ceu,            // cai do alto sobre o inimigo
    }

    // Cor de cada tom de um efeito (hex), do núcleo à sombra
    public sealed class CoresDoEfeito
    {
        public string Nucleo, Brilho, Luz, Base, Sombra, Fumaca, FumacaEscura, Faisca, Contorno = "#140A10";

        public CoresDoEfeito(string nucleo, string brilho, string luz, string @base, string sombra, string fumaca, string fumacaEscura, string faisca)
        {
            Nucleo = nucleo; Brilho = brilho; Luz = luz; Base = @base; Sombra = sombra; Fumaca = fumaca; FumacaEscura = fumacaEscura; Faisca = faisca;
        }
    }

    public sealed class EtapaDoEfeito
    {
        public string Quadros;            // id em DesenhosDeEfeitos
        public CoresDoEfeito Cores;
        public LugarDoEfeito Lugar;
        public float Inicio;              // segundos depois de lançar
        public float PorQuadro = 0.045f;
        public float Escala = 1;
        public bool Impacto;              // o dano entra quando esta etapa começa
        public float Voo = 0.28f;         // duração do voo (Trajeto e Ceu)
        public float Altura = 1.1f;       // metros acima do pé (no corpo)
    }

    public sealed class AnimacaoDeHabilidade
    {
        public string Id;
        public EtapaDoEfeito[] Etapas;
        // ultimates: faixas de cinema, tela escurece, câmera lenta curta e clarão no impacto, sem parar a luta
        public bool Cinematica;
        public float Tremor = 0.08f;

        public float Duracao
        {
            get
            {
                float d = 0;
                foreach (var e in Etapas)
                {
                    float voo = e.Lugar == LugarDoEfeito.Trajeto || e.Lugar == LugarDoEfeito.Ceu ? e.Voo : 0;
                    d = System.Math.Max(d, e.Inicio + voo + DesenhosDeEfeitos.Quadros(e.Quadros).Count * e.PorQuadro);
                }
                return d;
            }
        }

        // momento em que o dano entra (o da primeira etapa de impacto; sem ela, na hora)
        public float Impacto
        {
            get
            {
                foreach (var e in Etapas)
                    if (e.Impacto) return e.Inicio + (e.Lugar == LugarDoEfeito.Trajeto || e.Lugar == LugarDoEfeito.Ceu ? e.Voo : 0);
                return 0;
            }
        }
    }

    // Qual animação cada habilidade, ultimate e status usa
    public static class AnimacoesDeHabilidade
    {
        public static readonly CoresDoEfeito Aco = new CoresDoEfeito("#FFFFFF", "#E8F4FF", "#A8C8F0", "#6A88C0", "#34406E", "#8A8A9A", "#4A4A5A", "#FFE08A");
        public static readonly CoresDoEfeito Fogo = new CoresDoEfeito("#FFFBE0", "#FFE070", "#FFA030", "#E8501E", "#8A1E14", "#6A5A58", "#3A3034", "#FFD040");
        public static readonly CoresDoEfeito Arcano = new CoresDoEfeito("#FFFFFF", "#D8F0FF", "#78C8FF", "#4060E8", "#2A1C78", "#6A6A9A", "#30305A", "#B8E8FF");
        public static readonly CoresDoEfeito Veneno = new CoresDoEfeito("#F4FFE0", "#C8FF70", "#7CE040", "#3E9A2A", "#1E4A1E", "#5A7A50", "#2A3A28", "#E8FF90");
        public static readonly CoresDoEfeito Sombra = new CoresDoEfeito("#FFE8FF", "#E0A0FF", "#A060E0", "#5A2A9A", "#24103E", "#3A2A4A", "#140A1E", "#FF80E0");
        public static readonly CoresDoEfeito Gelo = new CoresDoEfeito("#FFFFFF", "#E0FFFF", "#A0E8FF", "#5AA8E0", "#2A5A9A", "#8AA8C0", "#4A6A8A", "#FFFFFF");
        public static readonly CoresDoEfeito Sagrado = new CoresDoEfeito("#FFFFFF", "#FFF8C8", "#FFE070", "#E0A830", "#8A5A18", "#A89070", "#5A4A38", "#FFFFFF");
        public static readonly CoresDoEfeito Furia = new CoresDoEfeito("#FFF0E0", "#FFB070", "#FF6040", "#C82020", "#5A0A14", "#6A4A48", "#3A2228", "#FFD060");
        public static readonly CoresDoEfeito Natureza = new CoresDoEfeito("#FFFFF0", "#F0FFB0", "#B8E070", "#6AA040", "#2E5A24", "#8A7A50", "#4A3E2A", "#FFE890");
        public static readonly CoresDoEfeito Sangue = new CoresDoEfeito("#FFE0E0", "#FF8080", "#E03030", "#A01020", "#4A0410", "#5A3030", "#2A1418", "#FF6060");
        public static readonly CoresDoEfeito Terra = new CoresDoEfeito("#FFF6E0", "#F0D8A0", "#C8A070", "#8A6440", "#4A3020", "#7A6A58", "#3E342A", "#FFE0A0");

        static EtapaDoEfeito E(string quadros, CoresDoEfeito cores, LugarDoEfeito lugar, float inicio = 0, bool impacto = false, float escala = 1, float porQuadro = 0.045f, float voo = 0.28f, float altura = 1.1f) =>
            new EtapaDoEfeito { Quadros = quadros, Cores = cores, Lugar = lugar, Inicio = inicio, Impacto = impacto, Escala = escala, PorQuadro = porQuadro, Voo = voo, Altura = altura };

        static AnimacaoDeHabilidade A(string id, params EtapaDoEfeito[] etapas) => new AnimacaoDeHabilidade { Id = id, Etapas = etapas };

        static AnimacaoDeHabilidade U(string id, float tremor, params EtapaDoEfeito[] etapas) =>
            new AnimacaoDeHabilidade { Id = id, Etapas = etapas, Cinematica = true, Tremor = tremor };

        // Golpes comuns reaproveitados
        static AnimacaoDeHabilidade Corte(string id, CoresDoEfeito c) =>
            A(id, E("corte", c, LugarDoEfeito.Inimigo, 0, true), E("faisca", c, LugarDoEfeito.Inimigo, 0.09f));

        static AnimacaoDeHabilidade CortePesado(string id, CoresDoEfeito c) =>
            A(id, E("aura", c, LugarDoEfeito.ChaoDoHeroi, 0, false, 0.7f, 0.03f), E("corte_pesado", c, LugarDoEfeito.Inimigo, 0.12f, true, 1, 0.05f),
                E("onda", c, LugarDoEfeito.ChaoDoInimigo, 0.24f, false, 0.8f));

        static AnimacaoDeHabilidade Projetil(string id, string quadros, CoresDoEfeito c, float voo = 0.28f) =>
            A(id, E(quadros, c, LugarDoEfeito.Trajeto, 0, true, 1, 0.05f, voo), E("explosao", c, LugarDoEfeito.Inimigo, voo, false, 0.9f, 0.05f));

        static AnimacaoDeHabilidade Aura(string id, CoresDoEfeito c) =>
            A(id, E("runas", c, LugarDoEfeito.ChaoDoHeroi, 0, false, 0.8f, 0.05f), E("aura", c, LugarDoEfeito.ChaoDoHeroi, 0.05f, true, 1, 0.05f));

        static readonly Dictionary<string, AnimacaoDeHabilidade[]> daClasse = new Dictionary<string, AnimacaoDeHabilidade[]>
        {
            [Progresso.ClassePadrao] = new[]
            {
                CortePesado("golpe_pesado", Aco),
                A("grito_de_guerra", E("onda", Furia, LugarDoEfeito.ChaoDoHeroi, 0, false, 0.8f), E("aura", Furia, LugarDoEfeito.ChaoDoHeroi, 0, true, 1.1f, 0.045f)),
                A("investida", E("onda", Terra, LugarDoEfeito.ChaoDoHeroi, 0, false, 0.7f, 0.035f), E("corte_pesado", Aco, LugarDoEfeito.Inimigo, 0.15f, true, 1.2f, 0.045f),
                    E("onda", Terra, LugarDoEfeito.ChaoDoInimigo, 0.25f, false, 1.1f), E("faisca", Aco, LugarDoEfeito.Inimigo, 0.25f, false, 1.4f)),
            },
            ["mago"] = new[]
            {
                A("bola_de_fogo", E("runas", Fogo, LugarDoEfeito.ChaoDoHeroi, 0, false, 0.6f, 0.03f), E("bola_de_fogo", Fogo, LugarDoEfeito.Trajeto, 0.1f, true, 1, 0.05f, 0.3f),
                    E("explosao", Fogo, LugarDoEfeito.Inimigo, 0.4f, false, 1, 0.05f)),
                A("raio_arcano", E("runas", Arcano, LugarDoEfeito.ChaoDoInimigo, 0, false, 0.8f, 0.03f), E("raio", Arcano, LugarDoEfeito.ChaoDoInimigo, 0.18f, true, 1, 0.045f),
                    E("faisca", Arcano, LugarDoEfeito.Inimigo, 0.3f, false, 1.3f)),
                Aura("concentracao", Arcano),
            },
            ["arqueira"] = new[]
            {
                A("tiro_certeiro", E("flecha", Natureza, LugarDoEfeito.Trajeto, 0, true, 1, 0.04f, 0.16f), E("faisca", Natureza, LugarDoEfeito.Inimigo, 0.16f, false, 1.1f)),
                A("rajada", E("flecha", Natureza, LugarDoEfeito.Trajeto, 0, true, 1, 0.04f, 0.15f), E("flecha", Natureza, LugarDoEfeito.Trajeto, 0.08f, false, 1, 0.04f, 0.15f),
                    E("flecha", Natureza, LugarDoEfeito.Trajeto, 0.16f, false, 1, 0.04f, 0.15f), E("faisca", Natureza, LugarDoEfeito.Inimigo, 0.31f, false, 1.4f)),
                A("marca_do_cacador", E("runas", Sagrado, LugarDoEfeito.ChaoDoInimigo, 0, true, 0.8f, 0.05f), E("aura", Natureza, LugarDoEfeito.ChaoDoHeroi, 0, false, 0.8f)),
            },
            ["ladino"] = new[]
            {
                Corte("punhalada", Aco),
                A("veneno", E("nuvem", Veneno, LugarDoEfeito.ChaoDoInimigo, 0, true, 1, 0.06f)),
                A("sombras", E("sombras", Sombra, LugarDoEfeito.Inimigo, 0, true, 1, 0.045f)),
            },
            ["lanceiro"] = new[]
            {
                Corte("estocada", Aco),
                CortePesado("giro_de_lanca", Aco),
                A("perfurar_armadura", E("runas", Sagrado, LugarDoEfeito.ChaoDoInimigo, 0, true, 0.8f, 0.05f), E("faisca", Sagrado, LugarDoEfeito.Inimigo, 0.15f, false, 1.2f)),
            },
        };

        static readonly Dictionary<string, AnimacaoDeHabilidade> ultimates = new Dictionary<string, AnimacaoDeHabilidade>
        {
            [Progresso.ClassePadrao] = U("golpe_devastador", 0.22f,
                E("aura", Furia, LugarDoEfeito.ChaoDoHeroi, 0, false, 1.4f, 0.04f),
                E("corte_pesado", Aco, LugarDoEfeito.Inimigo, 0.35f, true, 1.8f, 0.05f),
                E("onda", Furia, LugarDoEfeito.ChaoDoInimigo, 0.45f, false, 1.6f, 0.05f),
                E("explosao", Fogo, LugarDoEfeito.Inimigo, 0.5f, false, 1.3f, 0.05f)),
            ["mago"] = U("chuva_de_meteoros", 0.3f,
                E("runas", Fogo, LugarDoEfeito.ChaoDoInimigo, 0, false, 1.5f, 0.05f),
                E("meteoro", Fogo, LugarDoEfeito.Ceu, 0.15f, true, 1.6f, 0.05f, 0.35f),
                E("explosao", Fogo, LugarDoEfeito.Inimigo, 0.5f, false, 1.3f, 0.05f),
                E("meteoro", Fogo, LugarDoEfeito.Ceu, 0.35f, false, 1.2f, 0.05f, 0.35f),
                E("explosao", Fogo, LugarDoEfeito.Inimigo, 0.7f, false, 1.1f, 0.05f),
                E("meteoro", Fogo, LugarDoEfeito.Ceu, 0.55f, false, 2f, 0.05f, 0.35f),
                E("explosao", Fogo, LugarDoEfeito.Inimigo, 0.9f, false, 1.7f, 0.055f),
                E("onda", Fogo, LugarDoEfeito.ChaoDoInimigo, 0.9f, false, 1.8f, 0.05f)),
            ["arqueira"] = U("chuva_de_flechas", 0.18f,
                E("aura", Natureza, LugarDoEfeito.ChaoDoHeroi, 0, false, 1.1f, 0.035f),
                E("chuva_de_flechas", Natureza, LugarDoEfeito.ChaoDoInimigo, 0.25f, true, 1.3f, 0.06f),
                E("onda", Terra, LugarDoEfeito.ChaoDoInimigo, 0.55f, false, 1.2f)),
            ["ladino"] = U("danca_das_laminas", 0.2f,
                E("sombras", Sombra, LugarDoEfeito.Inimigo, 0, false, 1.2f, 0.035f),
                E("laminas", Aco, LugarDoEfeito.Inimigo, 0.2f, true, 1.4f, 0.05f)),
            ["lanceiro"] = U("estocada_celeste", 0.28f,
                E("runas", Sagrado, LugarDoEfeito.ChaoDoInimigo, 0, false, 1.5f, 0.04f),
                E("pilar", Sagrado, LugarDoEfeito.ChaoDoInimigo, 0.3f, true, 1.2f, 0.055f),
                E("onda", Sagrado, LugarDoEfeito.ChaoDoInimigo, 0.45f, false, 1.6f)),
        };

        static readonly Dictionary<FamiliaDoFollower, AnimacaoDeHabilidade[]> doFollower = new Dictionary<FamiliaDoFollower, AnimacaoDeHabilidade[]>
        {
            [FamiliaDoFollower.Humanoide] = new[] { Corte("golpe_treinado", Aco), Aura("grito_de_apoio", Sagrado) },
            [FamiliaDoFollower.Besta] = new[] { A("mordida", E("mandibula", Sangue, LugarDoEfeito.Inimigo, 0, true, 1, 0.045f)), Aura("uivo", Furia) },
            [FamiliaDoFollower.Ave] = new[] { CortePesado("mergulho", Arcano), Aura("olhar_afiado", Natureza) },
            [FamiliaDoFollower.Dragao] = new[] { Projetil("sopro", "bola_de_fogo", Fogo, 0.25f), A("brasas", E("explosao", Fogo, LugarDoEfeito.Inimigo, 0, true, 0.7f, 0.05f)) },
            [FamiliaDoFollower.Mitico] = new[] { CortePesado("investida_lendaria", Sagrado), Aura("bencao", Sagrado) },
            [FamiliaDoFollower.Espirito] = new[] { A("toque_etereo", E("gelo", Gelo, LugarDoEfeito.ChaoDoInimigo, 0, true, 1, 0.05f)), A("eco", E("sombras", Arcano, LugarDoEfeito.Inimigo, 0, true, 0.9f)) },
            [FamiliaDoFollower.Constructo] = new[] { A("soco_de_pedra", E("onda", Terra, LugarDoEfeito.ChaoDoInimigo, 0, true, 1, 0.04f), E("faisca", Terra, LugarDoEfeito.Inimigo, 0, false, 1.3f)),
                A("rachadura", E("onda", Terra, LugarDoEfeito.ChaoDoInimigo, 0, true, 1.3f, 0.05f)) },
        };

        // Habilidades novas da árvore, pelo id
        static readonly Dictionary<string, AnimacaoDeHabilidade> daArvore = Montar(
            // guerreiro
            A("fenda_sismica", E("onda", Terra, LugarDoEfeito.ChaoDoHeroi, 0, false, 0.8f, 0.035f), E("corte_pesado", Terra, LugarDoEfeito.Inimigo, 0.1f, true, 1.1f),
                E("onda", Terra, LugarDoEfeito.ChaoDoInimigo, 0.2f, false, 1.3f)),
            A("executar", E("aura", Furia, LugarDoEfeito.ChaoDoHeroi, 0, false, 0.9f, 0.03f), E("corte_pesado", Sangue, LugarDoEfeito.Inimigo, 0.18f, true, 1.5f, 0.05f),
                E("faisca", Sangue, LugarDoEfeito.Inimigo, 0.3f, false, 1.8f), E("onda", Sangue, LugarDoEfeito.ChaoDoInimigo, 0.3f, false, 1.2f)),
            A("furia_cega", E("aura", Sangue, LugarDoEfeito.ChaoDoHeroi, 0, true, 1.1f), E("onda", Furia, LugarDoEfeito.ChaoDoHeroi, 0.05f, false, 0.7f)),
            A("estandarte", E("pilar", Sagrado, LugarDoEfeito.ChaoDoHeroi, 0, false, 0.8f, 0.04f), E("runas", Sagrado, LugarDoEfeito.ChaoDoHeroi, 0.1f, true, 1.1f)),
            A("redemoinho", E("laminas", Aco, LugarDoEfeito.Heroi, 0, true, 0.9f, 0.035f), E("onda", Aco, LugarDoEfeito.ChaoDoHeroi, 0.1f, false, 0.9f)),
            A("terremoto", E("onda", Terra, LugarDoEfeito.ChaoDoHeroi, 0, false, 1.2f, 0.04f), E("onda", Terra, LugarDoEfeito.ChaoDoInimigo, 0.15f, true, 1.7f, 0.05f),
                E("explosao", Terra, LugarDoEfeito.Inimigo, 0.2f, false, 1.2f)),
            // mago
            A("lanca_de_chamas", E("bola_de_fogo", Fogo, LugarDoEfeito.Trajeto, 0, true, 1.4f, 0.04f, 0.18f), E("corte", Fogo, LugarDoEfeito.Inimigo, 0.18f, false, 1.4f),
                E("explosao", Fogo, LugarDoEfeito.Inimigo, 0.2f, false, 0.7f)),
            A("supernova", E("runas", Fogo, LugarDoEfeito.ChaoDoInimigo, 0, false, 1.4f, 0.04f), E("pilar", Fogo, LugarDoEfeito.ChaoDoInimigo, 0.2f, false, 1.1f, 0.04f),
                E("explosao", Fogo, LugarDoEfeito.Inimigo, 0.35f, true, 1.9f, 0.055f), E("onda", Fogo, LugarDoEfeito.ChaoDoInimigo, 0.4f, false, 1.8f)),
            A("corrente_de_raios", E("raio", Arcano, LugarDoEfeito.ChaoDoInimigo, 0, true, 0.8f, 0.035f), E("raio", Arcano, LugarDoEfeito.ChaoDoInimigo, 0.12f, false, 1, 0.035f),
                E("faisca", Arcano, LugarDoEfeito.Inimigo, 0.2f, false, 1.4f)),
            A("tempestade_arcana", E("runas", Arcano, LugarDoEfeito.ChaoDoInimigo, 0, false, 1.5f, 0.04f), E("raio", Arcano, LugarDoEfeito.ChaoDoInimigo, 0.2f, true, 1.3f, 0.04f),
                E("raio", Arcano, LugarDoEfeito.ChaoDoInimigo, 0.32f, false, 1, 0.04f), E("raio", Arcano, LugarDoEfeito.ChaoDoInimigo, 0.44f, false, 1.2f, 0.04f),
                E("onda", Arcano, LugarDoEfeito.ChaoDoInimigo, 0.45f, false, 1.4f)),
            A("mente_afiada", E("runas", Sagrado, LugarDoEfeito.ChaoDoHeroi, 0, false, 0.9f, 0.04f), E("aura", Arcano, LugarDoEfeito.ChaoDoHeroi, 0.05f, true, 1.1f)),
            A("sobrecarga", E("aura", Arcano, LugarDoEfeito.ChaoDoHeroi, 0, true, 1.3f, 0.035f), E("raio", Arcano, LugarDoEfeito.ChaoDoHeroi, 0.05f, false, 0.7f, 0.035f)),
            // arqueira
            A("flecha_perfurante", E("flecha", Aco, LugarDoEfeito.Trajeto, 0, true, 1.4f, 0.04f, 0.12f), E("corte", Aco, LugarDoEfeito.Inimigo, 0.12f, false, 1.2f),
                E("faisca", Aco, LugarDoEfeito.Inimigo, 0.14f, false, 1.3f)),
            A("tiro_do_falcao", E("aura", Natureza, LugarDoEfeito.ChaoDoHeroi, 0, false, 0.9f, 0.03f), E("flecha", Sagrado, LugarDoEfeito.Trajeto, 0.2f, true, 2, 0.04f, 0.14f),
                E("explosao", Sagrado, LugarDoEfeito.Inimigo, 0.34f, false, 1.1f)),
            A("flechas_gemeas", E("flecha", Natureza, LugarDoEfeito.Trajeto, 0, true, 1, 0.04f, 0.14f), E("flecha", Natureza, LugarDoEfeito.Trajeto, 0.05f, false, 1, 0.04f, 0.14f),
                E("faisca", Natureza, LugarDoEfeito.Inimigo, 0.19f, false, 1.2f)),
            A("flecha_venenosa", E("flecha", Veneno, LugarDoEfeito.Trajeto, 0, true, 1.2f, 0.04f, 0.15f), E("nuvem", Veneno, LugarDoEfeito.ChaoDoInimigo, 0.15f, false, 0.8f, 0.05f)),
            A("olho_de_lince", E("runas", Natureza, LugarDoEfeito.ChaoDoInimigo, 0, true, 1, 0.04f), E("aura", Natureza, LugarDoEfeito.ChaoDoHeroi, 0, false, 0.8f)),
            A("cacada", E("aura", Natureza, LugarDoEfeito.ChaoDoHeroi, 0, true, 1.2f), E("runas", Natureza, LugarDoEfeito.ChaoDoHeroi, 0, false, 1.1f, 0.05f)),
            // ladino
            A("golpe_nas_costas", E("sombras", Sombra, LugarDoEfeito.Inimigo, 0, true, 0.8f, 0.035f), E("faisca", Aco, LugarDoEfeito.Inimigo, 0.15f, false, 1.2f)),
            A("assassinato", E("sombras", Sombra, LugarDoEfeito.Inimigo, 0, false, 1.1f, 0.035f), E("corte_pesado", Sangue, LugarDoEfeito.Inimigo, 0.25f, true, 1.5f, 0.045f),
                E("faisca", Sangue, LugarDoEfeito.Inimigo, 0.35f, false, 1.8f)),
            A("lamina_toxica", E("corte", Veneno, LugarDoEfeito.Inimigo, 0, true, 1.2f), E("nuvem", Veneno, LugarDoEfeito.ChaoDoInimigo, 0.1f, false, 0.7f)),
            A("praga", E("nuvem", Veneno, LugarDoEfeito.ChaoDoInimigo, 0, true, 1.5f, 0.06f), E("runas", Veneno, LugarDoEfeito.ChaoDoInimigo, 0, false, 1.4f, 0.05f)),
            A("passo_sombrio", E("sombras", Sombra, LugarDoEfeito.Heroi, 0, true, 0.8f, 0.035f), E("aura", Sombra, LugarDoEfeito.ChaoDoHeroi, 0, false, 0.9f)),
            A("mil_cortes", E("laminas", Sombra, LugarDoEfeito.Inimigo, 0, true, 1.2f, 0.04f), E("sombras", Sombra, LugarDoEfeito.Inimigo, 0.2f, false, 1, 0.035f)),
            // lanceiro
            A("estocada_dupla", E("corte", Aco, LugarDoEfeito.Inimigo, 0, true, 1.1f), E("corte", Aco, LugarDoEfeito.Inimigo, 0.12f, false, 1.3f),
                E("faisca", Aco, LugarDoEfeito.Inimigo, 0.15f, false, 1.2f)),
            A("lanca_trovejante", E("runas", Arcano, LugarDoEfeito.ChaoDoInimigo, 0, false, 1.1f, 0.035f), E("raio", Arcano, LugarDoEfeito.ChaoDoInimigo, 0.15f, true, 1.2f),
                E("corte_pesado", Arcano, LugarDoEfeito.Inimigo, 0.2f, false, 1.2f)),
            A("ciclone", E("laminas", Aco, LugarDoEfeito.Inimigo, 0, true, 1, 0.035f), E("onda", Aco, LugarDoEfeito.ChaoDoInimigo, 0.1f, false, 1)),
            A("varredura", E("corte_pesado", Aco, LugarDoEfeito.Inimigo, 0, true, 1.6f, 0.045f), E("onda", Terra, LugarDoEfeito.ChaoDoInimigo, 0.15f, false, 1.4f)),
            A("postura_firme", E("runas", Terra, LugarDoEfeito.ChaoDoHeroi, 0, false, 1, 0.05f), E("aura", Terra, LugarDoEfeito.ChaoDoHeroi, 0.05f, true, 1.1f)),
            A("ponto_vital", E("runas", Sangue, LugarDoEfeito.ChaoDoInimigo, 0, true, 0.9f, 0.04f), E("faisca", Sangue, LugarDoEfeito.Inimigo, 0.12f, false, 1.3f)));

        static Dictionary<string, AnimacaoDeHabilidade> Montar(params AnimacaoDeHabilidade[] lista)
        {
            var d = new Dictionary<string, AnimacaoDeHabilidade>();
            foreach (var a in lista) d[a.Id] = a;
            return d;
        }

        // Animação de uma habilidade da classe: as novas pelo id; as iniciais pela posição no ramo
        public static AnimacaoDeHabilidade DaHabilidade(string classeId, DefinicaoDeHabilidade h)
        {
            if (h?.Id != null && daArvore.TryGetValue(h.Id, out var a)) return a;
            var iniciais = RegrasDasHabilidades.Da(new DefinicaoDeClasse { Id = classeId });
            for (int i = 0; i < iniciais.Count; i++)
                if (h != null && (iniciais[i].Id == h.Id || iniciais[i].Nome == h.Nome)) return DaClasse(classeId, i);
            return DaClasse(classeId, 0);
        }

        public static AnimacaoDeHabilidade DaClasse(string classeId, int indice)
        {
            if (classeId == null || !daClasse.TryGetValue(classeId, out var lista)) lista = daClasse[Progresso.ClassePadrao];
            return lista[System.Math.Max(0, System.Math.Min(lista.Length - 1, indice))];
        }

        public static AnimacaoDeHabilidade DaUltimate(string classeId) =>
            classeId != null && ultimates.TryGetValue(classeId, out var u) ? u : ultimates[Progresso.ClassePadrao];

        public static AnimacaoDeHabilidade DoFollower(FamiliaDoFollower familia, int indice)
        {
            var lista = doFollower[familia];
            return lista[System.Math.Max(0, System.Math.Min(lista.Length - 1, indice))];
        }

        // Laço que fica no inimigo enquanto o status dura
        public static (string quadros, CoresDoEfeito cores) DoStatus(EfeitoDeStatus e) => e switch
        {
            EfeitoDeStatus.Envenenado => ("s_veneno", Veneno),
            EfeitoDeStatus.Sangrando => ("s_sangue", Sangue),
            EfeitoDeStatus.Queimando => ("s_fogo", Fogo),
            EfeitoDeStatus.Atordoado => ("s_estrelas", Sagrado),
            _ => ("s_gelo", Gelo),
        };

        // Fumaça vermelha do chefe enfurecido, nas fases 1 e 2
        public static (string quadros, CoresDoEfeito cores) DaFaseDoChefe => ("s_fogo", Furia);

        public static IEnumerable<AnimacaoDeHabilidade> Todas()
        {
            foreach (var l in daClasse.Values) foreach (var a in l) yield return a;
            foreach (var a in ultimates.Values) yield return a;
            foreach (var a in daArvore.Values) yield return a;
            foreach (var l in doFollower.Values) foreach (var a in l) yield return a;
        }
    }
}
