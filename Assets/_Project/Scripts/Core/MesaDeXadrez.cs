using System;
using System.Collections.Generic;

namespace ALotOfDamage.Core
{
    // Estado de uma mesa de xadrez da taverna, como o servidor guarda. Os tempos são milissegundos UTC.
    [Serializable]
    public class MesaDeXadrez
    {
        public string Brancas = "", Pretas = "";
        public string NomeDasBrancas = "", NomeDasPretas = "";
        public long Aposta;
        public long InicioMs;                        // 0 enquanto falta alguém sentar
        public List<string> Lances = new List<string>();
        public List<long> Tempos = new List<long>();  // quando cada lance foi aceito
        public string EmpateOferecidoPor = "";
        public FimDoXadrez Fim;
        public string Vencedor = "";
        public long FimMs;

        public bool Comecou => InicioMs > 0;
        public bool Terminou => Fim != FimDoXadrez.EmAndamento;
        public bool Livre => Brancas == "" && Pretas == "";
    }

    public enum AcaoDoXadrez { Ver, Sentar, Levantar, Jogar, Desistir, OferecerEmpate, AceitarEmpate, RecusarEmpate }

    // Quanto de essência um jogador ganha (+) ou perde (−) com o que aconteceu na mesa
    public struct AcertoDeEssencia
    {
        public string JogadorId;
        public long Valor;
    }

    public class ResultadoNaMesa
    {
        public string Erro;
        public List<AcertoDeEssencia> Acertos = new List<AcertoDeEssencia>();
        public bool Mudou;
    }

    public static class RegrasDaMesaDeXadrez
    {
        // Mesa encerrada fica à vista um tempo e depois volta a ficar livre
        public const long MostrarFimMs = 60 * 1000;

        public static PartidaDeXadrez Partida(MesaDeXadrez m)
        {
            var p = new PartidaDeXadrez();
            foreach (var l in m.Lances) p.Jogar(l);
            return p;
        }

        public static RelogioDeXadrez Relogio(MesaDeXadrez m)
        {
            var r = new RelogioDeXadrez(RegrasDaApostaDoXadrez.TempoInicialMs, RegrasDaApostaDoXadrez.IncrementoMs);
            if (!m.Comecou) return r;
            r.Iniciar(m.InicioMs);
            foreach (long t in m.Tempos) r.Jogou(t);
            if (m.Terminou) r.Parar(m.FimMs);
            return r;
        }

        public static CorNoXadrez? CorDe(MesaDeXadrez m, string jogador) =>
            string.IsNullOrEmpty(jogador) ? (CorNoXadrez?)null : jogador == m.Brancas ? CorNoXadrez.Brancas : jogador == m.Pretas ? CorNoXadrez.Pretas : (CorNoXadrez?)null;

        // essenciaDisponivel: quanto o jogador tem agora (o servidor calcula do save e do saldo)
        public static ResultadoNaMesa Executar(MesaDeXadrez m, AcaoDoXadrez acao, string jogador, string nome, string texto, long aposta,
            long essenciaDisponivel, long agoraMs)
        {
            var r = new ResultadoNaMesa();
            if (string.IsNullOrEmpty(jogador)) { r.Erro = "Jogador inválido."; return r; }
            Liberar(m, agoraMs);
            ConferirTempo(m, agoraMs, r);
            var cor = CorDe(m, jogador);

            switch (acao)
            {
                case AcaoDoXadrez.Ver: break;
                case AcaoDoXadrez.Sentar:
                    if (cor != null) break;
                    if (m.Comecou) { r.Erro = "A mesa está ocupada."; break; }
                    if (m.Brancas == "")
                    {
                        if (!RegrasDaApostaDoXadrez.Valida(aposta, essenciaDisponivel, essenciaDisponivel)) { r.Erro = "Essência insuficiente para essa aposta."; break; }
                        m.Brancas = jogador; m.NomeDasBrancas = nome ?? ""; m.Aposta = aposta;
                    }
                    else
                    {
                        if (essenciaDisponivel < m.Aposta) { r.Erro = "Essência insuficiente para a aposta da mesa."; break; }
                        m.Pretas = jogador; m.NomeDasPretas = nome ?? "";
                        m.InicioMs = agoraMs;
                        if (m.Aposta > 0)
                        {
                            r.Acertos.Add(new AcertoDeEssencia { JogadorId = m.Brancas, Valor = -m.Aposta });
                            r.Acertos.Add(new AcertoDeEssencia { JogadorId = m.Pretas, Valor = -m.Aposta });
                        }
                    }
                    r.Mudou = true;
                    break;
                case AcaoDoXadrez.Levantar:
                    if (cor == null) break;
                    if (m.Comecou && !m.Terminou) { r.Erro = "Para sair no meio da partida, desista."; break; }
                    if (!m.Comecou) { Esvaziar(m); r.Mudou = true; }
                    break;
                case AcaoDoXadrez.Jogar:
                {
                    if (cor == null || !m.Comecou || m.Terminou) { r.Erro = "Não há partida sua aqui."; break; }
                    var p = Partida(m);
                    if (p.Vez != cor) { r.Erro = "Não é a sua vez."; break; }
                    if (!p.Jogar(texto)) { r.Erro = "Lance inválido."; break; }
                    m.Lances.Add(texto);
                    m.Tempos.Add(agoraMs);
                    m.EmpateOferecidoPor = "";
                    if (p.Terminou) Encerrar(m, p.Fim, p.Vencedor, agoraMs, r);
                    r.Mudou = true;
                    break;
                }
                case AcaoDoXadrez.Desistir:
                    if (cor == null || !m.Comecou || m.Terminou) break;
                    Encerrar(m, FimDoXadrez.Desistencia, cor.Value.Outra(), agoraMs, r);
                    r.Mudou = true;
                    break;
                case AcaoDoXadrez.OferecerEmpate:
                    if (cor == null || !m.Comecou || m.Terminou) break;
                    m.EmpateOferecidoPor = jogador;
                    r.Mudou = true;
                    break;
                case AcaoDoXadrez.AceitarEmpate:
                    if (cor == null || m.Terminou || m.EmpateOferecidoPor == "" || m.EmpateOferecidoPor == jogador) break;
                    Encerrar(m, FimDoXadrez.Acordo, null, agoraMs, r);
                    r.Mudou = true;
                    break;
                case AcaoDoXadrez.RecusarEmpate:
                    if (cor == null || m.EmpateOferecidoPor == "" || m.EmpateOferecidoPor == jogador) break;
                    m.EmpateOferecidoPor = "";
                    r.Mudou = true;
                    break;
            }
            return r;
        }

