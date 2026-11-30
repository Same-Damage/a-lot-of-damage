using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class EncontroCameraEMiniMapaTestes
    {
        // ---------- encontro: só o jogador começa a batalha ----------

        [Test]
        public void Atacar_pelas_costas_do_monstro_e_preventivo()
        {
            // monstro olhando para +z; jogador atrás dele (em -z)
            Assert.AreEqual(Vantagem.Preventivo, RegrasDoEncontro.AoAtacar(0, 1, 0, -2));
        }

        [Test]
        public void Atacar_de_frente_e_batalha_normal()
        {
            Assert.AreEqual(Vantagem.Normal, RegrasDoEncontro.AoAtacar(0, 1, 0, 3));
            Assert.AreEqual(Vantagem.Normal, RegrasDoEncontro.AoAtacar(0, 1, 2, 0.5f), "de lado, mas um pouco à frente");
        }

        [Test]
        public void Monstro_parado_sem_direcao_nao_viu_ninguem()
        {
            Assert.AreEqual(Vantagem.Preventivo, RegrasDoEncontro.AoAtacar(0, 0, 1, 1));
        }

        // ---------- zoom da câmera ----------

        [Test]
        public void Zoom_anda_em_passos_e_fica_entre_o_minimo_e_o_maximo()
        {
            // zoom livre: vai de bem perto do herói até a ilha inteira
            Assert.Less(RegrasDaCamera.DistanciaMinima, 3);
            Assert.Greater(RegrasDaCamera.DistanciaMaxima, 500);
            Assert.Less(RegrasDaCamera.Zoom(30, 1), 30, "aproximar diminui a distância");
            Assert.Greater(RegrasDaCamera.Zoom(30, -1), 30);
            Assert.AreEqual(RegrasDaCamera.DistanciaMinima, RegrasDaCamera.Zoom(RegrasDaCamera.DistanciaMinima, 5));
            Assert.AreEqual(RegrasDaCamera.DistanciaMaxima, RegrasDaCamera.Zoom(RegrasDaCamera.DistanciaMaxima, -5));
            Assert.AreEqual(RegrasDaCamera.DistanciaPadrao, RegrasDaCamera.Limitar(float.NaN));
        }

        [Test]
        public void Zoom_fica_salvo_no_progresso()
        {
            var p = new Progresso();
            Assert.AreEqual(RegrasDaCamera.DistanciaPadrao, p.DistanciaDaCamera);
            p.AproximarCamera(18);
            Assert.AreEqual(18, Progresso.Importar(p.Exportar()).DistanciaDaCamera);
            p.AproximarCamera(9999);
            Assert.AreEqual(RegrasDaCamera.DistanciaMaxima, p.DistanciaDaCamera);
        }

        // ---------- mini mapa ----------

        [Test]
        public void Coordenada_mostra_metros_inteiros()
        {
            Assert.AreEqual("X 12  Z -5", RegrasDoMiniMapa.Coordenada(12.4f, -4.6f));
            Assert.AreEqual("X 0  Z 0", RegrasDoMiniMapa.Coordenada(-0.2f, 0.3f));
        }

        [Test]
        public void Ponto_do_mundo_vai_para_a_tela_com_o_centro_no_meio_e_norte_para_cima()
        {
            var (x, y, dentro) = RegrasDoMiniMapa.ParaTela(10, 20, 10, 20, 2, 100);
            Assert.AreEqual(0, x, 1e-4); Assert.AreEqual(0, y, 1e-4); Assert.IsTrue(dentro);
            (x, y, dentro) = RegrasDoMiniMapa.ParaTela(15, 30, 10, 20, 2, 100);
            Assert.AreEqual(10, x, 1e-4, "5 m a leste com 2 px por metro");
            Assert.AreEqual(20, y, 1e-4, "10 m ao norte");
            Assert.IsTrue(dentro);
        }

        [Test]
        public void Ponto_longe_fica_preso_na_borda_e_avisa()
        {
            var (x, y, dentro) = RegrasDoMiniMapa.ParaTela(1000, 0, 0, 0, 2, 100);
            Assert.IsFalse(dentro);
            Assert.AreEqual(100, x, 1e-3);
            Assert.AreEqual(0, y, 1e-3);
        }

        [Test]
        public void Da_tela_volta_para_o_mundo()
        {
            var (mx, mz) = RegrasDoMiniMapa.ParaMundo(10, 20, 10, 20, 2);
            Assert.AreEqual(15, mx, 1e-4);
            Assert.AreEqual(30, mz, 1e-4);
        }

        [Test]
        public void Zoom_do_mini_mapa_tem_limites()
        {
            Assert.Greater(RegrasDoMiniMapa.Zoom(2, 1), 2);
            Assert.Less(RegrasDoMiniMapa.Zoom(2, -1), 2);
            Assert.AreEqual(RegrasDoMiniMapa.PixelsPorMetroMaximo, RegrasDoMiniMapa.Zoom(RegrasDoMiniMapa.PixelsPorMetroMaximo, 3));
            Assert.AreEqual(RegrasDoMiniMapa.PixelsPorMetroMinimo, RegrasDoMiniMapa.Zoom(RegrasDoMiniMapa.PixelsPorMetroMinimo, -3));
        }

        // ---------- coliseu da cidade ----------

        [Test]
        public void Posicao_no_coliseu_vale_na_rede_da_cidade()
        {
            float x = RegrasDaCidade.CentroDoColiseuX + 3, z = RegrasDaCidade.CentroDoColiseuZ - 2;
            Assert.IsTrue(RegrasDaCidade.Ponto(ref x, ref z));
            Assert.AreEqual(RegrasDaCidade.CentroDoColiseuX + 3, x, 1e-4, "não é puxada para a praça");
        }

        [Test]
        public void Lados_do_coliseu_sao_opostos_e_cada_jogador_pega_um()
        {
            var (ax, az) = RegrasDaCidade.LugarNoColiseu("aaa", "bbb");
            var (bx, bz) = RegrasDaCidade.LugarNoColiseu("bbb", "aaa");
            Assert.AreNotEqual(ax, bx);
            Assert.AreEqual(RegrasDaCidade.CentroDoColiseuZ, az, 1e-4);
            Assert.AreEqual(RegrasDaCidade.CentroDoColiseuX * 2, ax + bx, 1e-4);
        }
    }
}
