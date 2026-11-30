using System.Linq;
using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class IntroTestes
    {
        [Test]
        public void Coroa_inteira_e_dourada_com_joias()
        {
            var c = DesenhosDaIntro.Coroa(0);
            Assert.IsTrue(c.Pixels.Contains(Tons.Dourado));
            Assert.IsTrue(c.Pixels.Contains(Tons.Brilho));
            Assert.IsTrue(c.Pixels.Contains(Tons.Contorno));
        }

        [Test]
        public void Coroa_partida_tem_um_vao_no_meio_que_cresce()
        {
            int Vazios(int etapa)
            {
                var c = DesenhosDaIntro.Coroa(etapa);
                int meio = c.Largura / 2;
                return Enumerable.Range(0, c.Altura).Count(y => c.Em(meio, y) == Tons.Vazio && c.Em(meio - 1, y) == Tons.Vazio);
            }
            Assert.Less(Vazios(0), Vazios(1));
            Assert.Less(Vazios(1), Vazios(2));
        }

        [Test]
        public void Fragmento_brilha()
        {
            var f = DesenhosDaIntro.Fragmento();
            Assert.IsTrue(f.Pixels.Contains(Tons.Brilho));
            Assert.IsTrue(f.Pixels.Contains(Tons.Contorno));
        }

        [Test]
        public void Rei_Caido_tem_aparencia_propria()
        {
            var rei = AparenciasDosHerois.ReiCaido;
            Assert.AreEqual("Rei Caído", rei.Id);
            Assert.IsFalse(AparenciasDosHerois.Todas.Contains(rei) || AparenciasDosHerois.Npcs.Contains(rei));
            Assert.IsTrue(DesenhosDePersonagem.Criar(rei, true, DirecaoDoSprite.Frente, PoseDoSprite.Parado, 0).Pixels.Contains(Tons.Arma));
        }

        [Test]
        public void Texto_da_intro_tem_as_cenas_na_ordem_da_historia()
        {
            var cenas = RegrasDaIntro.Cenas;
            Assert.GreaterOrEqual(cenas.Count, 5);
            Assert.AreEqual(CenaDaIntro.Ilhas, cenas[0].Cena);
            Assert.AreEqual(CenaDaIntro.Heroi, cenas[cenas.Count - 1].Cena);
            Assert.IsTrue(cenas.All(c => !string.IsNullOrEmpty(c.Texto) && c.Segundos > 0));
            Assert.LessOrEqual(cenas.Sum(c => c.Segundos), 40, "a abertura é curta");
        }

        [Test]
        public void Texto_aparece_letra_por_letra()
        {
            Assert.AreEqual("", RegrasDaIntro.TextoAte("Olá", 0));
            Assert.AreEqual("Ol", RegrasDaIntro.TextoAte("Olá", 2 / RegrasDaIntro.LetrasPorSegundo + 0.001f));
            Assert.AreEqual("Olá", RegrasDaIntro.TextoAte("Olá", 99));
        }

        class Preferencias : IPreferenciasDoAparelho
        {
            public bool IntroVista { get; private set; }
            public void MarcarIntroVista() => IntroVista = true;
        }

        [Test]
        public void Abertura_aparece_so_na_primeira_vez_ou_quando_pedida()
        {
            var prefs = new Preferencias();
            var abertura = new AberturaDoJogo(prefs);
            Assert.IsTrue(abertura.Mostrar);
            abertura.Terminou();
            Assert.IsTrue(prefs.IntroVista);
            Assert.IsFalse(abertura.Mostrar);
            abertura.VerDeNovo();
            Assert.IsTrue(abertura.Mostrar);
            abertura.Terminou();
            Assert.IsFalse(abertura.Mostrar);
        }

    }
}
