using System.Collections.Generic;
using ALotOfDamage.Core;
using ALotOfDamage.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ALotOfDamage.World
{
    // Minimapa de perto: o bloco atual visto de cima, centrado no jogador e girando junto com a câmera (Q/E).
    // M abre o mapa do mundo, com a grade, a seta da direção do jogador, zoom e o nome do bloco sob o mouse.
    // Cada MarcadorNoMapa (monstros, chefe, coleta) vira um ponto sobre o chão do bloco
    public class MiniMapaDosBlocos : MonoBehaviour
    {
        const float Borda = 12, Lado = 280, PixelsPorMetro = 3.5f, LadoDoMundo = 760, MargemDaGrade = 90, ZoomMaximo = 4;
        const float AlturaDasEtiquetas = 74;
        static readonly Color CorDoDestaque = new Color(1f, 0.82f, 0.3f, 0.45f);
        const int Margem = 60;    // metros dos vizinhos em volta
        const int Pixels = 240 + 2 * Margem;   // um por metro

        Transform jogador;
        RectTransform mapa, norte, seta, mundo, janela, area, marca, setaNoMundo;
        RawImage chao;
        Text letraDoNorte;
        Text coordenada, legenda;
        Texture2D textura;
        RelevoDoBloco relevo;
        Vector3 anterior;
        float rumo, zoom = 1;
        int coluna, linha, sobreColuna = -1, sobreLinha = -1;
        Dictionary<TipoDeBloco, List<GameObject>> destaques;
        Dictionary<TipoDeBloco, Image> botoesDasEtiquetas;
        TipoDeBloco? etiqueta;
        int x = int.MinValue, z = int.MinValue;
        RectTransform pequeno;
        readonly List<MarcadorNoMapa> marcadores = new List<MarcadorNoMapa>();
        readonly List<Image> pontos = new List<Image>();
        float proximaBusca;

        public void Montar(Transform jogador, Texture2D mapaDoMundo)
        {
            this.jogador = jogador;
            var canvas = KitDeInterface.Canvas();
            MontarPequeno(canvas);
            MontarGrande(canvas, mapaDoMundo);
        }

        static RectTransform Marcador(string nome, Transform pai, Color cor, Vector2 tamanho)
        {
            var rt = (RectTransform)KitDeInterface.Painel(nome, pai, cor, false).transform;
            KitDeInterface.Ancorar(rt, new Vector2(0.5f, 0.5f), Vector2.zero, tamanho);
            return rt;
        }

        static Text Rotulo(Transform pai, string texto, EstiloDeTexto estilo, Vector2 ancora, Vector2 posicao, Vector2 medida)
        {
            var t = KitDeInterface.Texto("Rótulo", pai, estilo.Com(negrito: true), TextAnchor.MiddleCenter);
            KitDeInterface.Ancorar((RectTransform)t.transform, ancora, posicao, medida);
            t.text = texto;
            t.raycastTarget = false;
            return t;
        }

        static RawImage Imagem(string nome, Transform pai)
        {
            var imagem = new GameObject(nome, typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            imagem.transform.SetParent(pai, false);
            return imagem;
        }

        // Ponta de flecha em pixel art (IconesDoHud.Posicao) apontando para cima
        static RectTransform Seta(Transform pai)
        {
            var imagem = new GameObject("Seta", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            imagem.transform.SetParent(pai, false);
            imagem.sprite = IconesDoHud.Do(IconeDoHud.Posicao);
            imagem.raycastTarget = false;
            var rt = (RectTransform)imagem.transform;
            KitDeInterface.Ancorar(rt, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.one * DesenhosDeIcones.Lado * 1.25f);   // ~30 px no mini mapa
            return rt;
        }

        void MontarPequeno(Transform canvas)
        {
            // contorno: a moldura do HUD em volta do mapa, com folga para a borda não cobrir o chão
            var contorno = KitDeInterface.Painel("Contorno do mini mapa", canvas, Color.white, false);
            contorno.sprite = TemaVisual.MolduraDoHud;
            contorno.type = UnityEngine.UI.Image.Type.Sliced;
            contorno.raycastTarget = false;
            KitDeInterface.Ancorar(contorno.rectTransform, new Vector2(1, 1), new Vector2(-20 + Borda, -20 + Borda), new Vector2(Lado + 2 * Borda, Lado + 2 * Borda));
            contorno.gameObject.SetActive(contorno.sprite);

            var quadro = (RectTransform)KitDeInterface.Painel("Minimapa", canvas, TemaVisual.Cor(PaletaDoJogo.Noite, 0.9f), false).transform;
            KitDeInterface.Ancorar(quadro, new Vector2(1, 1), new Vector2(-20, -20), new Vector2(Lado, Lado));
            pequeno = quadro;
            quadro.gameObject.AddComponent<RectMask2D>();

            chao = Imagem("Bloco", quadro);
            mapa = (RectTransform)chao.transform;
            mapa.anchorMin = mapa.anchorMax = new Vector2(0.5f, 0.5f);

            // o jogador fica no meio; a seta aponta para onde o boneco anda
            seta = Seta(quadro);

            norte = Marcador("Norte", quadro, Color.clear, Vector2.zero);
            letraDoNorte = Rotulo(norte, "N", EstiloDeTexto.Corpo, new Vector2(0.5f, 0.5f), new Vector2(0, Lado / 2 - 18), new Vector2(30, 28));

            coordenada = Rotulo(canvas, "", EstiloDeTexto.Corpo, new Vector2(1, 1), new Vector2(-20, -24 - Lado), new Vector2(Lado, 30));
        }

        void MontarGrande(Transform canvas, Texture2D mapaDoMundo)
        {
            mundo = (RectTransform)KitDeInterface.Painel("Mapa do mundo", canvas).transform;
            KitDeInterface.Ancorar(mundo, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(LadoDoMundo + 120, LadoDoMundo + 200 + AlturaDasEtiquetas));

            // com zoom, o mapa é cortado nesta janela
            janela = KitDeInterface.Novo("Janela", mundo);
            KitDeInterface.Ancorar(janela, new Vector2(0.5f, 0.5f), new Vector2(0, AlturaDasEtiquetas / 2), Vector2.one * (LadoDoMundo + MargemDaGrade));
            janela.gameObject.AddComponent<RectMask2D>();

            var imagem = Imagem("Mundo", janela);
            imagem.texture = mapaDoMundo;
            area = (RectTransform)imagem.transform;
            KitDeInterface.Ancorar(area, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(LadoDoMundo, LadoDoMundo));

            int n = MapaDosCamposVerdes.Lado;
            float casa = LadoDoMundo / n;
            var linhaFina = new Color(0, 0, 0, 0.45f);
            for (int i = 0; i <= n; i++)
            {
                Marcador("Grade", area, linhaFina, new Vector2(2, LadoDoMundo)).anchoredPosition = new Vector2(i * casa - LadoDoMundo / 2, 0);
                Marcador("Grade", area, linhaFina, new Vector2(LadoDoMundo, 2)).anchoredPosition = new Vector2(0, i * casa - LadoDoMundo / 2);
                if (i == n) break;
                float meio = (i + 0.5f) * casa;
                Rotulo(area, ((char)('A' + i)).ToString(), EstiloDeTexto.Corpo, new Vector2(0, 1), new Vector2(meio - 20, 30), new Vector2(40, 28));
                Rotulo(area, (i + 1).ToString(), EstiloDeTexto.Corpo, new Vector2(0, 1), new Vector2(-42, 14 - meio), new Vector2(40, 28));
            }
            MontarEtiquetas(casa);

            marca = Marcador("Bloco atual", area, new Color(1, 0.15f, 0.1f, 0.4f), new Vector2(casa, casa));
            marca.anchorMin = marca.anchorMax = marca.pivot = new Vector2(0, 1);
            setaNoMundo = Seta(marca);
            setaNoMundo.anchorMin = setaNoMundo.anchorMax = Vector2.zero;

            Rotulo(mundo, "CAMPOS VERDES   [M]", EstiloDeTexto.Subtitulo, new Vector2(0.5f, 1), new Vector2(0, -8), new Vector2(LadoDoMundo, 34));
            legenda = Rotulo(mundo, "", EstiloDeTexto.Corpo, new Vector2(0.5f, 0), new Vector2(0, 10), new Vector2(LadoDoMundo, 34));
            var mais = KitDeInterface.Botao("Aproximar", mundo, "+", () => Zoom(1), EstiloDeTexto.Subtitulo);
            KitDeInterface.Ancorar((RectTransform)mais.transform, new Vector2(1, 0), new Vector2(-70, 8), new Vector2(44, 44));
            var menos = KitDeInterface.Botao("Afastar", mundo, "−", () => Zoom(-1), EstiloDeTexto.Subtitulo);
            KitDeInterface.Ancorar((RectTransform)menos.transform, new Vector2(1, 0), new Vector2(-18, 8), new Vector2(44, 44));
            mundo.gameObject.SetActive(false);
        }

        // Etiquetas embaixo do mapa, uma por tipo de terra: clicar acende os blocos daquele tipo; clicar de novo apaga
        void MontarEtiquetas(float casa)
        {
            destaques = new Dictionary<TipoDeBloco, List<GameObject>>();
            foreach (var tipo in MapaDosCamposVerdes.Etiquetas())
            {
                var lista = new List<GameObject>();
                foreach (var (c, l) in MapaDosCamposVerdes.Blocos(tipo))
                {
                    var d = Marcador("Destaque", area, CorDoDestaque, new Vector2(casa - 4, casa - 4));
                    d.anchorMin = d.anchorMax = d.pivot = new Vector2(0, 1);
                    d.anchoredPosition = new Vector2(c * casa + 2, -l * casa - 2);
                    d.SetAsFirstSibling();
                    d.gameObject.SetActive(false);
                    lista.Add(d.gameObject);
                }
                destaques[tipo] = lista;
            }

            var linha = KitDeInterface.Novo("Etiquetas", mundo);
            KitDeInterface.Ancorar(linha, new Vector2(0.5f, 0), new Vector2(0, 52), new Vector2(LadoDoMundo, AlturaDasEtiquetas));
            var grade = linha.gameObject.AddComponent<GridLayoutGroup>();
            grade.cellSize = new Vector2(118, 34);
            grade.spacing = new Vector2(6, 6);
            grade.childAlignment = TextAnchor.MiddleCenter;
            botoesDasEtiquetas = new Dictionary<TipoDeBloco, Image>();
            foreach (var tipo in MapaDosCamposVerdes.Etiquetas())
            {
                var t = tipo;
                var botao = KitDeInterface.Botao("Etiqueta " + tipo, linha, MapaDosCamposVerdes.NomeDoTipo(tipo), () => Etiquetar(t), EstiloDeTexto.Legenda);
                botoesDasEtiquetas[tipo] = botao.GetComponent<Image>();
            }
        }

        void Etiquetar(TipoDeBloco tipo)
        {
            TipoDeBloco? novo = etiqueta == tipo ? (TipoDeBloco?)null : tipo;
            etiqueta = novo;
            foreach (var par in destaques)
                foreach (var d in par.Value) d.SetActive(novo == par.Key);
            foreach (var par in botoesDasEtiquetas)
                par.Value.color = novo == par.Key ? TemaVisual.Ouro : Color.white;
        }

        void Zoom(int passos) => zoom = Mathf.Clamp(zoom * Mathf.Pow(1.5f, passos), 1, ZoomMaximo);

        public void MostrarBloco(int coluna, int linha, RelevoDoBloco relevo, List<ItemDoBloco> vegetacao, List<Construcao> construcoes)
        {
            this.coluna = coluna;
            this.linha = linha;
            this.relevo = relevo;
            Desenhar(vegetacao, construcoes);
            float casa = LadoDoMundo / MapaDosCamposVerdes.Lado;
            marca.anchoredPosition = new Vector2(coluna * casa, -linha * casa);
            x = int.MinValue;
            sobreColuna = sobreLinha = -1;
        }

        // O bloco visto de cima: chão, trilhas, água, paredões, árvores e pedras e as construções
        void Desenhar(List<ItemDoBloco> vegetacao, List<Construcao> construcoes)
        {
            if (!textura)
            {
                textura = new Texture2D(Pixels, Pixels, TextureFormat.RGB24, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
                chao.texture = textura;
            }
            float metro = 1, meio = Pixels / 2f;
            var cores = new Color32[Pixels * Pixels];
            // fora do bloco aparece o vizinho, um pouco escurecido
            for (int j = 0; j < Pixels; j++)
            for (int i = 0; i < Pixels; i++)
            {
                float px = (i + 0.5f) * metro - meio, pz = (j + 0.5f) * metro - meio;
                bool fora = Mathf.Abs(px) > relevo.Lado / 2 || Mathf.Abs(pz) > relevo.Lado / 2;
                cores[j * Pixels + i] = fora ? Color32.Lerp(CoresDoTerreno.De(relevo.Tipo(px, pz)), new Color32(0, 0, 0, 255), 0.15f)
                    : CoresDoTerreno.De(relevo.Tipo(px, pz));
            }

            void Quadrado(float mx, float mz, int raio, Color32 cor)
            {
                int ci = (int)((mx + meio) / metro), cj = (int)((mz + meio) / metro);
                for (int j = Mathf.Max(0, cj - raio); j <= Mathf.Min(Pixels - 1, cj + raio); j++)
                for (int i = Mathf.Max(0, ci - raio); i <= Mathf.Min(Pixels - 1, ci + raio); i++)
                    cores[j * Pixels + i] = cor;
            }
            foreach (var v in vegetacao)
                if (v.Raio > 0) Quadrado(v.X, v.Z, 1, new Color32(35, 75, 40, 255));
            foreach (var c in construcoes)
                Quadrado(c.X, c.Z, 2, c.Tipo == TipoDeConstrucao.Fogueira ? new Color32(255, 140, 30, 255) : new Color32(235, 225, 200, 255));

            textura.SetPixels32(cores);
            textura.Apply(false);
            mapa.sizeDelta = Vector2.one * (Pixels * PixelsPorMetro);
        }

        void Update()
        {
            if (relevo == null) return;
            // o menu de pausa ocupa a tela inteira: o minimapa some enquanto ele está aberto
            bool visivel = !JanelaDoJogo.MenuAberto;
            if (pequeno.gameObject.activeSelf != visivel)
            {
                pequeno.gameObject.SetActive(visivel);
                coordenada.gameObject.SetActive(visivel);
            }
            if (!visivel) return;
            DesenharMarcadores();
            var k = KitDeInterface.Teclado;
            if (k != null && (k.mKey.wasPressedThisFrame || (k.escapeKey.wasPressedThisFrame && mundo.gameObject.activeSelf)))
            {
                mundo.gameObject.SetActive(!mundo.gameObject.activeSelf);
                mundo.SetAsLastSibling();
            }

            var p = jogador.position;
            rumo = RegrasDoMiniMapa.Rumo(p.x - anterior.x, p.z - anterior.z, rumo);
            anterior = p;
            float camera = Camera.main ? Camera.main.transform.eulerAngles.y : 0;

            // o mapa gira com a câmera, em torno do ponto onde o jogador está
            var noBloco = new Vector2(p.x / relevo.Lado + 0.5f, p.z / relevo.Lado + 0.5f);
            mapa.pivot = new Vector2(p.x, p.z) / Pixels + new Vector2(0.5f, 0.5f);
            mapa.anchoredPosition = Vector2.zero;
            mapa.localEulerAngles = norte.localEulerAngles = new Vector3(0, 0, camera);
            seta.localEulerAngles = new Vector3(0, 0, camera - rumo);
            letraDoNorte.transform.localEulerAngles = new Vector3(0, 0, -camera);

            int cx = Mathf.RoundToInt(p.x), cz = Mathf.RoundToInt(p.z);
            if (cx != x || cz != z)
            {
                x = cx;
                z = cz;
                coordenada.text = $"{MapaDosCamposVerdes.Nome(coluna, linha)} · {RegrasDoMiniMapa.Coordenada(p.x, p.z)}";
            }

            if (!mundo.gameObject.activeSelf) return;
            var mouse = Mouse.current;
            float roda = mouse == null ? 0 : mouse.scroll.ReadValue().y;
            if (Mathf.Abs(roda) > 0.01f) Zoom(roda > 0 ? 1 : -1);

            float casa = LadoDoMundo / MapaDosCamposVerdes.Lado;
            setaNoMundo.anchoredPosition = noBloco * casa;
            setaNoMundo.localEulerAngles = new Vector3(0, 0, -rumo);
            setaNoMundo.localScale = Vector3.one / zoom;   // a seta não cresce com o mapa

            // aproximado, o mapa se centra no jogador sem passar das bordas
            var voce = marca.anchoredPosition + noBloco * casa + new Vector2(-LadoDoMundo / 2, LadoDoMundo / 2 - casa);
            float sobra = LadoDoMundo * (zoom - 1) / 2;
            area.localScale = Vector3.one * zoom;
            area.anchoredPosition = new Vector2(Mathf.Clamp(-voce.x * zoom, -sobra, sobra), Mathf.Clamp(-voce.y * zoom, -sobra, sobra));
            LegendaDoMouse();
        }

        // Pontos dos marcadores, filhos do chão do bloco: giram e andam junto com ele, e a máscara corta o que sai
        void DesenharMarcadores()
        {
            if (Time.unscaledTime >= proximaBusca)
            {
                proximaBusca = Time.unscaledTime + 1f;
                marcadores.Clear();
                marcadores.AddRange(FindObjectsByType<MarcadorNoMapa>(FindObjectsSortMode.None));
            }
            while (pontos.Count < marcadores.Count)
            {
                var img = new GameObject("Ponto", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                img.transform.SetParent(mapa, false);
                img.raycastTarget = false;
                pontos.Add(img);
            }
            for (int i = 0; i < pontos.Count; i++)
            {
                var m = i < marcadores.Count ? marcadores[i] : null;
                // o jogador já é a seta do meio
                bool mostrar = m && m.isActiveAndEnabled && !m.oculto && m.tipo != TipoDeMarcador.Jogador;
                if (pontos[i].enabled != mostrar) pontos[i].enabled = mostrar;
                if (!mostrar) continue;
                var rt = (RectTransform)pontos[i].transform;
                var mp = m.transform.position;
                rt.anchoredPosition = new Vector2(mp.x, mp.z) * PixelsPorMetro;
                float t = MarcadorNoMapa.Tamanho(m.tipo) * 1.25f;
                rt.sizeDelta = new Vector2(t, t);
                pontos[i].color = MarcadorNoMapa.Cor(m.tipo);
            }
        }

        // Nome e tipo do bloco sob o mouse (ou o dedo); fora do mapa, o bloco atual
        void LegendaDoMouse()
        {
            int c = coluna, l = linha;
            var ponteiro = Pointer.current;
            if (ponteiro != null && RectTransformUtility.RectangleContainsScreenPoint(janela, ponteiro.position.ReadValue(), null)
                && RectTransformUtility.ScreenPointToLocalPointInRectangle(area, ponteiro.position.ReadValue(), null, out var local)
                && Mathf.Abs(local.x) < LadoDoMundo / 2 && Mathf.Abs(local.y) < LadoDoMundo / 2)
            {
                float casa = LadoDoMundo / MapaDosCamposVerdes.Lado;
                c = (int)((local.x + LadoDoMundo / 2) / casa);
                l = (int)((LadoDoMundo / 2 - local.y) / casa);
            }
            if (c == sobreColuna && l == sobreLinha) return;
            sobreColuna = c;
            sobreLinha = l;
            string voce = c == coluna && l == linha ? " (você está aqui)" : "";
            legenda.text = $"{MapaDosCamposVerdes.Nome(c, l)} · {MapaDosCamposVerdes.NomeDoTipo(MapaDosCamposVerdes.Tipo(c, l))}{voce}";
        }

        void OnDestroy()
        {
            if (textura) Destroy(textura);
        }
    }

    // Cor de cada terreno visto de longe
    static class CoresDoTerreno
    {
        // na ordem do enum Terreno
        static readonly Color32[] paleta =
        {
            new Color32(70, 130, 60, 255), new Color32(215, 170, 110, 255), new Color32(40, 110, 190, 255),
            new Color32(235, 220, 160, 255), new Color32(25, 75, 35, 255), new Color32(120, 80, 55, 255),
            new Color32(60, 50, 55, 255), new Color32(90, 110, 60, 255), new Color32(240, 100, 30, 255),
        };

        public static Color32 De(Terreno terreno) => paleta[(int)terreno];
    }
}
