using System;
using System.Threading.Tasks;

namespace ALotOfDamage.Core
{
    // Conversa com o servidor do xadrez, guarda a última mesa vista e acerta a essência das apostas no progresso
    public class XadrezDoJogador
    {
        readonly IRepositorioDeProgresso repositorio;
        readonly IServicoDoXadrez servico;
        readonly IContaOnline conta;
        readonly IRelogio relogio;
        long diferencaDoServidorMs;

        public XadrezDoJogador(IRepositorioDeProgresso repositorio, IServicoDoXadrez servico, IContaOnline conta, IRelogio relogio)
        {
            this.repositorio = repositorio;
            this.servico = servico;
            this.conta = conta;
            this.relogio = relogio;
        }

        public string MesaId { get; private set; } = "";
        public MesaDeXadrez Mesa { get; private set; }
        public PartidaDeXadrez Partida { get; private set; }
        public int Versao { get; private set; }     // sobe a cada resposta que muda a mesa

        public long Essencia => repositorio.Carregar().Essencia;
        public string Eu => conta.JogadorId;
        public CorNoXadrez? MinhaCor => Mesa == null ? null : RegrasDaMesaDeXadrez.CorDe(Mesa, Eu);

        // Hora do servidor estimada pelo relógio do aparelho
        public long AgoraNoServidorMs => Ms(relogio.AgoraUtc) + diferencaDoServidorMs;

        static long Ms(DateTime t) => (long)(t - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;

        public long Restante(CorNoXadrez cor) => Mesa == null ? RegrasDaApostaDoXadrez.TempoInicialMs : RegrasDaMesaDeXadrez.Relogio(Mesa).Restante(cor, AgoraNoServidorMs);

        public async Task Pedir(AcaoDoXadrez acao, string mesa, string texto = "", long aposta = 0)
        {
            var v = await servico.Pedir(new PedidoDoXadrez { Acao = acao, Mesa = mesa ?? "", Texto = texto ?? "", Aposta = aposta });
            if (v == null) throw new FalhaOnline("Sem resposta do servidor.");
            if (v.AgoraMs > 0) diferencaDoServidorMs = v.AgoraMs - Ms(relogio.AgoraUtc);
            Acertar(v.SaldoDoXadrez);
            if (v.Mesa != null)
            {
                bool mudou = MesaId != mesa || Mesa == null || Mesa.Lances.Count != v.Mesa.Lances.Count || Mesa.Fim != v.Mesa.Fim
                    || Mesa.Brancas != v.Mesa.Brancas || Mesa.Pretas != v.Mesa.Pretas || Mesa.EmpateOferecidoPor != v.Mesa.EmpateOferecidoPor;
                MesaId = mesa;
                Mesa = v.Mesa;
                if (mudou)
                {
                    Partida = RegrasDaMesaDeXadrez.Partida(Mesa);
                    Versao++;
                }
            }
            if (!string.IsNullOrEmpty(v.Erro)) throw new FalhaOnline(v.Erro);
        }

        void Acertar(long saldo)
        {
            var p = repositorio.Carregar();
            if (p.SaldoDoXadrez == saldo) return;
            p.AcertarXadrez(saldo);
            repositorio.Salvar(p);
        }

        public void Esquecer()
        {
            MesaId = "";
            Mesa = null;
            Partida = null;
            Versao++;
        }
    }
}
