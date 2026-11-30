using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class RegrasDoMenuTestes
    {
        [Test]
        public void Vizinha_da_volta_nas_duas_pontas()
        {
            Assert.AreEqual(1, RegrasDoMenu.Vizinha(0, 1, 4));
            Assert.AreEqual(0, RegrasDoMenu.Vizinha(3, 1, 4));
            Assert.AreEqual(3, RegrasDoMenu.Vizinha(0, -1, 4));
        }

        [Test]
        public void Botao_do_heroi_junta_tudo_menos_o_mundo()
        {
            Assert.IsTrue(RegrasDoMenu.DoHeroi(CategoriaDoMenu.Equipamento));
            Assert.IsTrue(RegrasDoMenu.DoHeroi(CategoriaDoMenu.Companheiros));
            Assert.IsTrue(RegrasDoMenu.DoHeroi(CategoriaDoMenu.Poder));
            Assert.IsFalse(RegrasDoMenu.DoHeroi(CategoriaDoMenu.Mundo));
        }

        [Test]
        public void Transicao_desacelera_e_termina_em_um()
        {
            Assert.AreEqual(0f, RegrasDoMenu.Suavizar(0f));
            Assert.AreEqual(1f, RegrasDoMenu.Suavizar(1f));
            Assert.AreEqual(1f, RegrasDoMenu.Suavizar(2f));
            Assert.Greater(RegrasDoMenu.Suavizar(0.5f), 0.5f);
        }
    }
}
