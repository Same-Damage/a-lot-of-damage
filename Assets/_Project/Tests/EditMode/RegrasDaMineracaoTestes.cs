using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes
{
    public class RegrasDaMineracaoTestes
    {
        static DefinicaoDeRecurso Veio() => new DefinicaoDeRecurso
        {
            Id = "veio", MaterialId = "ferro", Forma = FormaDoRecurso.Veio, SegundosPorCiclo = 4, ReservaEmFracoes = 30,
        };

        [Test]
        public void So_veio_e_mineracao_longa()
        {
            Assert.IsTrue(RegrasDaMineracao.EVeio(Veio()));
            Assert.IsFalse(RegrasDaMineracao.EVeio(new DefinicaoDeRecurso { Forma = FormaDoRecurso.Minerio }));
        }

        [Test]
        public void Picareta_melhor_encurta_o_ciclo()
        {
            Assert.AreEqual(4, RegrasDaMineracao.SegundosPorCiclo(Veio(), 1), 1e-9);
            Assert.Less(RegrasDaMineracao.SegundosPorCiclo(Veio(), 5), 4);
        }

        [Test]
        public void Tempo_sozinho_completa_ciclos()
        {
            var a = RegrasDaMineracao.Avancar(0, 10, 0, 4);
            Assert.AreEqual(2, a.Ciclos);
            Assert.AreEqual(0.5, a.Andamento, 1e-9);
        }

        [Test]
        public void Clique_acelera_mas_parar_nao_volta_atras()
        {
            var semClique = RegrasDaMineracao.Avancar(0.5, 1, 0, 4);
            var comClique = RegrasDaMineracao.Avancar(0.5, 1, 3, 4);
            Assert.Greater(comClique.Ciclos + comClique.Andamento, semClique.Ciclos + semClique.Andamento);
            Assert.GreaterOrEqual(semClique.Andamento, 0.5);
        }

        [Test]
        public void Ciclos_param_na_reserva()
        {
            Assert.AreEqual(3, RegrasDaMineracao.FracoesDoCiclo(5, 3));
            Assert.AreEqual(0, RegrasDaMineracao.FracoesDoCiclo(5, 0));
        }

        [Test]
        public void Dez_fracoes_viram_uma_unidade()
        {
            var p = new Progresso();
            Assert.AreEqual(0, p.ReceberFracoes("ferro", 9));
            Assert.AreEqual(1, p.ReceberFracoes("ferro", 3));
            Assert.AreEqual(1, p.Material("ferro"));
            Assert.AreEqual(2, p.Fracoes("ferro"));
        }

        [Test]
        public void Fracoes_e_picareta_ficam_no_save()
        {
            var p = new Progresso();
            p.ReceberFracoes("ferro", 7);
            p.MelhorarPicareta();
            var copia = Progresso.Importar(p.Exportar());
            Assert.AreEqual(7, copia.Fracoes("ferro"));
            Assert.AreEqual(2, copia.NivelDaPicareta);
        }

        [Test]
        public void Custo_da_picareta_cresce_e_tem_teto()
        {
            Assert.Greater(RegrasDaMineracao.OuroDaPicareta(3), RegrasDaMineracao.OuroDaPicareta(2));
            Assert.Greater(RegrasDaMineracao.MinerioDaPicareta(3), RegrasDaMineracao.MinerioDaPicareta(2));
            Assert.IsFalse(RegrasDaMineracao.PodeMelhorar(RegrasDaMineracao.NivelMaximoDaPicareta));
        }

        [Test]
        public void Minerio_de_ferro_cobre_o_material_que_falta_no_refino()
        {
            var tipo = new DefinicaoDeItem { Id = "espada", MaterialId = "presa", CustoBaseEmOuro = 10, MaterialPorNivel = 2 };
            var p = new Progresso();
            p.ReceberOuro(100);
            var item = p.ReceberItem("espada", SlotDeItem.Arma, Raridade.Comum, 1, 10);
            p.AdicionarMaterial("presa", 1);
            p.AdicionarMaterial(RegrasDaMineracao.MinerioDaPicaretaId, 5);
            Assert.IsTrue(p.Refinar(item.Id, tipo, 0.99).Forjou);
            Assert.AreEqual(0, p.Material("presa"));
            Assert.AreEqual(4, p.Material(RegrasDaMineracao.MinerioDaPicaretaId));
        }

        [Test]
        public void Veio_raro_da_cristais_por_unidade()
        {
            var raro = new DefinicaoDeRecurso { Forma = FormaDoRecurso.Veio, CristaisPorUnidade = 5 };
            Assert.AreEqual(10, RegrasDaMineracao.Cristais(raro, 2));
            Assert.AreEqual(0, RegrasDaMineracao.Cristais(Veio(), 2));
        }

        [Test]
        public void Picareta_aparece_na_mao_do_heroi_e_barra_enche()
        {
            var mago = AparenciasDosHerois.Por("Mago");
            var comPicareta = new AparenciaDeHeroi { Id = "Mago", Arma = TipoDeArma.Picareta, Penteado = mago.Penteado, Tunica = true };
            var semArma = DesenhosDePersonagem.Criar(comPicareta, false, DirecaoDoSprite.Lado, PoseDoSprite.Golpe, 1);
            var comArma = DesenhosDePersonagem.Criar(comPicareta, true, DirecaoDoSprite.Lado, PoseDoSprite.Golpe, 1);
            Assert.Greater(Contar(comArma, Tons.Arma), Contar(semArma, Tons.Arma));
            Assert.Greater(Contar(DesenhosDaMineracao.Barra(1), Tons.Base), Contar(DesenhosDaMineracao.Barra(0.2f), Tons.Base));
        }

        static int Contar(DesenhoEmPixels d, byte tom)
        {
            int n = 0;
            foreach (var p in d.Pixels) if (p == tom) n++;
            return n;
        }
    }
}
