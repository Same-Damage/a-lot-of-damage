using System;
using System.Collections.Generic;
using System.Text;
using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ALotOfDamage.UI
{
    public enum EtapaDoXadrez { Fechada, Apostar, Entrar, Partida }

    // Modal do xadrez da taverna, no jeito dos sites de xadrez: tabuleiro em pixel art (DesenhosDoXadrez), clicar ou arrastar a peça,
    // pontos nos lances possíveis, último lance e xeque marcados, escolha da promoção, relógios, lista de lances,
    // oferecer empate e desistir. Antes da partida: escolher a aposta (mesa livre) ou aceitar a da mesa.
    // A janela só desenha e avisa; quem fala com o servidor é quem a abriu (Pedir)
    public class JanelaDoXadrez
    {
        const int Casa = DesenhosDoXadrez.Lado * (int)SpriteDeDesenho.Escala;   // 48
        const int Tabuleiro = Casa * 8, Borda = 18, LinhasDeLances = 11;

        public Action<AcaoDoXadrez, string, long> Pedir;   // ação, lance, aposta
        public Action Fechou;

        readonly XadrezDoJogador xadrez;
        readonly RectTransform raiz, tabuleiro, lateral, escolha, promocao;
        readonly Image[] fundos = new Image[64], pecas = new Image[64], marcas = new Image[64], realces = new Image[64];
        readonly Image fantasma;
        readonly Text nomeDeCima, nomeDeBaixo, relogioDeCima, relogioDeBaixo, lances, situacao, faixa, textoDaEscolha, valorDaAposta;
        readonly Button empate, desistir, aceitar, recusar, levantar, sentar, fecharBotao;
        readonly Image fundoDaFaixa;

        static Sprite[] spritesDasCasas;
        static Sprite[,] spritesDasPecas;
        static Sprite marcaDeLance, marcaDeCaptura;

        public EtapaDoXadrez Etapa { get; private set; }
        public bool Aberta => Etapa != EtapaDoXadrez.Fechada;
        long aposta;
        int versaoMostrada = -1, selecionada = -1, arrastada = -1;
        long relogioCima = -1, relogioBaixo = -1;
        bool virado;
        readonly List<LanceDeXadrez> possiveis = new List<LanceDeXadrez>();
        LanceDeXadrez? promocaoPendente;

        public JanelaDoXadrez(RectTransform canvas, XadrezDoJogador xadrez)
        {
            this.xadrez = xadrez;
            CriarSprites();

            raiz = KitDeInterface.Novo("Xadrez", canvas);
            KitDeInterface.Esticar(raiz);
            var escuro = raiz.gameObject.AddComponent<Image>();
            escuro.color = TemaVisual.Escurecer;   // bloqueia o clique no mundo atrás

            var painel = KitDeInterface.Painel("Mesa", raiz);
            var rp = KitDeInterface.Ancorar((RectTransform)painel.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(Tabuleiro + Borda * 2 + 440, Tabuleiro + Borda * 2 + 96));
            var titulo = KitDeInterface.Texto("Titulo", rp, EstiloDeTexto.Subtitulo, TextAnchor.MiddleCenter);
            KitDeInterface.Ancorar((RectTransform)titulo.transform, new Vector2(0.5f, 1), new Vector2(0, -24), new Vector2(600, 40));
            titulo.text = "Xadrez da Taverna";
            fecharBotao = KitDeInterface.Botao("Fechar", rp, "X", () => Fechar(), EstiloDeTexto.Corpo);
            KitDeInterface.Ancorar((RectTransform)fecharBotao.transform, new Vector2(1, 1), new Vector2(-18, -16), new Vector2(56, 48));

            // tabuleiro: moldura de madeira, casas, realces, peças, marcas e o fantasma da peça arrastada
            var moldura = KitDeInterface.Painel("Moldura do tabuleiro", rp, Color.white, false);
            moldura.sprite = SpriteDeDesenho.Criar(DesenhosDoXadrez.Moldura(), PaletaDasCasas, fatia: DesenhosDoXadrez.FatiaDaMoldura);
            moldura.type = Image.Type.Sliced;
            moldura.raycastTarget = false;
            KitDeInterface.Ancorar((RectTransform)moldura.transform, new Vector2(0, 0), new Vector2(28, 28), new Vector2(Tabuleiro + Borda * 2, Tabuleiro + Borda * 2));
            tabuleiro = KitDeInterface.Novo("Tabuleiro", moldura.transform);
            KitDeInterface.Ancorar(tabuleiro, new Vector2(0, 0), new Vector2(Borda, Borda), new Vector2(Tabuleiro, Tabuleiro));
            for (int i = 0; i < 64; i++)
            {
                fundos[i] = Imagem($"Casa {i}", tabuleiro, null);
                var evento = fundos[i].gameObject.AddComponent<CasaDoTabuleiro>();
                evento.janela = this;
                evento.indiceNaTela = i;
                realces[i] = Imagem("Realce", fundos[i].transform, null);
                realces[i].color = TemaVisual.Invisivel;
                pecas[i] = Imagem("Peca", fundos[i].transform, null);
                marcas[i] = Imagem("Marca", fundos[i].transform, null);
                marcas[i].color = TemaVisual.ComAlfa(Color.white, 0.75f);
            }
            fantasma = Imagem("Arrastada", tabuleiro, null);
            KitDeInterface.Ancorar(fantasma.rectTransform, Vector2.zero, Vector2.zero, Vector2.one * Casa);
            fantasma.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            fantasma.gameObject.SetActive(false);
            for (int c = 0; c < 8; c++) Coordenadas(c);

            // lateral: adversário, relógio, lances, eu, relógio e botões
            lateral = KitDeInterface.Novo("Lateral", rp);
            KitDeInterface.Ancorar(lateral, new Vector2(1, 0), new Vector2(-28, 28), new Vector2(400, Tabuleiro + Borda * 2));
            nomeDeCima = Texto("Adversario", new Vector2(0, -8), EstiloDeTexto.Corpo.Com(negrito: true), TextAnchor.UpperLeft);
            relogioDeCima = Texto("Relogio de cima", new Vector2(0, -8), EstiloDeTexto.Numero, TextAnchor.UpperRight);
            lances = Texto("Lances", new Vector2(0, -52), EstiloDeTexto.Legenda, TextAnchor.UpperLeft);
            lances.rectTransform.sizeDelta = new Vector2(400, 230);
            situacao = Texto("Situacao", new Vector2(0, -286), EstiloDeTexto.Legenda.Com(TemaVisual.Ouro), TextAnchor.UpperLeft);
            situacao.horizontalOverflow = HorizontalWrapMode.Wrap;
            situacao.rectTransform.sizeDelta = new Vector2(400, 50);
            nomeDeBaixo = Texto("Eu", new Vector2(0, -330), EstiloDeTexto.Corpo.Com(negrito: true), TextAnchor.UpperLeft);
            relogioDeBaixo = Texto("Relogio de baixo", new Vector2(0, -330), EstiloDeTexto.Numero, TextAnchor.UpperRight);
            empate = Botao("Empate", "Oferecer empate", () => Pedir?.Invoke(AcaoDoXadrez.OferecerEmpate, "", 0), 0, false);
            desistir = Botao("Desistir", "Desistir", () => Pedir?.Invoke(AcaoDoXadrez.Desistir, "", 0), 1, false);
            aceitar = Botao("Aceitar", "Aceitar empate", () => Pedir?.Invoke(AcaoDoXadrez.AceitarEmpate, "", 0), 0, true);
            recusar = Botao("Recusar", "Recusar", () => Pedir?.Invoke(AcaoDoXadrez.RecusarEmpate, "", 0), 1, false);
            levantar = Botao("Levantar", "Levantar da mesa", () => Pedir?.Invoke(AcaoDoXadrez.Levantar, "", 0), 0, false);
            ((RectTransform)levantar.transform).sizeDelta = new Vector2(400, 52);

            // faixa do resultado, por cima do tabuleiro
            fundoDaFaixa = KitDeInterface.Painel("Faixa", tabuleiro);
            KitDeInterface.Ancorar((RectTransform)fundoDaFaixa.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(Tabuleiro - 24, 160));
            faixa = KitDeInterface.Texto("Resultado", fundoDaFaixa.transform, EstiloDeTexto.Subtitulo, TextAnchor.MiddleCenter);
            faixa.horizontalOverflow = HorizontalWrapMode.Wrap;
            KitDeInterface.Esticar(faixa.rectTransform);
            fundoDaFaixa.gameObject.SetActive(false);

            // escolha da aposta ou de entrar na mesa (no lugar da lateral)
            escolha = KitDeInterface.Novo("Escolha", rp);
            KitDeInterface.Ancorar(escolha, new Vector2(1, 0), new Vector2(-28, 28), new Vector2(400, Tabuleiro + Borda * 2));
            textoDaEscolha = KitDeInterface.Texto("Explicacao", escolha, EstiloDeTexto.Corpo, TextAnchor.UpperLeft);
            textoDaEscolha.horizontalOverflow = HorizontalWrapMode.Wrap;
            KitDeInterface.Ancorar(textoDaEscolha.rectTransform, new Vector2(0, 1), new Vector2(0, -8), new Vector2(400, 190));
            valorDaAposta = KitDeInterface.Texto("Aposta", escolha, EstiloDeTexto.Destaque, TextAnchor.MiddleCenter);
            KitDeInterface.Ancorar(valorDaAposta.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -230), new Vector2(400, 60));
            int[] passos = { -100, -10, 10, 100 };
            for (int i = 0; i < passos.Length; i++)
            {
                int passo = passos[i];
                var b = KitDeInterface.Botao($"Aposta {passo}", escolha, passo > 0 ? $"+{passo}" : passo.ToString(), () => MudarAposta(passo), EstiloDeTexto.Corpo);
                KitDeInterface.Ancorar((RectTransform)b.transform, new Vector2(0, 1), new Vector2(i * 102, -300), new Vector2(94, 50));
            }
            sentar = KitDeInterface.Botao("Sentar", escolha, "Sentar", () => Sentar(), EstiloDeTexto.Corpo, true);
            KitDeInterface.Ancorar((RectTransform)sentar.transform, new Vector2(0, 0), new Vector2(0, 66), new Vector2(400, 56));
            var cancelar = KitDeInterface.Botao("Cancelar", escolha, "Cancelar", () => Fechar(), EstiloDeTexto.Corpo);
            KitDeInterface.Ancorar((RectTransform)cancelar.transform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(400, 52));

            // escolha da peça na promoção
            promocao = KitDeInterface.Novo("Promocao", tabuleiro);
            var fundoDaPromocao = promocao.gameObject.AddComponent<Image>();
            fundoDaPromocao.color = TemaVisual.FundoDaTela;
            promocao.sizeDelta = new Vector2(Casa * 4 + 16, Casa + 16);
            PecaDeXadrez[] opcoes = { PecaDeXadrez.Dama, PecaDeXadrez.Torre, PecaDeXadrez.Bispo, PecaDeXadrez.Cavalo };
            for (int i = 0; i < opcoes.Length; i++)
            {
                var p = opcoes[i];
                var img = Imagem($"Promover {p}", promocao, null);
                KitDeInterface.Ancorar(img.rectTransform, new Vector2(0, 0.5f), new Vector2(8 + i * Casa, 0), Vector2.one * Casa);
                img.raycastTarget = true;
                var b = img.gameObject.AddComponent<Button>();
                b.onClick.AddListener(() => Promover(p));
                MicrointeracaoDoBotao.Em(b);
            }
            promocao.gameObject.SetActive(false);

            raiz.gameObject.SetActive(false);
        }

        // ---- abrir e fechar ----

        public void AbrirParaApostar()
        {
            Etapa = EtapaDoXadrez.Apostar;
            aposta = Math.Min(aposta, xadrez.Essencia);
            Mostrar();
        }

        public void AbrirParaEntrar()
        {
            Etapa = EtapaDoXadrez.Entrar;
            Mostrar();
        }

        public void AbrirPartida()
        {
            Etapa = EtapaDoXadrez.Partida;
            Mostrar();
        }

        public void Fechar()
        {
            if (!Aberta) return;
            Etapa = EtapaDoXadrez.Fechada;
            raiz.gameObject.SetActive(false);
            Soltar();
            Fechou?.Invoke();
        }

        public void Avisar(string texto)
        {
            situacao.text = texto ?? "";
            textoDaEscolha.text = Etapa == EtapaDoXadrez.Partida ? textoDaEscolha.text : TextoDaEscolha() + (string.IsNullOrEmpty(texto) ? "" : "\n\n" + TemaVisual.Colorir(texto, TemaVisual.Negativo));
        }

        void Mostrar()
        {
            raiz.gameObject.SetActive(true);
            raiz.SetAsLastSibling();
            bool partida = Etapa == EtapaDoXadrez.Partida;
            lateral.gameObject.SetActive(partida);
            escolha.gameObject.SetActive(!partida);
            textoDaEscolha.text = TextoDaEscolha();
            valorDaAposta.text = Etapa == EtapaDoXadrez.Apostar ? $"{aposta} essência" : $"{xadrez.Mesa?.Aposta ?? 0} essência";
            sentar.GetComponentInChildren<Text>().text = Etapa == EtapaDoXadrez.Apostar ? "Sentar e esperar" : "Sentar e jogar";
            foreach (Transform b in escolha) if (b.name.StartsWith("Aposta ")) b.gameObject.SetActive(Etapa == EtapaDoXadrez.Apostar);
            versaoMostrada = -1;
            Atualizar();
        }

        string TextoDaEscolha()
        {
            if (Etapa == EtapaDoXadrez.Apostar)
                return $"Mesa livre. Escolha quanto de essência de follower apostar: o outro jogador põe o mesmo valor e quem vencer leva tudo. Empate devolve a aposta.\nVocê tem {xadrez.Essencia} essência.";
            var m = xadrez.Mesa;
            string quem = m == null || string.IsNullOrEmpty(m.NomeDasBrancas) ? "Alguém" : m.NomeDasBrancas;
            return $"{quem} espera um adversário nesta mesa. Sentando, a partida começa na hora (10 minutos para cada um).\nVocê tem {xadrez.Essencia} essência.";
        }

        void MudarAposta(int passo)
        {
            aposta = Math.Max(0, Math.Min(Math.Min(RegrasDaApostaDoXadrez.ApostaMaxima, xadrez.Essencia), aposta + passo));
            valorDaAposta.text = $"{aposta} essência";
        }

        void Sentar() => Pedir?.Invoke(AcaoDoXadrez.Sentar, "", Etapa == EtapaDoXadrez.Apostar ? aposta : xadrez.Mesa?.Aposta ?? 0);

        // ---- desenho ----

        // Chamado a cada quadro por quem abriu a janela: redesenha a mesa quando ela muda e os relógios quando o segundo vira
        public void Atualizar()
        {
            if (!Aberta) return;
            var partida = xadrez.Partida ?? new PartidaDeXadrez();
            var m = xadrez.Mesa;
            var eu = xadrez.MinhaCor;
            bool viradoAgora = eu == CorNoXadrez.Pretas;
            if (xadrez.Versao != versaoMostrada || viradoAgora != virado)
            {
                versaoMostrada = xadrez.Versao;
                virado = viradoAgora;
                Redesenhar(partida, m, eu);
            }
            if (Etapa != EtapaDoXadrez.Partida) return;
            var corDeBaixo = eu ?? CorNoXadrez.Brancas;
            AtualizarRelogio(relogioDeBaixo, xadrez.Restante(corDeBaixo), ref relogioBaixo, m != null && m.Comecou && !m.Terminou && partida.Vez == corDeBaixo);
            AtualizarRelogio(relogioDeCima, xadrez.Restante(corDeBaixo.Outra()), ref relogioCima, m != null && m.Comecou && !m.Terminou && partida.Vez != corDeBaixo);
            if (arrastada >= 0) Arrastar();
        }

        static void AtualizarRelogio(Text t, long ms, ref long mostrado, bool correndo)
        {
            long s = (ms + 999) / 1000;
            if (s == mostrado && t.fontStyle == (correndo ? FontStyle.Bold : FontStyle.Normal)) return;
            mostrado = s;
            t.text = $"{s / 60}:{s % 60:00}";
            t.fontStyle = correndo ? FontStyle.Bold : FontStyle.Normal;
            t.color = s <= 30 && correndo ? TemaVisual.Negativo : correndo ? TemaVisual.Ouro : TemaVisual.TextoApagado;
        }

        void Redesenhar(PartidaDeXadrez partida, MesaDeXadrez m, CorNoXadrez? eu)
        {
            Soltar();
            var ultimo = partida.UltimoLance;
            int reiEmXeque = -1;
            if (partida.EmXeque)
                for (int c = 0; c < 64; c++)
                    if (partida.Peca(c) == PecaDeXadrez.Rei && partida.Cor(c) == partida.Vez) reiEmXeque = c;
            for (int i = 0; i < 64; i++)
            {
                int casa = DaTela(i);
                fundos[i].sprite = spritesDasCasas[casa];
                var cor = partida.Cor(casa);
                pecas[i].sprite = cor == null ? null : spritesDasPecas[(int)cor.Value, (int)partida.Peca(casa)];
                pecas[i].enabled = cor != null;
                marcas[i].enabled = false;
                bool doUltimo = ultimo.HasValue && (ultimo.Value.De == casa || ultimo.Value.Para == casa);
                realces[i].color = casa == reiEmXeque ? TemaVisual.ComAlfa(TemaVisual.Negativo, 0.6f)
                    : doUltimo ? TemaVisual.ComAlfa(TemaVisual.Ouro, 0.35f) : TemaVisual.Invisivel;
            }

            string Nome(string n, string padrao) => string.IsNullOrEmpty(n) ? padrao : n;
            var corDeBaixo = eu ?? CorNoXadrez.Brancas;
            string brancas = Nome(m?.NomeDasBrancas, "Brancas"), pretas = Nome(m?.NomeDasPretas, m != null && m.Comecou ? "Pretas" : "esperando...");
            nomeDeBaixo.text = (corDeBaixo == CorNoXadrez.Brancas ? brancas : pretas) + (eu != null ? " (você)" : "");
            nomeDeCima.text = corDeBaixo == CorNoXadrez.Brancas ? pretas : brancas;
            lances.text = ListaDeLances(partida);

            bool jogando = m != null && m.Comecou && !m.Terminou && eu != null;
            bool ofereceram = jogando && !string.IsNullOrEmpty(m.EmpateOferecidoPor) && m.EmpateOferecidoPor != xadrez.Eu;
            empate.gameObject.SetActive(jogando && !ofereceram);
            empate.interactable = jogando && string.IsNullOrEmpty(m.EmpateOferecidoPor);
            desistir.gameObject.SetActive(jogando && !ofereceram);
            aceitar.gameObject.SetActive(ofereceram);
            recusar.gameObject.SetActive(ofereceram);
            levantar.gameObject.SetActive(m != null && !m.Comecou && eu != null);
            situacao.text = Situacao(partida, m, eu);

            bool fim = m != null && m.Terminou;
            fundoDaFaixa.gameObject.SetActive(fim);
            if (fim) faixa.text = Resultado(m, eu);
        }

        string Situacao(PartidaDeXadrez partida, MesaDeXadrez m, CorNoXadrez? eu)
        {
            if (m == null) return "";
            if (!m.Comecou) return $"Esperando um adversário · aposta {m.Aposta} essência";
            if (m.Terminou) return "Partida encerrada. Feche para voltar ao salão.";
            if (!string.IsNullOrEmpty(m.EmpateOferecidoPor)) return m.EmpateOferecidoPor == xadrez.Eu ? "Você ofereceu empate." : "O adversário oferece empate.";
            string vez = eu == null ? (partida.Vez == CorNoXadrez.Brancas ? "Vez das brancas" : "Vez das pretas") : partida.Vez == eu ? "Sua vez" : "Vez do adversário";
            return (partida.EmXeque ? "Xeque! " : "") + vez + (m.Aposta > 0 ? $" · pote de {m.Aposta * 2} essência" : "");
        }

        string Resultado(MesaDeXadrez m, CorNoXadrez? eu)
        {
            string como = RegrasDaMesaDeXadrez.TextoDoFim(m.Fim);
            if (string.IsNullOrEmpty(m.Vencedor)) return $"{como}\n{(m.Aposta > 0 ? $"A aposta de {m.Aposta} volta para cada um." : "")}";
            bool venci = m.Vencedor == xadrez.Eu;
            if (eu == null) return $"{como}\n{(m.Vencedor == m.Brancas ? m.NomeDasBrancas : m.NomeDasPretas)} venceu";
            return venci ? $"{como}\nVocê venceu!{(m.Aposta > 0 ? $" +{m.Aposta * 2} essência" : "")}" : $"{como}\nVocê perdeu.";
        }

        static string ListaDeLances(PartidaDeXadrez p)
        {
            var n = p.Notacao;
            int pares = (n.Count + 1) / 2, primeiro = Math.Max(0, pares - LinhasDeLances);
            var sb = new StringBuilder();
            for (int i = primeiro; i < pares; i++)
            {
                sb.Append($"{i + 1}.".PadRight(5)).Append(n[i * 2].PadRight(10));
                if (i * 2 + 1 < n.Count) sb.Append(n[i * 2 + 1]);
                sb.Append('\n');
            }
            return sb.ToString();
        }

        // ---- jogar: clicar ou arrastar ----

        int DaTela(int i)
        {
            int coluna = i % 8, linhaDeCima = i / 8;
            int linha = 7 - linhaDeCima;
            return virado ? (7 - linha) * 8 + (7 - coluna) : linha * 8 + coluna;
        }

        int NaTela(int casa)
        {
            for (int i = 0; i < 64; i++) if (DaTela(i) == casa) return i;
            return -1;
        }

        bool MinhaVez => Etapa == EtapaDoXadrez.Partida && xadrez.Mesa != null && xadrez.Mesa.Comecou && !xadrez.Mesa.Terminou
            && xadrez.Partida != null && xadrez.MinhaCor == xadrez.Partida.Vez;

        internal void Clicou(int indiceNaTela)
        {
            if (!MinhaVez || promocao.gameObject.activeSelf) return;
            int casa = DaTela(indiceNaTela);
            if (selecionada >= 0 && Tentar(selecionada, casa)) return;
            Selecionar(xadrez.Partida.Cor(casa) == xadrez.MinhaCor ? casa : -1);
        }

        internal void ComecouArrastar(int indiceNaTela)
        {
            if (!MinhaVez || promocao.gameObject.activeSelf) return;
            int casa = DaTela(indiceNaTela);
            if (xadrez.Partida.Cor(casa) != xadrez.MinhaCor) return;
            Selecionar(casa);
            arrastada = casa;
            fantasma.sprite = pecas[indiceNaTela].sprite;
            fantasma.gameObject.SetActive(true);
            fantasma.transform.SetAsLastSibling();
            pecas[indiceNaTela].color = TemaVisual.ComAlfa(Color.white, 0.35f);
            Arrastar();
        }

        void Arrastar()
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(tabuleiro, Ponteiro(), null, out var local);
            fantasma.rectTransform.anchoredPosition = local;
        }

        static Vector2 Ponteiro() =>
            UnityEngine.InputSystem.Pointer.current != null ? UnityEngine.InputSystem.Pointer.current.position.ReadValue() : Vector2.zero;

        internal void Soltou()
        {
            if (arrastada < 0) return;
            int de = arrastada;
            int i = NaTela(de);
            if (i >= 0) pecas[i].color = Color.white;
            arrastada = -1;
            fantasma.gameObject.SetActive(false);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(tabuleiro, Ponteiro(), null, out var local);
            int coluna = Mathf.FloorToInt(local.x / Casa), linhaDeCima = 7 - Mathf.FloorToInt(local.y / Casa);
            if (coluna < 0 || coluna > 7 || linhaDeCima < 0 || linhaDeCima > 7) return;
            int alvo = DaTela(linhaDeCima * 8 + coluna);
            if (alvo != de) Tentar(de, alvo);
        }

        void Selecionar(int casa)
        {
            foreach (var m in marcas) m.enabled = false;
            selecionada = casa;
            possiveis.Clear();
            if (casa < 0) return;
            possiveis.AddRange(xadrez.Partida.LancesValidosDe(casa));
            foreach (var l in possiveis)
            {
                int i = NaTela(l.Para);
                marcas[i].sprite = xadrez.Partida.Cor(l.Para) != null ? marcaDeCaptura : marcaDeLance;
                marcas[i].enabled = true;
            }
            realces[NaTela(casa)].color = TemaVisual.ComAlfa(TemaVisual.Destaque, 0.45f);
        }

        bool Tentar(int de, int para)
        {
            bool promove = false, existe = false;
            foreach (var l in possiveis)
            {
                if (l.De != de || l.Para != para) continue;
                existe = true;
                promove |= l.Promocao != PecaDeXadrez.Nada;
            }
            if (!existe) return false;
            if (promove)
            {
                promocaoPendente = new LanceDeXadrez(de, para);
                AbrirPromocao(para);
                return true;
            }
            Jogar(new LanceDeXadrez(de, para));
            return true;
        }

        void AbrirPromocao(int para)
        {
            int i = NaTela(para);
            float x = Mathf.Clamp((i % 8) * Casa - Casa * 1.5f, 0, Tabuleiro - promocao.sizeDelta.x);
            promocao.anchorMin = promocao.anchorMax = promocao.pivot = Vector2.zero;
            promocao.anchoredPosition = new Vector2(x, Tabuleiro / 2f - promocao.sizeDelta.y / 2);
            var cor = (int)(xadrez.MinhaCor ?? CorNoXadrez.Brancas);
            PecaDeXadrez[] opcoes = { PecaDeXadrez.Dama, PecaDeXadrez.Torre, PecaDeXadrez.Bispo, PecaDeXadrez.Cavalo };
            for (int k = 0; k < opcoes.Length; k++) promocao.GetChild(k).GetComponent<Image>().sprite = spritesDasPecas[cor, (int)opcoes[k]];
            promocao.gameObject.SetActive(true);
            promocao.SetAsLastSibling();
        }

        void Promover(PecaDeXadrez p)
        {
            promocao.gameObject.SetActive(false);
            if (promocaoPendente is LanceDeXadrez l) Jogar(new LanceDeXadrez(l.De, l.Para, p));
            promocaoPendente = null;
        }

        void Jogar(LanceDeXadrez l)
        {
            // mostra já o lance (o servidor confirma; se recusar, a mesa volta como ele mandou)
            int de = NaTela(l.De), para = NaTela(l.Para);
            pecas[para].sprite = l.Promocao != PecaDeXadrez.Nada ? spritesDasPecas[(int)xadrez.MinhaCor.Value, (int)l.Promocao] : pecas[de].sprite;
            pecas[para].enabled = true;
            pecas[de].enabled = false;
            Selecionar(-1);
            Pedir?.Invoke(AcaoDoXadrez.Jogar, l.ToString(), 0);
        }

        void Soltar()
        {
            if (arrastada >= 0)
            {
                int i = NaTela(arrastada);
                if (i >= 0) pecas[i].color = Color.white;
            }
            arrastada = -1;
            fantasma.gameObject.SetActive(false);
            promocao.gameObject.SetActive(false);
            promocaoPendente = null;
            Selecionar(-1);
        }

        // ---- peças da janela ----

        Image Imagem(string nome, Transform pai, Sprite s)
        {
            var rt = KitDeInterface.Novo(nome, pai);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = s;
            img.raycastTarget = false;
            if (pai == tabuleiro && nome.StartsWith("Casa"))
            {
                int n = Array.IndexOf(fundos, null);   // a casa ainda não guardada é a que está sendo criada
                KitDeInterface.Ancorar(rt, Vector2.zero, new Vector2((n % 8) * Casa, (7 - n / 8) * Casa), Vector2.one * Casa);
                img.raycastTarget = true;
            }
            else if (pai != tabuleiro && pai != promocao) KitDeInterface.Esticar(rt);
            return img;
        }

        void Coordenadas(int c)
        {
            var letra = KitDeInterface.Texto("Coluna", tabuleiro, EstiloDeTexto.Legenda.Com(TemaVisual.TextoApagado), TextAnchor.UpperCenter);
            KitDeInterface.Ancorar(letra.rectTransform, Vector2.zero, new Vector2(c * Casa, -Borda + 2), new Vector2(Casa, Borda));
            letra.text = ((char)('a' + c)).ToString();
            letra.gameObject.AddComponent<Coordenada>().Configurar(this, c, true);
            var numero = KitDeInterface.Texto("Linha", tabuleiro, EstiloDeTexto.Legenda.Com(TemaVisual.TextoApagado), TextAnchor.MiddleCenter);
            KitDeInterface.Ancorar(numero.rectTransform, Vector2.zero, new Vector2(-Borda, (7 - c) * Casa), new Vector2(Borda, Casa));
            numero.gameObject.AddComponent<Coordenada>().Configurar(this, c, false);
        }

        internal bool Virado => virado;

        Text Texto(string nome, Vector2 posicao, EstiloDeTexto estilo, TextAnchor alinhamento)
        {
            var t = KitDeInterface.Texto(nome, lateral, estilo, alinhamento);
            KitDeInterface.Ancorar(t.rectTransform, new Vector2(0, 1), posicao, new Vector2(400, 36));
            return t;
        }

        Button Botao(string nome, string rotulo, Action acao, int coluna, bool principal)
        {
            var b = KitDeInterface.Botao(nome, lateral, rotulo, acao, EstiloDeTexto.Corpo, principal);
            KitDeInterface.Ancorar((RectTransform)b.transform, new Vector2(0, 0), new Vector2(coluna * 204, 0), new Vector2(196, 52));
            return b;
        }

        // ---- sprites (uma vez por jogo) ----

        static Color[] paletaDasCasas, paletaDasBrancas, paletaDasPretas;
        static Color[] PaletaDasCasas => paletaDasCasas ??= TemaVisual.PaletaDeTons(PaletaDoJogo.Breu, PaletaDoJogo.Madeira, PaletaDoJogo.Carvao, PaletaDoJogo.Couro,
            PaletaDoJogo.Madeira, PaletaDoJogo.Couro, PaletaDoJogo.Pedra, PaletaDoJogo.PedraEscura, PaletaDoJogo.Mostarda,
            PaletaDoJogo.Madeira, PaletaDoJogo.Couro, PaletaDoJogo.Ceu, PaletaDoJogo.Areia, PaletaDoJogo.Pergaminho);

        static void CriarSprites()
        {
            if (spritesDasCasas != null) return;
            paletaDasBrancas = TemaVisual.PaletaDeTons(PaletaDoJogo.Breu, PaletaDoJogo.Areia, PaletaDoJogo.Cobre, PaletaDoJogo.Pergaminho,
                PaletaDoJogo.Areia, PaletaDoJogo.Cobre, PaletaDoJogo.Areia, PaletaDoJogo.Cobre, PaletaDoJogo.Mostarda,
                PaletaDoJogo.Madeira, PaletaDoJogo.Couro, PaletaDoJogo.Ferrugem, PaletaDoJogo.Areia, PaletaDoJogo.Pergaminho);
            paletaDasPretas = TemaVisual.PaletaDeTons(PaletaDoJogo.Breu, PaletaDoJogo.Chumbo, PaletaDoJogo.Grafite, PaletaDoJogo.PedraEscura,
                PaletaDoJogo.Chumbo, PaletaDoJogo.Grafite, PaletaDoJogo.Chumbo, PaletaDoJogo.Grafite, PaletaDoJogo.Mostarda,
                PaletaDoJogo.Madeira, PaletaDoJogo.Couro, PaletaDoJogo.Ceu, PaletaDoJogo.Areia, PaletaDoJogo.Pergaminho);
            spritesDasCasas = new Sprite[64];
            for (int i = 0; i < 64; i++) spritesDasCasas[i] = SpriteDeDesenho.Criar(DesenhosDoXadrez.Casa((i % 8 + i / 8) % 2 == 1, i), PaletaDasCasas);
            spritesDasPecas = new Sprite[2, 7];
            for (int p = 1; p < 7; p++)
            {
                spritesDasPecas[0, p] = SpriteDeDesenho.Criar(DesenhosDoXadrez.Peca((PecaDeXadrez)p), paletaDasBrancas);
                spritesDasPecas[1, p] = SpriteDeDesenho.Criar(DesenhosDoXadrez.Peca((PecaDeXadrez)p), paletaDasPretas);
            }
            marcaDeLance = SpriteDeDesenho.Criar(DesenhosDoXadrez.Marca(false), PaletaDasCasas);
            marcaDeCaptura = SpriteDeDesenho.Criar(DesenhosDoXadrez.Marca(true), PaletaDasCasas);
        }

        public void Destruir()
        {
            if (raiz) UnityEngine.Object.Destroy(raiz.gameObject);
        }
    }

    // Uma casa do tabuleiro recebe o clique e o arrastar e passa para a janela
    internal class CasaDoTabuleiro : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public JanelaDoXadrez janela;
        public int indiceNaTela;

        public void OnPointerClick(PointerEventData e) { if (!e.dragging) janela.Clicou(indiceNaTela); }
        public void OnBeginDrag(PointerEventData e) => janela.ComecouArrastar(indiceNaTela);
        public void OnDrag(PointerEventData e) { }
        public void OnEndDrag(PointerEventData e) => janela.Soltou();
    }

    // Letra ou número da borda, que troca quando o tabuleiro vira para as pretas
    internal class Coordenada : MonoBehaviour
    {
        JanelaDoXadrez janela;
        int indice;
        bool coluna, virado;
        Text texto;

        public void Configurar(JanelaDoXadrez j, int i, bool ehColuna)
        {
            janela = j; indice = i; coluna = ehColuna;
            texto = GetComponent<Text>();
            Escrever();
        }

        void Update()
        {
            if (janela.Virado != virado) Escrever();
        }

        void Escrever()
        {
            virado = janela.Virado;
            int k = virado ? 7 - indice : indice;
            texto.text = coluna ? ((char)('a' + k)).ToString() : (8 - k).ToString();
        }
    }
}
