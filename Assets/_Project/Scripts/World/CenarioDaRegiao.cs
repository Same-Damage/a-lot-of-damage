using System.Collections.Generic;
using ALotOfDamage.Core;
using ALotOfDamage.Visual;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using VContainer;

namespace ALotOfDamage.World
{
    // Monta o visual do mapa conforme a região da campanha: relevo da ilha, árvores, pedras, cristais e ruínas,
    // luz do sol, névoa, céu, pós-processamento (bloom, vinheta, cor e desfoque no fundo), mar de mar e partículas.
    // As regras de onde cada coisa nasce ficam em RegrasDoCenario; aqui só se desenha.
    public class CenarioDaRegiao : MonoBehaviour
    {
        public Light sol;
        public Camera camera_;
        public Transform jogador;
        public Material materialBase;          // URP Lit
        public Material materialDosSprites;    // URP Lit com recorte por alfa
        public Material materialDoMar;     // URP Unlit
        public Material materialDasParticulas; // URP Particles Unlit, transparente aditivo
        public ParametrosDaIlha ilha = new ParametrosDaIlha();
        [Tooltip("Parte da quantidade de objetos da região (a arena da batalha usa menos que o mapa)")]
        public float densidadeDeObjetos = 1;
        [Tooltip("Arena: nada nasce entre a câmera e o centro da luta")]
        public bool livreAteACamera;
        [Tooltip("Desligado: usa a primeira região (abertura e tela inicial, antes de haver personagem)")]
        public bool regiaoDaCampanha = true;
        [Tooltip("Mundo em blocos: o chão vem do MundoDosBlocos; aqui ficam só luz, névoa, pós-processamento e partículas")]
        public bool soAmbiente;

        ConsultarCampanha consultarCampanha;
        readonly List<Object> criados = new List<Object>();
        Material mar;
        SpritesDoCenario sprites;

        // Para o mini mapa desenhar o chão: as cores e a semente da região montada
        public VisualDaRegiao Visual { get; private set; }
        public int Semente { get; private set; }
        DepthOfField desfoque;
        float focoAplicado = -1;
        CameraIsometrica iso;

        // distância em que o desfoque está focado (o jogador fica nítido até ela)
        public float FocoDoDesfoque => focoAplicado;
        Vector2 ondulacao;
        Transform particulas;

        [Inject]
        public void Construir(ConsultarCampanha consultarCampanha) => this.consultarCampanha = consultarCampanha;

        void Start()
        {
            var regiao = regiaoDaCampanha ? consultarCampanha.Executar().Regiao : null;
            var visual = Densidade(regiao?.Visual ?? new VisualDaRegiao(), densidadeDeObjetos);
            int semente = Semente = SementeDe(regiao?.Nome);
            Visual = visual;
            // o desfoque segue o zoom desta câmera, também quando só o ambiente é montado (mundo em blocos)
            var cam = camera_ ? camera_ : Camera.main;
            iso = cam ? cam.GetComponent<CameraIsometrica>() : null;

            if (soAmbiente)
            {
                if (TryGetComponent<Renderer>(out var desenho)) desenho.enabled = false;
                if (TryGetComponent<Collider>(out var colisor)) colisor.enabled = false;
            }
            else
            {
                MontarIlha(visual, semente);
                MontarObjetos(visual, semente);
            }
            Iluminar(visual);
            PosProcessamento(visual);
            if (!soAmbiente) MontarMar(visual);
            MontarParticulas(visual);
        }

        void Update()
        {
            if (mar)
            {
                ondulacao.x += Time.deltaTime * 0.0035f;
                ondulacao.y += Time.deltaTime * 0.0015f;
                mar.mainTextureOffset = ondulacao;
            }
            if (particulas && jogador) particulas.position = jogador.position;
            if (sprites != null) Balancar();
            // o desfoque acompanha o zoom: o jogador fica sempre nítido
            if (desfoque && iso && Mathf.Abs(iso.distancia - focoAplicado) > 0.25f) Focar(iso.distancia);
        }

