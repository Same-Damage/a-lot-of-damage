using System;
using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ALotOfDamage.UI
{
    // Barra inferior da batalha, desenhada em pixel art como uma peça só (DesenhosDaInterface): orbe de vida à
    // esquerda, casas 1 a 5 (três habilidades, ultimate e uma vaga), Z e X com as habilidades do follower, orbe do
    // recurso da classe à direita e o botão Auto. Só desenha e repassa os toques; quem decide é o combate.
    public class BarraDeBatalha
    {
        public const int CasasNumeradas = 5;
        public const int CasaDaUltimate = 3;
        const float E = SpriteDeDesenho.Escala;

        static readonly Color CorDaVida = SpriteDeDesenho.Hex(0xd0202c);
        static readonly Color CorDoVidroVazio = SpriteDeDesenho.Hex(0x2a2024);

        static Sprite barra, botao, botaoAceso, branco;

        readonly Orbe vida, recurso;
        readonly CasaDaBarra[] casas = new CasaDaBarra[CasasNumeradas];
        readonly CasaDaBarra[] doFollower = new CasaDaBarra[2];
        readonly Image auto;
        readonly Text rotuloDoAuto;

        public BarraDeBatalha(Transform canvas, string[] nomes, IconeDoHud[] icones, Action<int> usar, Action ultimate,
            string[] nomesDoFollower, IconeDoHud[] iconesDoFollower, Action<int> usarDoFollower, Color corDoRecurso, Action alternarAuto)
        {
            var raiz = KitDeInterface.Novo("Barra de Batalha", canvas);
            KitDeInterface.Ancorar(raiz, new Vector2(0.5f, 0), new Vector2(-40, 8),
                new Vector2(DesenhosDaInterface.Largura, DesenhosDaInterface.Altura) * E);

            // o líquido fica atrás da barra e aparece pelo vidro vazado do engaste
            vida = new Orbe("Vida", raiz, DesenhosDaInterface.OrbeEsquerdoX, CorDaVida);
            recurso = new Orbe("Recurso", raiz, DesenhosDaInterface.OrbeDireitoX, corDoRecurso);

            var imagem = Imagem("Moldura", raiz, barra ? barra : barra = SpriteDeDesenho.Criar(DesenhosDaInterface.Barra(), PaletaDaBarra()));
            Colocar(imagem.rectTransform, DesenhosDaInterface.Largura / 2f - 0.5f, DesenhosDaInterface.Altura / 2f - 0.5f,
                new Vector2(DesenhosDaInterface.Largura, DesenhosDaInterface.Altura));

            vida.Numero(raiz);
            recurso.Numero(raiz);

            var x = DesenhosDaInterface.CasasX;
            for (int i = 0; i < CasasNumeradas; i++)
            {
                int qual = i;
                Action aoTocar = i < nomes.Length ? () => usar(qual) : i == CasaDaUltimate ? ultimate : (Action)null;
                var icone = i < nomes.Length ? icones[i] : i == CasaDaUltimate ? IconeDoHud.Ultimate : (IconeDoHud?)null;
                casas[i] = new CasaDaBarra("Casa " + (i + 1), raiz, x[i], icone, (i + 1).ToString(), false, aoTocar);
            }
            for (int i = 0; i < 2; i++)
            {
                int qual = i;
                bool tem = nomesDoFollower != null && i < nomesDoFollower.Length;
                doFollower[i] = new CasaDaBarra(i == 0 ? "Z" : "X", raiz, x[CasasNumeradas + i], tem ? iconesDoFollower[i] : (IconeDoHud?)null,
                    i == 0 ? "Z" : "X", true, tem ? () => usarDoFollower(qual) : (Action)null);
            }

            // Auto: botão redondo em pixel art à direita da barra
            if (!botao) botao = SpriteDeDesenho.Criar(DesenhosDaInterface.BotaoRedondo(), PaletaDaBarra());
            if (!botaoAceso) botaoAceso = SpriteDeDesenho.Criar(DesenhosDaInterface.BotaoRedondo(), PaletaAcesa());
            auto = Imagem("Auto", raiz, botao);
            auto.raycastTarget = true;
            Colocar(auto.rectTransform, DesenhosDaInterface.Largura + 22, 24, Vector2.one * DesenhosDaInterface.LadoDoBotao);
            var b = auto.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            b.navigation = new Navigation { mode = Navigation.Mode.None };
            b.onClick.AddListener(() => alternarAuto());
            rotuloDoAuto = KitDeInterface.Texto("Rotulo", auto.rectTransform, EstiloDeTexto.Numero, TextAnchor.MiddleCenter);
            KitDeInterface.Esticar((RectTransform)rotuloDoAuto.transform);
            rotuloDoAuto.text = "Auto";
        }

        internal static Color[] PaletaDaBarra()
        {
            var p = new Color[Tons.Quantidade];
            p[Tons.Contorno] = SpriteDeDesenho.Hex(0x120907);
            p[Tons.Base] = SpriteDeDesenho.Hex(0x34323d);
            p[Tons.BaseSombra] = SpriteDeDesenho.Hex(0x1b1a21);
            p[Tons.BaseLuz] = SpriteDeDesenho.Hex(0x57546a);
            p[Tons.Segunda] = SpriteDeDesenho.Hex(0x8f5c24);
            p[Tons.SegundaSombra] = SpriteDeDesenho.Hex(0x4b2d10);
            p[Tons.Pele] = SpriteDeDesenho.Hex(0x0e0b12);
            p[Tons.PeleSombra] = SpriteDeDesenho.Hex(0x060409);
            p[Tons.Dourado] = SpriteDeDesenho.Hex(0xd9a441);
            p[Tons.Brilho] = SpriteDeDesenho.Hex(0xffe6a3);
            p[Tons.Arma] = SpriteDeDesenho.Hex(0xb0182c);
            p[Tons.ArmaLuz] = SpriteDeDesenho.Hex(0xff5a62);
            p[Tons.Branco] = SpriteDeDesenho.Hex(0xfff6d8);
            return p;
        }

        // Botão ligado: o miolo de ferro vira brasa
        static Color[] PaletaAcesa()
        {
            var p = PaletaDaBarra();
            p[Tons.Base] = SpriteDeDesenho.Hex(0x9a5a14);
            p[Tons.BaseSombra] = SpriteDeDesenho.Hex(0x5a300a);
            p[Tons.BaseLuz] = SpriteDeDesenho.Hex(0xe8a23a);
            return p;
        }

        static Color[] PaletaDoVidro(Color cor)
        {
            var p = new Color[Tons.Quantidade];
            p[Tons.BaseSombra] = cor * 0.38f;
            p[Tons.Base] = cor * 0.72f;
            p[Tons.BaseLuz] = Color.Lerp(cor, Color.white, 0.18f);
            p[Tons.Brilho] = Color.Lerp(cor, Color.white, 0.55f);
            p[Tons.Branco] = Color.white;
            for (int i = 0; i < p.Length; i++) p[i].a = i == Tons.Branco ? 0.9f : 1;
            return p;
        }

        // Pixel (x, y) do desenho da barra para a posição no canvas, a partir do pé da barra
        static void Colocar(RectTransform rt, float px, float py, Vector2 tamanhoEmPixels)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2((px + 0.5f - DesenhosDaInterface.Largura / 2f) * E, (py + 0.5f) * E);
            rt.sizeDelta = tamanhoEmPixels * E;
        }

        static Image Imagem(string nome, RectTransform pai, Sprite sprite)
        {
            var img = KitDeInterface.Painel(nome, pai, Color.white, false);
            img.sprite = sprite;
            img.type = Image.Type.Simple;
            img.raycastTarget = false;
            return img;
        }

        static Sprite Branco => branco ? branco : branco = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 100 / E);

        public void Vida(double atual, double maxima, string texto) => vida.Definir((float)(Math.Max(0, atual) / maxima), texto);

        public void Recurso(double atual, double maximo, string texto) => recurso.Definir((float)(atual / maximo), texto);

        // cinza enquanto recarrega ou sem recurso
        public void Recarga(int casa, float fracao, bool podePagar) => casas[casa].Definir(fracao, podePagar && fracao <= 0, -1);

        public void Ultimate(float carga) => casas[CasaDaUltimate].Definir(1 - carga / 100f, carga >= 100, -1);

        public void RecargaDoFollower(int i, float fracao, float segundos) =>
            doFollower[i].Definir(fracao, fracao <= 0, fracao > 0 ? Mathf.CeilToInt(segundos) : 0);

        public void Auto(bool ligado)
        {
            auto.sprite = ligado ? botaoAceso : botao;
            rotuloDoAuto.color = ligado ? TemaVisual.Ouro : TemaVisual.Texto;
        }

        // Líquido do orbe: o vidro vazio por trás e o cheio por cima, que baixa de cima para baixo
        class Orbe
        {
            readonly int x;
            readonly Image liquido;
            Text numero;
            float mostrada = -1;

            public Orbe(string nome, RectTransform pai, int x, Color cor)
            {
                this.x = x;
                int lado = DesenhosDaInterface.RaioDoVidro * 2 + 1;
                var vidro = DesenhosDaInterface.Vidro();
                var vazio = Imagem(nome + " vazio", pai, SpriteDeDesenho.Criar(vidro, PaletaDoVidro(CorDoVidroVazio)));
                Colocar(vazio.rectTransform, x, DesenhosDaInterface.OrbeY, Vector2.one * lado);
                liquido = Imagem(nome, pai, SpriteDeDesenho.Criar(vidro, PaletaDoVidro(cor)));
                liquido.type = Image.Type.Filled;
                liquido.fillMethod = Image.FillMethod.Vertical;
                Colocar(liquido.rectTransform, x, DesenhosDaInterface.OrbeY, Vector2.one * lado);
            }

            // o número fica na plaqueta do pedestal, por cima da moldura
            public void Numero(RectTransform pai)
            {
                numero = KitDeInterface.Texto("Numero", pai, EstiloDeTexto.Corpo.Com(negrito: true), TextAnchor.MiddleCenter);
                Colocar((RectTransform)numero.transform, x, DesenhosDaInterface.PlaquetaY, new Vector2(38, 8));
            }

            public void Definir(float fracao, string texto)
            {
                if (!Mathf.Approximately(fracao, mostrada))
                {
                    mostrada = fracao;
                    liquido.fillAmount = Mathf.Clamp01(fracao);
                }
                if (numero.text != texto) numero.text = texto;
            }
        }

        // Toque, ícone, sombra de recarga, tecla e contador por cima de uma casa desenhada na barra
        class CasaDaBarra
        {
            readonly Image icone, sombra;
            readonly Text contador;
            float fracaoMostrada = -1;
            int estado = -1, segundosMostrados = -1;

            public CasaDaBarra(string nome, RectTransform pai, int x, IconeDoHud? desenho, string tecla, bool comContador, Action aoTocar)
            {
                int n = DesenhosDaInterface.LadoDaCasa;
                float cx = x + n / 2f - 0.5f, cy = DesenhosDaInterface.CasaY + n / 2f - 0.5f;
                var alvo = Imagem(nome, pai, Branco);
                alvo.color = Color.clear;
                Colocar(alvo.rectTransform, cx, cy, Vector2.one * n);
                if (aoTocar != null)
                {
                    alvo.raycastTarget = true;
                    var botao = alvo.gameObject.AddComponent<Button>();
                    botao.transition = Selectable.Transition.None;
                    botao.navigation = new Navigation { mode = Navigation.Mode.None };
                    botao.onClick.AddListener(() => aoTocar());
                }
                var rt = alvo.rectTransform;

                if (desenho.HasValue)
                {
                    icone = KitDeInterface.Icone("Icone", rt, desenho.Value);
                    icone.raycastTarget = false;
                    KitDeInterface.Ancorar((RectTransform)icone.transform, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.one * (n - 4) * E);
                }

                sombra = Imagem("Recarga", rt, Branco);
                sombra.color = TemaVisual.Cor(PaletaDoJogo.Breu, 0.72f);
                sombra.type = Image.Type.Filled;
                sombra.fillMethod = Image.FillMethod.Radial360;
                sombra.fillOrigin = (int)Image.Origin360.Top;
                sombra.fillClockwise = false;
                sombra.fillAmount = 0;
                KitDeInterface.Esticar(sombra.rectTransform);

                var rotulo = KitDeInterface.Texto("Tecla", rt, EstiloDeTexto.Legenda.Com(TemaVisual.Ouro, true), TextAnchor.LowerRight);
                KitDeInterface.Ancorar((RectTransform)rotulo.transform, new Vector2(1, 0), new Vector2(-3, 1), new Vector2(30, 22));
                rotulo.text = tecla;

                if (!comContador) return;
                contador = KitDeInterface.Texto("Contador", rt, EstiloDeTexto.Corpo.Com(TemaVisual.Branco, true), TextAnchor.MiddleCenter);
                KitDeInterface.Esticar((RectTransform)contador.transform);
            }

            // segundos: -1 deixa o contador como está, 0 o apaga
            public void Definir(float fracao, bool podePagar, int segundos)
            {
                if (!Mathf.Approximately(fracao, fracaoMostrada))
                {
                    fracaoMostrada = fracao;
                    sombra.fillAmount = Mathf.Clamp01(fracao);
                }
                int novo = podePagar ? 1 : 0;
                if (icone && novo != estado)
                {
                    estado = novo;
                    icone.color = podePagar ? Color.white : TemaVisual.Bloqueado;
                }
                if (!contador || segundos < 0 || segundos == segundosMostrados) return;
                segundosMostrados = segundos;
                contador.text = segundos > 0 ? segundos.ToString() : "";
            }
        }
    }
}
