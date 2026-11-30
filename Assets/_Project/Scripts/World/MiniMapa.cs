using System;
using System.Collections.Generic;
using ALotOfDamage.Core;
using ALotOfDamage.UI;
using ALotOfDamage.Visual;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ALotOfDamage.World
{
    // Mini mapa no canto superior direito: o chão do mapa atual visto de cima (norte para cima), centrado no jogador,
    // com um ponto para cada MarcadorNoMapa e a coordenada do jogador. Maximiza (botão ou Tab) e aproxima com
    // os botões ou a roda do mouse sobre ele; maximizado, passar o mouse (ou tocar) mostra a coordenada do ponto
    public class MiniMapa : MonoBehaviour
    {
        public Transform jogador;
        public CenarioDaRegiao cenario;          // mapa: o fundo vem da ilha e das cores da região
        public float raioDaCidade;               // cidade: o fundo é a praça (e o coliseu), sem cenário de região

        const float LadoPequeno = 230, LadoGrande = 680, MetrosDoFundo = 400;
        const int PixelsDoFundo = 256;

        RectTransform painel, janela;
        RawImage fundo;
        Text coordenada, dica;
        readonly List<MarcadorNoMapa> marcadores = new List<MarcadorNoMapa>();
        readonly List<Image> pontos = new List<Image>();
        Texture2D textura;
        float pixelsPorMetro = 2, proximaBusca;
        bool grande, fundoPronto;
        int coordenadaX = int.MinValue, coordenadaZ = int.MinValue;

        void Start()
        {
            if (!jogador) { var j = GameObject.FindWithTag("Player"); if (j) jogador = j.transform; }
            var canvas = KitDeInterface.Canvas();
            painel = (RectTransform)KitDeInterface.Painel("Mini mapa", canvas).transform;
            janela = KitDeInterface.Novo("Janela do mini mapa", painel);
            janela.gameObject.AddComponent<RectMask2D>();
            fundo = new GameObject("Fundo", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            fundo.transform.SetParent(janela, false);
            KitDeInterface.Esticar((RectTransform)fundo.transform);
            coordenada = KitDeInterface.Texto("Coordenada", painel, 18, KitDeInterface.TextoClaro, TextAnchor.MiddleCenter, true);
            dica = KitDeInterface.Texto("Ponto", painel, 16, KitDeInterface.Dourado, TextAnchor.MiddleCenter);
            Botao("Maximizar", "□", new Vector2(-18, -18), Alternar);
            Botao("Aproximar mapa", "+", new Vector2(-18, -56), () => Zoom(1));
            Botao("Afastar mapa", "−", new Vector2(-18, -94), () => Zoom(-1));
            Arrumar();
        }

        void Botao(string nome, string rotulo, Vector2 posicao, Action acao)
        {
            var b = KitDeInterface.Botao(nome, painel, rotulo, acao, 20);
            KitDeInterface.Ancorar((RectTransform)b.transform, new Vector2(1, 1), posicao, new Vector2(32, 32));
        }

        void Alternar()
        {
            grande = !grande;
            Arrumar();
        }

        void Zoom(int passos) => pixelsPorMetro = RegrasDoMiniMapa.Zoom(pixelsPorMetro, passos);

        // Pequeno no canto de cima à direita; grande no meio da tela
        void Arrumar()
        {
            float lado = grande ? LadoGrande : LadoPequeno;
            if (grande) KitDeInterface.Ancorar(painel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(lado + 70, lado + 70));
            else KitDeInterface.Ancorar(painel, new Vector2(1, 1), new Vector2(-24 - (lado + 60) / 2, -24 - (lado + 60) / 2), new Vector2(lado + 60, lado + 60));
            KitDeInterface.Ancorar(janela, new Vector2(0.5f, 0.5f), new Vector2(-16, 12), new Vector2(lado, lado));
            KitDeInterface.Ancorar((RectTransform)coordenada.transform, new Vector2(0.5f, 0), new Vector2(-16, 14), new Vector2(lado, 24));
            KitDeInterface.Ancorar((RectTransform)dica.transform, new Vector2(0.5f, 1), new Vector2(-16, -14), new Vector2(lado, 22));
            dica.text = "";
            painel.SetAsLastSibling();
        }

        // Fundo visto de cima, uma vez: mar, areia e grama da ilha (ou a praça da cidade)
        void MontarFundo()
        {
            Func<float, float, Color> cor;
            if (cenario)
            {
                if (cenario.Visual == null) return;
                var v = cenario.Visual;
                var ilha = cenario.ilha;
                Color C(string hex) => Paletas.Cor(hex, Color.magenta);
                Color mar = C(v.CorDoMar), areia = C(v.CorDaAreia), grama = C(v.CorDaGrama), morro = C(v.CorDaTerra);
                cor = (x, z) =>
                {
                    float h = RegrasDoCenario.Altura(ilha, x, z, cenario.Semente);
                    if (h < ilha.NivelDoMar) return mar;
                    float r = Mathf.Sqrt(x * x + z * z);
                    return r > ilha.RaioDaBorda ? areia : h > 0.5f ? morro : grama;
                };
            }
            else
            {
                Color mar = new Color(0.18f, 0.5f, 0.69f), grama = new Color(0.3f, 0.6f, 0.34f), pedra = new Color(0.8f, 0.77f, 0.68f), coliseu = new Color(0.72f, 0.62f, 0.48f);
                cor = (x, z) =>
                {
                    float dc = Mathf.Sqrt(Mathf.Pow(x - RegrasDaCidade.CentroDoColiseuX, 2) + Mathf.Pow(z - RegrasDaCidade.CentroDoColiseuZ, 2));
                    if (dc <= RegrasDaCidade.RaioDoColiseu + 3) return coliseu;
                    float r = Mathf.Sqrt(x * x + z * z);
                    return r <= 17 ? pedra : r <= raioDaCidade + 7 ? grama : mar;
                };
            }
            textura = new Texture2D(PixelsDoFundo, PixelsDoFundo, TextureFormat.RGB24, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "Mini mapa" };
            var px = new Color32[PixelsDoFundo * PixelsDoFundo];
            for (int y = 0; y < PixelsDoFundo; y++)
            for (int x = 0; x < PixelsDoFundo; x++)
                px[y * PixelsDoFundo + x] = cor((x + 0.5f) / PixelsDoFundo * MetrosDoFundo - MetrosDoFundo / 2, (y + 0.5f) / PixelsDoFundo * MetrosDoFundo - MetrosDoFundo / 2);
            textura.SetPixels32(px);
            textura.Apply(false);
            fundo.texture = textura;
            fundoPronto = true;
        }

        void Update()
        {
            // o menu de pausa ocupa a tela inteira: o mini mapa some enquanto ele está aberto
            bool visivel = !JanelaDoJogo.MenuAberto;
            if (painel.gameObject.activeSelf != visivel) painel.gameObject.SetActive(visivel);
            if (!visivel || !jogador) return;
            if (!fundoPronto) MontarFundo();
            var k = KitDeInterface.Teclado;
            if (k != null && k.tabKey.wasPressedThisFrame) Alternar();

            float lado = grande ? LadoGrande : LadoPequeno, raio = lado / 2;
            var p = jogador.position;

            // fundo: a janela de metros em volta do jogador
            float metros = lado / pixelsPorMetro;
            fundo.uvRect = new Rect((p.x - metros / 2 + MetrosDoFundo / 2) / MetrosDoFundo, (p.z - metros / 2 + MetrosDoFundo / 2) / MetrosDoFundo, metros / MetrosDoFundo, metros / MetrosDoFundo);

            if (Time.unscaledTime >= proximaBusca)
            {
                proximaBusca = Time.unscaledTime + 1f;
                marcadores.Clear();
                marcadores.AddRange(FindObjectsByType<MarcadorNoMapa>(FindObjectsSortMode.None));
            }
            while (pontos.Count < marcadores.Count)
            {
                var img = new GameObject("Ponto", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                img.transform.SetParent(janela, false);
                img.raycastTarget = false;
                pontos.Add(img);
            }
            for (int i = 0; i < pontos.Count; i++)
            {
                var m = i < marcadores.Count ? marcadores[i] : null;
                bool mostrar = m && m.isActiveAndEnabled && !m.oculto;
                if (pontos[i].enabled != mostrar) pontos[i].enabled = mostrar;
                if (!mostrar) continue;
                var mp = m.transform.position;
                var (x, y, dentro) = RegrasDoMiniMapa.ParaTela(mp.x, mp.z, p.x, p.z, pixelsPorMetro, raio - 6);
                // fora da janela só o chefe e o coliseu ficam presos na borda, apontando a direção
                if (!dentro && m.tipo != TipoDeMarcador.Chefe && m.tipo != TipoDeMarcador.Coliseu) { pontos[i].enabled = false; continue; }
                var rt = (RectTransform)pontos[i].transform;
                rt.anchoredPosition = new Vector2(x, y);
                float t = MarcadorNoMapa.Tamanho(m.tipo);
                rt.sizeDelta = new Vector2(t, t);
                pontos[i].color = MarcadorNoMapa.Cor(m.tipo);
                if (m.tipo == TipoDeMarcador.Jogador) rt.SetAsLastSibling();
            }

            int cx = Mathf.RoundToInt(p.x), cz = Mathf.RoundToInt(p.z);
            if (cx != coordenadaX || cz != coordenadaZ)
            {
                coordenadaX = cx;
                coordenadaZ = cz;
                coordenada.text = RegrasDoMiniMapa.Coordenada(p.x, p.z);
            }

            if (grande) MostrarPontoDoMouse(p);
            RodaSobreOMapa();
        }

        // Maximizado: o ponto do mapa sob o mouse (ou o dedo) mostra a coordenada
        void MostrarPontoDoMouse(Vector3 centro)
        {
            var ponteiro = Pointer.current;
            if (ponteiro == null) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(janela, ponteiro.position.ReadValue(), null, out var local)) return;
            if (Mathf.Abs(local.x) > LadoGrande / 2 || Mathf.Abs(local.y) > LadoGrande / 2) return;
            var (mx, mz) = RegrasDoMiniMapa.ParaMundo(local.x, local.y, centro.x, centro.z, pixelsPorMetro);
            dica.text = "Ponto: " + RegrasDoMiniMapa.Coordenada(mx, mz);
        }

        void RodaSobreOMapa()
        {
            var mouse = Mouse.current;
            if (mouse == null) return;
            float roda = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(roda) < 0.01f) return;
            if (RectTransformUtility.RectangleContainsScreenPoint(painel, mouse.position.ReadValue(), null)) Zoom(roda > 0 ? 1 : -1);
        }

        void OnDestroy()
        {
            if (textura) Destroy(textura);
        }
    }
}
