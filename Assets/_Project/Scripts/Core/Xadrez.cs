using System;
using System.Collections.Generic;
using System.Text;

namespace ALotOfDamage.Core
{
    public enum PecaDeXadrez { Nada, Peao, Cavalo, Bispo, Torre, Dama, Rei }
    public enum CorNoXadrez { Brancas, Pretas }

    public enum FimDoXadrez
    {
        EmAndamento, XequeMate, Afogamento, Cinquenta, Repeticao, MaterialInsuficiente,
        Desistencia, Acordo, Tempo, EmpateNoTempo,
    }

    public static class CoresNoXadrez
    {
        public static CorNoXadrez Outra(this CorNoXadrez c) => c == CorNoXadrez.Brancas ? CorNoXadrez.Pretas : CorNoXadrez.Brancas;
    }

    // Casas 0..63: coluna (a..h) + 8 × linha (1..8); a1 = 0, h8 = 63
    public readonly struct LanceDeXadrez : IEquatable<LanceDeXadrez>
    {
        public readonly int De, Para;
        public readonly PecaDeXadrez Promocao;

        public LanceDeXadrez(int de, int para, PecaDeXadrez promocao = PecaDeXadrez.Nada)
        {
            De = de; Para = para; Promocao = promocao;
        }

        public static string Casa(int c) => $"{(char)('a' + c % 8)}{c / 8 + 1}";

        public static int Casa(string nome) =>
            nome == null || nome.Length != 2 || nome[0] < 'a' || nome[0] > 'h' || nome[1] < '1' || nome[1] > '8'
                ? -1 : nome[0] - 'a' + 8 * (nome[1] - '1');

        // Notação de máquina (e2e4, e7e8q), a que viaja pela rede e vai ao servidor
        public override string ToString() =>
            Casa(De) + Casa(Para) + (Promocao == PecaDeXadrez.Nada ? "" : LetraDaPromocao(Promocao).ToString());

        public static bool TentarLer(string texto, out LanceDeXadrez lance)
        {
            lance = default;
            if (texto == null || (texto.Length != 4 && texto.Length != 5)) return false;
            int de = Casa(texto.Substring(0, 2)), para = Casa(texto.Substring(2, 2));
            if (de < 0 || para < 0) return false;
            var promocao = PecaDeXadrez.Nada;
            if (texto.Length == 5)
            {
                switch (texto[4])
                {
                    case 'q': promocao = PecaDeXadrez.Dama; break;
                    case 'r': promocao = PecaDeXadrez.Torre; break;
                    case 'b': promocao = PecaDeXadrez.Bispo; break;
                    case 'n': promocao = PecaDeXadrez.Cavalo; break;
                    default: return false;
                }
            }
            lance = new LanceDeXadrez(de, para, promocao);
            return true;
        }

        static char LetraDaPromocao(PecaDeXadrez p) =>
            p == PecaDeXadrez.Torre ? 'r' : p == PecaDeXadrez.Bispo ? 'b' : p == PecaDeXadrez.Cavalo ? 'n' : 'q';

        public bool Equals(LanceDeXadrez o) => De == o.De && Para == o.Para && Promocao == o.Promocao;
        public override bool Equals(object o) => o is LanceDeXadrez l && Equals(l);
        public override int GetHashCode() => De | (Para << 6) | ((int)Promocao << 12);
    }

    // Partida de xadrez com as regras completas: roque, en passant, promoção, xeque-mate, afogamento,
    // 50 lances, repetição tripla e material insuficiente. Igual no cliente e no servidor.
    public sealed class PartidaDeXadrez
    {
        // >0 brancas, <0 pretas, valor = (int)PecaDeXadrez
        readonly int[] casas = new int[64];
        bool roqueCurtoBrancas = true, roqueLongoBrancas = true, roqueCurtoPretas = true, roqueLongoPretas = true;
        readonly List<string> notacao = new List<string>();
        readonly List<LanceDeXadrez> lances = new List<LanceDeXadrez>();
        readonly Dictionary<string, int> posicoes = new Dictionary<string, int>();

