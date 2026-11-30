using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class ContaEmUsoTestes
    {
        class Armazem : IArmazemDaConta
        {
            public DadosDaConta Gravada;
            public int Gravacoes;
            public DadosDaConta Ler() => Gravada;
            public void Gravar(DadosDaConta c) { Gravada = c; Gravacoes++; }
        }

        static AparenciaEscolhida Visual() => new AparenciaEscolhida();

        [Test]
        public void Sem_personagem_cria_um_heroi_padrao_para_o_jogo_rodar()
        {
            var a = new Armazem();
            var conta = new ContaEmUso(a);
            var p = conta.Carregar();
            Assert.IsNotNull(p);
            Assert.AreEqual(1, conta.Conta.Personagens.Count);
            Assert.AreEqual(Progresso.ClassePadrao, p.ClasseId);
        }

        [Test]
        public void Salvar_grava_a_conta_inteira()
        {
            var a = new Armazem();
            var conta = new ContaEmUso(a);
            var p = conta.Carregar();
            p.ReceberOuro(10);
            conta.Salvar(p);
            Assert.AreEqual(1, a.Gravacoes);
            Assert.AreEqual(10, new ContaEmUso(a).Carregar().Ouro, 1e-9);
        }

        [Test]
        public void Trocar_de_personagem_carrega_o_progresso_dele()
        {
            var a = new Armazem();
            var conta = new ContaEmUso(a);
            RegrasDaConta.Criar(conta.Conta, "A", "guerreiro", Visual());
            RegrasDaConta.Criar(conta.Conta, "B", "mago", Visual());
            var pa = conta.Carregar();
            pa.ReceberOuro(77);
            conta.Salvar(pa);
            RegrasDaConta.Escolher(conta.Conta, conta.Conta.Personagens[1].Id);
            conta.SalvarConta();
            Assert.AreEqual("mago", conta.Carregar().ClasseId);
            Assert.AreEqual(0, conta.Carregar().Ouro, 1e-9);
        }

        [Test]
        public void Conta_baixada_da_nuvem_substitui_a_local()
        {
            var a = new Armazem();
            var conta = new ContaEmUso(a);
            conta.Carregar();
            var nova = new DadosDaConta();
            RegrasDaConta.Criar(nova, "Da Nuvem", "ladino", Visual());
            nova.Cristais = 500;
            conta.TrocarConta(nova);
            Assert.AreEqual("ladino", conta.Carregar().ClasseId);
            Assert.AreEqual(500, conta.Carregar().Cristais);
            Assert.AreSame(nova, a.Gravada);
        }
    }
}
