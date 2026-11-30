using System.Linq;
using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class ArvoreDeHabilidadesTestes
    {
        static readonly string[] Classes = { "guerreiro", "mago", "arqueira", "ladino", "lanceiro" };

        [Test]
        public void Nivel_sobe_com_a_experiencia_e_cada_nivel_custa_mais()
        {
            Assert.AreEqual(1, RegrasDoNivel.Nivel(0));
            long para2 = RegrasDoNivel.ExperienciaAte(2);
            Assert.AreEqual(1, RegrasDoNivel.Nivel(para2 - 1));
            Assert.AreEqual(2, RegrasDoNivel.Nivel(para2));
            for (int n = 2; n < 50; n++)
                Assert.Greater(RegrasDoNivel.ExperienciaAte(n + 1) - RegrasDoNivel.ExperienciaAte(n), RegrasDoNivel.ExperienciaAte(n) - RegrasDoNivel.ExperienciaAte(n - 1));
        }

        [Test]
        public void Chefe_e_monstro_dourado_dao_mais_experiencia()
        {
            long comum = RegrasDoNivel.ExperienciaDaVitoria(10, false, false);
            Assert.Greater(RegrasDoNivel.ExperienciaDaVitoria(20, false, false), comum);
            Assert.Greater(RegrasDoNivel.ExperienciaDaVitoria(10, true, false), comum);
            Assert.AreEqual(comum * RegrasDoMonstroDourado.MultiplicadorDeRecompensa, RegrasDoNivel.ExperienciaDaVitoria(10, false, true));
        }

        [Test]
        public void Cada_classe_tem_nove_habilidades_em_tres_ramos_e_as_tres_primeiras_vem_liberadas()
        {
            foreach (var c in Classes)
            {
                var nos = RegrasDaArvore.Da(c);
                Assert.AreEqual(9, nos.Count, c);
                Assert.AreEqual(9, nos.Select(n => n.Habilidade.Id).Distinct().Count(), c);
                Assert.AreEqual(3, nos.Count(n => n.Degrau == 0), c);
                foreach (var n in nos.Where(n => n.Degrau > 0))
                {
                    Assert.IsNotNull(nos.FirstOrDefault(o => o.Habilidade.Id == n.Requer), c + " " + n.Habilidade.Id);
                    Assert.Greater(n.Habilidade.Custo, 0, n.Habilidade.Id);
                }
                CollectionAssert.AreEqual(RegrasDasHabilidades.Da(new DefinicaoDeClasse { Id = c }).Select(h => h.Nome),
                    RegrasDaArvore.Equipadas(c, new Progresso()).Select(h => h.Nome), c);
            }
        }

        [Test]
        public void Liberar_pede_nivel_pontos_e_a_habilidade_de_antes()
        {
            var p = new Progresso();
            var no = RegrasDaArvore.Da("mago").First(n => n.Degrau == 1);
            var fundo = RegrasDaArvore.Da("mago").First(n => n.Degrau == 2 && n.Ramo == no.Ramo);
            Assert.AreEqual(ResultadoDaArvore.NivelBaixo, RegrasDaArvore.PodeLiberar("mago", p, no.Habilidade.Id));

            p.GanharExperiencia(RegrasDoNivel.ExperienciaAte(no.NivelMinimo));
            Assert.AreEqual(no.NivelMinimo - 1, RegrasDaArvore.Pontos("mago", p));
            Assert.AreEqual(ResultadoDaArvore.Pode, RegrasDaArvore.PodeLiberar("mago", p, no.Habilidade.Id));
            Assert.AreEqual(ResultadoDaArvore.FaltaAnterior, RegrasDaArvore.PodeLiberar("mago", p, fundo.Habilidade.Id));

            Assert.IsTrue(RegrasDaArvore.Liberar("mago", p, no.Habilidade.Id));
            Assert.AreEqual(ResultadoDaArvore.JaLiberada, RegrasDaArvore.PodeLiberar("mago", p, no.Habilidade.Id));
            Assert.AreEqual(no.NivelMinimo - 1 - no.Pontos, RegrasDaArvore.Pontos("mago", p));
        }

        [Test]
        public void Equipa_tres_liberadas_sem_repetir_e_o_save_guarda()
        {
            var p = new Progresso();
            p.GanharExperiencia(RegrasDoNivel.ExperienciaAte(40));
            var nova = RegrasDaArvore.Da("ladino").First(n => n.Degrau == 1).Habilidade.Id;
            Assert.IsFalse(RegrasDaArvore.Equipar("ladino", p, 0, nova), "ainda não liberada");
            RegrasDaArvore.Liberar("ladino", p, nova);
            Assert.IsTrue(RegrasDaArvore.Equipar("ladino", p, 0, nova));
            Assert.AreEqual(nova, RegrasDaArvore.Equipadas("ladino", p)[0].Id);

            // equipar a mesma em outra casa troca as duas de lugar
            var segunda = RegrasDaArvore.Equipadas("ladino", p)[1].Id;
            Assert.IsTrue(RegrasDaArvore.Equipar("ladino", p, 1, nova));
            Assert.AreEqual(nova, RegrasDaArvore.Equipadas("ladino", p)[1].Id);
            Assert.AreEqual(segunda, RegrasDaArvore.Equipadas("ladino", p)[0].Id);

            var copia = Progresso.Importar(p.Exportar());
            Assert.AreEqual(p.Experiencia, copia.Experiencia);
            CollectionAssert.AreEqual(RegrasDaArvore.Equipadas("ladino", p).Select(h => h.Id), RegrasDaArvore.Equipadas("ladino", copia).Select(h => h.Id));
        }

        [Test]
        public void Toda_habilidade_da_arvore_tem_animacao_propria()
        {
            foreach (var c in Classes)
            {
                var ids = RegrasDaArvore.Da(c).Select(n => AnimacoesDeHabilidade.DaHabilidade(c, n.Habilidade).Id).ToList();
                Assert.AreEqual(9, ids.Distinct().Count(), c);
            }
        }

        [Test]
        public void Arma_evolui_com_o_refino()
        {
            Assert.AreEqual(0, RegrasDeAparencia.EvolucaoDaArma(0));
            Assert.AreEqual(0, RegrasDeAparencia.EvolucaoDaArma(4));
            Assert.AreEqual(1, RegrasDeAparencia.EvolucaoDaArma(5));
            Assert.AreEqual(2, RegrasDeAparencia.EvolucaoDaArma(10));
            Assert.AreEqual(3, RegrasDeAparencia.EvolucaoDaArma(15));
            Assert.AreEqual(3, RegrasDeAparencia.EvolucaoDaArma(99));
            foreach (TipoDeArma arma in System.Enum.GetValues(typeof(TipoDeArma)))
            {
                var a = new AparenciaDeHeroi { Arma = arma, Penteado = Penteado.Curto };
                var desenhos = Enumerable.Range(0, 4).Select(e => DesenhosDeBatalha.Heroi(a, true, PoseDoSprite.Parado, 0, e).Pixels).ToList();
                for (int e = 1; e < 4; e++) Assert.IsFalse(desenhos[e].SequenceEqual(desenhos[e - 1]), $"{arma} evolução {e}");
            }
        }

        [Test]
        public void Monstro_dourado_e_raro_e_paga_muito_mais()
        {
            Assert.IsTrue(RegrasDoMonstroDourado.Nasce(0.005));
            Assert.IsFalse(RegrasDoMonstroDourado.Nasce(0.5));
            Assert.Greater(RegrasDoMonstroDourado.MultiplicadorDeRecompensa, 5);
            Assert.Greater(RegrasDoMonstroDourado.SegundosAteFugir, 10);
        }

        [Test]
        public void Desintegrar_espalha_os_pixels_e_some()
        {
            var d = DesenhosDeBatalha.Monstro(FormaDoMonstro.Golem, PoseDoSprite.Dano, 0);
            var q = DesenhosDeEfeitos.Desintegrar(d, 10);
            Assert.AreEqual(10, q.Length);
            int Pintados(DesenhoEmPixels x) => x.Pixels.Count(p => p != Tons.Vazio);
            Assert.Greater(Pintados(q[0]), Pintados(q[9]) * 4);
            Assert.Greater(q[0].Altura, d.Altura);
        }
    }
}
