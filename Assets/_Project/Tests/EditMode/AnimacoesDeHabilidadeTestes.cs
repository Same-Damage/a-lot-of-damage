using System.Linq;
using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class AnimacoesDeHabilidadeTestes
    {
        [Test]
        public void Todo_efeito_tem_quadros_desenhados_e_que_mudam()
        {
            foreach (var id in DesenhosDeEfeitos.Todos)
            {
                var q = DesenhosDeEfeitos.Quadros(id);
                Assert.Greater(q.Count, 1, id);
                Assert.IsTrue(q.Any(d => d.Pixels.Any(p => p != Tons.Vazio)), id + " vazio");
                for (int i = 1; i < q.Count; i++)
                    Assert.IsFalse(q[i].Pixels.SequenceEqual(q[i - 1].Pixels), $"{id}: quadro {i} repete o anterior");
            }
        }

        [Test]
        public void Toda_habilidade_tem_animacao_com_impacto_e_efeitos_que_existem()
        {
            foreach (var a in AnimacoesDeHabilidade.Todas())
            {
                Assert.IsTrue(a.Etapas.Any(e => e.Impacto), a.Id + " sem impacto");
                foreach (var e in a.Etapas) CollectionAssert.Contains(DesenhosDeEfeitos.Todos, e.Quadros, a.Id);
                Assert.Less(a.Duracao, 2f, a.Id + " longa demais: atrapalharia a luta");
            }
        }

        [Test]
        public void Cada_classe_tem_tres_animacoes_e_uma_ultimate_cinematica()
        {
            foreach (var classe in new[] { "guerreiro", "mago", "arqueira", "ladino", "lanceiro" })
            {
                var ids = Enumerable.Range(0, 3).Select(i => AnimacoesDeHabilidade.DaClasse(classe, i).Id).ToList();
                Assert.AreEqual(3, ids.Distinct().Count(), classe);
                Assert.IsTrue(AnimacoesDeHabilidade.DaUltimate(classe).Cinematica, classe);
                Assert.IsFalse(AnimacoesDeHabilidade.DaClasse(classe, 0).Cinematica, classe);
            }
        }

        [Test]
        public void O_dano_do_projetil_entra_quando_ele_chega()
        {
            var bola = AnimacoesDeHabilidade.DaClasse("mago", 0);
            Assert.Greater(bola.Impacto, 0.2f);
            Assert.AreEqual(0, AnimacoesDeHabilidade.DaClasse("ladino", 0).Impacto);
        }

        [Test]
        public void Todo_status_tem_laco_no_inimigo()
        {
            foreach (EfeitoDeStatus e in System.Enum.GetValues(typeof(EfeitoDeStatus)))
                CollectionAssert.Contains(DesenhosDeEfeitos.Todos, AnimacoesDeHabilidade.DoStatus(e).quadros);
        }
    }
}
