using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class ClassesTestes
    {
        [Test]
        public void Arqueira_faz_mais_dano_no_ponto_fraco()
        {
            var c = new DefinicaoDeClasse { MultiplicadorNoPontoFraco = 1.5 };
            Assert.AreEqual(1, RegrasDePersonagem.MultiplicadorDaClasse(c, 5, pontoFraco: false));
            Assert.AreEqual(1.5, RegrasDePersonagem.MultiplicadorDaClasse(c, 5, pontoFraco: true), 1e-9);
        }

        [Test]
        public void Classe_sem_bonus_no_ponto_fraco_nao_muda_o_golpe()
        {
            var c = new DefinicaoDeClasse();
            Assert.AreEqual(1, RegrasDePersonagem.MultiplicadorDaClasse(c, 0, pontoFraco: true));
        }

        [Test]
        public void Ladino_bate_duas_vezes_conforme_a_chance()
        {
            var c = new DefinicaoDeClasse { ChanceDeGolpeDuplo = 0.2 };
            Assert.IsTrue(RegrasDePersonagem.GolpeDuplo(c, 0.1));
            Assert.IsFalse(RegrasDePersonagem.GolpeDuplo(c, 0.2));
            Assert.IsFalse(RegrasDePersonagem.GolpeDuplo(new DefinicaoDeClasse(), 0));
            Assert.IsFalse(RegrasDePersonagem.GolpeDuplo(null, 0));
        }

        [Test]
        public void Mago_soma_chance_critica_sem_passar_de_cem_por_cento()
        {
            var c = new DefinicaoDeClasse { ChanceCriticaExtra = 0.15 };
            Assert.AreEqual(0.25, RegrasDePersonagem.ChanceCritica(c, 0.10), 1e-9);
            Assert.AreEqual(1, RegrasDePersonagem.ChanceCritica(c, 0.95), 1e-9);
            Assert.AreEqual(0.10, RegrasDePersonagem.ChanceCritica(null, 0.10), 1e-9);
        }
    }
}