        public CorNoXadrez Vez { get; private set; } = CorNoXadrez.Brancas;
        public int CasaDoEnPassant { get; private set; } = -1;
        public int LancesSemCapturaNemPeao { get; private set; }
        public FimDoXadrez Fim { get; private set; } = FimDoXadrez.EmAndamento;
        public CorNoXadrez? Vencedor { get; private set; }
        public bool Terminou => Fim != FimDoXadrez.EmAndamento;
        public IReadOnlyList<string> Notacao => notacao;
        public IReadOnlyList<LanceDeXadrez> Lances => lances;
        public LanceDeXadrez? UltimoLance => lances.Count > 0 ? lances[lances.Count - 1] : (LanceDeXadrez?)null;

        public PartidaDeXadrez()
        {
            PecaDeXadrez[] fundo = { PecaDeXadrez.Torre, PecaDeXadrez.Cavalo, PecaDeXadrez.Bispo, PecaDeXadrez.Dama,
                PecaDeXadrez.Rei, PecaDeXadrez.Bispo, PecaDeXadrez.Cavalo, PecaDeXadrez.Torre };
            for (int c = 0; c < 8; c++)
            {
                casas[c] = (int)fundo[c];
                casas[8 + c] = (int)PecaDeXadrez.Peao;
                casas[48 + c] = -(int)PecaDeXadrez.Peao;
                casas[56 + c] = -(int)fundo[c];
            }
            ContarPosicao();
        }

        // Monta a partir de uma posição FEN (testes e problemas)
        public static PartidaDeXadrez DeFen(string fen)
        {
            var p = new PartidaDeXadrez();
            Array.Clear(p.casas, 0, 64);
            p.posicoes.Clear();
            var partes = fen.Split(' ');
            int linha = 7, coluna = 0;
            foreach (char ch in partes[0])
            {
                if (ch == '/') { linha--; coluna = 0; continue; }
                if (char.IsDigit(ch)) { coluna += ch - '0'; continue; }
                var peca = PecaDaLetra(char.ToLowerInvariant(ch));
                p.casas[linha * 8 + coluna] = char.IsUpper(ch) ? (int)peca : -(int)peca;
                coluna++;
            }
            p.Vez = partes.Length > 1 && partes[1] == "b" ? CorNoXadrez.Pretas : CorNoXadrez.Brancas;
            string roques = partes.Length > 2 ? partes[2] : "-";
            p.roqueCurtoBrancas = roques.Contains("K");
            p.roqueLongoBrancas = roques.Contains("Q");
            p.roqueCurtoPretas = roques.Contains("k");
            p.roqueLongoPretas = roques.Contains("q");
            p.CasaDoEnPassant = partes.Length > 3 ? LanceDeXadrez.Casa(partes[3]) : -1;
            p.LancesSemCapturaNemPeao = partes.Length > 4 && int.TryParse(partes[4], out int m) ? m : 0;
            p.ContarPosicao();
            p.ConferirFim();
            return p;
        }

        static PecaDeXadrez PecaDaLetra(char c) =>
            c == 'p' ? PecaDeXadrez.Peao : c == 'n' ? PecaDeXadrez.Cavalo : c == 'b' ? PecaDeXadrez.Bispo :
            c == 'r' ? PecaDeXadrez.Torre : c == 'q' ? PecaDeXadrez.Dama : PecaDeXadrez.Rei;

        public PecaDeXadrez Peca(int casa) => (PecaDeXadrez)Math.Abs(casas[casa]);
        public CorNoXadrez? Cor(int casa) => casas[casa] == 0 ? (CorNoXadrez?)null : casas[casa] > 0 ? CorNoXadrez.Brancas : CorNoXadrez.Pretas;

        public bool EmXeque => Atacada(Rei(Vez), Vez.Outra());

        public List<LanceDeXadrez> LancesValidos()
        {
            var lista = new List<LanceDeXadrez>();
            if (Terminou) return lista;
            for (int c = 0; c < 64; c++) if (Cor(c) == Vez) LancesDe(c, lista);
            return lista;
        }

