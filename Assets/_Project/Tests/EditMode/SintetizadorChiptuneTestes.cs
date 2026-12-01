using System.Linq;
using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class SintetizadorChiptuneTestes
    {
        [Test]
        public void Musica_tem_som_sem_estourar_e_e_sempre_igual()
        {
            var a = SintetizadorChiptune.Musica(false);
            Assert.Greater(a.Length, SintetizadorChiptune.Taxa * 5);
            Assert.IsTrue(a.All(v => v >= -1 && v <= 1));
            Assert.Greater(a.Max(), 0.2f);
            CollectionAssert.AreEqual(a, SintetizadorChiptune.Musica(false));
        }

        [Test]
        public void Musica_do_chefe_acelera_a_cada_fase()
        {
            int f0 = SintetizadorChiptune.Musica(true, 0).Length, f1 = SintetizadorChiptune.Musica(true, 1).Length, f2 = SintetizadorChiptune.Musica(true, 2).Length;
            Assert.Greater(f0, f1);
            Assert.Greater(f1, f2);
        }

        [Test]
        public void Toda_habilidade_tem_som_e_as_ultimates_duram_mais()
        {
            foreach (var anim in AnimacoesDeHabilidade.Todas())
            {
                var s = SintetizadorChiptune.Som(anim);
                Assert.Greater(s.Max(v => System.Math.Abs(v)), 0.05f, anim.Id);
                Assert.IsTrue(s.All(v => v >= -1 && v <= 1), anim.Id);
            }
            Assert.Greater(SintetizadorChiptune.Som(AnimacoesDeHabilidade.DaUltimate("mago")).Length,
                SintetizadorChiptune.Som(AnimacoesDeHabilidade.DaClasse("mago", 0)).Length);
        }
    }
}
