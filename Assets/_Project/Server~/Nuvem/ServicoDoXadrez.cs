using System;
using System.Threading.Tasks;
using ALotOfDamage.Core;

namespace ALotOfDamage.Nuvem
{
    // Mesas de xadrez da taverna: o servidor confere cada lance com as regras do Core, segura a aposta e paga o vencedor
    public class ServicoDoXadrez
    {
        const int Tentativas = 4;
        const string ChaveDaMesa = "mesa", ChaveDoSaldo = "saldo";

        readonly IArmazem armazem;
        readonly string eu, meuNome;
        readonly long agoraMs;

        public ServicoDoXadrez(IArmazem armazem, string eu, string meuNome, DateTime agora)
        {
            this.armazem = armazem;
            this.eu = eu;
            this.meuNome = RegrasDaGuilda.NomeLimpo(meuNome);
            agoraMs = (long)(agora - DateTime.UnixEpoch).TotalMilliseconds;
        }

        static string DonoDaMesa(string id) => "xadrez-mesa-" + id;
        static string DonoDoSaldo(string jogador) => "xadrez-" + jogador;

        public async Task<VistaDoXadrez> Executar(PedidoDoXadrez pedido)
        {
            if (pedido == null || !IdsDasMesas.Valido(pedido.Mesa)) return new VistaDoXadrez { Erro = "Mesa inválida.", AgoraMs = agoraMs };
            long essencia = pedido.Acao == AcaoDoXadrez.Sentar ? await EssenciaDisponivel() : 0;

            for (int i = 0; i < Tentativas; i++)
            {
                var (texto, trava) = await armazem.Ler(DonoDaMesa(pedido.Mesa), ChaveDaMesa);
                var mesa = (string.IsNullOrEmpty(texto) ? null : Recepcao.Ler<MesaDeXadrez>(texto)) ?? new MesaDeXadrez();
                var r = RegrasDaMesaDeXadrez.Executar(mesa, pedido.Acao, eu, meuNome, pedido.Texto, pedido.Aposta, essencia, agoraMs);
                if (r.Erro != null) return new VistaDoXadrez { Erro = r.Erro, Mesa = mesa, SaldoDoXadrez = await Saldo(eu), AgoraMs = agoraMs };
                if (r.Mudou && !await armazem.Gravar(DonoDaMesa(pedido.Mesa), ChaveDaMesa, Recepcao.Escrever(mesa), trava)) continue;
                foreach (var a in r.Acertos) await Somar(a.JogadorId, a.Valor);
                return new VistaDoXadrez { Mesa = mesa, SaldoDoXadrez = await Saldo(eu), AgoraMs = agoraMs };
            }
            return new VistaDoXadrez { Erro = "A mesa está movimentada, tente de novo.", AgoraMs = agoraMs };
        }

        // Essência do último save na nuvem, corrigida pelo que o xadrez mudou depois dele
        async Task<long> EssenciaDisponivel()
        {
            var (texto, _) = await armazem.Ler("", ModuloDaNuvem.Chave);
            var save = Recepcao.Ler<SaveNaNuvem>(texto);
            var dados = save == null ? null : Recepcao.ProgressoAtivo(save.Progresso);
            if (dados == null) return 0;
            return Math.Max(0, dados.Essencia + (await Saldo(eu) - dados.SaldoDoXadrez));
        }

        async Task<long> Saldo(string jogador)
        {
            var (texto, _) = await armazem.Ler(DonoDoSaldo(jogador), ChaveDoSaldo);
            return string.IsNullOrEmpty(texto) ? 0 : (Recepcao.Ler<SaldoDoXadrez>(texto)?.Valor ?? 0);
        }

        async Task Somar(string jogador, long valor)
        {
            for (int i = 0; i < Tentativas; i++)
            {
                var (texto, trava) = await armazem.Ler(DonoDoSaldo(jogador), ChaveDoSaldo);
                var s = (string.IsNullOrEmpty(texto) ? null : Recepcao.Ler<SaldoDoXadrez>(texto)) ?? new SaldoDoXadrez();
                s.Valor += valor;
                if (await armazem.Gravar(DonoDoSaldo(jogador), ChaveDoSaldo, Recepcao.Escrever(s), trava)) return;
            }
            throw new InvalidOperationException("não foi possível gravar o saldo do xadrez");
        }
    }
}
