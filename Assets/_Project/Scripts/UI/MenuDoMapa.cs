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
        const float TamanhoDoBotao = 72, Passo = 104, Margem = 24;
        const float AlturaDoTopo = 84, AlturaDoRodape = 70, LarguraDaColuna = 440, AlturaDoItem = 84, LarguraDaAba = 270;
        const float DuracaoDaTroca = 0.25f, DuracaoDaAbertura = 0.2f;
        const Key Tecla = Key.Tab;
        static readonly Color Apagado = new Color(0.62f, 0.6f, 0.55f);
        static readonly Color Escuro = new Color(0.08f, 0.07f, 0.06f);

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
        Text tituloDaColuna, recursos, vazio;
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
            var caixa = KitDeInterface.Painel(nome, pai, new Color(1, 1, 1, 0.06f), false);
            caixa.raycastTarget = false;
            KitDeInterface.Ancorar((RectTransform)caixa.transform, ancora, posicao, new Vector2(54, 44));
            var borda = KitDeInterface.Painel("Borda", caixa.transform, new Color(0.75f, 0.72f, 0.65f, 0.5f), false);
            borda.raycastTarget = false;
            KitDeInterface.Ancorar((RectTransform)borda.transform, new Vector2(0.5f, 0), Vector2.zero, new Vector2(54, 2));
            var t = KitDeInterface.Texto("Letra", caixa.transform, 22, KitDeInterface.TextoClaro, TextAnchor.MiddleCenter, true);
            KitDeInterface.Esticar((RectTransform)t.transform);
            t.text = letra;
            return t;
        }

        void Montar(RectTransform raiz)
        {
            // fundo quase opaco: o mapa some, como no menu de pausa
            tela = (RectTransform)KitDeInterface.Painel("Tela", raiz, new Color(0.035f, 0.04f, 0.05f, 0.97f), false).transform;
            KitDeInterface.Esticar(tela);
            grupo = tela.gameObject.AddComponent<CanvasGroup>();
            var luz = KitDeInterface.Painel("Luz", tela, new Color(0.35f, 0.42f, 0.5f, 0.10f), false);
            luz.sprite = TemaVisual.Circulo;
            luz.raycastTarget = false;
            KitDeInterface.Ancorar((RectTransform)luz.transform, new Vector2(0.62f, 0.5f), Vector2.zero, new Vector2(1700, 1300));

            MontarColuna();
            conteudo = KitDeInterface.Novo("Conteudo", tela);
            Esticar(conteudo, LarguraDaColuna + 40, AlturaDoRodape + 20, 40, AlturaDoTopo + 20);
            vazio = KitDeInterface.Texto("Vazio", conteudo, 28, Apagado, TextAnchor.MiddleCenter);
            KitDeInterface.Esticar((RectTransform)vazio.transform);
            vazio.text = "Nada liberado aqui ainda.\nAvance na campanha.";
            MontarTopo();
            MontarRodape();

            heroi = new BotaoDeIcone("Botao Heroi", transform, IconeDoHud.Heroi, "Herói", TamanhoDoBotao, () => Alternar(CategoriaDoMenu.Equipamento));
            KitDeInterface.Ancorar(heroi.Rect, new Vector2(1, 1), new Vector2(-Margem, -Margem), Vector2.one * TamanhoDoBotao);
            mundo = new BotaoDeIcone("Botao Mundo", transform, IconeDoHud.Guilda, "Mundo", TamanhoDoBotao, () => Alternar(CategoriaDoMenu.Mundo));
            KitDeInterface.Ancorar(mundo.Rect, new Vector2(1, 1), new Vector2(-Margem, -Margem - Passo), Vector2.one * TamanhoDoBotao);

            tela.gameObject.SetActive(false);
        }

        void MontarTopo()
        {
            var topo = Barra("Topo", tela, new Color(0, 0, 0, 0.9f), true, AlturaDoTopo);
            var filete = Barra("Filete", topo, new Color(0.55f, 0.45f, 0.25f, 0.8f), false, 2);
            filete.anchoredPosition = Vector2.zero;

            Teclinha("Q", topo, "Q", new Vector2(0, 0.5f), new Vector2(22, 0));
            for (int i = 0; i < RegrasDoMenu.Categorias; i++)
            {
                int c = i;
                fundosDasAbas[i] = KitDeInterface.Painel($"Aba {RegrasDoMenu.Nomes[i]}", topo, new Color(1, 1, 1, 0), false);
                var rt = (RectTransform)fundosDasAbas[i].transform;
                KitDeInterface.Ancorar(rt, new Vector2(0, 0.5f), new Vector2(96 + i * LarguraDaAba, 0), new Vector2(LarguraDaAba - 4, AlturaDoTopo));
                fundosDasAbas[i].gameObject.AddComponent<Button>().onClick.AddListener(() => Mostrar(c, true));
                var divisoria = Faixa("Divisoria", rt, new Color(0.5f, 0.45f, 0.35f, 0.5f));
                KitDeInterface.Ancorar(divisoria, new Vector2(1, 0.5f), new Vector2(2, 0), new Vector2(2, 34));
                abas[i] = KitDeInterface.Texto("Nome", rt, 26, Apagado, TextAnchor.MiddleCenter, true);
                KitDeInterface.Esticar((RectTransform)abas[i].transform);
                abas[i].text = RegrasDoMenu.Nomes[i].ToUpperInvariant();
            }
            Teclinha("E", topo, "E", new Vector2(0, 0.5f), new Vector2(96 + RegrasDoMenu.Categorias * LarguraDaAba + 14, 0));

            // losango dourado sob a aba atual
            marcaDaAba = Faixa("Marca", topo, KitDeInterface.Dourado);
            KitDeInterface.Ancorar(marcaDaAba, new Vector2(0, 0), Vector2.zero, new Vector2(16, 16));
            marcaDaAba.localRotation = Quaternion.Euler(0, 0, 45);

            recursos = KitDeInterface.Texto("Recursos", topo, 26, KitDeInterface.Dourado, TextAnchor.MiddleRight, true);
            KitDeInterface.Ancorar((RectTransform)recursos.transform, new Vector2(1, 0.5f), new Vector2(-110, 0), new Vector2(620, 50));

            var sair = KitDeInterface.Botao("Sair", topo, "X", Fechar, 26);
            KitDeInterface.Ancorar((RectTransform)sair.transform, new Vector2(1, 0.5f), new Vector2(-24, 0), new Vector2(56, 56));
        }

        void MontarColuna()
        {
            coluna = Faixa("Coluna", tela, new Color(0, 0, 0, 0.55f));
            coluna.anchorMin = new Vector2(0, 0);
            coluna.anchorMax = new Vector2(0, 1);
            coluna.pivot = new Vector2(0, 0.5f);
            coluna.offsetMin = new Vector2(0, AlturaDoRodape);
            coluna.offsetMax = new Vector2(LarguraDaColuna, -AlturaDoTopo);
            var borda = Faixa("Borda", coluna, new Color(0.4f, 0.38f, 0.34f, 0.5f));
            borda.anchorMin = new Vector2(1, 0);
            borda.anchorMax = new Vector2(1, 1);
            borda.pivot = new Vector2(1, 0.5f);
            borda.offsetMin = new Vector2(-2, 0);
            borda.offsetMax = Vector2.zero;

            tituloDaColuna = KitDeInterface.Texto("Titulo", coluna, 44, KitDeInterface.TextoClaro, TextAnchor.MiddleCenter, true);
            KitDeInterface.Ancorar((RectTransform)tituloDaColuna.transform, new Vector2(0.5f, 1), new Vector2(0, -40), new Vector2(LarguraDaColuna - 40, 70));
            var linha = Faixa("Linha", coluna, new Color(0.55f, 0.45f, 0.25f, 0.7f));
            KitDeInterface.Ancorar(linha, new Vector2(0.5f, 1), new Vector2(0, -120), new Vector2(LarguraDaColuna - 120, 2));

            for (int i = 0; i < listas.Length; i++)
            {
                listas[i] = KitDeInterface.Novo($"Lista {RegrasDoMenu.Nomes[i]}", coluna);
                Esticar(listas[i], 0, 0, 0, 160);
                listas[i].gameObject.SetActive(false);
            }
        }

        void MontarRodape()
        {
            var rodape = Barra("Rodape", tela, new Color(0, 0, 0, 0.9f), false, AlturaDoRodape);
            var filete = Barra("Filete", rodape, new Color(0.55f, 0.45f, 0.25f, 0.6f), true, 2);
            filete.anchoredPosition = Vector2.zero;
            var dica = KitDeInterface.Texto("Comandos", rodape, 22, KitDeInterface.TextoClaro, TextAnchor.MiddleRight, true);
            KitDeInterface.Ancorar((RectTransform)dica.transform, new Vector2(1, 0.5f), new Vector2(-40, 0), new Vector2(1400, 40));
            dica.text = "<color=#FFCC52>Q E</color>  CATEGORIA        <color=#FFCC52>W S</color>  SISTEMA        <color=#FFCC52>ESC</color>  SAIR";
            dica.supportRichText = true;
        }

        // Item da coluna: ícone pequeno e nome; o atual ganha a faixa clara com texto escuro
        void MontarItem(Entrada e)
        {
            var fundo = KitDeInterface.Painel($"Item {e.Titulo}", listas[(int)e.Categoria], new Color(1, 1, 1, 0), false);
            e.Fundo = fundo;
            e.Item = (RectTransform)fundo.transform;
            fundo.gameObject.AddComponent<Button>().onClick.AddListener(() => e.Abrir());
            e.Botao.Rect.SetParent(e.Item, false);
            KitDeInterface.Ancorar(e.Botao.Rect, new Vector2(0, 0.5f), new Vector2(26, 0), new Vector2(58, 58));
            e.Botao.Rotulo.gameObject.SetActive(false);
            e.Nome = KitDeInterface.Texto("Nome", e.Item, 26, KitDeInterface.TextoClaro, TextAnchor.MiddleLeft, true);
            KitDeInterface.Ancorar((RectTransform)e.Nome.transform, new Vector2(0, 0.5f), new Vector2(104, 0), new Vector2(LarguraDaColuna - 170, 50));
            e.Nome.text = e.Titulo.ToUpperInvariant();

            var selo = KitDeInterface.Painel("Pendencias", e.Item, KitDeInterface.Vermelho, false);
            selo.sprite = TemaVisual.Circulo;
            selo.raycastTarget = false;
            KitDeInterface.Ancorar((RectTransform)selo.transform, new Vector2(1, 0.5f), new Vector2(-30, 0), new Vector2(30, 30));
            e.TextoDoSelo = KitDeInterface.Texto("Quantas", selo.transform, 17, Color.white, TextAnchor.MiddleCenter, true);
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
                abas[i].color = atual ? KitDeInterface.Dourado : Apagado;
                fundosDasAbas[i].color = atual ? new Color(1, 0.85f, 0.5f, 0.14f) : new Color(1, 1, 1, 0);
            }
            alvoDaMarca = 96 + categoria * LarguraDaAba + (LarguraDaAba - 4) / 2f;
            tituloDaColuna.text = RegrasDoMenu.Nomes[categoria].ToUpperInvariant();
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
                e.Fundo.color = atual ? new Color(0.86f, 0.84f, 0.8f, 0.95f) : new Color(1, 1, 1, 0);
                e.Nome.color = atual ? Escuro : KitDeInterface.TextoClaro;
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
            var texto = $"OURO  {FormatadorDeNumeros.Formatar(ouro)}      CRISTAIS  {FormatadorDeNumeros.Formatar(cristais)}";
            if (texto == recursosMostrados) return;
            recursosMostrados = texto;
            recursos.text = texto;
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