        void Focar(float foco)
        {
            focoAplicado = foco;
            desfoque.gaussianStart.Override(foco + 14);
            desfoque.gaussianEnd.Override(foco + 45);
        }

        // Cópia do visual com a quantidade de cada objeto multiplicada
        static VisualDaRegiao Densidade(VisualDaRegiao v, float d)
        {
            if (Mathf.Approximately(d, 1)) return v;
            var c = JsonUtility.FromJson<VisualDaRegiao>(JsonUtility.ToJson(v));
            int M(int n) => Mathf.RoundToInt(n * d);
            c.Arvores = M(v.Arvores); c.Pinheiros = M(v.Pinheiros); c.Pedras = M(v.Pedras); c.Cristais = M(v.Cristais);
            c.Ruinas = M(v.Ruinas); c.Arbustos = M(v.Arbustos); c.Grama = M(v.Grama);
            return c;
        }

        void Balancar() => sprites.Atualizar(Time.time, iso ? iso.Orientacao : camera_ ? camera_.transform.rotation : Quaternion.identity, transform);

        void OnDestroy()
        {
            foreach (var o in criados) if (o) Destroy(o);
        }

        // Mesmo nome de região, mesma semente (string.GetHashCode muda entre plataformas)
        public static int SementeDe(string nome)
        {
            unchecked
            {
                int h = 17;
                if (nome != null) foreach (char c in nome) h = h * 31 + c;
                return h & 0x7FFFFFFF;
            }
        }

        static Color Cor(string hex) => ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta;

        Material NovoMaterial(Color cor)
        {
            var m = new Material(materialBase) { color = cor };
            m.SetFloat("_Smoothness", 0.08f);
            criados.Add(m);
            return m;
        }

        // ---------- ilha e objetos ----------

        void MontarIlha(VisualDaRegiao v, int semente)
        {
            // O colisor (e o NavMesh) vêm do editor; o relevo da borda muda por região só no visual
            var malha = MalhaDaIlha.Criar(ilha, semente);
            criados.Add(malha);
            GetComponent<MeshFilter>().sharedMesh = malha;
            var chao = NovoMaterial(Color.white);
            chao.mainTexture = TexturaDoChao(v, semente);
            criados.Add(chao.mainTexture);
            var areia = NovoMaterial(Color.white);
            areia.mainTexture = TexturaDeGrao(Cor(v.CorDaAreia), 256, semente + 1);
            criados.Add(areia.mainTexture);
            GetComponent<MeshRenderer>().sharedMaterials = new[] { chao, areia };
        }

        void MontarObjetos(VisualDaRegiao v, int semente)
        {
            var livres = new List<AreaLivre>();
            foreach (var inimigo in FindObjectsByType<InimigoDoMapa>(FindObjectsSortMode.None))
                livres.Add(new AreaLivre(inimigo.transform.position.x, inimigo.transform.position.z, 3.5f));
            var olho = camera_ ? camera_ : Camera.main;
            if (livreAteACamera && olho) livres.AddRange(CorredorLivre.Entre(olho.transform.position.x, olho.transform.position.z, 0, 0, 4f));

            var itens = RegrasDoCenario.Espalhar(ilha, v, semente, livres);
            sprites = new SpritesDoCenario(v);
            var obstaculos = new GameObject("Obstaculos").transform;
            obstaculos.SetParent(transform, false);
            foreach (var item in itens)
            {
                sprites.Adicionar(item, semente);
                if (RegrasDoCenario.Bloqueia(item.Tipo) && item.X * item.X + item.Z * item.Z < ilha.RaioAndavel * ilha.RaioAndavel)
                    CriarObstaculo(obstaculos, item);
            }

            var malha = sprites.Criar();
            criados.Add(malha);
            criados.Add(sprites.Atlas);
            var folhas = new Material(materialDosSprites ? materialDosSprites : materialBase) { mainTexture = sprites.Atlas };
            criados.Add(folhas);
            var sp = new GameObject("Sprites do Cenario", typeof(MeshFilter), typeof(MeshRenderer));
            sp.transform.SetParent(transform, false);
            sp.GetComponent<MeshFilter>().sharedMesh = malha;
            Balancar();
            var r = sp.GetComponent<MeshRenderer>();
            r.sharedMaterial = folhas;
            r.receiveShadows = false;
        }

