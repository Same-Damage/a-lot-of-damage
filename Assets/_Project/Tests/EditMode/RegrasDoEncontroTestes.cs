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

        [Test]
        public void O_primeiro_ataque_do_inimigo_vem_em_1_2_s()
        {
            Assert.AreEqual(3f - 1.2f, RegrasDoEncontro.ContadorInicialDoAtaque(3f), 1e-4);
            // intervalo menor que 1,2 s: começa do zero e ataca no próprio intervalo
            Assert.AreEqual(0, RegrasDoEncontro.ContadorInicialDoAtaque(1f));
        }
    }
}