        public List<LanceDeXadrez> LancesValidosDe(int casa)
        {
            var lista = new List<LanceDeXadrez>();
            if (!Terminou && casa >= 0 && casa < 64 && Cor(casa) == Vez) LancesDe(casa, lista);
            return lista;
        }

        public bool Valido(LanceDeXadrez lance) => LancesValidosDe(lance.De).Contains(lance);

        // Joga o lance se for válido; peão que chega ao fim sem promoção escolhida vira dama
        public bool Jogar(LanceDeXadrez lance)
        {
            if (lance.Promocao == PecaDeXadrez.Nada && Peca(lance.De) == PecaDeXadrez.Peao && (lance.Para / 8 == 0 || lance.Para / 8 == 7))
                lance = new LanceDeXadrez(lance.De, lance.Para, PecaDeXadrez.Dama);
            if (!Valido(lance)) return false;
            string san = Notar(lance);
            Aplicar(lance);
            lances.Add(lance);
            ContarPosicao();
            ConferirFim();
            if (Fim == FimDoXadrez.XequeMate) san += "#";
            else if (EmXeque) san += "+";
            notacao.Add(san);
            return true;
        }

        public bool Jogar(string lance) => LanceDeXadrez.TentarLer(lance, out var l) && Jogar(l);

        public void Desistir(CorNoXadrez quem) => Encerrar(FimDoXadrez.Desistencia, quem.Outra());
        public void AcordarEmpate() => Encerrar(FimDoXadrez.Acordo, null);

        // Tempo esgotado perde, a menos que o adversário não tenha material para dar mate
        public void TempoEsgotado(CorNoXadrez quem)
        {
            if (SemMaterialParaMate(quem.Outra())) Encerrar(FimDoXadrez.EmpateNoTempo, null);
            else Encerrar(FimDoXadrez.Tempo, quem.Outra());
        }

        void Encerrar(FimDoXadrez fim, CorNoXadrez? vencedor)
        {
            if (Terminou) return;
            Fim = fim;
            Vencedor = vencedor;
        }

        // ---- geração de lances ----

