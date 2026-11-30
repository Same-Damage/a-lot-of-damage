using System;
using System.Linq;
using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class DesenhosDeBatalhaTestes
    {
        static DesenhoEmPixels Mago(PoseDoSprite p, int q, bool arma = true) =>
            DesenhosDeBatalha.Heroi(AparenciasDosHerois.Por("Mago"), arma, p, q);

        static DesenhoEmPixels Lobo(PoseDoSprite p, int q) => DesenhosDeBatalha.Monstro(FormaDoMonstro.Quadrupede, p, q);

        static DesenhoEmPixels Ave(PoseDoSprite p, int q) => DesenhosDeBatalha.Follower(FamiliaDoFollower.Ave, p, q);

        static readonly Func<PoseDoSprite, int, DesenhoEmPixels>[] Amostras = { (p, q) => Mago(p, q), Lobo, Ave };

        [Test]
        public void Os_desenhos_de_batalha_tem_o_dobro_da_resolucao()
        {
            Assert.AreEqual(DesenhosDePersonagem.Largura * 2, Mago(PoseDoSprite.Parado, 0).Largura);
            Assert.AreEqual(DesenhosDePersonagem.Altura * 2, Mago(PoseDoSprite.Parado, 0).Altura);
            Assert.AreEqual(64, Lobo(PoseDoSprite.Parado, 0).Largura);
            Assert.AreEqual(52, Ave(PoseDoSprite.Parado, 0).Largura);
        }

        [Test]
        public void Todas_as_poses_sao_desenhadas_com_varios_tons_e_contorno()
        {
            foreach (var amostra in Amostras)
            foreach (PoseDoSprite p in Enum.GetValues(typeof(PoseDoSprite)))
                for (int q = 0; q < RegrasDoSprite.Quadros(p); q++)
                {
                    var tons = amostra(p, q).Pixels.Distinct().ToList();
                    CollectionAssert.Contains(tons, Tons.Contorno);
                    Assert.GreaterOrEqual(tons.Count, 7);
                }
        }

        [Test]
        public void O_golpe_muda_o_desenho()
        {
            foreach (var amostra in Amostras)
                CollectionAssert.AreNotEqual(amostra(PoseDoSprite.Parado, 0).Pixels, amostra(PoseDoSprite.Golpe, 1).Pixels);
        }

        [Test]
        public void Sem_item_o_mago_nao_mostra_o_cajado()
        {
            CollectionAssert.Contains(Mago(PoseDoSprite.Parado, 0).Pixels, Tons.Arma);
            CollectionAssert.DoesNotContain(Mago(PoseDoSprite.Parado, 0, false).Pixels, Tons.Arma);
        }

        [Test]
        public void Todo_heroi_monstro_e_follower_tem_desenho_de_batalha_em_todas_as_poses()
        {
            foreach (PoseDoSprite p in Enum.GetValues(typeof(PoseDoSprite)))
                for (int q = 0; q < RegrasDoSprite.Quadros(p); q++)
                {
                    foreach (var a in AparenciasDosHerois.Todas)
                    {
                        CollectionAssert.Contains(DesenhosDeBatalha.Heroi(a, true, p, q).Pixels, Tons.Arma, a.Id);
                        CollectionAssert.DoesNotContain(DesenhosDeBatalha.Heroi(a, false, p, q).Pixels, Tons.Arma, a.Id);
                    }
                    foreach (FormaDoMonstro f in Enum.GetValues(typeof(FormaDoMonstro)))
                        CollectionAssert.Contains(DesenhosDeBatalha.Monstro(f, p, q).Pixels, Tons.Contorno, f.ToString());
                    foreach (FamiliaDoFollower f in Enum.GetValues(typeof(FamiliaDoFollower)))
                        CollectionAssert.Contains(DesenhosDeBatalha.Follower(f, p, q).Pixels, Tons.Contorno, f.ToString());
                }
        }

        [Test]
        public void Cada_heroi_tem_um_desenho_proprio()
        {
            var desenhos = AparenciasDosHerois.Todas.Select(a => string.Join(",", DesenhosDeBatalha.Heroi(a, true, PoseDoSprite.Parado, 0).Pixels));
            CollectionAssert.AllItemsAreUnique(desenhos.ToList());
        }
    }
}
