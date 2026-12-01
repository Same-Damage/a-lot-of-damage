using System.Collections.Generic;
using System.IO;
using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes
{
    public class BlocosNoMapaTestes
    {
        static readonly byte[] grade = File.ReadAllBytes("Assets/_Project/Art/Blocos/Resources/terreno_campos.bytes");

        [Test]
        public void So_a_primeira_regiao_usa_o_mundo_em_blocos()
        {
            var campos = new DefinicaoDeRegiao { Nome = "Campos Verdes" };
            var bosque = new DefinicaoDeRegiao { Nome = "Bosque Sombrio" };
            var regioes = new List<DefinicaoDeRegiao> { campos, bosque };
            Assert.IsTrue(RegrasDoMundo.UsaBlocos(regioes, campos));
            Assert.IsFalse(RegrasDoMundo.UsaBlocos(regioes, bosque));
            Assert.IsFalse(RegrasDoMundo.UsaBlocos(regioes, null));
        }

        [Test]
        public void O_personagem_novo_comeca_no_acampamento_e_o_mar_nao_vale()
        {
            var p = new Progresso();
            Assert.AreEqual(TipoDeBloco.Acampamento, MapaDosCamposVerdes.Tipo(p.ColunaDoBloco, p.LinhaDoBloco));
            p.EntrarNoBloco(0, 0);
            Assert.AreEqual((RegrasDoMundo.ColunaInicial, RegrasDoMundo.LinhaInicial), (p.ColunaDoBloco, p.LinhaDoBloco));
        }

        [Test]
        public void O_bloco_fica_salvo_e_save_antigo_cai_no_acampamento()
        {
            var p = new Progresso();
            p.EntrarNoBloco(6, 2);
            var volta = Progresso.Importar(p.Exportar());
            Assert.AreEqual((6, 2), (volta.ColunaDoBloco, volta.LinhaDoBloco));

            var antigo = Progresso.Importar(new DadosDoProgresso { ColunaDoBloco = 0, LinhaDoBloco = 0 });
            Assert.AreEqual((RegrasDoMundo.ColunaInicial, RegrasDoMundo.LinhaInicial), (antigo.ColunaDoBloco, antigo.LinhaDoBloco));
        }

        [Test]
        public void Os_lugares_do_bloco_sao_chao_livre_afastados_e_sempre_os_mesmos()
        {
            for (int l = 0; l < MapaDosCamposVerdes.Lado; l++)
            for (int c = 0; c < MapaDosCamposVerdes.Lado; c++)
            {
                if (!MapaDosCamposVerdes.Andavel(c, l)) continue;
                var relevo = new RelevoDoBloco(grade, c, l);
                var lugares = relevo.Lugares(10, 1);
                CollectionAssert.AreEqual(lugares, relevo.Lugares(10, 1));
                for (int i = 0; i < lugares.Count; i++)
                {
                    var (x, z) = lugares[i];
                    Assert.AreEqual(0, relevo.Altura(x, z), MapaDosCamposVerdes.Nome(c, l));
                    Assert.Contains(relevo.Tipo(x, z), new[] { Terreno.Grama, Terreno.Trilha, Terreno.Areia });
                    for (int j = 0; j < i; j++)
                        Assert.GreaterOrEqual((lugares[j].X - x) * (lugares[j].X - x) + (lugares[j].Z - z) * (lugares[j].Z - z), 100f);
                }
            }
        }

        [Test]
        public void O_acampamento_tem_lugar_para_todos_os_monstros_e_a_coleta()
        {
            var relevo = new RelevoDoBloco(grade, RegrasDoMundo.ColunaInicial, RegrasDoMundo.LinhaInicial);
            Assert.AreEqual(10, relevo.Lugares(10, 1).Count);
            Assert.AreEqual(12, relevo.Lugares(12, 2).Count);
        }
    }
}
