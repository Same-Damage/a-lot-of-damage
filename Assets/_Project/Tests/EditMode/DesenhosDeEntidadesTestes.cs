using System;
using System.Collections.Generic;
using System.Linq;
using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class DesenhosDeEntidadesTestes
    {
        static IEnumerable<(string nome, Func<DirecaoDoSprite, PoseDoSprite, int, DesenhoEmPixels> desenhar)> Entidades()
        {
            foreach (var a in AparenciasDosHerois.Todas)
                yield return (a.Id, (d, p, q) => DesenhosDePersonagem.Criar(a, true, d, p, q));
            foreach (FormaDoMonstro f in Enum.GetValues(typeof(FormaDoMonstro)))
                yield return (f.ToString(), (d, p, q) => DesenhosDeMonstro.Criar(f, d, p, q));
            foreach (FamiliaDoFollower f in Enum.GetValues(typeof(FamiliaDoFollower)))
                yield return (f.ToString(), (d, p, q) => DesenhosDeFollower.Criar(f, d, p, q));
        }

        static IEnumerable<(DirecaoDoSprite, PoseDoSprite, int)> TodosOsQuadros() =>
            from DirecaoDoSprite d in Enum.GetValues(typeof(DirecaoDoSprite))
            from PoseDoSprite p in Enum.GetValues(typeof(PoseDoSprite))
            from q in Enumerable.Range(0, RegrasDoSprite.Quadros(p))
            select (d, p, q);

        [Test]
        public void Ha_cinco_herois_com_os_nomes_das_classes()
        {
            CollectionAssert.AreEqual(new[] { "Cavaleiro", "Arqueira", "Ladino", "Mago", "Lanceiro" }, AparenciasDosHerois.Todas.Select(a => a.Id));
            Assert.AreEqual("Mago", AparenciasDosHerois.Por("Mago").Id);
            Assert.AreEqual("Cavaleiro", AparenciasDosHerois.Por("desconhecido").Id);
        }

        [Test]
        public void Todo_quadro_toca_o_chao_tem_contorno_e_cabe_no_mesmo_tamanho()
        {
            foreach (var (nome, desenhar) in Entidades())
            {
                var primeiro = desenhar(DirecaoDoSprite.Frente, PoseDoSprite.Parado, 0);
                foreach (var (d, p, q) in TodosOsQuadros())
                {
                    var s = desenhar(d, p, q);
                    string onde = $"{nome} {d} {p} {q}";
                    Assert.AreEqual(primeiro.Largura, s.Largura, onde);
                    Assert.AreEqual(primeiro.Altura, s.Altura, onde);
                    Assert.IsTrue(s.Pixels.Contains(Tons.Contorno), onde);
                    Assert.IsTrue(Enumerable.Range(0, s.Altura).Any(y => Enumerable.Range(0, s.Largura).Any(x => s.Em(x, y) != Tons.Vazio)), onde);
                }
            }
        }

        [Test]
        public void Quem_anda_no_chao_pisa_na_linha_de_baixo()
        {
            foreach (var (nome, desenhar) in Entidades())
            {
                // quem voa fica no alto
                if (Enum.TryParse<FamiliaDoFollower>(nome, out var f) && DesenhosDeFollower.Voa(f)) continue;
                if (nome == nameof(FormaDoMonstro.Ave) || nome == nameof(FormaDoMonstro.Elemental)) continue;
                // os piratas fantasmas flutuam
                if (nome == nameof(FormaDoMonstro.Pirata) || nome == nameof(FormaDoMonstro.CapitaoFantasma)) continue;
                var s = desenhar(DirecaoDoSprite.Frente, PoseDoSprite.Parado, 0);
                Assert.IsTrue(Enumerable.Range(0, s.Largura).Any(x => s.Em(x, 0) != Tons.Vazio), nome);
            }
        }

        [Test]
        public void Andar_muda_de_quadro_para_quadro_e_o_golpe_tambem()
        {
            foreach (var (nome, desenhar) in Entidades())
            foreach (DirecaoDoSprite d in Enum.GetValues(typeof(DirecaoDoSprite)))
            {
                CollectionAssert.AreNotEqual(desenhar(d, PoseDoSprite.Andar, 0).Pixels, desenhar(d, PoseDoSprite.Andar, 1).Pixels, $"{nome} {d}");
                CollectionAssert.AreNotEqual(desenhar(d, PoseDoSprite.Golpe, 0).Pixels, desenhar(d, PoseDoSprite.Golpe, 1).Pixels, $"{nome} {d}");
                CollectionAssert.AreNotEqual(desenhar(d, PoseDoSprite.Parado, 0).Pixels, desenhar(d, PoseDoSprite.Dano, 0).Pixels, $"{nome} {d}");
            }
        }

        [Test]
        public void As_tres_direcoes_sao_desenhos_diferentes()
        {
            foreach (var (nome, desenhar) in Entidades())
            {
                var frente = desenhar(DirecaoDoSprite.Frente, PoseDoSprite.Parado, 0).Pixels;
                var costas = desenhar(DirecaoDoSprite.Costas, PoseDoSprite.Parado, 0).Pixels;
                var lado = desenhar(DirecaoDoSprite.Lado, PoseDoSprite.Parado, 0).Pixels;
                CollectionAssert.AreNotEqual(frente, costas, nome);
                CollectionAssert.AreNotEqual(frente, lado, nome);
            }
        }

        [Test]
        public void Rosto_aparece_de_frente_e_some_de_costas()
        {
            foreach (var (nome, desenhar) in Entidades())
            {
                Assert.IsTrue(desenhar(DirecaoDoSprite.Frente, PoseDoSprite.Parado, 0).Pixels.Contains(Tons.Olho), nome);
                Assert.IsFalse(desenhar(DirecaoDoSprite.Costas, PoseDoSprite.Parado, 0).Pixels.Contains(Tons.Olho), nome);
            }
        }

        [Test]
        public void A_arma_so_aparece_com_item_equipado()
        {
            foreach (var a in AparenciasDosHerois.Todas)
            foreach (var (d, p, q) in TodosOsQuadros())
            {
                Assert.IsTrue(DesenhosDePersonagem.Criar(a, true, d, p, q).Pixels.Contains(Tons.Arma), $"{a.Id} {d} {p} {q}");
                Assert.IsFalse(DesenhosDePersonagem.Criar(a, false, d, p, q).Pixels.Contains(Tons.Arma), $"{a.Id} {d} {p} {q}");
            }
        }

        [Test]
        public void No_golpe_a_arma_vai_para_frente_de_lado()
        {
            foreach (var a in AparenciasDosHerois.Todas)
            {
                double Meio(int q)
                {
                    var s = DesenhosDePersonagem.Criar(a, true, DirecaoDoSprite.Lado, PoseDoSprite.Golpe, q);
                    var xs = Enumerable.Range(0, s.Pixels.Length).Where(i => s.Pixels[i] == Tons.Arma).Select(i => i % s.Largura).ToList();
                    return xs.Average();
                }
                Assert.Greater(Meio(1), Meio(0), a.Id);
            }
        }

        [Test]
        public void Desenhos_sao_iguais_para_os_mesmos_parametros()
        {
            foreach (var (nome, desenhar) in Entidades())
                CollectionAssert.AreEqual(desenhar(DirecaoDoSprite.Lado, PoseDoSprite.Andar, 2).Pixels, desenhar(DirecaoDoSprite.Lado, PoseDoSprite.Andar, 2).Pixels, nome);
        }

        [Test]
        public void Objetos_e_recursos_do_cenario_tambem_sao_sprites()
        {
            foreach (var tipo in new[] { TipoDeItemDoCenario.Pedra, TipoDeItemDoCenario.Cristal, TipoDeItemDoCenario.Ruina })
            {
                Assert.IsTrue(DesenhosDoCenario.EhSprite(tipo), tipo.ToString());
                var s = DesenhosDoCenario.Criar(tipo, 0);
                Assert.IsTrue(Enumerable.Range(0, s.Largura).Any(x => s.Em(x, 0) != Tons.Vazio), tipo.ToString());
                Assert.IsTrue(s.Pixels.Contains(Tons.Contorno) || s.Pixels.Contains(Tons.BaseSombra), tipo.ToString());
            }
            Assert.IsTrue(DesenhosDoCenario.Criar(TipoDeItemDoCenario.Cristal, 1).Pixels.Contains(Tons.Brilho));
            foreach (FormaDoRecurso f in Enum.GetValues(typeof(FormaDoRecurso)))
            {
                var s = DesenhosDoCenario.Recurso(f);
                Assert.IsTrue(s.Pixels.Contains(Tons.Base), f.ToString());
                Assert.IsTrue(Enumerable.Range(0, s.Largura).Any(x => s.Em(x, 0) != Tons.Vazio), f.ToString());
            }
        }

        [Test]
        public void So_quem_voa_fica_no_alto()
        {
            Assert.IsTrue(DesenhosDeFollower.Voa(FamiliaDoFollower.Ave));
            Assert.IsTrue(DesenhosDeFollower.Voa(FamiliaDoFollower.Dragao));
            Assert.IsTrue(DesenhosDeFollower.Voa(FamiliaDoFollower.Espirito));
            Assert.IsFalse(DesenhosDeFollower.Voa(FamiliaDoFollower.Besta));
        }
    }
}
