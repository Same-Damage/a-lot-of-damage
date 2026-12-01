using System;
using System.Collections.Generic;
using ALotOfDamage.Core;
using ALotOfDamage.Visual;
using UnityEngine;
using UnityEngine.UI;

namespace ALotOfDamage.Combat
{
    // Toca as animações de habilidade (AnimacoesDeHabilidade) na arena: cada etapa é um sprite em pixel art de um pool,
    // de frente para a câmera, no corpo ou no chão de quem lança ou do inimigo, voando entre eles ou caindo do céu.
    // Ultimates ganham um toque de cinema (faixas, tela escura, câmera lenta curta, zoom e clarão) sem travar a luta.
    // Também mantém os laços de status e a fúria do chefe sobre o inimigo. Nada é criado por frame.
    public class EfeitosDaArena : MonoBehaviour
    {
        const float PixelsPorMetro = SpriteDeEfeito.PixelsPorMetro;
        const int TamanhoDoPool = 28;

        public Transform heroi, follower, inimigo;
        public FeedbackDoGolpe feedback;

        class Tocando
        {
            public SpriteRenderer r;
            public Sprite[] quadros;
            public float comeca, porQuadro, voo;
            public LugarDoEfeito lugar;
            public Transform origem;
            public float altura;
            public bool laco, ativo;
            public Vector3 de;
        }

        class Agendado
        {
            public float em;
            public Action acao;
        }

        readonly List<Tocando> pool = new List<Tocando>();
        readonly List<Agendado> agenda = new List<Agendado>();
        readonly Tocando[] status = new Tocando[RegrasDosEfeitos.Quantidade];
        Tocando furia;
        Material material;
        Camera cam;
        Cinema cinema;

        void Awake()
        {
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
            material = new Material(shader) { name = "Efeitos da Arena" };
            for (int i = 0; i < TamanhoDoPool; i++) pool.Add(NovoTocando());
            cinema = new Cinema();
        }

        Tocando NovoTocando()
        {
            var go = new GameObject("Efeito", typeof(SpriteRenderer));
            go.transform.SetParent(transform, false);
            var r = go.GetComponent<SpriteRenderer>();
            r.sharedMaterial = material;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            r.sortingOrder = 100;
            go.SetActive(false);
            return new Tocando { r = r };
        }

        Camera Cam => cam ? cam : cam = Camera.main;

        // Toca a animação; aoImpactar roda quando o golpe chega (a etapa de impacto começa)
        public void Tocar(AnimacaoDeHabilidade a, Transform quemLanca, Action aoImpactar)
        {
            if (a == null) { aoImpactar?.Invoke(); return; }
            foreach (var e in a.Etapas) Agendar(e.Inicio, () => Iniciar(e, quemLanca ? quemLanca : heroi));
            if (aoImpactar != null) Agendar(a.Impacto, aoImpactar);
            if (a.Cinematica)
            {
                cinema.Comecar(a.Duracao, a.Impacto);
                feedback?.CameraLenta(0.42f, 0.32f);
                Agendar(a.Impacto, () => { cinema.Clarao(); feedback?.Tremer(a.Tremor * 2, 0.4f); });
            }
        }

        void Agendar(float daquiA, Action acao)
        {
            if (daquiA <= 0) { acao(); return; }
            agenda.Add(new Agendado { em = Time.time + daquiA, acao = acao });
        }

        void Iniciar(EtapaDoEfeito e, Transform quemLanca)
        {
            var t = Livre();
            if (t == null) return;
            bool noChao = e.Lugar == LugarDoEfeito.ChaoDoHeroi || e.Lugar == LugarDoEfeito.ChaoDoInimigo;
            t.quadros = SpriteDeEfeito.Quadros(e.Quadros, e.Cores, noChao);
            t.comeca = Time.time;
            t.porQuadro = e.PorQuadro;
            t.voo = e.Lugar == LugarDoEfeito.Trajeto || e.Lugar == LugarDoEfeito.Ceu ? e.Voo : 0;
            t.lugar = e.Lugar;
            t.altura = e.Altura;
            t.origem = e.Lugar == LugarDoEfeito.Heroi || e.Lugar == LugarDoEfeito.ChaoDoHeroi || e.Lugar == LugarDoEfeito.Trajeto ? quemLanca : inimigo;
            t.de = Corpo(quemLanca, e.Altura);
            t.laco = e.Lugar == LugarDoEfeito.Trajeto || e.Lugar == LugarDoEfeito.Ceu;
            t.ativo = true;
            t.r.transform.localScale = Vector3.one * e.Escala;
            t.r.flipX = false;
            t.r.sprite = t.quadros[0];
            t.r.gameObject.SetActive(true);
            Posicionar(t, 0);
        }

