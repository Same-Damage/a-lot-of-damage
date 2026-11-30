using System;
using System.Linq;
using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class TexturasENpcsTestes
    {
        [Test]
        public void Toda_textura_preenche_o_quadrado_com_pelo_menos_dois_tons()
        {
            foreach (TipoDeTextura t in Enum.GetValues(typeof(TipoDeTextura)))
            {
                var d = TexturasEmPixels.Criar(t);
                Assert.AreEqual(TexturasEmPixels.Lado, d.Largura, t.ToString());
                Assert.AreEqual(TexturasEmPixels.Lado, d.Altura, t.ToString());
                Assert.IsFalse(d.Pixels.Contains(Tons.Vazio), t.ToString());
                Assert.GreaterOrEqual(d.Pixels.Distinct().Count(), 2, t.ToString());
            }
        }

        [Test]
        public void Tijolo_tem_rejunte_em_linhas_e_juntas_desencontradas()
        {
            var d = TexturasEmPixels.Criar(TipoDeTextura.Tijolo);
            int meia = TexturasEmPixels.Lado / 2;
            Assert.IsTrue(Enumerable.Range(0, d.Largura).All(x => d.Em(x, 0) == Tons.BaseSombra));
            Assert.IsTrue(Enumerable.Range(0, d.Largura).All(x => d.Em(x, meia) == Tons.BaseSombra));
            int JuntaNaFileira(int y0) => Enumerable.Range(0, d.Largura).First(x => d.Em(x, y0 + 2) == Tons.BaseSombra);
            Assert.AreNotEqual(JuntaNaFileira(0), JuntaNaFileira(meia));
        }

        [Test]
        public void Texturas_ladrilham_sem_emenda_nas_bordas()
        {
            // a borda de cima continua a de baixo e a da direita continua a da esquerda: nada de linha dobrada na emenda
            foreach (TipoDeTextura t in Enum.GetValues(typeof(TipoDeTextura)))
            {
                var d = TexturasEmPixels.Criar(t);
                int n = TexturasEmPixels.Lado;
                bool linhaDuplaEmY = Enumerable.Range(0, n).All(x => d.Em(x, 0) == Tons.BaseSombra && d.Em(x, n - 1) == Tons.BaseSombra);
                bool linhaDuplaEmX = Enumerable.Range(0, n).All(y => d.Em(0, y) == Tons.BaseSombra && d.Em(n - 1, y) == Tons.BaseSombra);
                Assert.IsFalse(linhaDuplaEmY || linhaDuplaEmX, t.ToString());
            }
        }

        [Test]
        public void Npcs_da_cidade_tem_aparencia_propria_e_nao_viram_herois()
        {
            var npcs = AparenciasDosHerois.Npcs;
            Assert.AreEqual(4, npcs.Count);
            CollectionAssert.AreEquivalent(new[] { "Capitã Marina", "Alquimista Vex", "Ferreira Brunhilda", "Engenheiro Tobias" }, npcs.Select(n => n.Id));
            Assert.AreEqual("Engenheiro Tobias", AparenciasDosHerois.Por("Engenheiro Tobias").Id);
            Assert.IsFalse(AparenciasDosHerois.Todas.Any(h => npcs.Contains(h)));
            foreach (var n in npcs)
                Assert.IsTrue(DesenhosDePersonagem.Criar(n, false, DirecaoDoSprite.Frente, PoseDoSprite.Parado, 0).Pixels.Contains(Tons.Olho), n.Id);
        }
    }
}
