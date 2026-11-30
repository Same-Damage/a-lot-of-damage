using System.Linq;
using ALotOfDamage.Core;
using ALotOfDamage.Infrastructure;
using NUnit.Framework;
using UnityEngine;

namespace ALotOfDamage.Testes.EditMode
{
    // Dados padrão do Capítulo 2, da classe Lanceiro e das liberações, e as regras novas que eles usam
    public class Capitulo2ECidadeTestes
    {
        static T Novo<T>() where T : ScriptableObject => ScriptableObject.CreateInstance<T>();

        [Test]
        public void Inventario_ja_vem_aberto_no_estagio_1()
        {
            var historia = Novo<BalanceamentoDaHistoria>();
            Assert.IsTrue(RegrasDosCapitulos.Liberado(historia.liberacoes, SistemaDoJogo.Inventario, 1));
            Assert.IsFalse(RegrasDosCapitulos.Liberado(historia.liberacoes, SistemaDoJogo.Forja, 1));
        }

        [Test]
        public void Lanceiro_e_a_quinta_classe_com_perfuracao()
        {
            var classes = Novo<BalanceamentoDePersonagens>().classes;
            var lanceiro = classes.Single(c => c.Id == "lanceiro");
            Assert.AreEqual("Lanceiro", lanceiro.Nome);
            Assert.Greater(lanceiro.PerfuraACada, 0);
            Assert.Greater(lanceiro.MultiplicadorDaPerfuracao, 1);
            Assert.IsFalse(string.IsNullOrEmpty(lanceiro.NomeDaUltimate));
        }

        [Test]
        public void Perfuracao_multiplica_so_o_golpe_que_fecha_a_conta_do_combo()
        {
            var c = new DefinicaoDeClasse { PerfuraACada = 10, MultiplicadorDaPerfuracao = 3, CombosPorAcumulo = 0 };
            Assert.AreEqual(1, RegrasDePersonagem.MultiplicadorDaClasse(c, 9));
            Assert.AreEqual(3, RegrasDePersonagem.MultiplicadorDaClasse(c, 10));
            Assert.AreEqual(1, RegrasDePersonagem.MultiplicadorDaClasse(c, 11));
            Assert.AreEqual(3, RegrasDePersonagem.MultiplicadorDaClasse(c, 20));
            Assert.AreEqual(1, RegrasDePersonagem.MultiplicadorDaClasse(c, 0));
        }

        [Test]
        public void Multiplicador_da_classe_junta_furia_e_perfuracao()
        {
            var guerreiro = new DefinicaoDeClasse { BonusDeFuriaPorAcumulo = 0.05, CombosPorAcumulo = 10, MaximoDeAcumulos = 10 };
            Assert.AreEqual(RegrasDePersonagem.MultiplicadorDeFuria(guerreiro, 30), RegrasDePersonagem.MultiplicadorDaClasse(guerreiro, 30), 1e-9);
            Assert.AreEqual(1, RegrasDePersonagem.MultiplicadorDaClasse(null, 30));
        }

        [Test]
        public void Todas_as_classes_jogaveis_existem_com_passiva_e_ultimate()
        {
            var classes = Novo<BalanceamentoDePersonagens>().classes;
            foreach (var id in RegrasDaConta.ClassesJogaveis)
            {
                var c = classes.SingleOrDefault(x => x.Id == id);
                Assert.IsNotNull(c, id);
                Assert.IsFalse(string.IsNullOrEmpty(c.NomeDaPassiva), id);
                Assert.IsFalse(string.IsNullOrEmpty(c.NomeDaUltimate), id);
            }
        }

        [Test]
        public void Regioes_podem_durar_mais_estagios_e_depois_recomecam()
        {
            var p = new ParametrosDaCampanha { EstagiosPorRegiao = 10 };
            var regioes = new[]
            {
                new DefinicaoDeRegiao { Nome = "A" },
                new DefinicaoDeRegiao { Nome = "B", Estagios = 15 },
                new DefinicaoDeRegiao { Nome = "C" },
            };
            Assert.AreEqual("A", RegrasDaCampanha.Regiao(p, regioes, 10).Nome);
            Assert.AreEqual("B", RegrasDaCampanha.Regiao(p, regioes, 11).Nome);
            Assert.AreEqual("B", RegrasDaCampanha.Regiao(p, regioes, 25).Nome);
            Assert.AreEqual("C", RegrasDaCampanha.Regiao(p, regioes, 26).Nome);
            Assert.AreEqual("A", RegrasDaCampanha.Regiao(p, regioes, 36).Nome);
        }

        [Test]
        public void Capitulo_2_vai_do_31_ao_60_pelas_ilhas_do_ceu()
        {
            var historia = Novo<BalanceamentoDaHistoria>();
            var cap2 = RegrasDosCapitulos.Capitulo(historia.capitulos, 31);
            Assert.AreEqual(2, cap2.Numero);
            Assert.AreEqual(60, cap2.EstagioFinal);
            Assert.IsFalse(string.IsNullOrEmpty(cap2.NomeDoChefeFinal));
            Assert.IsTrue(cap2.Cenas.All(c => c.Estagio >= 31 && c.Estagio <= 61 && c.Falas.Count > 0));
            Assert.AreEqual(cap2.Cenas.Count, cap2.Cenas.Select(c => c.Id).Distinct().Count());

            var campanha = Novo<BalanceamentoDaCampanha>();
            var p = campanha.parametros;
            Assert.AreEqual("Ilhas do Céu", RegrasDaCampanha.Regiao(p, campanha.regioes, 31).Nome);
            Assert.AreEqual("Ilhas do Céu", RegrasDaCampanha.Regiao(p, campanha.regioes, 45).Nome);
            Assert.AreEqual("Arquipélago das Tempestades", RegrasDaCampanha.Regiao(p, campanha.regioes, 46).Nome);
            Assert.AreEqual("Arquipélago das Tempestades", RegrasDaCampanha.Regiao(p, campanha.regioes, 60).Nome);
        }

        [Test]
        public void Monstros_novos_do_ceu_tem_forma_propria_e_desenho()
        {
            var monstros = Novo<BalanceamentoDoBestiario>().monstros;
            var campanha = Novo<BalanceamentoDaCampanha>();
            foreach (var r in campanha.regioes)
                foreach (var id in r.Monstros) Assert.IsTrue(monstros.Any(m => m.Id == id), $"{r.Nome}: {id}");
            Assert.IsTrue(monstros.Any(m => m.Forma == FormaDoMonstro.Ave));
            Assert.IsTrue(monstros.Any(m => m.Forma == FormaDoMonstro.Elemental));
            foreach (var forma in new[] { FormaDoMonstro.Ave, FormaDoMonstro.Elemental })
            {
                var frente = DesenhosDeMonstro.Criar(forma, DirecaoDoSprite.Frente, PoseDoSprite.Parado, 0);
                Assert.IsTrue(frente.Pixels.Contains(Tons.Olho), forma.ToString());
                CollectionAssert.AreNotEqual(frente.Pixels, DesenhosDeMonstro.Criar(forma, DirecaoDoSprite.Frente, PoseDoSprite.Golpe, 1).Pixels, forma.ToString());
            }
        }
    }
}
