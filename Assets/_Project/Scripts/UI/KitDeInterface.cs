using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace ALotOfDamage.UI
{
    // Peças da interface montadas por código: painel escuro com moldura dourada, textos com sombra,
    // botões e barras. Direção de arte inspirada no Legend Online (ver CLAUDE.md).
    public static class KitDeInterface
    {
        static Font fonte;
        // Fontes do jogo (licença OFL, em Art/UI/Resources/Fontes): EB Garamond no texto e Cinzel nos títulos;
        // sem elas, a serifada do sistema
        public static Font Fonte => fonte ? fonte : fonte = Resources.Load<Font>("Fontes/EBGaramond") ?? FonteSerifada() ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        static Font fonteDosTitulos;
        public static Font FonteDosTitulos => fonteDosTitulos ? fonteDosTitulos : fonteDosTitulos = Resources.Load<Font>("Fontes/Cinzel") ?? Fonte;

        static Font FonteSerifada()
        {
            var instaladas = Font.GetOSInstalledFontNames();
            foreach (var nome in new[] { "Georgia", "Palatino Linotype", "Book Antiqua", "Times New Roman", "Noto Serif" })
                if (Array.IndexOf(instaladas, nome) >= 0) return Font.CreateDynamicFontFromOSFont(nome, 32);
            return null;
        }

        // Canvas único da cena para a interface do jogo (separado do canvas dos controles de toque)
        public static RectTransform Canvas()
        {
            var existente = GameObject.Find("Interface");
            if (existente) return (RectTransform)existente.transform;

            var go = new GameObject("Interface", typeof(RectTransform));
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var escalador = go.AddComponent<CanvasScaler>();
            escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escalador.referenceResolution = new Vector2(1920, 1080);
            escalador.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();

            if (!UnityEngine.Object.FindAnyObjectByType<EventSystem>())
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            return (RectTransform)go.transform;
        }

        // Posiciona pelo canto/ponto de âncora (0..1); pivot igual à âncora
        public static RectTransform Ancorar(RectTransform rt, Vector2 ancora, Vector2 posicao, Vector2 tamanho)
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = ancora;
            rt.anchoredPosition = posicao;
            rt.sizeDelta = tamanho;
            return rt;
        }

        public static RectTransform Novo(string nome, Transform pai)
        {
            var go = new GameObject(nome, typeof(RectTransform));
            go.transform.SetParent(pai, false);
            return (RectTransform)go.transform;
        }

        public static Image Painel(string nome, Transform pai, Color? cor = null, bool moldura = true)
        {
            var rt = Novo(nome, pai);
            var img = rt.gameObject.AddComponent<Image>();
            if (moldura)
            {
                // moldura de ouro em pixel art (TemaVisual.Painel)
                img.sprite = TemaVisual.Painel;
                img.type = Image.Type.Sliced;
                img.color = Color.white;   // a moldura já vem com as cores da paleta; a cor pedida não tinge
            }
            else img.color = cor ?? TemaVisual.Fundo;
            return img;
        }

        // Placa leve do HUD: translúcida, sem moldura, para não competir com o cenário
        public static RectTransform Placa(string nome, Transform pai)
        {
            var img = Painel(nome, pai, Color.white, false);
            // a moldura fina do atlas, um pouco translúcida para o cenário aparecer; sem ela, a placa do Core
            var moldura = TemaVisual.MolduraDoHud;
            img.sprite = moldura ? moldura : TemaVisual.Placa;
            if (moldura) img.color = new Color(1, 1, 1, 0.92f);
            img.type = Image.Type.Sliced;
            img.raycastTarget = false;
            return (RectTransform)img.transform;
        }

        public static Image Icone(string nome, Transform pai, IconeDoHud icone)
        {
            var img = Painel(nome, pai, Color.white, false);
            img.sprite = IconesDoHud.Do(icone);
            img.raycastTarget = false;
            return img;
        }

        public static Text Texto(string nome, Transform pai, EstiloDeTexto estilo, TextAnchor alinhamento = TextAnchor.MiddleLeft)
        {
            var rt = Novo(nome, pai);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = estilo.DeTitulo ? FonteDosTitulos : Fonte;
            t.fontSize = estilo.Tamanho;
            t.color = estilo.Cor;
            t.alignment = alinhamento;
            // a Cinzel já é encorpada: negrito falso nela cola as letras
            t.fontStyle = estilo.Negrito && !estilo.DeTitulo ? FontStyle.Bold : FontStyle.Normal;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            var sombra = rt.gameObject.AddComponent<Shadow>();
            sombra.effectColor = TemaVisual.SombraDoTexto;
            sombra.effectDistance = new Vector2(estilo.Sombra, -estilo.Sombra);
            if (estilo.Contorno)
            {
                var contorno = rt.gameObject.AddComponent<Outline>();
                contorno.effectColor = TemaVisual.SombraDoTexto;
                contorno.effectDistance = new Vector2(1.5f, -1.5f);
            }
            return t;
        }

        // Botão azul (secundário) ou dourado (principal, a ação mais importante da tela)
        public static Button Botao(string nome, Transform pai, string rotulo, Action aoClicar, EstiloDeTexto estilo = null, bool principal = false)
        {
            var img = Painel(nome, pai, Color.white, false);
            img.sprite = principal ? TemaVisual.BotaoPrincipal : TemaVisual.Botao;
            img.type = Image.Type.Sliced;
            var botao = img.gameObject.AddComponent<Button>();
            // aceso e apertado pelo tom (a arte tem um desenho só por cor)
            botao.transition = Selectable.Transition.ColorTint;
            botao.colors = new ColorBlock
            {
                // a tinta só escurece: o normal fica um pouco abaixo do branco para o aceso ter para onde subir
                normalColor = new Color(0.88f, 0.88f, 0.88f), highlightedColor = Color.white, selectedColor = new Color(0.88f, 0.88f, 0.88f),
                pressedColor = new Color(0.68f, 0.68f, 0.68f), disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.85f),
                colorMultiplier = 1f, fadeDuration = 0.08f,
            };
            botao.onClick.AddListener(() => aoClicar());

            MicrointeracaoDoBotao.Em(botao);

            var e = (estilo ?? EstiloDeTexto.Corpo).Com(principal ? TemaVisual.TextoEscuro : TemaVisual.Texto, true);
            var t = Texto("Rotulo", img.transform, e, TextAnchor.MiddleCenter);
            // o rótulo encolhe para caber e fica no meio da face do botão (o bisel de baixo é mais grosso)
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = 10;
            t.resizeTextMaxSize = e.Tamanho;
            t.alignByGeometry = true;
            var rt = (RectTransform)t.transform;
            Esticar(rt);
            // longe das pontas ornamentadas da arte
            rt.offsetMin = new Vector2(22, 6);
            rt.offsetMax = new Vector2(-22, -4);
            t.text = rotulo;
            return botao;
        }

        // Teclado do jogo: nulo enquanto o jogador digita num campo ou uma tela da nuvem está por cima
        public static Keyboard Teclado
        {
            get
            {
                if (SincroniaDaNuvem.Bloqueando) return null;
                var atual = EventSystem.current ? EventSystem.current.currentSelectedGameObject : null;
                return atual && atual.TryGetComponent<InputField>(out var campo) && campo.isFocused ? null : Keyboard.current;
            }
        }

        public static InputField Campo(string nome, Transform pai, string dica, bool secreto, int limite)
        {
            var img = Painel(nome, pai, Color.white, false);
            img.sprite = TemaVisual.FundoDaBarra;
            img.type = Image.Type.Sliced;
            var campo = img.gameObject.AddComponent<InputField>();
            Text Dentro(string n, Color cor)
            {
                var t = Texto(n, img.transform, EstiloDeTexto.Numero.Com(cor, false));
                t.supportRichText = false;
                t.horizontalOverflow = HorizontalWrapMode.Wrap;
                t.verticalOverflow = VerticalWrapMode.Truncate;
                var rt = (RectTransform)t.transform;
                Esticar(rt);
                rt.offsetMin = new Vector2(16, 4);
                rt.offsetMax = new Vector2(-16, -4);
                return t;
            }
            campo.textComponent = Dentro("Digitado", TemaVisual.Texto);
            campo.placeholder = Dentro("Dica", TemaVisual.TextoApagado);
            ((Text)campo.placeholder).text = dica;
            campo.characterLimit = limite;
            campo.contentType = secreto ? InputField.ContentType.Password : InputField.ContentType.Standard;
            campo.navigation = new Navigation { mode = Navigation.Mode.None };
            return campo;
        }

        public static void Esticar(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        public static Barra NovaBarra(string nome, Transform pai, Color cor)
        {
            var fundo = Painel(nome, pai, Color.white, false);
            fundo.sprite = TemaVisual.FundoDaBarra;
            fundo.type = Image.Type.Sliced;
            var cheio = Painel("Cheio", fundo.transform, cor, false);
            var rt = (RectTransform)cheio.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = new Vector2(0, 1);
            // o preenchimento fica dentro do filete da moldura
            rt.offsetMin = new Vector2(3, 3);
            rt.offsetMax = new Vector2(-3, -3);
            return new Barra(fundo, rt);
        }
    }

    public class Barra
    {
        public readonly Image Fundo;
        readonly RectTransform cheio;
        float atual = -1;

        public Barra(Image fundo, RectTransform cheio)
        {
            Fundo = fundo;
            this.cheio = cheio;
        }

        public RectTransform Rect => (RectTransform)Fundo.transform;

        public void Definir(float fracao)
        {
            fracao = Mathf.Clamp01(fracao);
            if (Mathf.Approximately(fracao, atual)) return;
            atual = fracao;
            cheio.anchorMax = new Vector2(fracao, 1);
        }
    }
}