        Tocando Livre()
        {
            foreach (var t in pool) if (!t.ativo) return t;
            return null;
        }

        static Vector3 Corpo(Transform t, float altura) => t ? t.position + Vector3.up * altura : Vector3.zero;

        Vector3 Alvo(float altura) => Corpo(inimigo, altura * EscalaDoInimigo);

        float EscalaDoInimigo => inimigo ? Mathf.Max(0.6f, inimigo.lossyScale.y) : 1;

        void Posicionar(Tocando t, float decorrido)
        {
            Vector3 p;
            // um pouco à frente do alvo, para o efeito não sumir atrás do sprite
            var paraCamera = Cam ? -Cam.transform.forward * 0.35f : Vector3.zero;
            switch (t.lugar)
            {
                case LugarDoEfeito.Trajeto:
                {
                    float k = Mathf.Clamp01(decorrido / Mathf.Max(0.01f, t.voo));
                    var fim = Alvo(t.altura);
                    p = Vector3.Lerp(t.de, fim, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 0.35f;
                    if (Cam) t.r.flipX = Vector3.Dot(fim - t.de, Cam.transform.right) < 0;
                    if (k >= 1) t.ativo = false;
                    break;
                }
                case LugarDoEfeito.Ceu:
                {
                    float k = Mathf.Clamp01(decorrido / Mathf.Max(0.01f, t.voo));
                    var fim = Alvo(t.altura);
                    var direita = Cam ? Cam.transform.right : Vector3.right;
                    var inicio = fim - direita * 4.5f + Vector3.up * 7f;
                    p = Vector3.Lerp(inicio, fim, k * k);
                    if (k >= 1) t.ativo = false;
                    break;
                }
                case LugarDoEfeito.ChaoDoHeroi:
                case LugarDoEfeito.ChaoDoInimigo:
                    p = (t.origem ? t.origem.position : Vector3.zero) + Vector3.up * 0.02f;
                    break;
                default:
                    p = t.origem == inimigo ? Alvo(t.altura) : Corpo(t.origem, t.altura);
                    break;
            }
            t.r.transform.position = p + paraCamera;
            if (Cam) t.r.transform.rotation = Cam.transform.rotation;
        }

        // Golpe final no chefe: câmera lenta, faixas de cinema, clarão e o monstro se desfazendo em pixels
        public void GolpeFinal(MonstroEmSprite monstro)
        {
            var quadro = monstro.QuadroAtual;
            var paleta = monstro.PaletaAtual;
            if (quadro == null || paleta == null) return;
            var t = Livre();
            if (t == null) return;
            cinema.Comecar(1.6f, 0.05f);
            cinema.Clarao();
            feedback?.CameraLenta(1.1f, 0.25f);
            feedback?.Tremer(0.35f, 0.6f);
            t.quadros = SpriteDeEfeito.Desintegrar(quadro, paleta, monstro.Escala);
            t.comeca = Time.time;
            t.porQuadro = 0.07f;
            t.voo = 0;
            t.laco = false;
            t.ativo = true;
            t.lugar = LugarDoEfeito.ChaoDoInimigo;
            t.origem = inimigo;
            t.r.transform.localScale = Vector3.one * (inimigo ? inimigo.lossyScale.y : 1);
            t.r.flipX = monstro.Espelhado;
            t.r.sprite = t.quadros[0];
            t.r.gameObject.SetActive(true);
            Posicionar(t, 0);
            monstro.Esconder(true);
            // explosão de luz no meio do corpo
            Iniciar(new EtapaDoEfeito { Quadros = "explosao", Cores = AnimacoesDeHabilidade.Sagrado, Lugar = LugarDoEfeito.Inimigo, Escala = 1.6f, PorQuadro = 0.06f, Altura = 1.2f }, inimigo);
            Agendar(0.12f, () => Iniciar(new EtapaDoEfeito { Quadros = "onda", Cores = AnimacoesDeHabilidade.Sagrado, Lugar = LugarDoEfeito.ChaoDoInimigo, Escala = 1.8f, PorQuadro = 0.05f }, inimigo));
        }

        Tocando brilhoDourado;

        // Estrelinhas e anel de ouro em volta do monstro dourado
        public void Dourado(bool ligado)
        {
            if (ligado && brilhoDourado == null) brilhoDourado = Laco("s_dourado", AnimacoesDeHabilidade.Sagrado, 0, true);
            if (brilhoDourado != null)
            {
                brilhoDourado.r.gameObject.SetActive(ligado);
                brilhoDourado.r.transform.localScale = Vector3.one * 1.4f * EscalaDoInimigo;
            }
        }

        // Mostra os laços dos efeitos ativos no inimigo e a fúria do chefe a partir da fase 1
        public void Status(EfeitosNoInimigo efeitos, int faseDoChefe)
        {
            for (int i = 0; i < status.Length; i++)
            {
                bool tem = efeitos.Tem((EfeitoDeStatus)i);
                if (tem && status[i] == null)
                {
                    var (q, c) = AnimacoesDeHabilidade.DoStatus((EfeitoDeStatus)i);
                    status[i] = Laco(q, c, (EfeitoDeStatus)i == EfeitoDeStatus.Atordoado ? 2.3f : (EfeitoDeStatus)i == EfeitoDeStatus.Congelado ? 0 : 0.7f,
                        (EfeitoDeStatus)i == EfeitoDeStatus.Congelado);
                }
                if (status[i] != null && status[i].r.gameObject.activeSelf != tem) status[i].r.gameObject.SetActive(tem);
            }
            bool brava = faseDoChefe > 0;
            if (brava && furia == null)
            {
                var (q, c) = AnimacoesDeHabilidade.DaFaseDoChefe;
                furia = Laco(q, c, 0, true);
            }
            if (furia != null)
            {
                if (furia.r.gameObject.activeSelf != brava) furia.r.gameObject.SetActive(brava);
                furia.r.transform.localScale = Vector3.one * (1.6f + faseDoChefe * 0.6f) * EscalaDoInimigo;
            }
        }

        Tocando Laco(string quadros, CoresDoEfeito cores, float altura, bool noChao)
        {
            var t = NovoTocando();
            t.quadros = SpriteDeEfeito.Quadros(quadros, cores, noChao);
            t.porQuadro = 0.09f;
            t.laco = true;
            t.ativo = true;
            t.lugar = noChao ? LugarDoEfeito.ChaoDoInimigo : LugarDoEfeito.Inimigo;
            t.origem = inimigo;
            t.altura = altura;
            t.comeca = Time.time;
            t.r.sprite = t.quadros[0];
            t.r.sortingOrder = 90;
            return t;
        }

        void Update()
        {
            float agora = Time.time;
            for (int i = agenda.Count - 1; i >= 0; i--)
            {
                if (agora < agenda[i].em) continue;
                var a = agenda[i].acao;
                agenda.RemoveAt(i);
                a();
            }

            foreach (var t in pool) if (t.ativo) Avancar(t, agora);
            foreach (var t in status) if (t != null && t.r.gameObject.activeSelf) Avancar(t, agora);
            if (furia != null && furia.r.gameObject.activeSelf) Avancar(furia, agora);
            if (brilhoDourado != null && brilhoDourado.r.gameObject.activeSelf) Avancar(brilhoDourado, agora);
            cinema.Atualizar(Cam);
        }

        void Avancar(Tocando t, float agora)
        {
            float decorrido = agora - t.comeca;
            int q = (int)(decorrido / t.porQuadro);
            if (!t.laco && q >= t.quadros.Length)
            {
                t.ativo = false;
                t.r.gameObject.SetActive(false);
                return;
            }
            t.r.sprite = t.quadros[q % t.quadros.Length];
            Posicionar(t, decorrido);
            if (!t.ativo) t.r.gameObject.SetActive(false);
        }

        void OnDestroy()
        {
            if (material) Destroy(material);
            cinema.Destruir();
        }

        // Camada de cinema das ultimates: faixas pretas que entram, tela escurecendo em volta, zoom curto e clarão no impacto
        class Cinema
        {
            readonly RectTransform cima, baixo;
            readonly Image escuro, clarao;
            readonly GameObject raiz;
            float comecou = -10, dura, impacto, claraoEm = -10, campoOriginal = -1;

            public Cinema()
            {
                raiz = new GameObject("Cinema", typeof(RectTransform));
                var canvas = raiz.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 5;   // abaixo da interface (10)
                escuro = Peca("Escuro", new Color(0.02f, 0.01f, 0.04f, 0));
                cima = (RectTransform)Peca("Faixa de Cima", Color.black).transform;
                baixo = (RectTransform)Peca("Faixa de Baixo", Color.black).transform;
                clarao = Peca("Clarao", new Color(1, 0.97f, 0.88f, 0));
                Faixa(cima, 1);
                Faixa(baixo, 0);
                raiz.SetActive(false);
            }

            Image Peca(string nome, Color cor)
            {
                var go = new GameObject(nome, typeof(RectTransform), typeof(Image));
                go.transform.SetParent(raiz.transform, false);
                var img = go.GetComponent<Image>();
                img.color = cor;
                img.raycastTarget = false;
                var rt = (RectTransform)go.transform;
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = rt.offsetMax = Vector2.zero;
                return img;
            }

            static void Faixa(RectTransform rt, float y)
            {
                rt.anchorMin = new Vector2(0, y);
                rt.anchorMax = new Vector2(1, y);
                rt.pivot = new Vector2(0.5f, y);
                rt.sizeDelta = new Vector2(0, 0);
            }

            public void Comecar(float duracao, float momentoDoImpacto)
            {
                comecou = Time.unscaledTime;
                dura = duracao + 0.25f;
                impacto = momentoDoImpacto;
                raiz.SetActive(true);
            }

            public void Clarao() => claraoEm = Time.unscaledTime;

            public void Atualizar(Camera cam)
            {
                if (!raiz.activeSelf) return;
                float t = Time.unscaledTime - comecou;
                // entra rápido, segura e sai rápido
                float k = Mathf.Clamp01(t / 0.14f) * Mathf.Clamp01((dura - t) / 0.2f);
                float altura = Screen.height * 0.09f * k;
                cima.sizeDelta = new Vector2(0, altura);
                baixo.sizeDelta = new Vector2(0, altura);
                escuro.color = new Color(0.02f, 0.01f, 0.04f, 0.32f * k);
                float c = 1 - Mathf.Clamp01((Time.unscaledTime - claraoEm) / 0.18f);
                clarao.color = new Color(1, 0.97f, 0.88f, 0.75f * c * c);

                if (cam)
                {
                    if (campoOriginal < 0) campoOriginal = cam.fieldOfView;
                    // aproxima um pouco até o impacto e volta com um soco depois dele
                    float zoom = t < impacto ? Mathf.SmoothStep(0, 1, t / Mathf.Max(0.01f, impacto)) * 0.1f : 0.1f * k;
                    cam.fieldOfView = campoOriginal * (1 - zoom);
                }
                if (t >= dura)
                {
                    raiz.SetActive(false);
                    if (cam && campoOriginal > 0) cam.fieldOfView = campoOriginal;
                    campoOriginal = -1;
                }
            }

            public void Destruir()
            {
                if (raiz) UnityEngine.Object.Destroy(raiz);
            }
        }
    }

