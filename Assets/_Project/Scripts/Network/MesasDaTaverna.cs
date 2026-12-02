using System.Collections.Generic;
using ALotOfDamage.Core;
using ALotOfDamage.UI;
using ALotOfDamage.World;
using UnityEngine;
using VContainer;

namespace ALotOfDamage.Network
{
    // Mesas de xadrez do salão: perto de um assento, F abre a mesa. Sentado, o herói fica parado no banco até a partida acabar.
    // O servidor (XadrezDoJogador) decide tudo; a rede da sala só avisa quem olha a mesma mesa que algo mudou
    // (JogadorNaCidade.AvisarMesa), e aí cada um pede a mesa de novo
    public class MesasDaTaverna : MonoBehaviour
    {
        const float VerACada = 6f, VerNoTempo = 2f;

        public CidadeOnline sala;
        public MovimentoDoJogador movimento;

        XadrezDoJogador xadrez;
        JanelaDoXadrez janela;
        AvisoDeInteracao aviso;
        readonly Dictionary<JogadorNaCidade, int> versoesVistas = new Dictionary<JogadorNaCidade, int>();
        int mesaPerto = -1;
        CorNoXadrez lado;
        float proximaVista;
        bool pedindo, sentado;

        [Inject]
        public void Construir(XadrezDoJogador xadrez) => this.xadrez = xadrez;

        void Start()
        {
            var canvas = KitDeInterface.Canvas();
            aviso = new AvisoDeInteracao(canvas, Abrir, 330);
            janela = new JanelaDoXadrez(canvas, xadrez) { Pedir = Pedir, Fechou = AoFechar };
            xadrez.Esquecer();
        }

        string IdDaMesa(int mesa) => RegrasDaTavernaDaCidade.IdDaMesa(sala ? sala.SalaId : "", mesa);

        void Update()
        {
            movimento.travado = janela.Aberta || sentado;
            if (janela.Aberta)
            {
                var k = KitDeInterface.Teclado;
                if (k != null && k.escapeKey.wasPressedThisFrame) { janela.Fechar(); return; }
                aviso.Mostrar(null);
                janela.Atualizar();
                Acompanhar();
                return;
            }
            var p = movimento.transform.position;
            mesaPerto = JanelaDoJogo.InterfaceOcupada ? -1 : RegrasDaTavernaDaCidade.MesaPerto(p.x, p.z, out lado);
            aviso.Mostrar(mesaPerto >= 0 ? "F: mesa de xadrez" : null);
            if (aviso.Apertou()) Abrir();
        }

        async void Abrir()
        {
            if (mesaPerto < 0 || pedindo) return;
            int mesa = mesaPerto;
            janela.AbrirParaApostar();
            pedindo = true;
            try { await xadrez.Pedir(AcaoDoXadrez.Ver, IdDaMesa(mesa)); }
            catch (FalhaOnline e) { if (this) janela.Avisar(e.Message); }
            finally { pedindo = false; }
            if (!this || !janela.Aberta) return;
            Escolher();
        }

        // Mesa livre: escolher a aposta. Alguém esperando: entrar com a aposta dele. Já sentado ou em partida: o tabuleiro
        void Escolher()
        {
            var m = xadrez.Mesa;
            if (m == null) return;
            if (xadrez.MinhaCor != null || m.Comecou) janela.AbrirPartida();
            else if (m.Brancas != "") janela.AbrirParaEntrar();
            else janela.AbrirParaApostar();
            Sentar(xadrez.MinhaCor != null);
        }

