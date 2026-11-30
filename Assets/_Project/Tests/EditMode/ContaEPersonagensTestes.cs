using System.Linq;
using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class ContaEPersonagensTestes
    {
        static AparenciaEscolhida Visual() => new AparenciaEscolhida { Penteado = Penteado.Longo, Pele = 1, Cabelo = 2, Roupa = 3, Tunica = false };

        // ---------- personagens ----------

        [Test]
        public void Cria_ate_seis_personagens_e_o_primeiro_fica_ativo()
        {
            var conta = new DadosDaConta();
            for (int i = 0; i < RegrasDaConta.MaximoDePersonagens; i++)
                Assert.IsNull(RegrasDaConta.Criar(conta, $"Heroi{i}", "guerreiro", Visual()), $"personagem {i}");
            Assert.AreEqual(6, conta.Personagens.Count);
            Assert.AreEqual(conta.Personagens[0].Id, conta.AtivoId);
            Assert.IsNotNull(RegrasDaConta.Criar(conta, "Setimo", "guerreiro", Visual()), "o 7º é recusado");
        }

        [Test]
        public void Nome_precisa_ser_valido_e_unico_na_conta()
        {
            var conta = new DadosDaConta();
            Assert.IsNotNull(RegrasDaConta.Criar(conta, "", "guerreiro", Visual()));
            Assert.IsNotNull(RegrasDaConta.Criar(conta, "  ", "guerreiro", Visual()));
            Assert.IsNotNull(RegrasDaConta.Criar(conta, new string('a', RegrasDaConta.TamanhoMaximoDoNome + 1), "guerreiro", Visual()));
            Assert.IsNull(RegrasDaConta.Criar(conta, "Aria", "mago", Visual()));
            Assert.IsNotNull(RegrasDaConta.Criar(conta, "aria", "mago", Visual()), "o mesmo nome com outra caixa também é repetido");
        }

        [Test]
        public void A_classe_fica_no_personagem_e_nao_muda()
        {
            var conta = new DadosDaConta();
            RegrasDaConta.Criar(conta, "Lia", "lanceiro", Visual());
            var p = RegrasDaConta.ProgressoDoAtivo(conta);
            Assert.AreEqual("lanceiro", p.ClasseId);
            Assert.AreEqual(TipoDeArma.Lanca, RegrasDaConta.Aparencia(conta.Personagens[0]).Arma);
        }

        [Test]
        public void Classe_desconhecida_e_recusada()
        {
            var conta = new DadosDaConta();
            Assert.IsNotNull(RegrasDaConta.Criar(conta, "Lia", "pirata", Visual()));
        }

        [Test]
        public void Visual_escolhido_vira_a_aparencia_do_sprite()
        {
            var conta = new DadosDaConta();
            RegrasDaConta.Criar(conta, "Lia", "mago", new AparenciaEscolhida { Penteado = Penteado.Capuz, Pele = 2, Cabelo = 0, Roupa = 4, Tunica = true });
            var a = RegrasDaConta.Aparencia(conta.Personagens[0]);
            Assert.AreEqual(Penteado.Capuz, a.Penteado);
            Assert.IsTrue(a.Tunica);
            Assert.AreEqual(RegrasDaConta.CoresDePele[2], a.Pele);
            Assert.AreEqual(RegrasDaConta.CoresDeRoupa[4], a.Roupa);
            Assert.AreEqual(TipoDeArma.Cajado, a.Arma);
            Assert.AreEqual("Lia", a.Id);
        }

        [Test]
        public void Indice_de_cor_fora_da_lista_usa_a_primeira()
        {
            var a = RegrasDaConta.Aparencia(new FichaDoPersonagem { Nome = "X", ClasseId = "guerreiro", Aparencia = new AparenciaEscolhida { Pele = 99, Cabelo = -3 } });
            Assert.AreEqual(RegrasDaConta.CoresDePele[0], a.Pele);
            Assert.AreEqual(RegrasDaConta.CoresDeCabelo[0], a.Cabelo);
        }

        [Test]
        public void Aparencia_vai_e_volta_em_texto_para_a_rede()
        {
            var e = new AparenciaEscolhida { Penteado = Penteado.Chapeu, Pele = 3, Cabelo = 5, Roupa = 1, Tunica = true };
            string texto = RegrasDaConta.ParaTexto("arqueira", e);
            Assert.LessOrEqual(texto.Length, 30);
            var (classe, volta) = RegrasDaConta.DeTexto(texto);
            Assert.AreEqual("arqueira", classe);
            Assert.AreEqual(e.Penteado, volta.Penteado);
            Assert.AreEqual(e.Pele, volta.Pele);
            Assert.AreEqual(e.Cabelo, volta.Cabelo);
            Assert.AreEqual(e.Roupa, volta.Roupa);
            Assert.AreEqual(e.Tunica, volta.Tunica);
            Assert.AreEqual(Progresso.ClassePadrao, RegrasDaConta.DeTexto("lixo").classe);
        }

        [Test]
        public void Excluir_tira_o_personagem_e_ativa_outro()
        {
            var conta = new DadosDaConta();
            RegrasDaConta.Criar(conta, "A", "guerreiro", Visual());
            RegrasDaConta.Criar(conta, "B", "mago", Visual());
            string a = conta.Personagens[0].Id;
            Assert.IsTrue(RegrasDaConta.Excluir(conta, a));
            Assert.AreEqual(1, conta.Personagens.Count);
            Assert.AreEqual(conta.Personagens[0].Id, conta.AtivoId);
            Assert.IsFalse(RegrasDaConta.Excluir(conta, "nao-existe"));
        }

        [Test]
        public void Ids_nao_se_repetem_depois_de_excluir()
        {
            var conta = new DadosDaConta();
            RegrasDaConta.Criar(conta, "A", "guerreiro", Visual());
            RegrasDaConta.Criar(conta, "B", "guerreiro", Visual());
            RegrasDaConta.Excluir(conta, conta.Personagens[0].Id);
            RegrasDaConta.Criar(conta, "C", "guerreiro", Visual());
            CollectionAssert.AllItemsAreUnique(conta.Personagens.Select(f => f.Id));
        }

        // ---------- o que é da conta e o que é do personagem ----------

        [Test]
        public void Cristais_e_followers_sao_da_conta_e_o_resto_do_personagem()
        {
            var conta = new DadosDaConta();
            RegrasDaConta.Criar(conta, "A", "guerreiro", Visual());
            RegrasDaConta.Criar(conta, "B", "mago", Visual());

            var a = RegrasDaConta.ProgressoDoAtivo(conta);
            a.ReceberCristais(300);
            a.ReceberOuro(5000);
            RegrasDaConta.Guardar(conta, a);

            Assert.IsTrue(RegrasDaConta.Escolher(conta, conta.Personagens[1].Id));
            var b = RegrasDaConta.ProgressoDoAtivo(conta);
            Assert.AreEqual(300, b.Cristais, "cristais são da conta");
            Assert.AreEqual(0, b.Ouro, "ouro é do personagem");
            Assert.AreEqual("mago", b.ClasseId);

            b.ReceberCristais(50);
            RegrasDaConta.Guardar(conta, b);
            RegrasDaConta.Escolher(conta, conta.Personagens[0].Id);
            var a2 = RegrasDaConta.ProgressoDoAtivo(conta);
            Assert.AreEqual(350, a2.Cristais);
            Assert.AreEqual(5000, a2.Ouro);
        }

        [Test]
        public void Escolher_personagem_que_nao_existe_nao_muda_o_ativo()
        {
            var conta = new DadosDaConta();
            RegrasDaConta.Criar(conta, "A", "guerreiro", Visual());
            string ativo = conta.AtivoId;
            Assert.IsFalse(RegrasDaConta.Escolher(conta, "x"));
            Assert.AreEqual(ativo, conta.AtivoId);
        }

        // ---------- save antigo ----------

        [Test]
        public void Save_antigo_vira_o_primeiro_personagem_e_leva_os_cristais_para_a_conta()
        {
            var antigo = new Progresso();
            antigo.ReceberCristais(120);
            antigo.ReceberOuro(999);
            antigo.TrocarHeroi("Mago");
            var conta = RegrasDaConta.DeSaveAntigo(antigo.Exportar());
            Assert.AreEqual(1, conta.Personagens.Count);
            Assert.AreEqual(Progresso.ClassePadrao, conta.Personagens[0].ClasseId);
            Assert.AreEqual(120, conta.Cristais);
            var p = RegrasDaConta.ProgressoDoAtivo(conta);
            Assert.AreEqual(999, p.Ouro);
            Assert.AreEqual(120, p.Cristais);
            Assert.AreEqual(Penteado.Chapeu, conta.Personagens[0].Aparencia.Penteado, "mantém o visual do herói que estava escolhido");
        }

        [Test]
        public void Conta_sem_personagem_nao_tem_progresso_ativo()
        {
            Assert.IsNull(RegrasDaConta.ProgressoDoAtivo(new DadosDaConta()));
            Assert.IsTrue(RegrasDaNuvem.Vazio(new DadosDaConta()));
        }
    }
}
