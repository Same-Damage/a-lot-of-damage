using System.Linq;
using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class RegrasDoSpriteTestes
    {
        [Test]
        public void Andar_para_longe_da_camera_mostra_as_costas_e_para_perto_mostra_a_frente()
        {
            // câmera olhando para +z (giro 0)
            Assert.AreEqual(DirecaoDoSprite.Costas, RegrasDoSprite.Direcao(0, 1, 0).Direcao);
            Assert.AreEqual(DirecaoDoSprite.Frente, RegrasDoSprite.Direcao(0, -1, 0).Direcao);
        }

        [Test]
        public void De_lado_a_esquerda_e_a_direita_espelhada()
        {
            var direita = RegrasDoSprite.Direcao(1, 0, 0);
            var esquerda = RegrasDoSprite.Direcao(-1, 0, 0);
            Assert.AreEqual(DirecaoDoSprite.Lado, direita.Direcao);
            Assert.IsFalse(direita.Espelhar);
            Assert.AreEqual(DirecaoDoSprite.Lado, esquerda.Direcao);
            Assert.IsTrue(esquerda.Espelhar);
        }

        [Test]
        public void A_direcao_e_relativa_ao_giro_da_camera()
        {
            // câmera girada 90°: olhando para +x; andar em +x é afastar-se dela
            Assert.AreEqual(DirecaoDoSprite.Costas, RegrasDoSprite.Direcao(1, 0, 90).Direcao);
            Assert.AreEqual(DirecaoDoSprite.Frente, RegrasDoSprite.Direcao(-1, 0, 90).Direcao);
        }

        [Test]
        public void Cada_pose_tem_seus_quadros_e_o_indice_nao_se_repete()
        {
            Assert.AreEqual(2, RegrasDoSprite.Quadros(PoseDoSprite.Parado));
            Assert.AreEqual(4, RegrasDoSprite.Quadros(PoseDoSprite.Andar));
            Assert.AreEqual(3, RegrasDoSprite.Quadros(PoseDoSprite.Golpe));
            Assert.AreEqual(1, RegrasDoSprite.Quadros(PoseDoSprite.Dano));

            var indices = (from DirecaoDoSprite d in System.Enum.GetValues(typeof(DirecaoDoSprite))
                           from PoseDoSprite p in System.Enum.GetValues(typeof(PoseDoSprite))
                           from q in Enumerable.Range(0, RegrasDoSprite.Quadros(p))
                           select RegrasDoSprite.Indice(d, p, q)).ToList();
            Assert.AreEqual(RegrasDoSprite.TotalDeQuadros, indices.Count);
            CollectionAssert.AllItemsAreUnique(indices);
            Assert.AreEqual(RegrasDoSprite.TotalDeQuadros - 1, indices.Max());
        }

        [Test]
        public void Imagem_parada_respira_avanca_no_golpe_e_recua_no_dano()
        {
            var a = new AnimacaoDoSprite();
            Assert.AreEqual(0, a.Movimento(0).Avanco);
            Assert.AreNotEqual(a.Movimento(0).Altura, a.Movimento(0.5f).Altura);

            a.Golpear(10, 1);
            Assert.Greater(a.Movimento(10.5f).Avanco, 0.3f);
            Assert.AreEqual(0, a.Movimento(11.5f).Avanco);

            a.Ferir(20);
            Assert.Less(a.Movimento(20.1f).Avanco, 0);
        }

        [Test]
        public void Andar_e_parado_repetem_em_ciclo()
        {
            float porQuadro = 1f / RegrasDoSprite.QuadrosPorSegundo(PoseDoSprite.Andar);
            Assert.AreEqual(0, RegrasDoSprite.Quadro(PoseDoSprite.Andar, 0));
            Assert.AreEqual(1, RegrasDoSprite.Quadro(PoseDoSprite.Andar, porQuadro * 1.5f));
            Assert.AreEqual(0, RegrasDoSprite.Quadro(PoseDoSprite.Andar, porQuadro * 4.2f));
        }

        [Test]
        public void Golpe_segue_o_progresso_e_para_no_ultimo_quadro()
        {
            Assert.AreEqual(0, RegrasDoSprite.QuadroDoGolpe(0f));
            Assert.AreEqual(1, RegrasDoSprite.QuadroDoGolpe(0.5f));
            Assert.AreEqual(2, RegrasDoSprite.QuadroDoGolpe(0.99f));
            Assert.AreEqual(2, RegrasDoSprite.QuadroDoGolpe(3f));
        }

        [Test]
        public void Vento_balanca_em_degraus_de_um_pixel_e_fases_diferentes_nao_andam_juntas()
        {
            var passos = Enumerable.Range(0, RegrasDoSprite.PassosDoVento).Select(p => RegrasDoSprite.Vento(p, 0, 1)).ToArray();
            CollectionAssert.AreEquivalent(new[] { 0, 1, 0, -1 }, passos);
            Assert.IsTrue(passos.All(v => System.Math.Abs(v) <= 1));
            Assert.AreNotEqual(RegrasDoSprite.Vento(0, 0, 1), RegrasDoSprite.Vento(0, 1, 1));
            Assert.AreEqual(0, RegrasDoSprite.Vento(1, 2, 0));
        }

        [Test]
        public void Todos_os_quadros_ficam_na_ordem_do_indice()
        {
            var quadros = RegrasDoSprite.TodosOsQuadros((d, p, q) => { var s = new DesenhoEmPixels(1, 1); s.Pintar(0, 0, (byte)RegrasDoSprite.Indice(d, p, q)); return s; });
            Assert.AreEqual(RegrasDoSprite.TotalDeQuadros, quadros.Length);
            for (int i = 0; i < quadros.Length; i++) Assert.AreEqual(i, quadros[i].Em(0, 0));
        }

        [Test]
        public void Animacao_parada_e_andando()
        {
            var a = new AnimacaoDoSprite();
            Assert.AreEqual(RegrasDoSprite.Indice(DirecaoDoSprite.Frente, PoseDoSprite.Parado, 0), a.Indice(0));
            a.Andando = true;
            a.Olhar(1, 0, 0);
            Assert.AreEqual(RegrasDoSprite.Indice(DirecaoDoSprite.Lado, PoseDoSprite.Andar, 0), a.Indice(0));
            Assert.IsFalse(a.Espelhar);
            a.Olhar(-1, 0, 0);
            Assert.IsTrue(a.Espelhar);
        }

        [Test]
        public void Olhar_sem_movimento_mantem_a_direcao()
        {
            var a = new AnimacaoDoSprite();
            a.Olhar(0, 1, 0);
            a.Olhar(0, 0, 0);
            Assert.AreEqual(DirecaoDoSprite.Costas, a.Direcao);
        }

        [Test]
        public void Golpe_toca_uma_vez_e_volta_para_a_pose_de_antes()
        {
            var a = new AnimacaoDoSprite();
            a.Golpear(10, 0.3f);
            Assert.AreEqual(RegrasDoSprite.Indice(DirecaoDoSprite.Frente, PoseDoSprite.Golpe, 0), a.Indice(10));
            Assert.AreEqual(RegrasDoSprite.Indice(DirecaoDoSprite.Frente, PoseDoSprite.Golpe, 1), a.Indice(10.15f));
            Assert.IsTrue(a.Golpeando(10.2f));
            Assert.IsFalse(a.Golpeando(10.31f));
            Assert.AreEqual(PoseDoSprite.Parado, a.Pose(10.31f));
        }

        [Test]
        public void Dano_passa_na_frente_do_golpe_e_dura_pouco()
        {
            var a = new AnimacaoDoSprite();
            a.Golpear(0, 1);
            a.Ferir(0.1f);
            Assert.AreEqual(PoseDoSprite.Dano, a.Pose(0.2f));
            Assert.AreEqual(PoseDoSprite.Golpe, a.Pose(0.1f + AnimacaoDoSprite.DuracaoDoDano + 0.01f));
        }

        [Test]
        public void Girar_a_camera_mantem_para_onde_ele_olha_no_mundo()
        {
            var a = new AnimacaoDoSprite();
            a.Olhar(0, 1, 0);                   // de costas para a câmera
            Assert.AreEqual(DirecaoDoSprite.Costas, a.Direcao);
            a.Girar(180);                       // a câmera deu meia-volta: agora ele olha para ela
            Assert.AreEqual(DirecaoDoSprite.Frente, a.Direcao);
            a.Girar(90);
            Assert.AreEqual(DirecaoDoSprite.Lado, a.Direcao);
        }

        [Test]
        public void Girar_sem_ter_olhado_para_lugar_nenhum_fica_de_frente()
        {
            var a = new AnimacaoDoSprite();
            a.Girar(135);
            Assert.AreEqual(DirecaoDoSprite.Frente, a.Direcao);
        }

        [Test]
        public void O_desfase_desencontra_quem_anda_junto()
        {
            var a = new AnimacaoDoSprite { Andando = true };
            var b = new AnimacaoDoSprite { Andando = true, Desfase = 1f / 8 };
            Assert.AreNotEqual(a.Indice(0), b.Indice(0));
        }
    }
}
