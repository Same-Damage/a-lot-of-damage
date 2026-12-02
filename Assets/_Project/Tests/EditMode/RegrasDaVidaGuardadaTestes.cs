using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes
{
    public class RegrasDaVidaGuardadaTestes
    {
        [Test]
        public void Cura_na_taverna_enche_a_vida_em_sete_minutos()
        {
            Assert.AreEqual(1, RegrasDaVidaGuardada.Curar(0, 420), 1e-9);
            Assert.AreEqual(0.5, RegrasDaVidaGuardada.Curar(0, 210), 1e-9);
        }

        [Test]
        public void Cura_nao_passa_da_vida_cheia_nem_volta_com_tempo_negativo()
        {
            Assert.AreEqual(1, RegrasDaVidaGuardada.Curar(0.9, 1000), 1e-9);
            Assert.AreEqual(0.3, RegrasDaVidaGuardada.Curar(0.3, -50), 1e-9);
        }

        [Test]
        public void Segundos_ate_curar_contam_o_que_falta()
        {
            Assert.AreEqual(210, RegrasDaVidaGuardada.SegundosParaCurar(0.5), 1e-9);
            Assert.AreEqual(0, RegrasDaVidaGuardada.SegundosParaCurar(1), 1e-9);
        }

        [Test]
        public void Heroi_entra_na_batalha_com_a_vida_guardada_e_pelo_menos_um()
        {
            var vida = new VidaDoHeroi(1000, 0.25);
            Assert.AreEqual(250, vida.Atual, 1e-9);
            Assert.AreEqual(1, new VidaDoHeroi(1000, 0).Atual, 1e-9);
            Assert.AreEqual(1000, new VidaDoHeroi(1000).Atual, 1e-9);
        }

        [Test]
        public void Fracao_da_vida_volta_para_guardar()
        {
            var vida = new VidaDoHeroi(1000, 0.5);
            vida.LevarGolpe(false);
            Assert.AreEqual(0.44, vida.Fracao, 1e-9);
        }

        [Test]
        public void Progresso_guarda_a_vida_e_saves_antigos_comecam_cheios()
        {
            var p = new Progresso();
            Assert.AreEqual(1, p.FracaoDaVida, 1e-9);
            p.GuardarVida(0.3);
            Assert.AreEqual(0.3, Progresso.Importar(p.Exportar()).FracaoDaVida, 1e-9);
            Assert.AreEqual(1, Progresso.Importar(new DadosDoProgresso { FracaoDaVida = -1 }).FracaoDaVida, 1e-9);
        }

        [Test]
        public void Descansar_cura_o_progresso_salvo()
        {
            var repo = new ALotOfDamage.Infrastructure.RepositorioDeProgressoEmMemoria();
            var p = repo.Carregar();
            p.GuardarVida(0);
            repo.Salvar(p);
            new DescansarNaTaverna(repo).Executar(105);
            Assert.AreEqual(0.25, repo.Carregar().FracaoDaVida, 1e-9);
        }
    }
}