        // O relógio de quem está na vez pode acabar sem lance nenhum: qualquer pedido confere
        static void ConferirTempo(MesaDeXadrez m, long agoraMs, ResultadoNaMesa r)
        {
            if (!m.Comecou || m.Terminou) return;
            var relogio = Relogio(m);
            if (!relogio.Esgotou(agoraMs)) return;
            var p = Partida(m);
            p.TempoEsgotado(relogio.Correndo);
            Encerrar(m, p.Fim, p.Vencedor, agoraMs, r);
            r.Mudou = true;
        }

        static void Encerrar(MesaDeXadrez m, FimDoXadrez fim, CorNoXadrez? vencedor, long agoraMs, ResultadoNaMesa r)
        {
            m.Fim = fim;
            m.FimMs = agoraMs;
            m.Vencedor = vencedor == null ? "" : vencedor == CorNoXadrez.Brancas ? m.Brancas : m.Pretas;
            m.EmpateOferecidoPor = "";
            var (brancas, pretas) = RegrasDaApostaDoXadrez.Pagamento(vencedor, m.Aposta);
            if (brancas > 0) r.Acertos.Add(new AcertoDeEssencia { JogadorId = m.Brancas, Valor = brancas });
            if (pretas > 0) r.Acertos.Add(new AcertoDeEssencia { JogadorId = m.Pretas, Valor = pretas });
        }

        static void Liberar(MesaDeXadrez m, long agoraMs)
        {
            if (m.Terminou && agoraMs - m.FimMs >= MostrarFimMs) Esvaziar(m);
        }

        static void Esvaziar(MesaDeXadrez m)
        {
            m.Brancas = m.Pretas = m.NomeDasBrancas = m.NomeDasPretas = m.EmpateOferecidoPor = m.Vencedor = "";
            m.Aposta = m.InicioMs = m.FimMs = 0;
            m.Lances.Clear();
            m.Tempos.Clear();
            m.Fim = FimDoXadrez.EmAndamento;
        }

        public static string TextoDoFim(FimDoXadrez f)
        {
            switch (f)
            {
                case FimDoXadrez.XequeMate: return "Xeque-mate";
                case FimDoXadrez.Afogamento: return "Empate por afogamento";
                case FimDoXadrez.Cinquenta: return "Empate pela regra dos 50 lances";
                case FimDoXadrez.Repeticao: return "Empate por repetição";
                case FimDoXadrez.MaterialInsuficiente: return "Empate por material insuficiente";
                case FimDoXadrez.Desistencia: return "Vitória por desistência";
                case FimDoXadrez.Acordo: return "Empate combinado";
                case FimDoXadrez.Tempo: return "Vitória no tempo";
                case FimDoXadrez.EmpateNoTempo: return "Empate: tempo esgotado sem material para mate";
                default: return "";
            }
        }
    }
}

namespace ALotOfDamage.Core
{
    [Serializable]
    public class PedidoDoXadrez
    {
        public AcaoDoXadrez Acao;
        public string Mesa = "";
        public string Texto = "";
        public long Aposta;
    }

    [Serializable]
    public class VistaDoXadrez
    {
        public string Erro;
        public MesaDeXadrez Mesa;
        public long SaldoDoXadrez;   // total do jogador no servidor; o Progresso aplica a diferença
        public long AgoraMs;         // hora do servidor, para o relógio na tela
    }

    [Serializable]
    public class SaldoDoXadrez
    {
        public long Valor;
    }

    public static class IdsDasMesas
    {
        // sala da taverna + número da mesa; só letras, números e hífen
        public static bool Valido(string id)
        {
            if (string.IsNullOrEmpty(id) || id.Length > 48) return false;
            foreach (char c in id) if (!(c < 128 && (char.IsLetterOrDigit(c) || c == '-'))) return false;
            return true;
        }
    }
}
