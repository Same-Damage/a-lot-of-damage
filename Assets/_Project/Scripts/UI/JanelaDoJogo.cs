using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using VContainer;

namespace ALotOfDamage.UI
{
    // Base das janelas do mapa (upgrades, forja, bestiário) no kit de interface.
    // Cada janela tem um ícone no MenuDoMapa e uma tecla; só uma fica aberta por vez (Esc fecha).
    public abstract class JanelaDoJogo : MonoBehaviour
    {
        const float Largura = 1000;
        const float IntervaloDeAtualizacao = 0.15f;

        static JanelaDoJogo aberta;

        protected IRepositorioDeProgresso repositorio;
        protected ICatalogo catalogo;
        protected Progresso Progresso => repositorio.Carregar();
        protected Faixa faixa;

        RectTransform painel;
        Text cabecalho;
        BotaoDeIcone botao;
        MenuDoMapa menu;
        float proximaAtualizacao;

        protected abstract string Titulo { get; }
        protected abstract Key Tecla { get; }
        protected abstract CategoriaDoMenu Categoria { get; }
        protected abstract int Ordem { get; }   // posição do cartão dentro da categoria
        protected abstract IconeDoHud Icone { get; }
        protected virtual TipoDePendencia? Pendencia => null;   // o que acende o selo do ícone
        protected virtual SistemaDoJogo? Sistema => null;        // sistema liberado pela história; null = sempre aberto
        float proximaLiberacao;
        bool liberada = true;
        protected abstract int Linhas { get; }
        protected abstract float AlturaDaLinha { get; }
        protected abstract void MontarLinha(int i, RectTransform linha);
        protected abstract void AtualizarLinha(int i);

        // Janelas com layout próprio (como o inventário) trocam o tamanho e o conteúdo em vez de usar linhas
        protected virtual Vector2 Tamanho => new Vector2(Largura, 90 + Linhas * AlturaDaLinha);

        protected virtual void MontarConteudo(RectTransform painel)
        {
            for (int i = 0; i < Linhas; i++)
            {
                var linha = KitDeInterface.Novo($"Linha {i}", painel);
                KitDeInterface.Ancorar(linha, new Vector2(0, 1), new Vector2(0, -80 - i * AlturaDaLinha), new Vector2(Largura, AlturaDaLinha));
                MontarLinha(i, linha);
            }
        }

        protected virtual void AoAbrir() { }

        protected virtual void AtualizarConteudo()
        {
            for (int i = 0; i < Linhas; i++) AtualizarLinha(i);
        }

        public bool Aberta => aberta == this;
        public static bool AlgumaAberta => aberta;
        // O MenuDoMapa avisa quando está aberto, para o HUD sumir e a câmera não girar com Q/E
        public static bool MenuAberto { get; internal set; }
        public static bool InterfaceOcupada => AlgumaAberta || MenuAberto;

        [Inject]
        public void ConstruirJanela(IRepositorioDeProgresso repositorio, ICatalogo catalogo)
        {
            this.repositorio = repositorio;
            this.catalogo = catalogo;
        }

        protected virtual void Start()
        {
            var canvas = KitDeInterface.Canvas();
            faixa = Faixa.DoCanvas(canvas);

            menu = MenuDoMapa.DoCanvas(canvas);
            botao = menu.Adicionar(Categoria, Ordem, Icone, Titulo, Pendencia, Alternar);

            // Sem caixa: o conteúdo é a área da direita do menu de pausa, direto sobre o fundo dele
            var tamanho = Tamanho;
            painel = (RectTransform)KitDeInterface.Painel($"Janela {Titulo}", canvas, Color.clear, false).transform;
            menu.Encaixar(painel, tamanho);

            cabecalho = KitDeInterface.Texto("Cabecalho", painel, EstiloDeTexto.Titulo, TextAnchor.MiddleLeft);
            cabecalho.supportRichText = true;
            KitDeInterface.Ancorar((RectTransform)cabecalho.transform, new Vector2(0, 1), new Vector2(20, -12), new Vector2(tamanho.x - 40, 48));
            var linha = (RectTransform)KitDeInterface.Painel("Linha", painel, TemaVisual.Linha, false).transform;
            KitDeInterface.Ancorar(linha, new Vector2(0, 1), new Vector2(20, -64), new Vector2(tamanho.x - 40, 2));

            MontarConteudo(painel);
            painel.gameObject.SetActive(false);
        }

        // Abre a janela fechada ou fecha a aberta (botão, tecla e testes)
        public void Alternar()
        {
            aberta = Aberta ? null : this;
            proximaAtualizacao = 0;
            if (Aberta) { AoAbrir(); menu.Focar(botao); }
        }

        public static void FecharAberta()
        {
            if (aberta) aberta.Alternar();
        }

        void OnDisable()
        {
            if (Aberta) aberta = null;
        }

        protected virtual void Update()
        {
            // trancada pela história: sem ícone e sem tecla até o estágio de liberação
            if (Sistema.HasValue && Time.unscaledTime >= proximaLiberacao)
            {
                proximaLiberacao = Time.unscaledTime + 1f;
                liberada = RegrasDosCapitulos.Liberado(catalogo.Liberacoes, Sistema.Value, Progresso.EstagioMaximo);
                if (botao.Rect.gameObject.activeSelf != liberada) botao.Rect.gameObject.SetActive(liberada);
                if (!liberada && Aberta) Alternar();
            }

            var k = KitDeInterface.Teclado;
            if (liberada && k != null && (k[Tecla].wasPressedThisFrame || (Aberta && k.escapeKey.wasPressedThisFrame))) Alternar();

            if (painel.gameObject.activeSelf != Aberta)
            {
                painel.gameObject.SetActive(Aberta);
                // por cima do HUD e das outras janelas
                if (Aberta) painel.SetAsLastSibling();
                botao.Destacar(Aberta);
            }
            if (!Aberta || Time.unscaledTime < proximaAtualizacao) return;

            proximaAtualizacao = Time.unscaledTime + IntervaloDeAtualizacao;
            if (cabecalho.text.Length == 0) cabecalho.text = $"{Titulo.ToUpperInvariant()}   <size={EstiloDeTexto.Corpo.Tamanho}><color={TemaVisual.HexApagado}>[{Tecla}]</color></size>";
            var p = Progresso;
            menu.Recursos(p.Ouro, p.Cristais);
            AtualizarConteudo();
        }

        // Atalhos para as linhas
        protected static Text Texto(RectTransform linha, float x, float y, EstiloDeTexto estilo, float largura = 560)
        {
            var t = KitDeInterface.Texto("Texto", linha, estilo);
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            KitDeInterface.Ancorar((RectTransform)t.transform, new Vector2(0, 1), new Vector2(x, -y), new Vector2(largura, estilo.Altura));
            return t;
        }

        protected static Button Botao(RectTransform linha, string rotulo, float xDaDireita, float largura, System.Action aoClicar, float y = 14)
        {
            var b = KitDeInterface.Botao(rotulo, linha, rotulo, aoClicar);
            KitDeInterface.Ancorar((RectTransform)b.transform, new Vector2(1, 1), new Vector2(-xDaDireita, -y), new Vector2(largura, 56));
            return b;
        }

        protected static Barra Barra(RectTransform linha, float x, float y, float largura, Color cor)
        {
            var b = KitDeInterface.NovaBarra("Barra", linha, cor);
            KitDeInterface.Ancorar(b.Rect, new Vector2(0, 1), new Vector2(x, -y), new Vector2(largura, 14));
            return b;
        }
    }
}