    // Sprites dos quadros de um efeito, com as cores dele, feitos uma vez e guardados
    static class SpriteDeEfeito
    {
        // Quadros do monstro se desfazendo, com as cores dele; pivô no pé, como o sprite do monstro
        public static Sprite[] Desintegrar(DesenhoEmPixels quadro, Color[] paleta, float escala)
        {
            var desenhos = DesenhosDeEfeitos.Desintegrar(quadro, 14);
            int l = desenhos[0].Largura, a = desenhos[0].Altura;
            var tex = new Texture2D(l * desenhos.Length, a, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontSave,
                name = "desintegrar",
            };
            var px = new Color32[tex.width * a];
            for (int q = 0; q < desenhos.Length; q++)
            for (int y = 0; y < a; y++)
            for (int x = 0; x < l; x++)
            {
                byte t = desenhos[q].Em(x, y);
                px[y * tex.width + q * l + x] = t == Tons.Vazio ? new Color32(0, 0, 0, 0) : (Color32)paleta[t];
            }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            var s = new Sprite[desenhos.Length];
            // a margem do desintegrar é de 24 pixels: o pé do monstro fica nela
            var pivo = new Vector2(0.5f, 24f / a);
            float ppm = Visual.SpriteAnimado.PixelsPorMetro / Mathf.Max(0.01f, escala);
            for (int q = 0; q < s.Length; q++)
            {
                s[q] = Sprite.Create(tex, new Rect(q * l, 0, l, a), pivo, ppm, 0, SpriteMeshType.FullRect);
                s[q].hideFlags = HideFlags.DontSave;
            }
            return s;
        }

