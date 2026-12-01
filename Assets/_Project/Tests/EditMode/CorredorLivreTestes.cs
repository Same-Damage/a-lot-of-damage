using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes
{
    public class CorredorLivreTestes
    {
        static bool Livre(System.Collections.Generic.List<AreaLivre> areas, float x, float z)
        {
            foreach (var a in areas)
                if ((x - a.X) * (x - a.X) + (z - a.Z) * (z - a.Z) <= a.Raio * a.Raio) return true;
            return false;
        }

        [Test]
        public void O_caminho_da_camera_ate_a_luta_fica_todo_livre()
        {
            var areas = CorredorLivre.Entre(-1.2f, -8.6f, 0, 0, 3);
            for (float t = 0; t <= 1; t += 0.05f)
                Assert.IsTrue(Livre(areas, -1.2f + 1.2f * t, -8.6f + 8.6f * t), $"t = {t}");
            Assert.IsFalse(Livre(areas, 8, 0));
        }
    }
}
