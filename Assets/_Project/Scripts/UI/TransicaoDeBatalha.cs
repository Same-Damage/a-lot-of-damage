using System;
using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ALotOfDamage.UI
{
    // Entrada na batalha (tempos em RegrasDaTransicao, peças em DesenhosDaAbertura). No mapa, o golpe congela o jogo
    // e a tela clareia até o branco; a cena troca por trás. Na arena, o branco some e a abertura explode no meio:
    // risco de luz, clarão em estrela, pinceladas de tinta, anel de choque e o grito da luta.
    // O objeto vive só durante a transição e atravessa a troca de cena.
    // Roda depois das câmeras do jogo: a pose da transição entra por cima da que elas puseram no quadro
    [DefaultExecutionOrder(1000)]
    public sealed class TransicaoDeBatalha : MonoBehaviour
    {
        enum Fase { Impacto, Clarear, Esperar, Abertura }

        static readonly Color Ouro = TemaVisual.Ouro, Laranja = TemaVisual.Alerta;
        // ângulo de cada pincelada; as três últimas saem para a esquerda
        static readonly float[] Angulos = { -14, 3, 16, -16, 2, 13 };

        public static bool Tocando { get; private set; }

        Image branco, risco, estrela, anel, velocidade;
        Image[] pinceladas;
        Text grito;
        Action aoCobrir;
        Fase fase;
        float inicio, unidade;
        int quadrosNaCena;

        // câmera mexida pela transição: a pose que o jogo deu a ela e a última que a transição pôs
        Transform camera_;
        Vector3 basePosicao, ultimaPosicao;
        Quaternion baseRotacao, ultimaRotacao;

        public static void Tocar(Vantagem vantagem, Action aoCobrir)
        {
            if (Tocando) return;
            Tocando = true;
            var go = new GameObject("Transicao de Batalha", typeof(Canvas));
            DontDestroyOnLoad(go);
            go.AddComponent<TransicaoDeBatalha>().Montar(vantagem, aoCobrir);
        }

        void Montar(Vantagem vantagem, Action aoCobrir)
        {
            this.aoCobrir = aoCobrir;
            var canvas = GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;
            unidade = Screen.height / 1080f;

            var paleta = new Color[Tons.Quantidade];
            for (int i = 0; i < paleta.Length; i++) paleta[i] = Color.white;
            paleta[Tons.Brilho] = new Color(1f, 0.95f, 0.75f);
            paleta[Tons.BaseLuz] = new Color(0.8f, 0.85f, 0.95f);
            bool dourada = RegrasDaTransicao.Dourada(vantagem);
            var tinta = dourada ? Ouro : Color.white;

            risco = Peca("Risco", null, tinta, new Vector2(Screen.width, 6 * unidade), new Vector2(0.5f, 0.5f));
            pinceladas = new Image[Angulos.Length];
            for (int i = 0; i < pinceladas.Length; i++)
            {
                pinceladas[i] = Peca("Pincelada", SpriteDeDesenho.Criar(DesenhosDaAbertura.Pincelada(i + 1), paleta), tinta,
                    new Vector2(Screen.width * 0.55f, 140 * unidade), new Vector2(0, 0.5f));
                pinceladas[i].rectTransform.localEulerAngles = new Vector3(0, 0, i < 3 ? Angulos[i] : 180 + Angulos[i]);
            }
            estrela = Peca("Estrela", SpriteDeDesenho.Criar(DesenhosDaAbertura.Estrela(), paleta), tinta, Vector2.one * 300 * unidade, new Vector2(0.5f, 0.5f));
            anel = Peca("Anel", SpriteDeDesenho.Criar(DesenhosDaAbertura.Anel(), paleta), tinta, Vector2.one * 720 * unidade, new Vector2(0.5f, 0.5f));

            grito = KitDeInterface.Texto("Grito", transform, EstiloDeTexto.TituloDaAbertura.Com(dourada ? Ouro : Laranja), TextAnchor.MiddleCenter);
            grito.fontSize = Mathf.RoundToInt(110 * unidade);   // acompanha a altura da tela, não o canvas
            KitDeInterface.Ancorar((RectTransform)grito.transform, new Vector2(0.5f, 0.5f), new Vector2(0, -150 * unidade), new Vector2(Screen.width, 200 * unidade));
            grito.text = RegrasDaTransicao.TextoDoGrito(vantagem);
            grito.horizontalOverflow = HorizontalWrapMode.Overflow;
            grito.raycastTarget = false;
            grito.enabled = false;

            float diagonal = Mathf.Sqrt(Screen.width * Screen.width + Screen.height * Screen.height);
            velocidade = Peca("Velocidade", SpriteDeDesenho.Criar(DesenhosDaAbertura.Velocidade(7), paleta), Color.white, Vector2.one * diagonal * 1.1f, new Vector2(0.5f, 0.5f));
            velocidade.transform.SetSiblingIndex(0);

            branco = Peca("Branco", null, new Color(1, 1, 1, 0), Vector2.zero, new Vector2(0.5f, 0.5f));
            KitDeInterface.Esticar(branco.rectTransform);

            fase = Fase.Impacto;
            inicio = Time.unscaledTime;
            Time.timeScale = 0;   // hit stop do golpe que começou a luta
        }

        Image Peca(string nome, Sprite sprite, Color cor, Vector2 tamanho, Vector2 pivo)
        {
            var img = new GameObject(nome, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            img.transform.SetParent(transform, false);
            img.sprite = sprite;
            img.color = cor;
            img.raycastTarget = false;
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = pivo;
            rt.sizeDelta = tamanho;
            rt.anchoredPosition = Vector2.zero;
            img.enabled = false;
            return img;
        }

        void Update()
        {
            float t = Time.unscaledTime - inicio;
            switch (fase)
            {
                case Fase.Impacto:
                    Alfa(branco, 0.15f * Mathf.Clamp01(t / RegrasDaTransicao.SegundosDoImpacto));
                    if (t >= RegrasDaTransicao.SegundosDoImpacto) Proxima(Fase.Clarear);
                    return;

                case Fase.Clarear:
                    // o branco cresce no fim, para o mergulho da câmera aparecer antes
                    float c = Mathf.Clamp01(t / RegrasDaTransicao.SegundosParaClarear);
                    Alfa(branco, 0.15f + 0.85f * c * c * c * c);
                    Alfa(velocidade, 0.8f * c);
                    velocidade.rectTransform.localEulerAngles = new Vector3(0, 0, -t * 120);
                    if (t < RegrasDaTransicao.SegundosParaClarear) return;
                    Alfa(branco, 1);
                    Time.timeScale = 1;
                    SceneManager.sceneLoaded += AoCarregar;
                    Proxima(Fase.Esperar);
                    var acao = aoCobrir;
                    aoCobrir = null;
                    acao?.Invoke();
                    return;

                case Fase.Esperar:
                    // alguns quadros na arena para ela se montar por trás do branco
                    if (quadrosNaCena > 0 && ++quadrosNaCena > 3) Proxima(Fase.Abertura);
                    return;

                case Fase.Abertura:
                    // primeiro o giro da câmera em volta da luta, com as linhas de velocidade; depois a explosão
                    float g = Mathf.Clamp01(t / RegrasDaTransicao.SegundosDoGiro);
                    Alfa(velocidade, 0.8f * (1 - g));
                    velocidade.rectTransform.localEulerAngles = new Vector3(0, 0, t * 160);
                    Alfa(branco, 1 - t / RegrasDaTransicao.SegundosParaRevelar);
                    Abrir(t - RegrasDaTransicao.SegundosDoGiro);
                    if (t >= RegrasDaTransicao.SegundosDoGiro + RegrasDaTransicao.DuracaoDaAbertura) Destroy(gameObject);
                    return;
            }
        }

        void Abrir(float t)
        {

            float a = RegrasDaTransicao.Andamento(RegrasDaTransicao.Risco, t);
            risco.rectTransform.localScale = new Vector3(a, 1, 1);
            Alfa(risco, RegrasDaTransicao.Opacidade(RegrasDaTransicao.Risco, t) > 0 ? 1 : 0);

            a = RegrasDaTransicao.Andamento(RegrasDaTransicao.Estrela, t);
            estrela.rectTransform.localScale = Vector3.one * (0.3f + a);
            Alfa(estrela, RegrasDaTransicao.Opacidade(RegrasDaTransicao.Estrela, t));

            // as pinceladas saem rápido e freiam no fim
            a = RegrasDaTransicao.Andamento(RegrasDaTransicao.Pinceladas, t);
            float esticar = 1 - (1 - a) * (1 - a) * (1 - a), opaca = RegrasDaTransicao.Opacidade(RegrasDaTransicao.Pinceladas, t);
            foreach (var p in pinceladas)
            {
                p.rectTransform.localScale = new Vector3(esticar, 1, 1);
                Alfa(p, opaca);
            }

            a = RegrasDaTransicao.Andamento(RegrasDaTransicao.Anel, t);
            anel.rectTransform.localScale = Vector3.one * (0.25f + 1.15f * a);
            Alfa(anel, RegrasDaTransicao.Opacidade(RegrasDaTransicao.Anel, t));

            float g = RegrasDaTransicao.Opacidade(RegrasDaTransicao.Grito, t);
            grito.enabled = g > 0;
            if (g <= 0) return;
            var cor = grito.color;
            cor.a = g;
            grito.color = cor;
            grito.rectTransform.localScale = Vector3.one * RegrasDaTransicao.EscalaDoGrito(t);
        }

        void LateUpdate()
        {
            float t = Time.unscaledTime - inicio;
            switch (fase)
            {
                case Fase.Clarear: Posar(RegrasDaTransicao.MergulhoNoMapa(t / RegrasDaTransicao.SegundosParaClarear), 0); break;
                case Fase.Esperar: if (quadrosNaCena > 0) Posar(RegrasDaTransicao.GiroNaArena(0), 0); break;
                case Fase.Abertura: Posar(RegrasDaTransicao.GiroNaArena(t), RegrasDaTransicao.Tremor(t - RegrasDaTransicao.SegundosDoGiro)); break;
            }
        }

        // Aplica a pose extra em volta do ponto do chão que a câmera olha, partindo da pose que o jogo deu a ela
        void Posar(RegrasDaTransicao.PoseDaCamera pose, float tremor)
        {
            var cam = Camera.main ? Camera.main.transform : null;
            if (!cam) return;
            bool mexidaSoPorNos = cam == camera_ && cam.position == ultimaPosicao && cam.rotation == ultimaRotacao;
            if (!mexidaSoPorNos)
            {
                camera_ = cam;
                basePosicao = cam.position;
                baseRotacao = cam.rotation;
            }

            var frente = baseRotacao * Vector3.forward;
            float distancia = frente.y < -0.1f ? Mathf.Clamp(-basePosicao.y / frente.y, 3, 60) : 12;
            var alvo = basePosicao + frente * distancia;
            var direcao = basePosicao - alvo;
            direcao = Quaternion.AngleAxis(pose.Orbita, Vector3.up) * direcao;
            var lado = Vector3.Cross(Vector3.up, direcao).normalized;
            direcao = Quaternion.AngleAxis(pose.Baixar, lado) * direcao;
            var posicao = alvo + direcao * (1 - pose.Aproximar);
            var rotacao = Quaternion.LookRotation(alvo - posicao, Vector3.up) * Quaternion.Euler(0, 0, pose.Rolar);
            if (tremor > 0)
            {
                var sacudida = UnityEngine.Random.insideUnitCircle * tremor;
                posicao += rotacao * new Vector3(sacudida.x, sacudida.y, 0);
            }
            cam.SetPositionAndRotation(posicao, rotacao);
            ultimaPosicao = posicao;
            ultimaRotacao = rotacao;
        }

        static void Alfa(Image img, float a)
        {
            img.enabled = a > 0.001f;
            if (!img.enabled) return;
            var c = img.color;
            c.a = Mathf.Clamp01(a);
            img.color = c;
        }

        void AoCarregar(Scene cena, LoadSceneMode modo)
        {
            SceneManager.sceneLoaded -= AoCarregar;
            quadrosNaCena = 1;
        }

        void Proxima(Fase f)
        {
            fase = f;
            inicio = Time.unscaledTime;
        }

        void OnDestroy()
        {
            SceneManager.sceneLoaded -= AoCarregar;
            if (Time.timeScale == 0) Time.timeScale = 1;
            // devolve a câmera parada da arena ao enquadramento dela
            if (camera_ && camera_.position == ultimaPosicao && camera_.rotation == ultimaRotacao)
                camera_.SetPositionAndRotation(basePosicao, baseRotacao);
            Tocando = false;
        }
    }
}