        public const float PixelsPorMetro = 24;
        static readonly Dictionary<string, Sprite[]> cache = new Dictionary<string, Sprite[]>();

        public static Sprite[] Quadros(string id, CoresDoEfeito cores, bool noChao)
        {
            string chave = id + cores.Base + noChao;
            if (cache.TryGetValue(chave, out var s)) return s;
            var desenhos = DesenhosDeEfeitos.Quadros(id);
            var paleta = Paleta(cores);
            int l = desenhos[0].Largura, a = desenhos[0].Altura;
            var tex = new Texture2D(l * desenhos.Count, a, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontSave,
                name = id,
            };
            var px = new Color32[tex.width * a];
            for (int q = 0; q < desenhos.Count; q++)
            for (int y = 0; y < a; y++)
            for (int x = 0; x < l; x++)
            {
                byte t = desenhos[q].Em(x, y);
                px[y * tex.width + q * l + x] = t == Tons.Vazio ? new Color32(0, 0, 0, 0) : paleta[t];
            }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            s = new Sprite[desenhos.Count];
            var pivo = noChao ? new Vector2(0.5f, 0.1f) : new Vector2(0.5f, 0.5f);
            for (int q = 0; q < s.Length; q++)
            {
                s[q] = Sprite.Create(tex, new Rect(q * l, 0, l, a), pivo, PixelsPorMetro, 0, SpriteMeshType.FullRect);
                s[q].hideFlags = HideFlags.DontSave;
            }
            cache[chave] = s;
            return s;
        }

        static Color32[] Paleta(CoresDoEfeito c)
        {
            var p = new Color32[Tons.Quantidade];
            for (int i = 0; i < p.Length; i++) p[i] = Cor(c.Base);
            p[Tons.Branco] = Cor(c.Nucleo);
            p[Tons.Brilho] = Cor(c.Brilho);
            p[Tons.BaseLuz] = Cor(c.Luz);
            p[Tons.Base] = Cor(c.Base);
            p[Tons.BaseSombra] = Cor(c.Sombra);
            p[Tons.Segunda] = Cor(c.Fumaca);
            p[Tons.SegundaSombra] = Cor(c.FumacaEscura);
            p[Tons.Dourado] = Cor(c.Faisca);
            p[Tons.Contorno] = Cor(c.Contorno);
            return p;
        }

        static Color32 Cor(string hex) => ColorUtility.TryParseHtmlString(hex, out var c) ? (Color32)c : new Color32(255, 0, 255, 255);
    }
}
