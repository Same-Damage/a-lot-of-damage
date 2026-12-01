using System;
using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ALotOfDamage.UI
{
    // Janela do menu em cartões: à esquerda uma lista rolável de cartões (ícone em moldura de bronze, título, valor,
    // barra opcional, próximo passo e até dois botões); à direita o detalhe do cartão escolhido, com o ícone num
    // losango de ouro, efeito atual, efeito próximo, custo e o botão grande. A janela filha só preenche os textos.
    public abstract class JanelaDeCartoes : JanelaDoJogo
    {
        const float XCartoes = 20, LarguraDoCartao = 880, AlturaDoCartao = 150, PassoDoCartao = 164, TopoDaLista = -86;
        const float XDetalhe = 930, LarguraDoDetalhe = 540;

        protected override int Linhas => 0;
        protected override float AlturaDaLinha => 0;
        protected override Vector2 Tamanho => new Vector2(1520, 880);
        protected override void MontarLinha(int i, RectTransform linha) { }
        protected override void AtualizarLinha(int i) { }

        static readonly Color CorDoCartao = TemaVisual.FundoDoCartao;

        protected abstract int Cartoes { get; }
        protected abstract Sprite IconeDoCartao(int i);
        // a filha escreve no cartão e no detalhe pelos métodos deles (só reescrevem o que mudou)
        protected abstract void PreencherCartao(int i, Cartao c);
        protected abstract void PreencherDetalhe(int i, Detalhe d);
        protected abstract void Agir(int i);                   // botão principal do cartão e o grande do detalhe
        protected virtual void AgirExtra(int i) { }            // botão menor à esquerda do principal
        protected virtual string RotuloExtra(int i) => null;   // null = cartão sem botão extra

        protected int Escolhido { get; private set; }
        Cartao[] cartoes;
        Detalhe detalhe;

        protected static Sprite SpriteDoIcone(IconeDoHud icone) => IconesDoHud.Do(icone);

        protected override void MontarConteudo(RectTransform painel)
        {
            int n = Cartoes;
            var lista = MontarLista(painel, n);
            cartoes = new Cartao[n];
            for (int i = 0; i < n; i++)
            {
                int indice = i;
                cartoes[i] = new Cartao(lista, i, IconeDoCartao(i), RotuloExtra(i),
                    () => Escolhido = indice,
                    () => { Escolhido = indice; Agir(indice); AtualizarConteudo(); },
                    () => { Escolhido = indice; AgirExtra(indice); AtualizarConteudo(); });
            }
            detalhe = new Detalhe(painel, () => { Agir(Escolhido); AtualizarConteudo(); });
        }

        // Área rolável com a roda do mouse ou arrastando
        static RectTransform MontarLista(RectTransform painel, int n)
        {
            var vista = KitDeInterface.Novo("Lista", painel);
            KitDeInterface.Ancorar(vista, new Vector2(0, 1), new Vector2(XCartoes, TopoDaLista), new Vector2(LarguraDoCartao + 10, 780));
            vista.gameObject.AddComponent<RectMask2D>();
            var alvo = vista.gameObject.AddComponent<Image>();
            alvo.color = Color.clear;
            var conteudo = KitDeInterface.Novo("Conteúdo", vista);
            KitDeInterface.Ancorar(conteudo, new Vector2(0, 1), Vector2.zero, new Vector2(LarguraDoCartao, n * PassoDoCartao));
            conteudo.pivot = new Vector2(0, 1);
            var rolagem = vista.gameObject.AddComponent<ScrollRect>();
            rolagem.content = conteudo;
            rolagem.horizontal = false;
            rolagem.movementType = ScrollRect.MovementType.Clamped;
            rolagem.scrollSensitivity = 40;
            return conteudo;
        }

        protected override void AtualizarConteudo()
        {
            if (cartoes == null || cartoes.Length == 0) return;
            Escolhido = Mathf.Clamp(Escolhido, 0, cartoes.Length - 1);
            for (int i = 0; i < cartoes.Length; i++)
            {
                cartoes[i].Destacar(i == Escolhido);
                PreencherCartao(i, cartoes[i]);
            }
            detalhe.Icone(IconeDoCartao(Escolhido));
            PreencherDetalhe(Escolhido, detalhe);
        }

        internal static Text TextoEm(Transform pai, EstiloDeTexto estilo, TextAnchor alinhamento, Vector2 posicao, Vector2 area)
        {
            var t = KitDeInterface.Texto("Texto", pai, estilo, alinhamento);
            // texto com área: quebra a linha dentro dela em vez de vazar pela moldura
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            KitDeInterface.Ancorar((RectTransform)t.transform, new Vector2(0, 1), posicao, area);
            t.raycastTarget = false;
            return t;
        }

        internal static void Divisoria(Transform pai, float x, float y, float largura)
        {
            var d = TemaVisual.OuroEscuro;
            var linha = KitDeInterface.Painel("Divisória", pai, TemaVisual.ComAlfa(d, 0.6f), false);
            KitDeInterface.Ancorar(linha.rectTransform, new Vector2(0, 1), new Vector2(x, y), new Vector2(largura, 2));
            linha.raycastTarget = false;
        }

        internal static void Escrever(Text t, string texto)
        {
            if (t.text != texto) t.text = texto;
        }

        public sealed class Cartao
        {
            readonly Image fundo, icone;
            readonly Text titulo, valor, proximo, marco, rotulo, rotuloExtra;
            readonly Barra barra;
            readonly Button principal, extra;
            readonly GameObject botoes;

            internal Cartao(RectTransform lista, int i, Sprite sprite, string textoExtra, Action escolher, Action agir, Action agirExtra)
            {
                fundo = KitDeInterface.Painel("Cartão", lista, CorDoCartao);
                KitDeInterface.Ancorar(fundo.rectTransform, new Vector2(0, 1), new Vector2(-6, -i * PassoDoCartao + 6), new Vector2(LarguraDoCartao + 12, AlturaDoCartao + 12));
                var b = fundo.gameObject.AddComponent<Button>();
                b.transition = Selectable.Transition.None;
                b.onClick.AddListener(() => escolher());
                var rt = fundo.rectTransform;

                icone = PecasDasJanelas.MolduraComIcone(rt, sprite, new Vector2(18, -18), 114);
                titulo = TextoEm(rt, EstiloDeTexto.Subtitulo, TextAnchor.MiddleLeft, new Vector2(152, -18), new Vector2(500, 36));
                valor = TextoEm(rt, EstiloDeTexto.Corpo, TextAnchor.MiddleLeft, new Vector2(152, -50), new Vector2(500, 30));
                barra = KitDeInterface.NovaBarra("Barra", rt, TemaVisual.Ouro);
                KitDeInterface.Ancorar(barra.Rect, new Vector2(0, 1), new Vector2(152, -88), new Vector2(330, 16));
                marco = TextoEm(rt, EstiloDeTexto.Selo.Com(TemaVisual.Ouro, false), TextAnchor.MiddleLeft, new Vector2(494, -82), new Vector2(200, 26));
                proximo = TextoEm(rt, EstiloDeTexto.Corpo.Com(TemaVisual.Positivo, true), TextAnchor.MiddleLeft, new Vector2(152, -104), new Vector2(520, 30));
                BarraDoMarco(-1, "");

                var grupo = KitDeInterface.Novo("Botões", rt);
                KitDeInterface.Esticar(grupo);
                botoes = grupo.gameObject;
                principal = KitDeInterface.Botao("Ação", grupo, "", agir, EstiloDeTexto.Legenda);
                KitDeInterface.Ancorar((RectTransform)principal.transform, new Vector2(1, 1), new Vector2(-24, -47), new Vector2(160, 56));
                rotulo = principal.GetComponentInChildren<Text>();
                if (textoExtra != null)
                {
                    extra = KitDeInterface.Botao("Extra", grupo, textoExtra, agirExtra, EstiloDeTexto.Legenda);
                    KitDeInterface.Ancorar((RectTransform)extra.transform, new Vector2(1, 1), new Vector2(-196, -47), new Vector2(110, 56));
                    rotuloExtra = extra.GetComponentInChildren<Text>();
                }
            }

            internal void Destacar(bool sim) => fundo.sprite = sim ? TemaVisual.PainelEscolhido : TemaVisual.Painel;

            public void Icone(Sprite sprite)
            {
                if (icone.sprite != sprite) icone.sprite = sprite;
            }

            // título em dourado com um complemento menor e apagado (ex.: "· nível 3")
            public void Titulo(string nome, string complemento = null) =>
                Escrever(titulo, complemento == null ? nome : $"{nome} <size={EstiloDeTexto.Corpo.Tamanho}><color={TemaVisual.HexApagado}>{complemento}</color></size>");

            public void Valor(string texto) => Escrever(valor, texto);

            public void Proximo(string texto, bool bom = true)
            {
                Escrever(proximo, texto);
                proximo.color = bom ? TemaVisual.Positivo : TemaVisual.Negativo;
            }

            public void ProximoNeutro(string texto)
            {
                Escrever(proximo, texto);
                proximo.color = TemaVisual.Texto;
            }

            // fração < 0 esconde a barra
            public void BarraDoMarco(float fracao, string rotuloDaBarra)
            {
                bool tem = fracao >= 0;
                if (barra.Fundo.gameObject.activeSelf != tem) barra.Fundo.gameObject.SetActive(tem);
                if (marco.enabled != tem) marco.enabled = tem;
                if (!tem) return;
                barra.Definir(fracao);
                Escrever(marco, rotuloDaBarra);
            }

            // rótulo null esconde os botões
            public void Acao(string texto, bool ativa)
            {
                bool tem = texto != null;
                if (botoes.activeSelf != tem) botoes.SetActive(tem);
                if (!tem) return;
                Escrever(rotulo, texto);
                principal.interactable = ativa;
            }

            public void AcaoExtra(string texto, bool ativa)
            {
                if (extra == null) return;
                Escrever(rotuloExtra, texto);
                extra.interactable = ativa;
            }
        }

        public sealed class Detalhe
        {
            readonly Image icone;
            readonly Text nome, descricao, rotuloAtual, atual, rotuloProximo, proximo, custo, rotulo;
            readonly Image iconeDoCusto;
            readonly Button botao;

            internal Detalhe(RectTransform painel, Action agir)
            {
                var fundo = KitDeInterface.Painel("Detalhe", painel, CorDoCartao);
                KitDeInterface.Ancorar(fundo.rectTransform, new Vector2(0, 1), new Vector2(XDetalhe, -150), new Vector2(LarguraDoDetalhe, 620));
                fundo.raycastTarget = false;
                var rt = fundo.rectTransform;

                icone = PecasDasJanelas.LosangoComIcone(painel, new Vector2(XDetalhe + LarguraDoDetalhe / 2, -160), DesenhosDasJanelas.LadoDoLosango * SpriteDeDesenho.Escala);

                float largura = LarguraDoDetalhe - 60;
                nome = TextoEm(rt, EstiloDeTexto.Subtitulo, TextAnchor.MiddleCenter, new Vector2(30, -96), new Vector2(largura, 44));
                descricao = TextoEm(rt, EstiloDeTexto.Corpo, TextAnchor.UpperCenter, new Vector2(30, -144), new Vector2(largura, 66));
                Divisoria(rt, 30, -216, largura);
                rotuloAtual = TextoEm(rt, EstiloDeTexto.Corpo.Com(TemaVisual.Ouro, true), TextAnchor.MiddleLeft, new Vector2(30, -230), new Vector2(largura, 32));
                atual = TextoEm(rt, EstiloDeTexto.Corpo, TextAnchor.UpperLeft, new Vector2(30, -264), new Vector2(largura, 52));
                rotuloProximo = TextoEm(rt, EstiloDeTexto.Corpo.Com(TemaVisual.Ouro, true), TextAnchor.MiddleLeft, new Vector2(30, -320), new Vector2(largura, 32));
                proximo = TextoEm(rt, EstiloDeTexto.Corpo, TextAnchor.UpperLeft, new Vector2(30, -354), new Vector2(largura, 52));
                Divisoria(rt, 30, -416, largura);

                iconeDoCusto = KitDeInterface.Icone("Moeda", rt, IconeDoHud.Ouro);
                KitDeInterface.Ancorar(iconeDoCusto.rectTransform, new Vector2(0, 1), new Vector2(LarguraDoDetalhe / 2 - 130, -432), new Vector2(34, 34));
                custo = TextoEm(rt, EstiloDeTexto.Numero.Com(TemaVisual.Ouro), TextAnchor.MiddleLeft, new Vector2(LarguraDoDetalhe / 2 - 88, -430), new Vector2(300, 38));

                botao = KitDeInterface.Botao("Botão", rt, "", agir, EstiloDeTexto.Subtitulo);
                KitDeInterface.Ancorar((RectTransform)botao.transform, new Vector2(0, 1), new Vector2(LarguraDoDetalhe / 2 - 160, -500), new Vector2(320, 76));
                rotulo = botao.GetComponentInChildren<Text>();
            }

            internal void Icone(Sprite sprite)
            {
                if (icone.sprite != sprite) icone.sprite = sprite;
            }

            public void Nome(string texto, string descricaoDoItem)
            {
                Escrever(nome, texto);
                Escrever(descricao, descricaoDoItem);
            }

            public void Atual(string rotuloDoBloco, string texto)
            {
                Escrever(rotuloAtual, rotuloDoBloco);
                Escrever(atual, texto);
            }

            public void Proximo(string rotuloDoBloco, string texto)
            {
                Escrever(rotuloProximo, rotuloDoBloco);
                Escrever(proximo, texto);
            }

            // texto null esconde a linha de custo; moeda escolhe o ícone ao lado
            public void Custo(string texto, IconeDoHud moeda = IconeDoHud.Ouro)
            {
                bool tem = texto != null;
                custo.enabled = iconeDoCusto.enabled = tem;
                if (!tem) return;
                Escrever(custo, texto);
                var s = IconesDoHud.Do(moeda);
                if (iconeDoCusto.sprite != s) iconeDoCusto.sprite = s;
            }

            // rótulo null esconde o botão
            public void Acao(string texto, bool ativa)
            {
                bool tem = texto != null;
                if (botao.gameObject.activeSelf != tem) botao.gameObject.SetActive(tem);
                if (!tem) return;
                Escrever(rotulo, texto);
                botao.interactable = ativa;
            }
        }
    }

    // Sprites das peças em pixel art das janelas (DesenhosDasJanelas), criados uma vez com a paleta da barra de batalha
    public static class PecasDasJanelas
    {
        static Sprite losango, moldura, encaixe, pedestal;

        public static Sprite Losango => losango ? losango : losango = SpriteDeDesenho.Criar(DesenhosDasJanelas.Losango(), BarraDeBatalha.PaletaDaBarra());
        public static Sprite Moldura => moldura ? moldura : moldura = SpriteDeDesenho.Criar(DesenhosDasJanelas.MolduraDeIcone(), BarraDeBatalha.PaletaDaBarra());
        public static Sprite Encaixe => encaixe ? encaixe : encaixe = SpriteDeDesenho.Criar(DesenhosDasJanelas.Encaixe(), BarraDeBatalha.PaletaDaBarra());
        public static Sprite Pedestal => pedestal ? pedestal : pedestal = SpriteDeDesenho.Criar(DesenhosDasJanelas.Pedestal(), BarraDeBatalha.PaletaDaBarra());

        public static Image Imagem(string nome, Transform pai, Sprite sprite, Vector2 posicao, Vector2 tamanho)
        {
            var img = KitDeInterface.Novo(nome, pai).gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.raycastTarget = false;
            KitDeInterface.Ancorar(img.rectTransform, new Vector2(0, 1), posicao, tamanho);
            return img;
        }

        // Moldura de bronze com o ícone por cima; devolve a imagem do ícone
        public static Image MolduraComIcone(Transform pai, Sprite sprite, Vector2 posicao, float lado)
        {
            var m = Imagem("Moldura", pai, Moldura, posicao, new Vector2(lado, lado));
            var icone = Imagem("Ícone", m.transform, sprite, Vector2.zero, Vector2.zero);
            KitDeInterface.Esticar(icone.rectTransform);
            float borda = lado * 7 / DesenhosDasJanelas.LadoDaMoldura;
            icone.rectTransform.offsetMin = new Vector2(borda, borda);
            icone.rectTransform.offsetMax = new Vector2(-borda, -borda);
            icone.preserveAspect = true;
            return icone;
        }

        // Losango de ouro centrado em 'centro', com o ícone dentro; devolve a imagem do ícone
        public static Image LosangoComIcone(Transform pai, Vector2 centro, float lado)
        {
            Imagem("Losango", pai, Losango, centro - new Vector2(lado / 2, -lado / 2), new Vector2(lado, lado));
            float interno = lado * 0.5f;
            var icone = Imagem("Ícone", pai, null, centro - new Vector2(interno / 2, -interno / 2), new Vector2(interno, interno));
            icone.preserveAspect = true;
            return icone;
        }
    }
}
