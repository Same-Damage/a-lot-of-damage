using System.Collections.Generic;
using System.IO;
using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes
{
    public class TerrenoDosBlocosTestes
    {
        static readonly byte[] grade = File.ReadAllBytes("Assets/_Project/Art/Blocos/Resources/terreno_campos.bytes");
        static RelevoDoBloco Bloco(int c, int l) => new RelevoDoBloco(grade, c, l);

        [Test]
        public void A_grade_cobre_o_mundo_inteiro() =>
            Assert.AreEqual(RelevoDoBloco.LadoDaGrade * RelevoDoBloco.LadoDaGrade, grade.Length);

        [Test]
        public void O_lago_do_meio_e_agua_e_o_canto_do_mundo_e_mar()
        {
            Assert.AreEqual(Terreno.Agua, Bloco(4, 4).Tipo(110, -110));
            Assert.AreEqual(Terreno.Agua, Bloco(0, 0).Tipo(0, 0));
        }

        [Test]
        public void O_terreno_continua_de_um_bloco_no_outro()
        {
            for (float z = -110; z < 110; z += 7)
                Assert.AreEqual(Bloco(6, 2).Altura(120, z), Bloco(7, 2).Altura(-120, z), 0.01f);
        }

        [Test]
        public void A_chegada_nunca_e_no_paredao()
        {
            for (int l = 0; l < 10; l++)
            for (int c = 0; c < 10; c++)
            {
                if (!MapaDosCamposVerdes.Andavel(c, l)) continue;
                var r = Bloco(c, l);
                foreach (Direcao d in System.Enum.GetValues(typeof(Direcao)))
                {
                    var (x, z) = r.Chegada(d);
                    Assert.AreEqual(0f, r.Altura(x, z), MapaDosCamposVerdes.Nome(c, l));
                }
            }
        }

        [Test]
        public void Do_acampamento_se_anda_ate_todos_os_blocos_sem_escalar_montanha()
        {
            int n = RelevoDoBloco.LadoDaGrade, por = RelevoDoBloco.CelulasPorBloco;
            var vistas = new bool[n * n];
            var fila = new Queue<int>();
            var blocos = new HashSet<int>();
            int inicio = (8 * por + por * 3 / 4) * n + 4 * por + por / 2;
            vistas[inicio] = true;
            fila.Enqueue(inicio);
            while (fila.Count > 0)
            {
                int i = fila.Dequeue(), x = i % n, y = i / n;
                if (!MapaDosCamposVerdes.Andavel(x / por, y / por)) continue;
                blocos.Add(y / por * 10 + x / por);
                foreach (var v in new[] { i - 1, i + 1, i - n, i + n })
                    if (v >= 0 && v < n * n && !vistas[v] && grade[v] != (byte)Terreno.Montanha) { vistas[v] = true; fila.Enqueue(v); }
            }
            Assert.AreEqual(70, blocos.Count);
        }

        [Test]
        public void A_vegetacao_nasce_igual_e_fora_da_trilha_e_da_agua()
        {
            var r = Bloco(2, 1);
            var a = VegetacaoDoBloco.Do(r);
            Assert.AreEqual(a.Count, VegetacaoDoBloco.Do(r).Count);
            Assert.IsNotEmpty(a);
            foreach (var i in a)
            {
                Assert.AreNotEqual(Terreno.Trilha, r.Tipo(i.X, i.Z));
                Assert.AreNotEqual(Terreno.Agua, r.Tipo(i.X, i.Z));
            }
        }

        [Test]
        public void O_acampamento_tem_tendas_onde_a_pintura_mostra() =>
            Assert.IsTrue(ConstrucoesDoBloco.Do(Bloco(4, 8)).Exists(x => x.Tipo == TipoDeConstrucao.Tenda));
    }
}
