using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class RegrasDaBarraDeBatalhaTestes
    {
        static DefinicaoDeHabilidade Golpe(double custo) =>
            new DefinicaoDeHabilidade { Nome = "Golpe", Tipo = TipoDeHabilidade.Golpe, Recarga = 1, Valor = 2, Custo = custo };

        [Test]
        public void Cada_classe_usa_o_recurso_dela()
        {
            Assert.AreEqual(TipoDeRecurso.Mana, RegrasDoRecurso.DaClasse("mago"));
            Assert.AreEqual(TipoDeRecurso.Furia, RegrasDoRecurso.DaClasse(Progresso.ClassePadrao));
            Assert.AreEqual(TipoDeRecurso.Energia, RegrasDoRecurso.DaClasse("ladino"));
            Assert.AreEqual(TipoDeRecurso.Energia, RegrasDoRecurso.DaClasse("arqueira"));
            Assert.AreEqual(TipoDeRecurso.Energia, RegrasDoRecurso.DaClasse("lanceiro"));
            Assert.AreEqual(TipoDeRecurso.Furia, RegrasDoRecurso.DaClasse(null));
        }

        [Test]
        public void Mana_comeca_cheia_e_regenera_devagar()
        {
            var r = new RecursoDeCombate(TipoDeRecurso.Mana);
            Assert.AreEqual(RecursoDeCombate.Maximo, r.Atual);
            Assert.IsTrue(r.Gastar(40));
            r.Avancar(2);
            Assert.AreEqual(60 + 2 * RegrasDoRecurso.RegeneracaoDaMana, r.Atual, 1e-4);
        }

        [Test]
        public void Energia_regenera_mais_rapido_que_a_mana()
        {
            Assert.Greater(RegrasDoRecurso.RegeneracaoDaEnergia, RegrasDoRecurso.RegeneracaoDaMana);
            var r = new RecursoDeCombate(TipoDeRecurso.Energia);
            r.Gastar(100);
            r.Avancar(100);
            Assert.AreEqual(RecursoDeCombate.Maximo, r.Atual);
        }

        [Test]
        public void Furia_comeca_vazia_e_enche_batendo_e_apanhando()
        {
            var r = new RecursoDeCombate(TipoDeRecurso.Furia);
            Assert.AreEqual(0, r.Atual);
            r.Avancar(10);
            Assert.AreEqual(0, r.Atual);
            r.AoAtacar();
            r.AoLevarDano();
            Assert.AreEqual(RegrasDoRecurso.FuriaPorAtaque + RegrasDoRecurso.FuriaPorDano, r.Atual, 1e-4);
        }

        [Test]
        public void Sem_recurso_a_habilidade_nao_sai_nem_entra_em_recarga()
        {
            var recurso = new RecursoDeCombate(TipoDeRecurso.Furia);
            var c = new CombateDeHabilidades(new[] { Golpe(20) }, recurso);
            Assert.IsFalse(c.PodeUsar(0));
            Assert.IsFalse(c.Usar(0, out _));
            Assert.IsTrue(c.Pronta(0));
            for (int i = 0; i < 3; i++) recurso.AoAtacar();
            Assert.IsTrue(c.Usar(0, out _));
            Assert.AreEqual(3 * RegrasDoRecurso.FuriaPorAtaque - 20, recurso.Atual, 1e-4);
        }

        [Test]
        public void Habilidades_da_classe_tem_custo()
        {
            foreach (var h in RegrasDasHabilidades.Da(new DefinicaoDeClasse { Id = "mago" }))
                Assert.Greater(h.Custo, 0, h.Nome);
        }

        [Test]
        public void Todo_follower_tem_duas_habilidades_sem_custo()
        {
            foreach (FamiliaDoFollower f in System.Enum.GetValues(typeof(FamiliaDoFollower)))
            {
                var h = RegrasDasHabilidades.DoFollower(f);
                Assert.AreEqual(2, h.Count, f.ToString());
                Assert.AreEqual(0, h[0].Custo);
                Assert.AreNotEqual(h[0].Nome, h[1].Nome);
            }
        }

        [Test]
        public void Heroi_perde_uma_fracao_da_vida_por_golpe_e_cai_no_zero()
        {
            var v = new VidaDoHeroi(1000);
            Assert.IsFalse(v.LevarGolpe(chefe: false));
            Assert.AreEqual(1000 * (1 - RegrasDaVidaDoHeroi.FracaoPorGolpe), v.Atual, 1e-6);
            int golpes = 1;
            while (!v.LevarGolpe(chefe: false)) golpes++;
            Assert.AreEqual(0, v.Atual);
            Assert.IsTrue(v.Caiu);
            Assert.AreEqual((int)System.Math.Ceiling(1 / RegrasDaVidaDoHeroi.FracaoPorGolpe), golpes + 1);
        }

        [Test]
        public void Chefe_bate_mais_forte()
        {
            var comum = new VidaDoHeroi(1000);
            var chefe = new VidaDoHeroi(1000);
            comum.LevarGolpe(false);
            chefe.LevarGolpe(true);
            Assert.Less(chefe.Atual, comum.Atual);
        }

        [Test]
        public void Vida_maxima_cresce_com_o_dano_do_heroi()
        {
            Assert.Greater(RegrasDaVidaDoHeroi.Maxima(100, 50), RegrasDaVidaDoHeroi.Maxima(10, 5));
            Assert.Greater(RegrasDaVidaDoHeroi.Maxima(0, 0), 0);
        }
    }
}
