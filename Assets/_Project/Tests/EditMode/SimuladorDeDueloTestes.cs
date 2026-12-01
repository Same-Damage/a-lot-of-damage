using System.Linq;
using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class SimuladorDeDueloTestes
    {
        static readonly ParametrosDaArena P = new ParametrosDaArena();

        static CombatenteDoDuelo Lutador(string nome, string classe, double dano, double critico = 0, DefinicaoDeFollower follower = null) =>
            new CombatenteDoDuelo
            {
                Nome = nome,
                Atributos = new AtributosDeCombate
                {
                    DanoDoClick = dano, DanoAutomatico = dano / 2, ChanceCritica = critico,
                    Classe = new DefinicaoDeClasse { Id = classe, Nome = classe, NomeDaUltimate = "Ultimate", MultiplicadorDaUltimate = 50 },
                    Follower = follower, DanoDoFollower = follower == null ? 0 : dano / 4,
                },
            };

        [Test]
        public void A_mesma_semente_da_a_mesma_luta()
        {
            var a = SimuladorDeDuelo.Simular(P, Lutador("A", "ladino", 100, 0.2), Lutador("B", "mago", 100, 0.2), 42);
            var b = SimuladorDeDuelo.Simular(P, Lutador("A", "ladino", 100, 0.2), Lutador("B", "mago", 100, 0.2), 42);
            Assert.AreEqual(a.Venceu, b.Venceu);
            Assert.AreEqual(a.Lances.Count, b.Lances.Count);
            for (int i = 0; i < a.Lances.Count; i++) Assert.AreEqual(a.Lances[i].Dano, b.Lances[i].Dano);
        }

        [Test]
        public void Muito_mais_forte_vence()
        {
            var r = SimuladorDeDuelo.Simular(P, Lutador("A", "guerreiro", 1000), Lutador("B", "guerreiro", 10), 1);
            Assert.IsTrue(r.Venceu);
            Assert.LessOrEqual(r.Lances.Last().VidaDoAlvo, 0);
        }

        [Test]
        public void Mais_fraco_perde()
        {
            var r = SimuladorDeDuelo.Simular(P, Lutador("A", "guerreiro", 10), Lutador("B", "guerreiro", 1000), 1);
            Assert.IsFalse(r.Venceu);
        }

        [Test]
        public void Tempo_esgotado_da_a_vitoria_ao_defensor()
        {
            var p = new ParametrosDaArena { DuracaoDoDuelo = 3 };
            var r = SimuladorDeDuelo.Simular(p, Lutador("A", "guerreiro", 100), Lutador("B", "guerreiro", 100), 7);
            Assert.IsFalse(r.Venceu);
            Assert.AreEqual(3, r.Duracao, 0.11);
            Assert.IsTrue(r.Lances.All(l => l.Tempo <= 3.0001f));
        }

        [Test]
        public void Usa_as_habilidades_da_classe_e_a_ultimate()
        {
            var r = SimuladorDeDuelo.Simular(P, Lutador("A", "mago", 100), Lutador("B", "mago", 100), 3);
            var nomes = RegrasDasHabilidades.Da(new DefinicaoDeClasse { Id = "mago" }).Select(h => h.Nome);
            foreach (var n in nomes) Assert.IsTrue(r.Lances.Any(l => l.Tipo == TipoDeLance.Habilidade && l.Nome == n), n);
            Assert.IsTrue(r.Lances.Any(l => l.Tipo == TipoDeLance.Ultimate));
        }

        [Test]
        public void O_follower_luta_e_usa_as_habilidades_dele()
        {
            var f = new DefinicaoDeFollower { Id = "lobo", Nome = "Lobo", Familia = FamiliaDoFollower.Besta };
            var r = SimuladorDeDuelo.Simular(P, Lutador("A", "guerreiro", 100, 0, f), Lutador("B", "guerreiro", 100), 5);
            Assert.IsTrue(r.Lances.Any(l => l.Lado == 0 && l.Tipo == TipoDeLance.Follower));
            Assert.IsTrue(r.Lances.Any(l => l.Lado == 0 && l.Tipo == TipoDeLance.HabilidadeDoFollower && l.Nome == "Mordida"));
            Assert.IsFalse(r.Lances.Any(l => l.Lado == 1 && l.Tipo == TipoDeLance.Follower));
        }

        [Test]
        public void Classe_pesa_com_o_mesmo_dano()
        {
            // Com tudo igual, classes diferentes não lutam iguais: as habilidades e passivas mudam o dano causado
            double Total(string classe) => SimuladorDeDuelo.Simular(new ParametrosDaArena { DuracaoDoDuelo = 20 },
                Lutador("A", classe, 100), Lutador("B", "guerreiro", 1e9), 9).Lances.Where(l => l.Lado == 0).Sum(l => l.Dano);
            Assert.AreNotEqual(Total("mago"), Total("ladino"));
        }

        [Test]
        public void Vida_vem_dos_atributos_vezes_o_fator_do_duelo()
        {
            var r = SimuladorDeDuelo.Simular(P, Lutador("A", "guerreiro", 100), Lutador("B", "guerreiro", 100), 1);
            Assert.AreEqual(RegrasDaVidaDoHeroi.Maxima(100, 50) * P.VidaNoDuelo, r.Desafiante.Vida);
            Assert.AreEqual("A", r.Desafiante.Nome);
            Assert.AreEqual("B", r.Defensor.Nome);
        }

        [Test]
        public void Enfrentar_gasta_a_luta_e_da_pontos_so_na_vitoria()
        {
            var j = new JogadorNaArena { Pontos = 1000 };
            j.Ofertas.Add(new AdversarioDaArena { JogadorId = "x", Nome = "X", Pontos = 1000 });
            var utc = new System.DateTime(2026, 12, 1, 0, 0, 0, System.DateTimeKind.Utc);
            var r = RegrasDaArena.Enfrentar(P, j, "x", Lutador("A", "guerreiro", 1000), Lutador("X", "guerreiro", 10), 4, utc);
            Assert.IsTrue(r.Venceu);
            Assert.AreEqual(1, j.LutasNoDia);
            Assert.AreEqual(1000 + P.PontosPorVitoria, j.Pontos);
            Assert.AreEqual("X", r.Adversario);
            Assert.AreEqual(4, r.Duelo.Semente);
        }

        [Test]
        public void Cenario_da_arena_preenche_a_tela_com_varios_tons()
        {
            var d = DesenhosDaArena.Fundo();
            Assert.AreEqual(DesenhosDaArena.Largura, d.Largura);
            Assert.IsFalse(d.Pixels.Any(p => p == Tons.Vazio), "o fundo não tem buracos");
            Assert.GreaterOrEqual(d.Pixels.Distinct().Count(), 12);
        }
    }
}