        static readonly int[] DirecoesDoCavalo = { 17, 15, 10, 6, -6, -10, -15, -17 };
        static readonly int[,] Raios = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 }, { 1, 1 }, { 1, -1 }, { -1, 1 }, { -1, -1 } };

        void LancesDe(int de, List<LanceDeXadrez> lista)
        {
            var possiveis = new List<LanceDeXadrez>();
            Pseudo(de, possiveis);
            var cor = Vez;
            foreach (var l in possiveis)
            {
                var copia = Copiar();
                copia.Aplicar(l);
                if (!copia.Atacada(copia.Rei(cor), cor.Outra())) lista.Add(l);
            }
        }

        void Pseudo(int de, List<LanceDeXadrez> lista)
        {
            var cor = Cor(de).Value;
            int col = de % 8, lin = de / 8;
            switch (Peca(de))
            {
                case PecaDeXadrez.Peao:
                {
                    int passo = cor == CorNoXadrez.Brancas ? 1 : -1, inicio = cor == CorNoXadrez.Brancas ? 1 : 6;
                    int frente = lin + passo;
                    if (frente < 0 || frente > 7) break;
                    if (casas[frente * 8 + col] == 0)
                    {
                        AdicionarDePeao(de, frente * 8 + col, lista);
                        if (lin == inicio && casas[(lin + 2 * passo) * 8 + col] == 0) lista.Add(new LanceDeXadrez(de, (lin + 2 * passo) * 8 + col));
                    }
                    for (int dc = -1; dc <= 1; dc += 2)
                    {
                        int c = col + dc;
                        if (c < 0 || c > 7) continue;
                        int alvo = frente * 8 + c;
                        if ((casas[alvo] != 0 && Cor(alvo) != cor) || alvo == CasaDoEnPassant) AdicionarDePeao(de, alvo, lista);
                    }
                    break;
                }
                case PecaDeXadrez.Cavalo:
                    foreach (int d in DirecoesDoCavalo)
                    {
                        int alvo = de + d;
                        if (alvo < 0 || alvo > 63 || Math.Abs(alvo % 8 - col) > 2) continue;
                        if (Cor(alvo) != cor) lista.Add(new LanceDeXadrez(de, alvo));
                    }
                    break;
                case PecaDeXadrez.Bispo: Deslizar(de, cor, 4, 8, lista); break;
                case PecaDeXadrez.Torre: Deslizar(de, cor, 0, 4, lista); break;
                case PecaDeXadrez.Dama: Deslizar(de, cor, 0, 8, lista); break;
                case PecaDeXadrez.Rei:
                    for (int i = 0; i < 8; i++)
                    {
                        int c = col + Raios[i, 0], l = lin + Raios[i, 1];
                        if (c < 0 || c > 7 || l < 0 || l > 7) continue;
                        if (Cor(l * 8 + c) != cor) lista.Add(new LanceDeXadrez(de, l * 8 + c));
                    }
                    Roques(de, cor, lista);
                    break;
            }
        }

        static void AdicionarDePeao(int de, int para, List<LanceDeXadrez> lista)
        {
            if (para / 8 == 0 || para / 8 == 7)
            {
                lista.Add(new LanceDeXadrez(de, para, PecaDeXadrez.Dama));
                lista.Add(new LanceDeXadrez(de, para, PecaDeXadrez.Torre));
                lista.Add(new LanceDeXadrez(de, para, PecaDeXadrez.Bispo));
                lista.Add(new LanceDeXadrez(de, para, PecaDeXadrez.Cavalo));
            }
            else lista.Add(new LanceDeXadrez(de, para));
        }

        void Deslizar(int de, CorNoXadrez cor, int primeiro, int ultimo, List<LanceDeXadrez> lista)
        {
            for (int i = primeiro; i < ultimo; i++)
            {
                int c = de % 8, l = de / 8;
                while (true)
                {
                    c += Raios[i, 0]; l += Raios[i, 1];
                    if (c < 0 || c > 7 || l < 0 || l > 7) break;
                    int alvo = l * 8 + c;
                    if (Cor(alvo) == cor) break;
                    lista.Add(new LanceDeXadrez(de, alvo));
                    if (casas[alvo] != 0) break;
                }
            }
        }

        void Roques(int de, CorNoXadrez cor, List<LanceDeXadrez> lista)
        {
            int base8 = cor == CorNoXadrez.Brancas ? 0 : 56;
            if (de != base8 + 4 || Atacada(de, cor.Outra())) return;
            bool curto = cor == CorNoXadrez.Brancas ? roqueCurtoBrancas : roqueCurtoPretas;
            bool longo = cor == CorNoXadrez.Brancas ? roqueLongoBrancas : roqueLongoPretas;
            if (curto && casas[base8 + 5] == 0 && casas[base8 + 6] == 0 && Peca(base8 + 7) == PecaDeXadrez.Torre && Cor(base8 + 7) == cor
                && !Atacada(base8 + 5, cor.Outra()))
                lista.Add(new LanceDeXadrez(de, base8 + 6));
            if (longo && casas[base8 + 3] == 0 && casas[base8 + 2] == 0 && casas[base8 + 1] == 0 && Peca(base8) == PecaDeXadrez.Torre && Cor(base8) == cor
                && !Atacada(base8 + 3, cor.Outra()))
                lista.Add(new LanceDeXadrez(de, base8 + 2));
        }

        int Rei(CorNoXadrez cor)
        {
            int alvo = cor == CorNoXadrez.Brancas ? (int)PecaDeXadrez.Rei : -(int)PecaDeXadrez.Rei;
            for (int c = 0; c < 64; c++) if (casas[c] == alvo) return c;
            return -1;
        }

        // A casa é atacada por alguma peça de "por"?
        bool Atacada(int casa, CorNoXadrez por)
        {
            if (casa < 0) return false;
            int s = por == CorNoXadrez.Brancas ? 1 : -1;
            int col = casa % 8, lin = casa / 8;
            int linhaDoPeao = lin - s;
            if (linhaDoPeao >= 0 && linhaDoPeao <= 7)
                for (int dc = -1; dc <= 1; dc += 2)
                {
                    int c = col + dc;
                    if (c >= 0 && c <= 7 && casas[linhaDoPeao * 8 + c] == s * (int)PecaDeXadrez.Peao) return true;
                }
            foreach (int d in DirecoesDoCavalo)
            {
                int o = casa + d;
                if (o >= 0 && o <= 63 && Math.Abs(o % 8 - col) <= 2 && casas[o] == s * (int)PecaDeXadrez.Cavalo) return true;
            }
            for (int i = 0; i < 8; i++)
            {
                int c = col, l = lin, passos = 0;
                while (true)
                {
                    c += Raios[i, 0]; l += Raios[i, 1]; passos++;
                    if (c < 0 || c > 7 || l < 0 || l > 7) break;
                    int v = casas[l * 8 + c];
                    if (v == 0) continue;
                    if (Math.Sign(v) != s) break;
                    var p = (PecaDeXadrez)Math.Abs(v);
                    bool reto = i < 4;
                    if (p == PecaDeXadrez.Dama || (reto && p == PecaDeXadrez.Torre) || (!reto && p == PecaDeXadrez.Bispo)
                        || (passos == 1 && p == PecaDeXadrez.Rei)) return true;
                    break;
                }
            }
            return false;
        }

        // ---- aplicar ----

        void Aplicar(LanceDeXadrez l)
        {
            int peca = casas[l.De];
            var tipo = (PecaDeXadrez)Math.Abs(peca);
            int s = Math.Sign(peca);
            bool captura = casas[l.Para] != 0;

            if (tipo == PecaDeXadrez.Peao && l.Para == CasaDoEnPassant)
            {
                casas[l.Para - 8 * s] = 0;
                captura = true;
            }
            if (tipo == PecaDeXadrez.Rei && Math.Abs(l.Para - l.De) == 2)
            {
                bool curto = l.Para > l.De;
                int torreDe = curto ? l.De + 3 : l.De - 4, torrePara = curto ? l.De + 1 : l.De - 1;
                casas[torrePara] = casas[torreDe];
                casas[torreDe] = 0;
            }

            casas[l.Para] = l.Promocao != PecaDeXadrez.Nada ? s * (int)l.Promocao : peca;
            casas[l.De] = 0;

            CasaDoEnPassant = tipo == PecaDeXadrez.Peao && Math.Abs(l.Para - l.De) == 16 ? (l.De + l.Para) / 2 : -1;
            LancesSemCapturaNemPeao = tipo == PecaDeXadrez.Peao || captura ? 0 : LancesSemCapturaNemPeao + 1;

            if (l.De == 4 || l.Para == 4) roqueCurtoBrancas = roqueLongoBrancas = false;
            if (l.De == 60 || l.Para == 60) roqueCurtoPretas = roqueLongoPretas = false;
            if (l.De == 0 || l.Para == 0) roqueLongoBrancas = false;
            if (l.De == 7 || l.Para == 7) roqueCurtoBrancas = false;
            if (l.De == 56 || l.Para == 56) roqueLongoPretas = false;
            if (l.De == 63 || l.Para == 63) roqueCurtoPretas = false;

            Vez = Vez.Outra();
        }

        PartidaDeXadrez Copiar() => new PartidaDeXadrez(this);

        // cópia leve só do tabuleiro e dos direitos, para testar xeque
        PartidaDeXadrez(PartidaDeXadrez o)
        {
            Array.Copy(o.casas, casas, 64);
            roqueCurtoBrancas = o.roqueCurtoBrancas; roqueLongoBrancas = o.roqueLongoBrancas;
            roqueCurtoPretas = o.roqueCurtoPretas; roqueLongoPretas = o.roqueLongoPretas;
            Vez = o.Vez;
            CasaDoEnPassant = o.CasaDoEnPassant;
        }

        // ---- fim ----

        void ConferirFim()
        {
            if (Terminou) return;
            bool temLance = false;
            for (int c = 0; c < 64 && !temLance; c++)
            {
                if (Cor(c) != Vez) continue;
                var l = new List<LanceDeXadrez>();
                LancesDe(c, l);
                temLance = l.Count > 0;
            }
            if (!temLance)
            {
                if (EmXeque) Encerrar(FimDoXadrez.XequeMate, Vez.Outra());
                else Encerrar(FimDoXadrez.Afogamento, null);
            }
            else if (SemMaterialParaMate(CorNoXadrez.Brancas) && SemMaterialParaMate(CorNoXadrez.Pretas)) Encerrar(FimDoXadrez.MaterialInsuficiente, null);
            else if (LancesSemCapturaNemPeao >= 100) Encerrar(FimDoXadrez.Cinquenta, null);
            else if (posicoes.TryGetValue(Chave(), out int vezes) && vezes >= 3) Encerrar(FimDoXadrez.Repeticao, null);
        }

        // Só rei, rei e um cavalo ou rei e bispos todos da mesma cor de casa
        public bool SemMaterialParaMate(CorNoXadrez cor)
        {
            int s = cor == CorNoXadrez.Brancas ? 1 : -1, cavalos = 0, bisposClaros = 0, bisposEscuros = 0;
            for (int c = 0; c < 64; c++)
            {
                if (Math.Sign(casas[c]) != s) continue;
                switch ((PecaDeXadrez)Math.Abs(casas[c]))
                {
                    case PecaDeXadrez.Rei: break;
                    case PecaDeXadrez.Cavalo: cavalos++; break;
                    case PecaDeXadrez.Bispo: if ((c % 8 + c / 8) % 2 == 0) bisposEscuros++; else bisposClaros++; break;
                    default: return false;
                }
            }
            int bispos = bisposClaros + bisposEscuros;
            return (cavalos == 0 && (bisposClaros == 0 || bisposEscuros == 0)) || (cavalos == 1 && bispos == 0);
        }

        void ContarPosicao()
        {
            string k = Chave();
            posicoes[k] = posicoes.TryGetValue(k, out int v) ? v + 1 : 1;
        }

        string Chave()
        {
            var sb = new StringBuilder(80);
            for (int c = 0; c < 64; c++) sb.Append((char)('g' + casas[c]));
            sb.Append(Vez == CorNoXadrez.Brancas ? 'w' : 'b');
            sb.Append(roqueCurtoBrancas ? 'K' : '-').Append(roqueLongoBrancas ? 'Q' : '-').Append(roqueCurtoPretas ? 'k' : '-').Append(roqueLongoPretas ? 'q' : '-');
            // en passant só conta quando dá para capturar de fato
            if (CasaDoEnPassant >= 0 && LancesValidosSemFim().Exists(l => l.Para == CasaDoEnPassant && Peca(l.De) == PecaDeXadrez.Peao))
                sb.Append(CasaDoEnPassant);
            return sb.ToString();
        }

        List<LanceDeXadrez> LancesValidosSemFim()
        {
            var lista = new List<LanceDeXadrez>();
            for (int c = 0; c < 64; c++) if (Cor(c) == Vez) LancesDe(c, lista);
            return lista;
        }

        // ---- notação algébrica (histórico como no chess.com) ----

        static string Letra(PecaDeXadrez p) =>
            p == PecaDeXadrez.Cavalo ? "N" : p == PecaDeXadrez.Bispo ? "B" : p == PecaDeXadrez.Torre ? "R" :
            p == PecaDeXadrez.Dama ? "Q" : p == PecaDeXadrez.Rei ? "K" : "";

        string Notar(LanceDeXadrez l)
        {
            var tipo = Peca(l.De);
            if (tipo == PecaDeXadrez.Rei && Math.Abs(l.Para - l.De) == 2) return l.Para > l.De ? "O-O" : "O-O-O";
            bool captura = casas[l.Para] != 0 || (tipo == PecaDeXadrez.Peao && l.Para == CasaDoEnPassant);
            var sb = new StringBuilder();
            if (tipo == PecaDeXadrez.Peao)
            {
                if (captura) sb.Append((char)('a' + l.De % 8));
            }
            else
            {
                sb.Append(Letra(tipo));
                bool mesmaColuna = false, mesmaLinha = false, ambiguo = false;
                foreach (var o in LancesValidosSemFim())
                {
                    if (o.Para != l.Para || o.De == l.De || Peca(o.De) != tipo) continue;
                    ambiguo = true;
                    if (o.De % 8 == l.De % 8) mesmaColuna = true;
                    if (o.De / 8 == l.De / 8) mesmaLinha = true;
                }
                if (ambiguo)
                {
                    if (!mesmaColuna) sb.Append((char)('a' + l.De % 8));
                    else if (!mesmaLinha) sb.Append((char)('1' + l.De / 8));
                    else sb.Append(LanceDeXadrez.Casa(l.De));
                }
            }
            if (captura) sb.Append('x');
            sb.Append(LanceDeXadrez.Casa(l.Para));
            if (l.Promocao != PecaDeXadrez.Nada) sb.Append('=').Append(Letra(l.Promocao));
            return sb.ToString();
        }
    }

    // Relógio da partida, em milissegundos, com incremento por lance. O tempo entra por parâmetro.
    public sealed class RelogioDeXadrez
    {
        readonly long[] restante = new long[2];
        public long Incremento { get; }
        public CorNoXadrez Correndo { get; private set; } = CorNoXadrez.Brancas;
        long marca;
        bool ligado;

        public RelogioDeXadrez(long inicialMs, long incrementoMs)
        {
            restante[0] = restante[1] = inicialMs;
            Incremento = incrementoMs;
        }

        public void Iniciar(long agoraMs) { marca = agoraMs; ligado = true; }
        public void Parar(long agoraMs) { if (ligado) Descontar(agoraMs); ligado = false; }

        public long Restante(CorNoXadrez cor, long agoraMs)
        {
            long r = restante[(int)cor];
            if (ligado && cor == Correndo) r -= Math.Max(0, agoraMs - marca);
            return Math.Max(0, r);
        }

        public bool Esgotou(long agoraMs) => ligado && Restante(Correndo, agoraMs) <= 0;

        // Fecha o lance de quem está correndo: desconta, soma o incremento e passa a vez. Devolve falso se o tempo acabou antes.
        public bool Jogou(long agoraMs)
        {
            if (!ligado) return true;
            Descontar(agoraMs);
            if (restante[(int)Correndo] <= 0) return false;
            restante[(int)Correndo] += Incremento;
            Correndo = Correndo.Outra();
            return true;
        }

        void Descontar(long agoraMs)
        {
            restante[(int)Correndo] = Math.Max(0, restante[(int)Correndo] - Math.Max(0, agoraMs - marca));
            marca = agoraMs;
        }
    }

    // Aposta de essência entre os dois jogadores da mesa
    public static class RegrasDaApostaDoXadrez
    {
        public const long ApostaMaxima = 1000;
        public const long TempoInicialMs = 10 * 60 * 1000;
        public const long IncrementoMs = 0;

        public static bool Valida(long aposta, long essenciaDasBrancas, long essenciaDasPretas) =>
            aposta >= 0 && aposta <= ApostaMaxima && essenciaDasBrancas >= aposta && essenciaDasPretas >= aposta;

        // Quanto cada um recebe de volta no fim (a aposta já saiu dos dois ao começar)
        public static (long brancas, long pretas) Pagamento(CorNoXadrez? vencedor, long aposta)
        {
            if (vencedor == null) return (aposta, aposta);
            return vencedor == CorNoXadrez.Brancas ? (2 * aposta, 0L) : (0L, 2 * aposta);
        }
    }
}
