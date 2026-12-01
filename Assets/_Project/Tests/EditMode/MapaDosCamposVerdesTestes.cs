using System.Collections.Generic;
using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes
{
    public class MapaDosCamposVerdesTestes
    {
        static IEnumerable<(int C, int L)> Andaveis()
        {
            for (int l = 0; l < 10; l++)
            for (int c = 0; c < 10; c++)
                if (MapaDosCamposVerdes.Andavel(c, l)) yield return (c, l);
        }

        [Test]
        public void Sao_70_blocos_andaveis_e_a_G3_e_uma_mina()
        {
            Assert.AreEqual(70, new List<(int, int)>(Andaveis()).Count);
            Assert.AreEqual(TipoDeBloco.Mina, MapaDosCamposVerdes.Tipo(6, 2));
            Assert.AreEqual("G3", MapaDosCamposVerdes.Nome(6, 2));
            Assert.IsFalse(MapaDosCamposVerdes.Andavel(0, 0));
            Assert.IsFalse(MapaDosCamposVerdes.Andavel(10, 3));
        }

        [Test]
        public void Do_acampamento_se_chega_a_todos_os_blocos()
        {
            var vistos = new HashSet<(int, int)> { (4, 8) };
            var fila = new Queue<(int C, int L)>(vistos);
            while (fila.Count > 0)
            {
                var (c, l) = fila.Dequeue();
                foreach (var v in new[] { (c + 1, l), (c - 1, l), (c, l + 1), (c, l - 1) })
                    if (MapaDosCamposVerdes.Andavel(v.Item1, v.Item2) && vistos.Add(v)) fila.Enqueue(v);
            }
            Assert.AreEqual(70, vistos.Count);
        }
    }
}
