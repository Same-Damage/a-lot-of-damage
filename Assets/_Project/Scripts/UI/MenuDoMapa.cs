using System;
using System.Collections.Generic;
using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ALotOfDamage.UI
{
    // Menu de pausa em tela cheia, no formato do menu do God of War:
    // barra de abas no topo (categorias, Q/E nas pontas, recursos à direita), coluna à esquerda com os sistemas
    // da categoria (W/S ou setas), o sistema aberto ocupando o resto e a barra de comandos embaixo.
    // No mapa ficam só os botões Herói e Mundo; o menu sempre mostra um sistema aberto e fecha junto com ele.
    public class MenuDoMapa : MonoBehaviour
    {
        const float TamanhoDoBotao = 72, Passo = 104, Margem = 24, AfastamentoDoMiniMapa = 340;
        const float AlturaDoTopo = 84, AlturaDoRodape = 70, LarguraDaColuna = 440, AlturaDoItem = 84, LarguraDaAba = 270;
        const float DuracaoDaTroca = 0.25f, DuracaoDaAbertura = 0.2f;
        const Key Tecla = Key.Tab;
        static readonly Color Apagado = TemaVisual.TextoApagado;
        static readonly Color Escuro = TemaVisual.TextoEscuro;

        class Entrada
        {
            public BotaoDeIcone Botao; public int Ordem; public TipoDePendencia? Tipo; public CategoriaDoMenu Categoria;
            public string Titulo; public Action Abrir; public bool Janela;
            public RectTransform Item; public Image Fundo; public Text Nome; public GameObject Selo; public Text TextoDoSelo;
        }

        readonly List<Entrada> entradas = new List<Entrada>();
        readonly List<Entrada> visiveis = new List<Entrada>();
        readonly Text[] abas = new Text[RegrasDoMenu.Categorias];
        readonly Image[] fundosDasAbas = new Image[RegrasDoMenu.Categorias];
        readonly int[] selosDaCategoria = new int[RegrasDoMenu.Categorias];
        readonly int[] contagemMostrada = { -1, -1, -1, -1 };
        readonly RectTransform[] listas = new RectTransform[RegrasDoMenu.Categorias];
        BotaoDeIcone heroi, mundo;
        RectTransform tela, coluna, marcaDaAba, conteudo;
        Text tituloDaColuna, recursos, cristais, vazio;
        CanvasGroup grupo;
        Entrada focada;
        int categoria;
        float inicioDaTroca = -10, inicioDaAbertura = -10, alvoDaMarca;
        string recursosMostrados;

        public bool Aberto => tela.gameObject.activeSelf;
        public CategoriaDoMenu Categoria => (CategoriaDoMenu)categoria;
        public int Sistemas => entradas.Count;

        public static MenuDoMapa DoCanvas(RectTransform canvas)
        {
            var existente = canvas.Find("Menu do Mapa");
            if (existente) return existente.GetComponent<MenuDoMapa>();
            var raiz = KitDeInterface.Novo("Menu do Mapa", canvas);
            KitDeInterface.Esticar(raiz);
            var m = raiz.gameObject.AddComponent<MenuDoMapa>();
            m.Montar(raiz);
            return m;
        }

        static RectTransform Faixa(string nome, Transform pai, Color cor)
        {
            var img = KitDeInterface.Painel(nome, pai, cor, false);
            img.raycastTarget = false;
            return (RectTransform)img.transform;
        }

        static void Esticar(RectTransform rt, float esquerda, float baixo, float direita, float cima)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(esquerda, baixo);
            rt.offsetMax = new Vector2(-direita, -cima);
        }

        // Faixa que ocupa a largura toda, presa no topo ou no pé da tela
        static RectTransform Barra(string nome, Transform pai, Color cor, bool emCima, float altura)
        {
            var rt = Faixa(nome, pai, cor);
            rt.anchorMin = new Vector2(0, emCima ? 1 : 0);
            rt.anchorMax = new Vector2(1, emCima ? 1 : 0);
            rt.pivot = new Vector2(0.5f, emCima ? 1 : 0);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(0, altura);
            return rt;
        }

        static Text Teclinha(string nome, Transform pai, string letra, Vector2 ancora, Vector2 posicao)
        {
            var caixa = KitDeInterface.Painel(nome, pai, Color.white, false);
            caixa.sprite = TemaVisual.Arte("Tecla", 20);
            caixa.type = Image.Type.Sliced;
            caixa.raycastTarget = false;
            KitDeInterface.Ancorar((RectTransform)caixa.transform, ancora, posicao, new Vector2(52, 52));
            var t = KitDeInterface.Texto("Letra", caixa.transform, EstiloDeTexto.Corpo.Com(negrito: true), TextAnchor.MiddleCenter);
            KitDeInterface.Esticar((RectTransform)t.transform);
            t.text = letra;
            return t;
        }

        void Montar(RectTransform raiz)
        {
            // fundo quase opaco: o mapa some, como no menu de pausa
            var fundo = KitDeInterface.Painel("Tela", raiz, TemaVisual.FundoDaTela, false);
            // a paisagem do castelo, escurecida e suave, atrás do menu
            var paisagem = TemaVisual.Arte("FundoDoMenu", 0, false);
            if (paisagem) { fundo.sprite = paisagem; fundo.color = new Color(0.38f, 0.38f, 0.46f); }
            tela = (RectTransform)fundo.transform;
            KitDeInterface.Esticar(tela);
            grupo = tela.gameObject.AddComponent<CanvasGroup>();
            var luz = KitDeInterface.Painel("Luz", tela, TemaVisual.Cor(PaletaDoJogo.Breu, 0.35f), false);
            luz.sprite = TemaVisual.Circulo;
            luz.raycastTarget = false;
            KitDeInterface.Ancorar((RectTransform)luz.transform, new Vector2(0.62f, 0.5f), Vector2.zero, new Vector2(1700, 1300));

            MontarColuna();
            conteudo = KitDeInterface.Novo("Conteudo", tela);
            Esticar(conteudo, LarguraDaColuna + 40, AlturaDoRodape + 20, 40, AlturaDoTopo + 20);
            vazio = KitDeInterface.Texto("Vazio", conteudo, EstiloDeTexto.Subtitulo.Com(Apagado, false), TextAnchor.MiddleCenter);
            KitDeInterface.Esticar((RectTransform)vazio.transform);
            vazio.text = "Nada liberado aqui ainda.\nAvance na campanha.";
            MontarTopo();
            MontarRodape();

            heroi = new BotaoDeIcone("Botao Heroi", transform, IconeDoHud.Heroi, "Herói", TamanhoDoBotao, () => Alternar(CategoriaDoMenu.Equipamento));
            // à esquerda do mini mapa, para não ficar em cima dele
            KitDeInterface.Ancorar(heroi.Rect, new Vector2(1, 1), new Vector2(-AfastamentoDoMiniMapa, -Margem), Vector2.one * TamanhoDoBotao);
            mundo = new BotaoDeIcone("Botao Mundo", transform, IconeDoHud.Guilda, "Mundo", TamanhoDoBotao, () => Alternar(CategoriaDoMenu.Mundo));
            KitDeInterface.Ancorar(mundo.Rect, new Vector2(1, 1), new Vector2(-AfastamentoDoMiniMapa, -Margem - Passo), Vector2.one * TamanhoDoBotao);

            tela.gameObject.SetActive(false);
        }

        void MontarTopo()
        {
            var topo = Barra("Topo", tela, TemaVisual.Cor(PaletaDoJogo.Breu, 0.9f), true, AlturaDoTopo);
            var filete = Barra("Filete", topo, TemaVisual.Linha, false, 2);
            filete.anchoredPosition = Vector2.zero;

            Teclinha("Q", topo, "Q", new Vector2(0, 0.5f), new Vector2(22, 0));
            for (int i = 0; i < RegrasDoMenu.Categorias; i++)
            {
                int c = i;
                fundosDasAbas[i] = KitDeInterface.Painel($"Aba {RegrasDoMenu.Nomes[i]}", topo, Color.white, false);
                fundosDasAbas[i].sprite = TemaVisual.Arte("AbaNormal", 34);
                fundosDasAbas[i].type = Image.Type.Sliced;
                var rt = (RectTransform)fundosDasAbas[i].transform;
                KitDeInterface.Ancorar(rt, new Vector2(0, 0.5f), new Vector2(96 + i * LarguraDaAba, 0), new Vector2(LarguraDaAba - 10, AlturaDoTopo - 14));
                var botaoDaAba = fundosDasAbas[i].gameObject.AddComponent<Button>();
                botaoDaAba.transition = Selectable.Transition.None;
                botaoDaAba.onClick.AddListener(() => Mostrar(c, true));
                MicrointeracaoDoBotao.Em(botaoDaAba);
                abas[i] = KitDeInterface.Texto("Nome", rt, EstiloDeTexto.Aba, TextAnchor.MiddleCenter);
                KitDeInterface.Esticar((RectTransform)abas[i].transform);
                // longe das pontas da placa e acima do losango da aba ativa
                ((RectTransform)abas[i].transform).offsetMin = new Vector2(26, 10);
                ((RectTransform)abas[i].transform).offsetMax = new Vector2(-26, -6);
                abas[i].horizontalOverflow = HorizontalWrapMode.Wrap;
                abas[i].verticalOverflow = VerticalWrapMode.Truncate;   // o ajuste de tamanho só encolhe com as duas quebras ligadas
                abas[i].resizeTextForBestFit = true;
                abas[i].resizeTextMinSize = 12;
                abas[i].resizeTextMaxSize = EstiloDeTexto.Aba.Tamanho;
                abas[i].text = RegrasDoMenu.Nomes[i];
            }
            Teclinha("E", topo, "E", new Vector2(0, 0.5f), new Vector2(96 + RegrasDoMenu.Categorias * LarguraDaAba + 14, 0));

            // losango dourado sob a aba atual
            // a aba ativa já traz o losango; a marca fica só para quem não tem a arte
            marcaDaAba = Faixa("Marca", topo, TemaVisual.Ouro);
            KitDeInterface.Ancorar(marcaDaAba, new Vector2(0, 0), Vector2.zero, new Vector2(16, 16));
            marcaDaAba.localRotation = Quaternion.Euler(0, 0, 45);
            marcaDaAba.gameObject.SetActive(!TemaVisual.Arte("AbaAtiva", 34));

            cristais = Pilula("Cristais", topo, "MoedaCristal", new Vector2(-104, 0));
            recursos = Pilula("Ouro", topo, "MoedaOuro", new Vector2(-104 - 290, 0));

            var sair = KitDeInterface.Painel("Sair", topo, Color.white, false);
            sair.sprite = TemaVisual.Arte("BotaoFechar");
            KitDeInterface.Ancorar(sair.rectTransform, new Vector2(1, 0.5f), new Vector2(-20, 0), new Vector2(64, 64));
            var botaoSair = sair.gameObject.AddComponent<Button>();
            botaoSair.onClick.AddListener(Fechar);
            MicrointeracaoDoBotao.Em(botaoSair);
        }

        // Contador de moeda: pílula escura com o ícone da moeda à esquerda e o valor
        static Text Pilula(string nome, Transform pai, string moeda, Vector2 posicao)
        {
            var fundo = KitDeInterface.Painel(nome, pai, Color.white, false);
            // sem arte própria de pílula: a placa da aba, escurecida
            fundo.sprite = TemaVisual.Arte("Pilula", 24) ?? TemaVisual.Arte("AbaNormal", 34);
            fundo.type = Image.Type.Sliced;
            if (fundo.sprite && fundo.sprite.name != "Pilula") fundo.color = new Color(0.6f, 0.6f, 0.65f);
            fundo.raycastTarget = false;
            KitDeInterface.Ancorar(fundo.rectTransform, new Vector2(1, 0.5f), posicao, new Vector2(270, 56));
            var icone = KitDeInterface.Painel("Moeda", fundo.transform, Color.white, false);
            icone.sprite = TemaVisual.Arte(moeda);
            icone.raycastTarget = false;
            KitDeInterface.Ancorar(icone.rectTransform, new Vector2(1, 0.5f), new Vector2(-6, 0), new Vector2(48, 48));
            var t = KitDeInterface.Texto("Valor", fundo.transform, EstiloDeTexto.Numero.Com(TemaVisual.Ouro), TextAnchor.MiddleRight);
            KitDeInterface.Esticar((RectTransform)t.transform);
            ((RectTransform)t.transform).offsetMin = new Vector2(18, 0);
            ((RectTransform)t.transform).offsetMax = new Vector2(-60, 0);
            return t;
        }

        void MontarColuna()
        {
            coluna = Faixa("Coluna", tela, TemaVisual.Cor(PaletaDoJogo.Breu, 0.55f));
            coluna.anchorMin = new Vector2(0, 0);
            coluna.anchorMax = new Vector2(0, 1);
            coluna.pivot = new Vector2(0, 0.5f);
            coluna.offsetMin = new Vector2(0, AlturaDoRodape);
            coluna.offsetMax = new Vector2(LarguraDaColuna, -AlturaDoTopo);
            var borda = Faixa("Borda", coluna, TemaVisual.LinhaApagada);
            borda.anchorMin = new Vector2(1, 0);
            borda.anchorMax = new Vector2(1, 1);
            borda.pivot = new Vector2(1, 0.5f);
            borda.offsetMin = new Vector2(-2, 0);
            borda.offsetMax = Vector2.zero;

            // brasão gravado bem apagado no fundo da coluna
            var brasao = KitDeInterface.Painel("Brasão", coluna, new Color(1, 1, 1, 0.12f), false);
            brasao.sprite = TemaVisual.Arte("Brasao", 0, false);
            brasao.raycastTarget = false;
            brasao.preserveAspect = true;
            KitDeInterface.Ancorar(brasao.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 60), new Vector2(320, 380));
            brasao.gameObject.SetActive(brasao.sprite);

            // título no estandarte azul
            var estandarte = KitDeInterface.Painel("Estandarte", coluna, Color.white, false);
            estandarte.sprite = TemaVisual.Arte("Estandarte", 60);
            estandarte.type = Image.Type.Sliced;
            estandarte.raycastTarget = false;
            KitDeInterface.Ancorar(estandarte.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -24), new Vector2(LarguraDaColuna - 24, 110));
            tituloDaColuna = KitDeInterface.Texto("Titulo", estandarte.transform, EstiloDeTexto.Titulo.Com(TemaVisual.Ouro), TextAnchor.MiddleCenter);
            KitDeInterface.Esticar((RectTransform)tituloDaColuna.transform);

            for (int i = 0; i < listas.Length; i++)
            {
                listas[i] = KitDeInterface.Novo($"Lista {RegrasDoMenu.Nomes[i]}", coluna);
                Esticar(listas[i], 0, 0, 0, 160);
                listas[i].gameObject.SetActive(false);
            }
        }

        void MontarRodape()
        {
            var rodape = Barra("Rodape", tela, TemaVisual.Cor(PaletaDoJogo.Breu, 0.9f), false, AlturaDoRodape);
            var filete = Barra("Filete", rodape, TemaVisual.Linha, true, 2);
            filete.anchoredPosition = Vector2.zero;
            var dica = KitDeInterface.Texto("Comandos", rodape, EstiloDeTexto.Corpo.Com(negrito: true), TextAnchor.MiddleRight);
            KitDeInterface.Ancorar((RectTransform)dica.transform, new Vector2(1, 0.5f), new Vector2(-40, 0), new Vector2(1400, 40));
            dica.text = $"<color={TemaVisual.HexOuro}>Q E</color>  CATEGORIA        <color={TemaVisual.HexOuro}>W S</color>  SISTEMA        <color={TemaVisual.HexOuro}>ESC</color>  SAIR";
            dica.supportRichText = true;
        }

        // Item da coluna: ícone pequeno e nome; o atual ganha a faixa clara com texto escuro
        void MontarItem(Entrada e)
        {
            var fundo = KitDeInterface.Painel($"Item {e.Titulo}", listas[(int)e.Categoria], TemaVisual.Invisivel, false);
            e.Fundo = fundo;
            e.Item = (RectTransform)fundo.transform;
            fundo.gameObject.AddComponent<Button>().onClick.AddListener(() => e.Abrir());
            e.Botao.Rect.SetParent(e.Item, false);
            KitDeInterface.Ancorar(e.Botao.Rect, new Vector2(0, 0.5f), new Vector2(26, 0), new Vector2(58, 58));
            e.Botao.Rotulo.gameObject.SetActive(false);
            fundo.type = Image.Type.Sliced;
            e.Nome = KitDeInterface.Texto("Nome", e.Item, EstiloDeTexto.Subtitulo.Com(TemaVisual.Texto), TextAnchor.MiddleLeft);
            KitDeInterface.Ancorar((RectTransform)e.Nome.transform, new Vector2(0, 0.5f), new Vector2(104, 0), new Vector2(LarguraDaColuna - 170, 50));
            e.Nome.text = e.Titulo;

            var selo = KitDeInterface.Painel("Pendencias", e.Item, TemaVisual.Negativo, false);
            selo.sprite = TemaVisual.Circulo;
            selo.raycastTarget = false;
            KitDeInterface.Ancorar((RectTransform)selo.transform, new Vector2(1, 0.5f), new Vector2(-30, 0), new Vector2(30, 30));
            e.TextoDoSelo = KitDeInterface.Texto("Quantas", selo.transform, EstiloDeTexto.Legenda.Com(TemaVisual.Branco, true), TextAnchor.MiddleCenter);
            KitDeInterface.Esticar((RectTransform)e.TextoDoSelo.transform);
            e.Selo = selo.gameObject;
            e.Selo.SetActive(false);
        }

        public BotaoDeIcone Adicionar(CategoriaDoMenu categoria, int ordem, IconeDoHud icone, string titulo, TipoDePendencia? tipo, Action abrir, bool janela = true)
        {
            var b = new BotaoDeIcone($"Icone {titulo}", transform, icone, titulo, 58, abrir);
            var e = new Entrada { Botao = b, Ordem = ordem, Tipo = tipo, Categoria = categoria, Titulo = titulo, Abrir = abrir, Janela = janela };
            MontarItem(e);
            entradas.Add(e);
            entradas.Sort((x, y) => x.Ordem.CompareTo(y.Ordem));
            return b;
        }

        // A janela pede para entrar na área de conteúdo: encolhe se não couber, nunca cresce
        public void Encaixar(RectTransform painel, Vector2 tamanho)
        {
            var area = new Vector2(1920 - LarguraDaColuna - 80, 1080 - AlturaDoTopo - AlturaDoRodape - 40);
            float escala = Mathf.Min(1f, area.x / tamanho.x, area.y / tamanho.y);
            painel.localScale = Vector3.one * escala;
            KitDeInterface.Ancorar(painel, new Vector2(0.5f, 0.5f), new Vector2((LarguraDaColuna + 40 - 40) / 2f, (AlturaDoRodape - AlturaDoTopo) / 2f), tamanho);
        }

        // O botão abre o menu na categoria dele; apertado de novo com o menu nela, fecha
        public void Alternar(CategoriaDoMenu alvo)
        {
            if (Aberto && RegrasDoMenu.DoHeroi(alvo) == RegrasDoMenu.DoHeroi(Categoria)) { Fechar(); return; }
            Abrir(alvo);
        }

        public void Abrir(CategoriaDoMenu alvo)
        {
            MostrarTela();
            Mostrar((int)alvo, true);
        }

        void MostrarTela()
        {
            if (Aberto) return;
            tela.gameObject.SetActive(true);
            tela.SetAsLastSibling();
            inicioDaAbertura = Time.unscaledTime;
            JanelaDoJogo.MenuAberto = true;
        }

        // Uma janela abriu (pela coluna, por Q/E ou pela tecla dela): o menu vai para a categoria dela e marca o item
        public void Focar(BotaoDeIcone botao)
        {
            var e = entradas.Find(x => x.Botao == botao);
            if (e == null) return;
            MostrarTela();
            if ((int)e.Categoria != categoria || !listas[categoria].gameObject.activeSelf) Mostrar((int)e.Categoria, false);
            focada = e;
            vazio.gameObject.SetActive(false);
            inicioDaTroca = Time.unscaledTime;
            PintarItens();
        }

        public void Fechar()
        {
            if (!Aberto) return;
            tela.gameObject.SetActive(false);
            JanelaDoJogo.MenuAberto = false;
            focada = null;
            JanelaDoJogo.FecharAberta();
            DestacarBotoes();
        }

        // troca de cena com o menu aberto (portão da cidade) não pode deixar a câmera travada
        void OnDisable() => JanelaDoJogo.MenuAberto = false;

        void DestacarBotoes()
        {
            heroi.Destacar(Aberto && RegrasDoMenu.DoHeroi(Categoria));
            mundo.Destacar(Aberto && !RegrasDoMenu.DoHeroi(Categoria));
        }

        // Troca de categoria; com abrirPrimeiro, já abre o primeiro sistema dela
        void Mostrar(int nova, bool abrirPrimeiro)
        {
            categoria = nova;
            for (int i = 0; i < listas.Length; i++) listas[i].gameObject.SetActive(i == categoria);
            for (int i = 0; i < abas.Length; i++)
            {
                bool atual = i == categoria;
                abas[i].color = atual ? TemaVisual.TextoEscuro : TemaVisual.Texto;
                fundosDasAbas[i].sprite = TemaVisual.Arte(atual ? "AbaAtiva" : "AbaNormal", 34);
            }
            alvoDaMarca = 96 + categoria * LarguraDaAba + (LarguraDaAba - 4) / 2f;
            tituloDaColuna.text = RegrasDoMenu.Nomes[categoria];
            Organizar();
            DestacarBotoes();
            if (!abrirPrimeiro) return;

            Entrada primeira = null;
            foreach (var e in visiveis) if (e.Janela) { primeira = e; break; }
            if (primeira != null) primeira.Abrir();
            else
            {
                JanelaDoJogo.FecharAberta();
                focada = null;
                vazio.gameObject.SetActive(true);
                PintarItens();
            }
        }

        // Itens da coluna: só os sistemas liberados, um embaixo do outro
        void Organizar()
        {
            visiveis.Clear();
            foreach (var e in entradas)
            {
                bool liberado = e.Botao.Rect.gameObject.activeSelf;
                if (e.Item.gameObject.activeSelf != liberado) e.Item.gameObject.SetActive(liberado);
                if ((int)e.Categoria == categoria && liberado) visiveis.Add(e);
            }
            for (int i = 0; i < visiveis.Count; i++)
            {
                var rt = visiveis[i].Item;
                rt.anchorMin = new Vector2(0, 1);
                rt.anchorMax = new Vector2(1, 1);
                rt.pivot = new Vector2(0.5f, 1);
                rt.anchoredPosition = new Vector2(0, -i * (AlturaDoItem + 6));
                rt.sizeDelta = new Vector2(-2, AlturaDoItem);
            }
        }

        void PintarItens()
        {
            foreach (var e in entradas)
            {
                bool atual = e == focada;
                // o atual ganha a faixa dourada com setas
                e.Fundo.sprite = atual ? TemaVisual.Arte("FaixaDeSelecao", 36) : null;
                e.Fundo.color = atual ? Color.white : TemaVisual.Invisivel;
                e.Nome.color = atual ? Escuro : TemaVisual.Texto;
            }
        }

        void Update()
        {
            if (!Aberto) { LerTecla(); return; }

            // o menu existe em volta de um sistema: fechou o sistema (Esc, tecla dele), fecha o menu
            if (focada != null && !JanelaDoJogo.AlgumaAberta) { Fechar(); return; }

            float a = RegrasDoMenu.Suavizar((Time.unscaledTime - inicioDaAbertura) / DuracaoDaAbertura);
            grupo.alpha = a;
            tela.localScale = Vector3.one * Mathf.Lerp(1.03f, 1f, a);

            // o item atual desliza um pouco para a direita ao ser escolhido
            float t = RegrasDoMenu.Suavizar((Time.unscaledTime - inicioDaTroca) / DuracaoDaTroca);
            foreach (var e in visiveis)
            {
                float x = e == focada ? 14 * t : 0;
                if (!Mathf.Approximately(e.Nome.rectTransform.anchoredPosition.x, 104 + x)) e.Nome.rectTransform.anchoredPosition = new Vector2(104 + x, 0);
            }
            float mx = Mathf.Lerp(marcaDaAba.anchoredPosition.x, alvoDaMarca, 1 - Mathf.Exp(-Time.unscaledDeltaTime * 18));
            marcaDaAba.anchoredPosition = new Vector2(mx, 0);

            LerTecla();
            if (Aberto && (KitDeInterface.Teclado?.escapeKey.wasPressedThisFrame == true || (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame))) Fechar();
        }

        void LerTecla()
        {
            var k = KitDeInterface.Teclado;
            var g = Gamepad.current;
            if ((k != null && k[Tecla].wasPressedThisFrame) || (g != null && g.startButton.wasPressedThisFrame))
            {
                if (Aberto) Fechar(); else Abrir(Categoria);
                return;
            }
            if (!Aberto) return;

            if ((k != null && k.qKey.wasPressedThisFrame) || (g != null && g.leftShoulder.wasPressedThisFrame)) Mostrar(RegrasDoMenu.Vizinha(categoria, -1, RegrasDoMenu.Categorias), true);
            else if ((k != null && k.eKey.wasPressedThisFrame) || (g != null && g.rightShoulder.wasPressedThisFrame)) Mostrar(RegrasDoMenu.Vizinha(categoria, 1, RegrasDoMenu.Categorias), true);

            int passo = 0;
            if ((k != null && k.wKey.wasPressedThisFrame) || (g != null && g.dpad.up.wasPressedThisFrame)) passo = -1;
            if ((k != null && k.sKey.wasPressedThisFrame) || (g != null && g.dpad.down.wasPressedThisFrame)) passo = 1;
            if (passo == 0 || visiveis.Count < 2) return;
            int atual = Math.Max(0, visiveis.IndexOf(focada));
            for (int i = 1; i <= visiveis.Count; i++)
            {
                var e = visiveis[RegrasDoMenu.Vizinha(atual, passo * i, visiveis.Count)];
                if (e.Janela) { e.Abrir(); return; }
            }
        }

        // A janela aberta informa os recursos do jogador para o canto do topo
        public void Recursos(double ouro, long cristais)
        {
            var texto = $"{ouro}|{cristais}";
            if (texto == recursosMostrados) return;
            recursosMostrados = texto;
            recursos.text = $"Ouro {FormatadorDeNumeros.Formatar(ouro)}";
            this.cristais.text = $"Cristais {FormatadorDeNumeros.Formatar(cristais)}";
        }

        public void Pendencias(List<Pendencia> lista)
        {
            int doHeroi = 0, doMundo = 0;
            Array.Clear(selosDaCategoria, 0, selosDaCategoria.Length);
            foreach (var e in entradas)
            {
                int n = e.Tipo.HasValue && e.Botao.Rect.gameObject.activeSelf ? RegrasDasPendencias.Quantas(lista, e.Tipo.Value) : 0;
                if (e.Selo.activeSelf != n > 0) e.Selo.SetActive(n > 0);
                if (n > 0) e.TextoDoSelo.text = RegrasDasPendencias.Selo(n);
                selosDaCategoria[(int)e.Categoria] += n;
                if (RegrasDoMenu.DoHeroi(e.Categoria)) doHeroi += n; else doMundo += n;
            }
            heroi.Selo(doHeroi);
            mundo.Selo(doMundo);
            for (int i = 0; i < abas.Length; i++)
            {
                if (contagemMostrada[i] == selosDaCategoria[i]) continue;
                contagemMostrada[i] = selosDaCategoria[i];
                string nome = RegrasDoMenu.Nomes[i].ToUpperInvariant();
                abas[i].text = selosDaCategoria[i] > 0 ? $"{nome}  •{selosDaCategoria[i]}" : nome;
            }
            if (Aberto) Organizar();
        }
    }
}