        // Grão em pixel art: quatro tons em volta da cor, em manchas, sem filtro; ladrilha sem emenda
        static Texture2D TexturaDeGrao(Color cor, int n, int semente)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point };
            var px = new Color[n * n];
            float[] tons = { 0.84f, 0.94f, 1f, 1.08f };
            int camada = semente % 1000;
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float v = RuidoSuave(x * 4f / n, y * 4f / n, 4, camada) * 0.55f + Ruido.Valor(x + camada, y) * 0.45f;
                var c = cor * tons[Mathf.Clamp((int)(v * tons.Length), 0, tons.Length - 1)];
                c.a = 1;
                px[y * n + x] = c;
            }
            t.SetPixels(px);
            t.Apply(true);
            return t;
        }

        static void CriarObstaculo(Transform pai, ItemDoCenario item)
        {
            float raio = item.Escala * (item.Tipo switch
            {
                TipoDeItemDoCenario.Ruina => 0.95f,
                TipoDeItemDoCenario.Pedra => 0.9f,
                TipoDeItemDoCenario.Cristal => 0.7f,
                TipoDeItemDoCenario.Pinheiro => 0.45f,
                _ => 0.55f,
            });
            var go = new GameObject(item.Tipo.ToString());
            go.transform.SetParent(pai, false);
            go.transform.position = new Vector3(item.X, item.Y + 1, item.Z);
            var colisor = go.AddComponent<CapsuleCollider>();
            colisor.radius = raio;
            colisor.height = 3;
            var obstaculo = go.AddComponent<NavMeshObstacle>();
            obstaculo.shape = NavMeshObstacleShape.Capsule;
            obstaculo.radius = raio;
            obstaculo.height = 3;
            obstaculo.carving = true;
            obstaculo.carveOnlyStationary = true;
        }

        // ---------- luz, névoa e pós ----------

        void Iluminar(VisualDaRegiao v)
        {
            Color ceu = Cor(v.CorDoCeu), nevoa = Cor(v.CorDaNevoa), grama = Cor(v.CorDaGrama);
            if (sol)
            {
                sol.color = Cor(v.CorDoSol);
                sol.intensity = v.IntensidadeDoSol;
                sol.shadows = LightShadows.Soft;
                sol.shadowStrength = 0.75f;
                sol.transform.rotation = Quaternion.Euler(48, -35, 0);
            }
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = ceu * 0.95f;
            RenderSettings.ambientEquatorColor = nevoa * 0.75f;
            RenderSettings.ambientGroundColor = grama * 0.35f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = v.DensidadeDaNevoa;
            RenderSettings.fogColor = nevoa;
            if (camera_)
            {
                camera_.clearFlags = CameraClearFlags.SolidColor;
                camera_.backgroundColor = nevoa;
            }
        }

        void PosProcessamento(VisualDaRegiao v)
        {
            if (!camera_) return;
            camera_.GetUniversalAdditionalCameraData().renderPostProcessing = true;

            var perfil = ScriptableObject.CreateInstance<VolumeProfile>();
            criados.Add(perfil);
            var volume = gameObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = perfil;

            var bloom = perfil.Add<Bloom>(true);
            bloom.threshold.Override(0.95f);
            bloom.intensity.Override(0.6f);
            bloom.scatter.Override(0.7f);

            var vinheta = perfil.Add<Vignette>(true);
            vinheta.intensity.Override(0.3f);
            vinheta.smoothness.Override(0.45f);

            var cor = perfil.Add<ColorAdjustments>(true);
            cor.postExposure.Override(0.1f);
            cor.contrast.Override(14f);
            cor.saturation.Override(14f);
            cor.colorFilter.Override(Color.Lerp(Color.white, Cor(v.CorDoSol), 0.25f));

            perfil.Add<Tonemapping>(true).mode.Override(TonemappingMode.Neutral);

            // Desfoque no fundo da tela, o efeito "miniatura" do HD-2D; caro demais para celular
            if (Application.isMobilePlatform) return;
            // a câmera ainda pode não ter chegado na posição no Start: usa a distância configurada nela
            var iso = camera_.GetComponent<CameraIsometrica>();
            float foco = iso ? iso.distancia : 30;
            desfoque = perfil.Add<DepthOfField>(true);
            desfoque.mode.Override(DepthOfFieldMode.Gaussian);
            Focar(foco);
            desfoque.gaussianMaxRadius.Override(0.8f);
        }

        // ---------- mar e partículas ----------

        // Plano de água no nível do mar, com o ruído suave deslizando como ondulação
        void MontarMar(VisualDaRegiao v)
        {
            if (!materialDoMar) return;
            var m = new Malhas(1);
            const float lado = 500;
            m.Quad(0, new Vector3(-lado, 0, -lado), new Vector3(-lado, 0, lado), new Vector3(lado, 0, lado), new Vector3(lado, 0, -lado));
            var malha = m.Criar("Mar");
            var uv = new Vector2[malha.vertexCount];
            var vertices = malha.vertices;
            for (int i = 0; i < uv.Length; i++) uv[i] = new Vector2(vertices[i].x, vertices[i].z) / (lado * 2) + Vector2.one * 0.5f;
            malha.uv = uv;
            criados.Add(malha);

            mar = new Material(materialDoMar) { color = Cor(v.CorDoMar), mainTexture = TexturaDaOndulacao() };
            // mesma densidade de pixels do resto do cenário
            mar.mainTextureScale = Vector2.one * (lado * 2 * SpritesDoCenario.PixelsPorMetro / 64);
            criados.Add(mar);
            criados.Add(mar.mainTexture);

            var go = new GameObject("Mar", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0, ilha.NivelDoMar, 0);
            go.GetComponent<MeshFilter>().sharedMesh = malha;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = mar;
            r.shadowCastingMode = ShadowCastingMode.Off;
        }

        // Chão em pixel art: grama em três tons com manchas grandes e clareiras de terra; ladrilha sem emenda
        static Texture2D TexturaDoChao(VisualDaRegiao v, int semente)
        {
            const int n = 256;
            Color grama = Cor(v.CorDaGrama), terra = Cor(v.CorDaTerra);
            var t = new Texture2D(n, n, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point };
            var px = new Color[n * n];
            int camada = semente % 1000;
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float manchas = RuidoSuave(x * 3f / n, y * 3f / n, 3, camada);
                float clareira = RuidoSuave(x * 3f / n, y * 3f / n, 3, camada + 5);
                float grao = Ruido.Valor(x + camada, y);
                float tom = manchas * 0.6f + grao * 0.4f;
                var c = tom < 0.38f ? grama * 0.86f : tom > 0.62f ? grama * 1.1f : grama;
                if (clareira > 0.72f)
                {
                    float borda = Mathf.InverseLerp(0.72f, 0.78f, clareira);
                    if (grao < borda) c = terra * (0.92f + grao * 0.16f);
                }
                c.a = 1;
                px[y * n + x] = c;
            }
            t.SetPixels(px);
            t.Apply(true);
            return t;
        }

        // Água em pixel art: ruído suave que ladrilha sem emenda, em três tons e sem filtro
        static Texture2D TexturaDaOndulacao()
        {
            const int n = 64;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float v = 0, peso = 0.55f, total = 0;
                for (int o = 0, celulas = 4; o < 4; o++, celulas *= 2, peso *= 0.5f)
                {
                    v += RuidoSuave(x * celulas / (float)n, y * celulas / (float)n, celulas, o) * peso;
                    total += peso;
                }
                v /= total;
                float claro = v < 0.45f ? 0 : v < 0.6f ? 0.45f : 1;
                px[y * n + x] = Color.Lerp(new Color(0.72f, 0.76f, 0.86f), Color.white, claro);
            }
            t.SetPixels(px);
            t.Apply(true);
            return t;
        }

        static float RuidoSuave(float x, float y, int periodo, int camada)
        {
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            float fx = x - x0, fy = y - y0;
            fx = fx * fx * (3 - 2 * fx);
            fy = fy * fy * (3 - 2 * fy);
            float V(int i, int j) => Ruido.Valor(((i % periodo) + periodo) % periodo + camada * 977, ((j % periodo) + periodo) % periodo);
            return Mathf.Lerp(Mathf.Lerp(V(x0, y0), V(x0 + 1, y0), fx), Mathf.Lerp(V(x0, y0 + 1), V(x0 + 1, y0 + 1), fx), fy);
        }

        void MontarParticulas(VisualDaRegiao v)
        {
            if (v.Particulas == TipoDeParticula.Nenhuma || !materialDasParticulas) return;

            var go = new GameObject("Particulas do Ambiente");
            go.transform.SetParent(transform, false);
            particulas = go.transform;
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var principal = ps.main;
            principal.loop = true;
            principal.simulationSpace = ParticleSystemSimulationSpace.World;
            principal.maxParticles = 150;
            principal.startLifetime = new ParticleSystem.MinMaxCurve(5, 9);
            principal.startSpeed = 0.2f;

            var forma = ps.shape;
            forma.shapeType = ParticleSystemShapeType.Box;
            forma.scale = new Vector3(36, 6, 36);
            forma.position = new Vector3(0, 3, 0);

            var ruido = ps.noise;
            ruido.enabled = true;
            ruido.frequency = 0.3f;

            var emissao = ps.emission;
            var vida = ps.colorOverLifetime;
            vida.enabled = true;
            var fade = new Gradient();
            fade.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, 0.2f), new GradientAlphaKey(1, 0.8f), new GradientAlphaKey(0, 1) });
            vida.color = fade;

            switch (v.Particulas)
            {
                case TipoDeParticula.Folhas:
                    principal.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.22f);
                    principal.startColor = new ParticleSystem.MinMaxGradient(Cor(v.CorDaFolhagem) * 1.3f, new Color(0.95f, 0.75f, 0.3f));
                    principal.gravityModifier = 0.02f;
                    principal.startRotation = new ParticleSystem.MinMaxCurve(0, Mathf.PI * 2);
                    ruido.strength = 0.6f;
                    emissao.rateOverTime = 10;
                    break;
                case TipoDeParticula.Vagalumes:
                    principal.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.2f);
                    principal.startColor = new Color(1f, 0.92f, 0.45f);
                    ruido.strength = 0.9f;
                    emissao.rateOverTime = 14;
                    break;
                case TipoDeParticula.Poeira:
                    principal.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.11f);
                    principal.startColor = Color.Lerp(Cor(v.CorDaNevoa), Color.white, 0.5f);
                    ruido.strength = 0.4f;
                    emissao.rateOverTime = 18;
                    break;
            }

            var material = new Material(materialDasParticulas) { mainTexture = TexturaDePonto() };
            criados.Add(material);
            criados.Add(material.mainTexture);
            var renderizador = go.GetComponent<ParticleSystemRenderer>();
            renderizador.sharedMaterial = material;
            renderizador.shadowCastingMode = ShadowCastingMode.Off;
            ps.Play();
        }

        static Texture2D TexturaDePonto()
        {
            const int n = 32;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n / 2f, n / 2f)) / (n / 2f);
                float a = Mathf.Clamp01(1 - d);
                px[y * n + x] = new Color(1, 1, 1, a * a);
            }
            t.SetPixels(px);
            t.Apply();
            return t;
        }
    }
}