        async void Pedir(AcaoDoXadrez acao, string lance, long aposta)
        {
            if (pedindo || string.IsNullOrEmpty(xadrez.MesaId)) return;
            pedindo = true;
            string mesa = xadrez.MesaId;
            try
            {
                await xadrez.Pedir(acao, mesa, lance, aposta);
                if (!this) return;
                sala?.Meu?.AvisarMesa(mesa);
                janela.Avisar(null);
            }
            catch (FalhaOnline e)
            {
                if (!this) return;
                janela.Avisar(e.Message);
                // lance recusado: a mesa volta como o servidor tem
                if (acao == AcaoDoXadrez.Jogar) try { await xadrez.Pedir(AcaoDoXadrez.Ver, mesa); } catch (FalhaOnline) { }
            }
            finally { pedindo = false; }
            if (!this || !janela.Aberta) return;
            if (acao == AcaoDoXadrez.Levantar) { janela.Fechar(); return; }
            Escolher();
        }

        // Enquanto a janela está aberta: pede a mesa quando outro jogador avisa que mexeu nela, de tempos em tempos
        // e quando o relógio de quem está na vez chega a zero (o servidor encerra no tempo)
        void Acompanhar()
        {
            if (pedindo || string.IsNullOrEmpty(xadrez.MesaId)) return;
            bool mudou = false;
            foreach (var j in JogadorNaCidade.Presentes)
            {
                if (j.EhMeu || j.Mesa != xadrez.MesaId) continue;
                if (!versoesVistas.TryGetValue(j, out int v) || v != j.VersaoDaMesa) mudou |= versoesVistas.ContainsKey(j) || j.VersaoDaMesa > 0;
                versoesVistas[j] = j.VersaoDaMesa;
            }
            var m = xadrez.Mesa;
            bool semTempo = m != null && m.Comecou && !m.Terminou && xadrez.Partida != null && xadrez.Restante(xadrez.Partida.Vez) <= 0;
            float agora = Time.unscaledTime;
            if (!mudou && agora < proximaVista) return;
            if (!mudou && semTempo && agora < proximaVista - VerACada + VerNoTempo) return;
            proximaVista = agora + (semTempo ? VerNoTempo : VerACada);
            Ver();
        }

        async void Ver()
        {
            pedindo = true;
            try { await xadrez.Pedir(AcaoDoXadrez.Ver, xadrez.MesaId); }
            catch (FalhaOnline) { }
            finally { pedindo = false; }
            if (this && janela.Aberta && janela.Etapa != EtapaDoXadrez.Partida && xadrez.Mesa != null && (xadrez.MinhaCor != null || xadrez.Mesa.Comecou)) Escolher();
        }

        // Sentado: o herói vai para o banco do seu lado, olha para a mesa e não anda
        void Sentar(bool sim)
        {
            if (sim == sentado) return;
            sentado = sim;
            if (!sim || xadrez.MinhaCor == null) return;
            int mesa = MesaDoId(xadrez.MesaId);
            if (mesa < 0) return;
            var a = RegrasDaTavernaDaCidade.Assento(mesa, xadrez.MinhaCor.Value);
            movimento.Teletransportar(new Vector3(a.x, movimento.transform.position.y, a.z));
            var centro = RegrasDaTavernaDaCidade.Mesas[mesa];
            if (movimento.boneco is ALotOfDamage.Visual.PersonagemEmSprite sprite) sprite.OlharPara(new Vector3(centro.x - a.x, 0, 0));
        }

        int MesaDoId(string id)
        {
            for (int i = 0; i < RegrasDaTavernaDaCidade.Mesas.Length; i++) if (IdDaMesa(i) == id) return i;
            return -1;
        }

        // Fechar no meio da partida só esconde o tabuleiro: o herói continua sentado e F reabre
        void AoFechar()
        {
            var m = xadrez.Mesa;
            bool emPartida = m != null && m.Comecou && !m.Terminou && xadrez.MinhaCor != null;
            if (m != null && !m.Comecou && xadrez.MinhaCor != null) Pedir(AcaoDoXadrez.Levantar, "", 0);
            if (!emPartida)
            {
                Sentar(false);
                xadrez.Esquecer();
            }
            versoesVistas.Clear();
        }

        void OnDestroy()
        {
            aviso?.Destruir();
            janela?.Destruir();
        }
    }
}
