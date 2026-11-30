using System.Linq;
using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class DesenhosDoCenarioTestes
    {
        static readonly TipoDeItemDoCenario[] Tipos =
        {
            TipoDeItemDoCenario.Arvore, TipoDeItemDoCenario.Pinheiro, TipoDeItemDoCenario.Arbusto, TipoDeItemDoCenario.Grama,
        };

        [Test]
        public void Cada_tipo_tem_o_tamanho_em_pixels_dele()
        {
            Assert.AreEqual((32, 48), Tamanho(DesenhosDoCenario.Criar(TipoDeItemDoCenario.Arvore, 0)));
            Assert.AreEqual((24, 48), Tamanho(DesenhosDoCenario.Criar(TipoDeItemDoCenario.Pinheiro, 0)));
            Assert.AreEqual((24, 16), Tamanho(DesenhosDoCenario.Criar(TipoDeItemDoCenario.Arbusto, 0)));
            Assert.AreEqual((12, 10), Tamanho(DesenhosDoCenario.Criar(TipoDeItemDoCenario.Grama, 0)));
        }

        [Test]
        public void Plantas_balancam_com_o_vento_e_pedras_nao()
        {
            Assert.IsTrue(DesenhosDoCenario.EhSprite(TipoDeItemDoCenario.Grama));
            Assert.AreEqual(1, DesenhosDoCenario.Balanco(TipoDeItemDoCenario.Arvore));
            Assert.AreEqual(0, DesenhosDoCenario.Balanco(TipoDeItemDoCenario.Pedra));
        }

        [Test]
        public void Cantos_de_cima_ficam_transparentes_e_o_desenho_toca_o_chao()
        {
            foreach (var tipo in Tipos)
            for (int v = 0; v < DesenhosDoCenario.Variacoes; v++)
            {
                var d = DesenhosDoCenario.Criar(tipo, v);
                Assert.AreEqual(DesenhosDoCenario.Vazio, d.Em(0, d.Altura - 1), $"{tipo} {v}");
                Assert.AreEqual(DesenhosDoCenario.Vazio, d.Em(d.Largura - 1, d.Altura - 1), $"{tipo} {v}");
                Assert.IsTrue(Enumerable.Range(0, d.Largura).Any(x => d.Em(x, 0) != DesenhosDoCenario.Vazio), $"{tipo} {v}");
            }
        }

        [Test]
        public void Arvore_tem_tronco_no_meio_do_pe()
        {
            var d = DesenhosDoCenario.Criar(TipoDeItemDoCenario.Arvore, 1);
            var pe = d.Em(d.Largura / 2, 0);
            Assert.IsTrue(pe == DesenhosDoCenario.Tronco || pe == DesenhosDoCenario.TroncoEscuro);
        }

        [Test]
        public void Mesma_variacao_da_o_mesmo_desenho_e_variacoes_diferentes_mudam()
        {
            foreach (var tipo in Tipos)
            {
                CollectionAssert.AreEqual(DesenhosDoCenario.Criar(tipo, 2).Pixels, DesenhosDoCenario.Criar(tipo, 2).Pixels);
                CollectionAssert.AreNotEqual(DesenhosDoCenario.Criar(tipo, 0).Pixels, DesenhosDoCenario.Criar(tipo, 1).Pixels, tipo.ToString());
            }
        }

        [Test]
        public void Luz_vem_de_cima_e_da_esquerda()
        {
            var d = DesenhosDoCenario.Criar(TipoDeItemDoCenario.Arvore, 0);
            double xClaro = 0, xEscuro = 0, nClaro = 0, nEscuro = 0;
            for (int y = 0; y < d.Altura; y++)
            for (int x = 0; x < d.Largura; x++)
            {
                if (d.Em(x, y) == DesenhosDoCenario.FolhaClara) { xClaro += x - y; nClaro++; }
                if (d.Em(x, y) == DesenhosDoCenario.FolhaEscura) { xEscuro += x - y; nEscuro++; }
            }
            Assert.Greater(nClaro, 0);
            Assert.Less(xClaro / nClaro, xEscuro / nEscuro);
        }

        [Test]
        public void Borda_da_copa_tem_contorno_escuro()
        {
            var d = DesenhosDoCenario.Criar(TipoDeItemDoCenario.Arbusto, 0);
            for (int y = 0; y < d.Altura; y++)
            for (int x = 0; x < d.Largura; x++)
            {
                if (d.Em(x, y) == DesenhosDoCenario.Vazio) continue;
                bool borda = x == 0 || x == d.Largura - 1 || y == d.Altura - 1
                    || d.Em(x - 1, y) == DesenhosDoCenario.Vazio || d.Em(x + 1, y) == DesenhosDoCenario.Vazio || d.Em(x, y + 1) == DesenhosDoCenario.Vazio;
                if (borda) Assert.AreEqual(DesenhosDoCenario.FolhaEscura, d.Em(x, y), $"{x},{y}");
            }
        }

        [Test]
        public void Tronco_da_arvore_encosta_na_copa_sem_vao()
        {
            for (int v = 0; v < DesenhosDoCenario.Variacoes; v++)
            {
                var d = DesenhosDoCenario.Criar(TipoDeItemDoCenario.Arvore, v);
                int x = d.Largura / 2;
                int topoDaCopa = 0;
                for (int y = 0; y < d.Altura; y++) if (d.Em(x, y) != DesenhosDoCenario.Vazio) topoDaCopa = y;
                for (int y = 0; y <= topoDaCopa; y++) Assert.AreNotEqual(DesenhosDoCenario.Vazio, d.Em(x, y), $"variação {v}, y {y}");
            }
        }

        static (int, int) Tamanho(DesenhoEmPixels d) => (d.Largura, d.Altura);
    }
}
