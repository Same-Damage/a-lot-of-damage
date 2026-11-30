using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes
{
    // Quem começa com vantagem está em EncontroCameraEMiniMapaTestes; aqui fica o renascer
    public class RegrasDoEncontroTestes
    {
        [Test]
        public void Monstro_derrotado_renasce_depois_do_tempo()
        {
            Assert.IsFalse(RegrasDoEncontro.Renasceu(100f, 129f, 30f));
            Assert.IsTrue(RegrasDoEncontro.Renasceu(100f, 130f, 30f));
        }
    }
}
