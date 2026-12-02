using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ALotOfDamage.Core;
using ALotOfDamage.Nuvem;
using NUnit.Framework;

namespace ALotOfDamage.Testes
{
    public class XadrezNaNuvemTestes
    {
        class Armazem : IArmazem
        {
            readonly Dictionary<string, string> d;
            readonly string eu;
            public Armazem(Dictionary<string, string> d, string eu) { this.d = d; this.eu = eu; }
            string K(string dono, string chave) => (dono == "" ? Armazens.DoJogador(eu) : dono) + "/" + chave;
            public Task<(string texto, string trava)> Ler(string dono, string chave) => Task.FromResult(d.TryGetValue(K(dono, chave), out var t) ? (t, "1") : ((string)null, (string)null));
            public Task<Dictionary<string, string>> LerVarios(string dono, List<string> chaves) => throw new NotSupportedException();
            public Task<bool> Gravar(string dono, string chave, string texto, string trava) { d[K(dono, chave)] = texto; return Task.FromResult(true); }
            public Task Apagar(string dono, string chave) { d.Remove(K(dono, chave)); return Task.CompletedTask; }
        }

        readonly Dictionary<string, string> dados = new Dictionary<string, string>();
        DateTime agora = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

        [SetUp] public void Limpar() => dados.Clear();

        void ComEssencia(string jogador, long essencia)
        {
            var conta = new DadosDaConta { Essencia = essencia, AtivoId = "p1" };
            conta.Personagens.Add(new FichaDoPersonagem { Id = "p1", Nome = jogador, ClasseId = Progresso.ClassePadrao });
            dados[Armazens.DoJogador(jogador) + "/" + ModuloDaNuvem.Chave] = Recepcao.Escrever(new SaveNaNuvem { Progresso = Recepcao.Escrever(conta) });
        }

        Task<VistaDoXadrez> Fazer(string quem, AcaoDoXadrez acao, string texto = "", long aposta = 0)
        {
            agora = agora.AddSeconds(1);
            return new ServicoDoXadrez(new Armazem(dados, quem), quem, quem, agora)
                .Executar(new PedidoDoXadrez { Acao = acao, Mesa = "sala1-1", Texto = texto, Aposta = aposta });
        }

        [Test]
        public async Task Aposta_sai_dos_dois_e_o_vencedor_recebe_o_pote()
        {
            ComEssencia("ana", 50);
            ComEssencia("bia", 50);
            await Fazer("ana", AcaoDoXadrez.Sentar, aposta: 30);
            var v = await Fazer("bia", AcaoDoXadrez.Sentar);
            Assert.IsNull(v.Erro);
            Assert.AreEqual(-30, v.SaldoDoXadrez);
            Assert.IsNotNull((await Fazer("bia", AcaoDoXadrez.Jogar, "e7e5")).Erro);
            await Fazer("ana", AcaoDoXadrez.Desistir);
            Assert.AreEqual(30, (await Fazer("bia", AcaoDoXadrez.Ver)).SaldoDoXadrez);
            Assert.AreEqual(-30, (await Fazer("ana", AcaoDoXadrez.Ver)).SaldoDoXadrez);
        }

        [Test]
        public async Task Sem_essencia_no_save_nao_aposta()
        {
            ComEssencia("ana", 10);
            Assert.IsNotNull((await Fazer("ana", AcaoDoXadrez.Sentar, aposta: 30)).Erro);
        }
    }
}
