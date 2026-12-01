using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes
{
    public class SonsDosMonstrosTestes
    {
        [Test]
        public void So_o_lobo_tem_som_de_entrada_por_enquanto()
        {
            var lobo = SonsDosMonstros.Do(FormaDoMonstro.Quadrupede);
            Assert.AreEqual("lobo_uivo", lobo.Uivo);
            Assert.AreEqual("lobo_rosnado", lobo.Rosnado);
            Assert.IsNull(SonsDosMonstros.Do(FormaDoMonstro.Golem));
        }

        [Test]
        public void A_trilha_e_mais_baixa_no_monstro_comum_e_mais_alta_no_lobo()
        {
            float comum = SonsDosMonstros.VolumeDaTrilha(FormaDoMonstro.Golem, false);
            float lobo = SonsDosMonstros.VolumeDaTrilha(FormaDoMonstro.Quadrupede, false);
            Assert.Greater(lobo, comum);
            Assert.Less(SonsDosMonstros.VolumeDaTrilha(FormaDoMonstro.Quadrupede, true), lobo);
            Assert.AreEqual(comum, SonsDosMonstros.VolumeDaTrilha(null, false));
        }

        [Test]
        public void O_uivo_toca_cheio_e_some_quando_o_rosnado_entra()
        {
            Assert.AreEqual(1, SonsDosMonstros.VolumeDoUivo(0.5f));
            Assert.AreEqual(1, SonsDosMonstros.VolumeDoUivo(SonsDosMonstros.RosnadoEntraEm - 0.01f));
            Assert.Less(SonsDosMonstros.VolumeDoUivo(SonsDosMonstros.RosnadoEntraEm + 0.5f), 1);
            Assert.AreEqual(0, SonsDosMonstros.VolumeDoUivo(SonsDosMonstros.RosnadoEntraEm + SonsDosMonstros.UivoSomeEm));
        }

        [Test]
        public void O_rosnado_entra_em_sequencia_e_termina_sem_corte()
        {
            const float duracao = 3.4f;
            Assert.AreEqual(0, SonsDosMonstros.VolumeDoRosnado(SonsDosMonstros.RosnadoEntraEm - 0.1f, duracao));
            Assert.AreEqual(1, SonsDosMonstros.VolumeDoRosnado(SonsDosMonstros.RosnadoEntraEm + 1, duracao), 1e-4);
            Assert.Less(SonsDosMonstros.VolumeDoRosnado(SonsDosMonstros.RosnadoEntraEm + duracao - 0.1f, duracao), 0.3f);
            Assert.AreEqual(SonsDosMonstros.RosnadoEntraEm + duracao, SonsDosMonstros.FimDaEntrada(duracao), 1e-4);
        }
    }
}
