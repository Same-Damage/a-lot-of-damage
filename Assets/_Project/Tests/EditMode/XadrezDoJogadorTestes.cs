using System;
using System.Threading.Tasks;
using ALotOfDamage.Core;
using ALotOfDamage.Infrastructure;
using NUnit.Framework;

namespace ALotOfDamage.Testes
{
    public class XadrezDoJogadorTestes
    {
        class Servico : IServicoDoXadrez
        {
            public VistaDoXadrez Resposta;
            public PedidoDoXadrez Ultimo;
            public Task<VistaDoXadrez> Pedir(PedidoDoXadrez p) { Ultimo = p; return Task.FromResult(Resposta); }
        }

        class Conta : OnlineDesligado { }

        class Relogio : IRelogio { public DateTime AgoraUtc { get; set; } = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc); }

        [Test]
        public async Task Saldo_do_servidor_vira_essencia_e_a_mesa_fica_guardada()
        {
            var repo = new RepositorioDeProgressoEmMemoria();
            var p = repo.Carregar();
            p.ReceberEssencia(50);
            repo.Salvar(p);
            var mesa = new MesaDeXadrez { Brancas = "a", Pretas = "b", InicioMs = 1, Aposta = 20 };
            mesa.Lances.Add("e2e4");
            var s = new Servico { Resposta = new VistaDoXadrez { Mesa = mesa, SaldoDoXadrez = -20, AgoraMs = 1000 } };
            var x = new XadrezDoJogador(repo, s, new Conta(), new Relogio());
            await x.Pedir(AcaoDoXadrez.Sentar, "sala-1", aposta: 20);
            Assert.AreEqual(30, repo.Carregar().Essencia);
            Assert.AreEqual(20, s.Ultimo.Aposta);
            Assert.AreEqual(CorNoXadrez.Pretas, x.Partida.Vez);
            Assert.AreEqual(1, x.Versao);
        }

        [Test]
        public void Erro_do_servidor_vira_falha_online()
        {
            var s = new Servico { Resposta = new VistaDoXadrez { Erro = "Lance inválido." } };
            var x = new XadrezDoJogador(new RepositorioDeProgressoEmMemoria(), s, new Conta(), new Relogio());
            Assert.ThrowsAsync<FalhaOnline>(() => x.Pedir(AcaoDoXadrez.Jogar, "m", "e2e5"));
        }
    }
}
