using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class RegrasDasHabilidadesTestes
    {
        static CombateDeHabilidades Combate(params DefinicaoDeHabilidade[] h) => new CombateDeHabilidades(h);

        static DefinicaoDeHabilidade H(TipoDeHabilidade tipo, float recarga, double valor, float duracao = 0) =>
            new DefinicaoDeHabilidade { Nome = tipo.ToString(), Tipo = tipo, Recarga = recarga, Valor = valor, Duracao = duracao };

        [Test]
        public void Cada_classe_tem_tres_habilidades()
        {
            foreach (var id in new[] { Progresso.ClassePadrao, "mago", "arqueira", "ladino", "lanceiro" })
                Assert.AreEqual(3, RegrasDasHabilidades.Da(new DefinicaoDeClasse { Id = id }).Count, id);
            Assert.AreNotEqual(RegrasDasHabilidades.Da(new DefinicaoDeClasse { Id = "mago" })[0].Nome,
                RegrasDasHabilidades.Da(new DefinicaoDeClasse { Id = "ladino" })[0].Nome);
        }

        [Test]
        public void Habilidade_usada_entra_em_recarga_e_volta_depois()
        {
            var c = Combate(H(TipoDeHabilidade.Golpe, 6, 8));
            Assert.IsTrue(c.Usar(0, out double golpe));
            Assert.AreEqual(8, golpe);
            Assert.IsFalse(c.Usar(0, out _));
            Assert.AreEqual(1, c.FracaoDaRecarga(0), 1e-4);
            c.Avancar(3);
            Assert.AreEqual(0.5, c.FracaoDaRecarga(0), 1e-4);
            c.Avancar(3);
            Assert.IsTrue(c.Pronta(0));
        }

        [Test]
        public void Reforco_aumenta_o_dano_so_enquanto_dura()
        {
            var c = Combate(H(TipoDeHabilidade.ReforcoDeDano, 10, 0.5, 5));
            Assert.AreEqual(1, c.MultiplicadorDeDano);
            c.Usar(0, out double golpe);
            Assert.AreEqual(0, golpe);
            Assert.AreEqual(1.5, c.MultiplicadorDeDano, 1e-9);
            c.Avancar(5);
            Assert.AreEqual(1, c.MultiplicadorDeDano);
        }

        [Test]
        public void Critico_e_golpe_duplo_somam_a_chance_enquanto_duram()
        {
            var c = Combate(H(TipoDeHabilidade.Critico, 15, 0.3, 6), H(TipoDeHabilidade.GolpeDuplo, 15, 0.6, 6));
            c.Usar(0, out _);
            c.Usar(1, out _);
            Assert.AreEqual(0.3, c.CriticoExtra, 1e-9);
            Assert.AreEqual(0.6, c.ChanceDeGolpeDuplo, 1e-9);
            c.Avancar(7);
            Assert.AreEqual(0, c.CriticoExtra);
            Assert.AreEqual(0, c.ChanceDeGolpeDuplo);
        }

        [Test]
        public void Veneno_causa_um_golpe_por_segundo_ate_acabar()
        {
            var c = Combate(H(TipoDeHabilidade.Veneno, 10, 3, 6));
            c.Usar(0, out _);
            double total = 0;
            for (int i = 0; i < 100; i++) total += c.Avancar(0.1f);
            Assert.AreEqual(18, total, 1e-9);
        }

        [Test]
        public void Automatico_escolhe_a_primeira_pronta()
        {
            var c = Combate(H(TipoDeHabilidade.Golpe, 6, 8), H(TipoDeHabilidade.Golpe, 10, 15));
            Assert.AreEqual(0, c.PrimeiraPronta());
            c.Usar(0, out _);
            Assert.AreEqual(1, c.PrimeiraPronta());
            c.Usar(1, out _);
            Assert.AreEqual(-1, c.PrimeiraPronta());
        }

        [Test]
        public void Ultimate_so_sai_cheia_e_esvazia()
        {
            var c = Combate();
            c.Carregar(60);
            Assert.IsFalse(c.GastarUltimate());
            c.Carregar(60);
            Assert.AreEqual(100, c.Ultimate);
            Assert.IsTrue(c.GastarUltimate());
            Assert.AreEqual(0, c.Ultimate);
        }

        [Test]
        public void Preferencia_de_combate_automatico_vai_para_o_save()
        {
            var p = new Progresso();
            Assert.IsFalse(p.CombateAutomatico);
            p.UsarCombateAutomatico(true);
            Assert.IsTrue(Progresso.Importar(p.Exportar()).CombateAutomatico);
        }
    }
}
