using System.Linq;
using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class MonstrosNovosTestes
    {
        static readonly FormaDoMonstro[] Novas =
        {
            FormaDoMonstro.MortoVivo, FormaDoMonstro.CavaleiroMorto, FormaDoMonstro.Besouro, FormaDoMonstro.Escorpiao,
            FormaDoMonstro.Planta, FormaDoMonstro.Espinheira, FormaDoMonstro.Pirata, FormaDoMonstro.CapitaoFantasma,
        };

        [Test]
        public void Cada_forma_nova_tem_desenho_proprio_e_animado()
        {
            var parados = Novas.Select(f => DesenhosDeBatalha.Monstro(f, PoseDoSprite.Parado, 0)).ToList();
            for (int i = 0; i < Novas.Length; i++)
            {
                Assert.Contains(Tons.Contorno, parados[i].Pixels, Novas[i].ToString());
                for (int j = i + 1; j < Novas.Length; j++)
                    Assert.IsFalse(parados[i].Pixels.SequenceEqual(parados[j].Pixels), Novas[i] + " = " + Novas[j]);
                var golpe = DesenhosDeBatalha.Monstro(Novas[i], PoseDoSprite.Golpe, 1);
                Assert.IsFalse(golpe.Pixels.SequenceEqual(parados[i].Pixels), Novas[i] + " não se mexe no golpe");
            }
        }

        [Test]
        public void No_mapa_as_formas_novas_usam_o_desenho_de_batalha_na_metade()
        {
            foreach (var f in Novas)
            {
                var batalha = DesenhosDeBatalha.Monstro(f, PoseDoSprite.Andar, 1);
                var mapa = DesenhosDeMonstro.Criar(f, DirecaoDoSprite.Lado, PoseDoSprite.Andar, 1);
                Assert.AreEqual((batalha.Largura + 1) / 2, mapa.Largura, f.ToString());
                Assert.Greater(mapa.Pixels.Count(p => p != Tons.Vazio), 40, f.ToString());
            }
        }
    }
}
