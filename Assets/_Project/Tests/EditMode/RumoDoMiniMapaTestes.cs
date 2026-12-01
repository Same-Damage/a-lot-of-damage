using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes
{
    public class RumoDoMiniMapaTestes
    {
        [TestCase(0f, 1f, 0f)]       // norte
        [TestCase(1f, 0f, 90f)]      // leste
        [TestCase(0f, -1f, 180f)]    // sul
        [TestCase(-1f, 0f, -90f)]    // oeste
        public void O_rumo_segue_o_passo_do_boneco(float dx, float dz, float graus) =>
            Assert.AreEqual(graus, RegrasDoMiniMapa.Rumo(dx, dz, 33), 0.01f);

        [Test]
        public void Parado_ou_teletransportado_mantem_o_rumo()
        {
            Assert.AreEqual(33, RegrasDoMiniMapa.Rumo(0, 0, 33));
            Assert.AreEqual(33, RegrasDoMiniMapa.Rumo(-230, 0, 33));
        }
    }
}
