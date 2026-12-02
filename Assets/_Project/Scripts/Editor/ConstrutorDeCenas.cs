using System.Linq;
using ALotOfDamage.Combat;
using ALotOfDamage.Core;
using ALotOfDamage.Infrastructure;
using ALotOfDamage.UI;
using ALotOfDamage.Network;
using ALotOfDamage.World;
using ALotOfDamage.Visual;
using UnityEditor;
using UnityEditor.SceneManagement;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace ALotOfDamage.Ferramentas
{
    // Menu que monta as cenas de protótipo com placeholders
    public static partial class ConstrutorDeCenas
    {
        const string Pasta = "Assets/_Project/Scenes";

        // Também usado em linha de comando (-executeMethod)
        [MenuItem("A Lot of Damage/Recriar todas as cenas")]
        public static void CriarTodas()
        {
            CriarBalanceamento();
            CriarIntro();
            CriarInicio();
            CriarBatalha();
            CriarCidade();
            CriarTaverna();
            CriarMapa();
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene($"{Pasta}/Intro.unity", true),
                new EditorBuildSettingsScene($"{Pasta}/Inicio.unity", true),
                new EditorBuildSettingsScene($"{Pasta}/Mapa.unity", true),
                new EditorBuildSettingsScene($"{Pasta}/Batalha.unity", true),
                new EditorBuildSettingsScene($"{Pasta}/Cidade.unity", true),
                new EditorBuildSettingsScene($"{Pasta}/Taverna.unity", true),
            };
        }

        // Cria os assets de balanceamento com os valores padrão, se ainda não existirem
        [MenuItem("A Lot of Damage/Criar assets de balanceamento")]
        public static void CriarBalanceamento()
        {
            CriarAssetSeFaltar<BalanceamentoDeUpgrades>();
            CriarAssetSeFaltar<BalanceamentoDaForja>();
            CriarAssetSeFaltar<BalanceamentoDoBestiario>();
            CriarAssetSeFaltar<BalanceamentoDePersonagens>();
            CriarAssetSeFaltar<BalanceamentoDaCampanha>();
            CriarAssetSeFaltar<BalanceamentoDasConquistas>();
            CriarAssetSeFaltar<BalanceamentoDasReliquias>();
            CriarAssetSeFaltar<BalanceamentoDaTaverna>();
            CriarAssetSeFaltar<BalanceamentoDaGuilda>();
            CriarAssetSeFaltar<BalanceamentoDaHistoria>();
            AdicionarRecursosQueFaltam();
            AssetDatabase.SaveAssets();
        }

        // Ponto de coleta novo no código (ex.: veios da mineração) entra no asset que já existe, e o que virou veio
        // no código é trocado inteiro; os outros ficam como estão no asset
        static void AdicionarRecursosQueFaltam()
        {
            var asset = BalanceamentoDaCampanha.Carregar();
            if (!asset) return;
            bool mudou = false;
            foreach (var r in ScriptableObject.CreateInstance<BalanceamentoDaCampanha>().recursos)
            {
                int i = asset.recursos.FindIndex(x => x.Id == r.Id);
                if (i < 0) { asset.recursos.Add(r); mudou = true; }
                else if (asset.recursos[i].Forma != r.Forma) { asset.recursos[i] = r; mudou = true; }
            }
            if (mudou) EditorUtility.SetDirty(asset);
        }

        static void CriarAssetSeFaltar<T>() where T : ScriptableObject
        {
            const string pasta = "Assets/_Project/Data/Resources";
            string caminho = $"{pasta}/{typeof(T).Name}.asset";
            if (AssetDatabase.LoadAssetAtPath<T>(caminho)) return;

            if (!AssetDatabase.IsValidFolder("Assets/_Project/Data")) AssetDatabase.CreateFolder("Assets/_Project", "Data");
            if (!AssetDatabase.IsValidFolder(pasta)) AssetDatabase.CreateFolder("Assets/_Project/Data", "Resources");
            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<T>(), caminho);
        }

        [MenuItem("A Lot of Damage/Criar cena: Mapa")]
        public static void CriarMapa()
        {
            var cena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            new GameObject("Escopo da Cena").AddComponent<EscopoDaCena>();
            Random.InitState(42);

            // Ilha flutuante: o relevo da borda e os objetos mudam por região em tempo de jogo (CenarioDaRegiao);
            // a forma base fica salva aqui para o colisor e o NavMesh
            var parametrosDaIlha = new ParametrosDaIlha();
            var ilha = new GameObject("Ilha", typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));
            var malhaDaIlha = SalvarAsset(MalhaDaIlha.Criar(parametrosDaIlha, 0), $"{Pasta}/Mapa/Ilha.asset");
            ilha.GetComponent<MeshFilter>().sharedMesh = malhaDaIlha;
            ilha.GetComponent<MeshCollider>().sharedMesh = malhaDaIlha;
            var materialDoCenario = MaterialDoMapa("Cenario", "Universal Render Pipeline/Lit");
            ilha.GetComponent<MeshRenderer>().sharedMaterials = new[] { materialDoCenario, materialDoCenario };
            var cenario = ilha.AddComponent<CenarioDaRegiao>();
            cenario.ilha = parametrosDaIlha;
            cenario.materialBase = materialDoCenario;
            cenario.materialDosSprites = MaterialDosSprites();
            cenario.materialDoMar = MaterialDoMapa("Mar", "Universal Render Pipeline/Unlit");
            cenario.materialDasParticulas = MaterialDoMapa("Particulas", "Universal Render Pipeline/2D/Sprite-Unlit-Default");
            CriarMuralha(parametrosDaIlha);

            var jogador = new GameObject("Jogador") { tag = "Player" };
            jogador.transform.position = new Vector3(0, 1, 0);
            jogador.AddComponent<CharacterController>();
            var movimento = jogador.AddComponent<MovimentoDoJogador>();
            jogador.AddComponent<AtaqueNoMapa>();

            // Heróis em pixel art, com os pés na base do CharacterController
            var herois = CriarHerois(jogador.transform, new Vector3(0, -1f, 0), Vector3.zero);
            var boneco = herois.herois[0];
            CriarSombra(jogador.transform, new Vector3(0, -0.98f, 0), 0.9f, 0.5f, 0.6f);
            movimento.boneco = boneco;
            jogador.GetComponent<AtaqueNoMapa>().boneco = boneco;
            jogador.AddComponent<MarcadorNoMapa>().tipo = TipoDeMarcador.Jogador;

            // Follower ativo acompanhando o jogador
            var follower = CriarFollower(new Vector3(-1.6f, 2.8f, 0), Vector3.back);
            follower.seguidor = follower.gameObject.AddComponent<SeguidorNoMapa>();
            follower.seguidor.alvo = jogador.transform;

            // Pontos de monstro: o tipo de cada um vem da região atual da campanha
            for (int i = 0; i < 9; i++)
            {
                float ang = Random.Range(0f, Mathf.PI * 2);
                float distancia = 12f + i * 2.2f;
                CriarPontoDeMonstro($"ponto_{i + 1}", i, false, new Vector3(Mathf.Cos(ang) * distancia, 1, Mathf.Sin(ang) * distancia));
            }
            CriarPontoDeMonstro("chefe", 0, true, new Vector3(0, 1, 32));

            // Pontos de coleta (ingredientes da alquimia), revezando os recursos da campanha
            // o veio raro (dá cristais) aparece uma vez só; os outros se revezam
            var todos = BalanceamentoDaCampanha.Carregar().recursos;
            var recursos = todos.FindAll(r => r.CristaisPorUnidade <= 0);
            var raro = todos.Find(r => r.CristaisPorUnidade > 0);
            for (int i = 0; i < 12 && recursos.Count > 0; i++)
            {
                float ang = i * 2.4f + 0.7f;
                float distancia = 7f + (i % 4) * 5f;
                var ponto = new GameObject($"Coleta {i + 1}").AddComponent<PontoDeColeta>();
                ponto.transform.position = new Vector3(Mathf.Cos(ang) * distancia, 1, Mathf.Sin(ang) * distancia);
                ponto.recursoId = i == 11 && raro != null ? raro.Id : recursos[i % recursos.Count].Id;
                ponto.gameObject.AddComponent<MarcadorNoMapa>().tipo = TipoDeMarcador.Coleta;
                ponto.materialBase = MaterialDosSprites();
            }

            var cam = Camera.main;
            var iso = cam.gameObject.AddComponent<CameraIsometrica>();
            // Câmera baixa e quase sem perspectiva, para os sprites ficarem retos e grandes na tela
            iso.inclinacao = 32f;
            iso.distancia = 30f;
            cam.fieldOfView = 24f;
            iso.alvo = jogador.transform;
            movimento.camera_ = cam.transform;
            cenario.camera_ = cam;
            cenario.jogador = jogador.transform;
            cenario.sol = Object.FindAnyObjectByType<Light>();

            var miniMapa = new GameObject("Mini mapa").AddComponent<MiniMapa>();
            miniMapa.jogador = jogador.transform;
            miniMapa.cenario = cenario;
            AssarNavMesh(ilha);

            // Na primeira região (Campos Verdes) o chão é o mundo em blocos: em jogo ele desliga a ilha
            // e leva monstros e coleta para o bloco atual (MundoDosBlocos)
            var mundo = NovoMundoDosBlocos(jogador.transform, movimento, iso);
            mundo.cenario = cenario;
            mundo.muralha = GameObject.Find("Muralha");
            mundo.miniMapaDaIlha = miniMapa;
            mundo.monstros = Object.FindObjectsByType<InimigoDoMapa>(FindObjectsSortMode.None).OrderBy(m => m.name).ToArray();
            mundo.coletas = Object.FindObjectsByType<PontoDeColeta>(FindObjectsSortMode.None).OrderBy(c => c.name).ToArray();

            CriarControlesDeToque();
            var janelas = new GameObject("Janelas");
            janelas.AddComponent<JanelaDeUpgrades>();
            janelas.AddComponent<JanelaDaForja>();
            janelas.AddComponent<JanelaDaArvore>();
            janelas.AddComponent<JanelaDoBestiario>();
            janelas.AddComponent<JanelaDaAscensao>();
            janelas.AddComponent<JanelaDasConquistas>();
            janelas.AddComponent<JanelaDosFollowers>();
            janelas.AddComponent<JanelaDasReliquias>();
            janelas.AddComponent<JanelaDaTaverna>();
            janelas.AddComponent<JanelaDasExpedicoes>();
            janelas.AddComponent<JanelaDaAlquimia>();
            janelas.AddComponent<JanelaDaGuilda>();
            janelas.AddComponent<RetratosDoDuelo>();   // sprites da reprodução do duelo da arena
            janelas.AddComponent<JanelaDaArena>();
            janelas.AddComponent<PortaoDaCidade>();
            janelas.AddComponent<JanelaDeChat>();
            janelas.AddComponent<JanelaDoRanking>();
            janelas.AddComponent<JanelaDaConta>();
            janelas.AddComponent<JanelaDosMapas>();   // só no editor e em build de desenvolvimento
            var vitrine = new GameObject("Vitrine do herói").AddComponent<VitrineDoHeroi>();
            vitrine.herois = herois;
            vitrine.brilho = herois.GetComponent<BrilhoDasArmas>();
            vitrine.janela = janelas.AddComponent<JanelaDeInventario>();
            new GameObject("HUD do Mapa").AddComponent<HudDoMapa>();
            new GameObject("Recompensa AFK").AddComponent<JanelaDaRecompensaAfk>();
            new GameObject("História").AddComponent<CaixaDeDialogo>();
            new GameObject("Nuvem").AddComponent<SincroniaDaNuvem>();
            Salvar(cena, "Mapa");
        }

        // Material das sombras de contato (sprite sem luz)
        static Material MaterialDasSombras()
        {
            const string caminho = "Assets/_Project/Art/Mapa/Sombra.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(caminho);
            if (material) return material;
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (!shader) shader = Shader.Find("Sprites/Default");
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, caminho);
            return material;
        }

        static void CriarSombra(Transform dono, Vector3 posicao, float largura, float profundidade, float opacidade = 0.45f)
        {
            var go = new GameObject("Sombra", typeof(SpriteRenderer));
            go.transform.SetParent(dono, false);
            go.transform.localPosition = posicao;
            go.GetComponent<SpriteRenderer>().sharedMaterial = MaterialDasSombras();
            var sombra = go.AddComponent<SombraDeContato>();
            sombra.largura = largura;
            sombra.profundidade = profundidade;
            sombra.opacidade = opacidade;
        }

        // Follower ativo: raiz que se move (segue o herói no mapa) e, dentro, o sprite da família dele,
        // montado em jogo pelo FollowerDaCena conforme o follower escolhido; a sombra é ajustada à altura de cada um
        static FollowerDaCena CriarFollower(Vector3 posicao, Vector3 olharPara)
        {
            var go = new GameObject("Follower");
            go.transform.position = posicao;
            var modelo = NovoSprite<FollowerEmSprite>("Modelo", go.transform);
            CriarSombra(go.transform, Vector3.zero, 0.6f, 0.35f, 0.35f);
            var f = go.AddComponent<FollowerDaCena>();
            f.modelo = modelo;
            f.sombra = go.GetComponentInChildren<SombraDeContato>();
            f.olharPara = olharPara;
            return f;
        }

        static void CriarPontoDeMonstro(string id, int indice, bool chefe, Vector3 posicao)
        {
            var go = new GameObject(chefe ? "Ponto do Chefe" : $"Ponto de Monstro {indice + 1}");
            go.transform.position = posicao;
            // o ponto fica 1 acima do chão (meio do agente); o sprite pisa no chão
            var modelo = NovoSprite<MonstroEmSprite>("Modelo", go.transform);
            modelo.transform.localPosition = new Vector3(0, -1, 0);

            var agente = go.AddComponent<NavMeshAgent>();
            agente.radius = 0.5f;
            agente.acceleration = 20f;
            go.AddComponent<MarcadorNoMapa>().tipo = chefe ? TipoDeMarcador.Chefe : TipoDeMarcador.Monstro;
            var e = go.AddComponent<InimigoDoMapa>();
            e.idDoInimigo = id;
            e.indiceDoPonto = indice;
            e.pontoDoChefe = chefe;
            e.modelo = modelo;
        }

        // Parede invisível na beira da área andável: os morros e o penhasco ficam só de cenário
        static void CriarMuralha(ParametrosDaIlha p)
        {
            var muralha = new GameObject("Muralha");
            const int pedacos = 48;
            float raio = p.RaioAndavel + 0.5f;
            float largura = 2 * Mathf.PI * raio / pedacos + 0.5f;
            for (int i = 0; i < pedacos; i++)
            {
                float ang = i * 360f / pedacos;
                var parte = new GameObject("Parede", typeof(BoxCollider));
                parte.transform.SetParent(muralha.transform, false);
                parte.transform.SetPositionAndRotation(Quaternion.Euler(0, ang, 0) * new Vector3(0, 2, raio), Quaternion.Euler(0, ang, 0));
                parte.GetComponent<BoxCollider>().size = new Vector3(largura, 6, 1);
                var modificador = parte.AddComponent<NavMeshModifier>();
                modificador.overrideArea = true;
                modificador.area = NavMesh.GetAreaFromName("Not Walkable");
            }
        }

        // Sprite em pixel art (herói, monstro, follower) com o material de recorte por alfa
        static T NovoSprite<T>(string nome, Transform pai) where T : Component
        {
            var go = new GameObject(nome);
            if (pai) go.transform.SetParent(pai, false);
            go.AddComponent<SpriteAnimado>().material = MaterialDosSprites();
            var existente = go.GetComponent<T>();   // o próprio SpriteAnimado, quando é ele que se pede
            return existente ? existente : go.AddComponent<T>();
        }

        // URP Lit com recorte por alfa: salvo como asset para o build levar a variante do shader
        static Material MaterialDosSprites()
        {
            var m = MaterialDoMapa("Sprites", "Universal Render Pipeline/Lit");
            m.SetFloat("_AlphaClip", 1);
            m.SetFloat("_Cutoff", 0.5f);
            m.EnableKeyword("_ALPHATEST_ON");
            m.SetOverrideTag("RenderType", "TransparentCutout");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
            m.SetFloat("_Cull", 0);
            m.SetFloat("_Smoothness", 0.05f);
            EditorUtility.SetDirty(m);
            return m;
        }

        static Material MaterialDoMapa(string nome, string shader)
        {
            string caminho = $"Assets/_Project/Art/Mapa/{nome}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(caminho);
            if (material) return material;
            if (!AssetDatabase.IsValidFolder("Assets/_Project/Art/Mapa")) AssetDatabase.CreateFolder("Assets/_Project/Art", "Mapa");
            material = new Material(Shader.Find(shader)) { enableInstancing = true };
            AssetDatabase.CreateAsset(material, caminho);
            return material;
        }

        static T SalvarAsset<T>(T asset, string caminho) where T : Object
        {
            if (!AssetDatabase.IsValidFolder($"{Pasta}/Mapa")) AssetDatabase.CreateFolder(Pasta, "Mapa");
            AssetDatabase.DeleteAsset(caminho);
            AssetDatabase.CreateAsset(asset, caminho);
            return asset;
        }

        // Gera o NavMesh do chão (obstáculos ficam como não andáveis) e salva ao lado da cena
        static void AssarNavMesh(GameObject chao)
        {
            var superficie = chao.AddComponent<NavMeshSurface>();
            superficie.collectObjects = CollectObjects.All;
            // Só colisores contam; monstros não têm colisor e o jogador fica de fora
            superficie.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            GameObject.FindWithTag("Player").AddComponent<NavMeshModifier>().ignoreFromBuild = true;
            superficie.BuildNavMesh();

            string pasta = $"{Pasta}/Mapa";
            if (!AssetDatabase.IsValidFolder(pasta)) AssetDatabase.CreateFolder(Pasta, "Mapa");
            string caminho = $"{pasta}/NavMesh.asset";
            AssetDatabase.DeleteAsset(caminho);
            AssetDatabase.CreateAsset(superficie.navMeshData, caminho);
        }

        static void CriarControlesDeToque(bool comAtaque = true)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();

            var canvasGo = new GameObject("Controles de Toque");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var escalador = canvasGo.AddComponent<CanvasScaler>();
            escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escalador.referenceResolution = new Vector2(1920, 1080);
            escalador.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();
            canvasGo.AddComponent<ControlesDeToque>();

            var circulo = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");

            // Joystick no canto inferior esquerdo
            var fundo = NovaImagem("Joystick", canvasGo.transform, circulo, new Color(1, 1, 1, 0.16f), 230);
            fundo.anchorMin = fundo.anchorMax = new Vector2(0, 0);
            fundo.anchoredPosition = new Vector2(220, 220);
            var pino = NovaImagem("Pino", fundo, circulo, new Color(1, 1, 1, 0.5f), 96);
            pino.GetComponent<Image>().raycastTarget = false;
            var joy = fundo.gameObject.AddComponent<JoystickVirtual>();
            joy.fundo = fundo;
            joy.pino = pino;

            if (!comAtaque) return;
            // Botão de ataque no canto inferior direito
            var ataque = NovaImagem("Botao de Ataque", canvasGo.transform, circulo, new Color(0.8f, 0.25f, 0.2f, 0.55f), 150);
            ataque.anchorMin = ataque.anchorMax = new Vector2(1, 0);
            ataque.anchoredPosition = new Vector2(-150, 150);
            ataque.gameObject.AddComponent<BotaoDeAtaque>();
        }

        static RectTransform NovaImagem(string nome, Transform pai, Sprite sprite, Color cor, float tamanho)
        {
            var go = new GameObject(nome, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(pai, false);
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.color = cor;
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(tamanho, tamanho);
            return rt;
        }

        [MenuItem("A Lot of Damage/Criar cena: Batalha")]
        public static void CriarBatalha()
        {
            var cena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            new GameObject("Escopo da Cena").AddComponent<EscopoDaCena>();

            var cam = Camera.main;
            // mais afastada e no meio do grupo, para a luta respirar entre herói, follower e inimigo
            cam.transform.position = new Vector3(-1.2f, 2.6f, -8.6f);
            cam.transform.rotation = Quaternion.Euler(10, 0, 0);

            // Arena: ilha pequena da região atual, com o mesmo cenário em pixel art do mapa e menos objetos
            var parametrosDaArena = new ParametrosDaIlha { RaioAndavel = 9, RaioDaBorda = 15, RaioDaPraia = 22, RaioLivreNoInicio = 7 };
            var arena = new GameObject("Arena", typeof(MeshFilter), typeof(MeshRenderer));
            var materialDaArena = MaterialDoMapa("Cenario", "Universal Render Pipeline/Lit");
            arena.GetComponent<MeshRenderer>().sharedMaterials = new[] { materialDaArena, materialDaArena };
            var cenarioDaArena = arena.AddComponent<CenarioDaRegiao>();
            cenarioDaArena.ilha = parametrosDaArena;
            cenarioDaArena.densidadeDeObjetos = 0.12f;
            cenarioDaArena.livreAteACamera = true;
            cenarioDaArena.materialBase = materialDaArena;
            cenarioDaArena.materialDosSprites = MaterialDosSprites();
            cenarioDaArena.materialDoMar = MaterialDoMapa("Mar", "Universal Render Pipeline/Unlit");
            cenarioDaArena.materialDasParticulas = MaterialDoMapa("Particulas", "Universal Render Pipeline/2D/Sprite-Unlit-Default");
            cenarioDaArena.camera_ = cam;
            cenarioDaArena.sol = Object.FindAnyObjectByType<Light>();

            var raiz = new GameObject("Inimigo");
            raiz.transform.position = new Vector3(0.8f, 0, 0);
            // virado para o herói, à esquerda e um pouco à frente
            var corpo = NovoSprite<MonstroEmSprite>("Modelo", raiz.transform);
            corpo.olharInicial = new Vector3(-1, 0, -0.5f);

            // ao lado do herói, no chão da arena, virado para o inimigo
            var follower = CriarFollower(new Vector3(-5f, 0, 0.6f), new Vector3(1, 0, -0.3f));

            // de lado, virados para o inimigo
            var herois = CriarHerois(null, new Vector3(-3f, 0, -0.6f), new Vector3(1, 0, 0.25f));

            // na batalha só marca a presença (a janela de recompensa aparece no mapa)
            new GameObject("Presença").AddComponent<JanelaDaRecompensaAfk>().mostrarJanela = false;
            new GameObject("Nuvem").AddComponent<SincroniaDaNuvem>().mostrarTelas = false;
            var combate = new GameObject("Combate").AddComponent<CombateClicker>();
            combate.visualDoInimigo = corpo.transform;
            combate.modeloDoInimigo = corpo;
            combate.modeloDoFollower = follower.modelo;
            combate.herois = herois;

            Salvar(cena, "Batalha");
        }


        const string CaminhoDoJogadorDaRede = "Assets/_Project/Online/JogadorNaCidade.prefab";

        // Cidade online: praça com casas numa ilha; os outros jogadores são desenhados pela CidadeOnline
        [MenuItem("A Lot of Damage/Criar cena: Cidade")]
        public static void CriarCidade()
        {
            var cena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            new GameObject("Escopo da Cena").AddComponent<EscopoDaCena>();

            var predios = new GameObject("Cidade", typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));
            var malha = SalvarAsset(ModeloDaCidade.Criar(RegrasDaCidade.Raio), $"{Pasta}/Mapa/Cidade.asset");
            predios.GetComponent<MeshFilter>().sharedMesh = malha;
            predios.GetComponent<MeshCollider>().sharedMesh = malha;
            var materiais = new Material[ModeloDaCidade.Cores.Length];
            for (int i = 0; i < materiais.Length; i++)
            {
                materiais[i] = MaterialDoMapa($"Cidade {i}", "Universal Render Pipeline/Lit");
                ColorUtility.TryParseHtmlString(ModeloDaCidade.Cores[i], out var cor);
                materiais[i].SetColor("_BaseColor", cor);
                materiais[i].SetFloat("_Smoothness", 0.05f);
                EditorUtility.SetDirty(materiais[i]);
            }
            predios.GetComponent<MeshRenderer>().sharedMaterials = materiais;
            CriarMuralha(new ParametrosDaIlha { RaioAndavel = RegrasDaCidade.Raio });

            var lugar = CriarLugarOnline(new Vector3(0, 1.1f, -9), false);
            var jogador = lugar.jogador;
            var movimento = lugar.movimento;
            var herois = lugar.herois;
            var iso = lugar.iso;
            var sol = Object.FindAnyObjectByType<Light>();
            sol.color = new Color(1f, 0.93f, 0.8f);
            sol.intensity = 1.25f;
            sol.transform.rotation = Quaternion.Euler(48, -35, 0);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.66f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.62f, 0.78f, 0.9f);
            RenderSettings.fogStartDistance = 45;
            RenderSettings.fogEndDistance = 120;

            // Pixel art: textura em cada parte da cidade, árvores e arbustos em sprite
            var cenarioDaCidade = predios.AddComponent<CenarioDaCidade>();
            cenarioDaCidade.materialDosSprites = MaterialDosSprites();
            cenarioDaCidade.cameraIsometrica = iso;
            cenarioDaCidade.raio = RegrasDaCidade.Raio;

            var missoes = lugar.janelas.AddComponent<JanelaDasMissoes>();
            lugar.janelas.AddComponent<PortaDaTaverna>().movimento = movimento;

            // NPCs das missões diárias, perto de onde trabalham, virados para a praça
            var npcs = new GameObject("NPCs").transform;
            var lugares = new[] { (16f, 17f), (62f, 16.5f), (180f, 18f), (298f, 16.5f) };
            for (int i = 0; i < AparenciasDosHerois.Npcs.Count; i++)
            {
                string nome = AparenciasDosHerois.Npcs[i].Id;
                var ponto = Quaternion.Euler(0, lugares[i].Item1, 0) * new Vector3(0, 0, lugares[i].Item2);
                var raizDoNpc = new GameObject(nome).transform;
                raizDoNpc.SetParent(npcs, false);
                raizDoNpc.position = ponto;
                var visual = NovoSprite<PersonagemEmSprite>("Sprite", raizDoNpc);
                visual.aparencia = nome;
                visual.armado = false;
                visual.olharInicial = -ponto;
                CriarSombra(raizDoNpc, new Vector3(0, 0.02f, 0), 0.9f, 0.5f, 0.6f);
                var marcador = raizDoNpc.gameObject.AddComponent<MarcadorNoMapa>();
                marcador.tipo = TipoDeMarcador.Npc;
                marcador.nome = nome;
                var npc = raizDoNpc.gameObject.AddComponent<NpcDaCidade>();
                npc.nome = nome;
                npc.janela = missoes;
            }

            // Duelo ao vivo entre jogadores da sala
            var duelo = new GameObject("Duelo").AddComponent<DueloNaCidade>();
            duelo.jogador = jogador.transform;
            duelo.herois = herois;
            duelo.movimento = movimento;
            duelo.cameraIsometrica = iso;
            var coliseu = new GameObject("Coliseu").AddComponent<MarcadorNoMapa>();
            coliseu.transform.position = new Vector3(RegrasDaCidade.CentroDoColiseuX, 0, RegrasDaCidade.CentroDoColiseuZ);
            coliseu.tipo = TipoDeMarcador.Coliseu;
            coliseu.nome = "Coliseu";
            var miniMapaDaCidade = new GameObject("Mini mapa").AddComponent<MiniMapa>();
            miniMapaDaCidade.jogador = jogador.transform;
            miniMapaDaCidade.raioDaCidade = RegrasDaCidade.Raio;
            new GameObject("Presença").AddComponent<JanelaDaRecompensaAfk>().mostrarJanela = false;
            new GameObject("Nuvem").AddComponent<SincroniaDaNuvem>().mostrarTelas = false;
            Salvar(cena, "Cidade");
        }

        struct LugarOnline
        {
            public GameObject jogador, janelas;
            public MovimentoDoJogador movimento;
            public HeroisDaCena herois;
            public CameraIsometrica iso;
            public CidadeOnline online;
        }

        // Jogador, câmera, rede, sala online e conversa: o que a praça e o salão da taverna têm em comum
        static LugarOnline CriarLugarOnline(Vector3 inicio, bool taverna)
        {
            var jogador = new GameObject("Jogador") { tag = "Player" };
            jogador.transform.position = inicio;
            jogador.AddComponent<CharacterController>();
            var movimento = jogador.AddComponent<MovimentoDoJogador>();
            movimento.voltaAoPonto = false;
            var herois = CriarHerois(jogador.transform, new Vector3(0, -1f, 0), Vector3.zero);
            movimento.boneco = herois.herois[0];
            CriarSombra(jogador.transform, new Vector3(0, -0.98f, 0), 0.9f, 0.5f, 0.6f);
            jogador.AddComponent<MarcadorNoMapa>().tipo = TipoDeMarcador.Jogador;
            var follower = CriarFollower(inicio + new Vector3(-1.6f, 1.7f, 0), Vector3.back);
            follower.seguidor = follower.gameObject.AddComponent<SeguidorNoMapa>();
            follower.seguidor.alvo = jogador.transform;

            var cam = Camera.main;
            var iso = cam.gameObject.AddComponent<CameraIsometrica>();
            iso.inclinacao = 32f;
            iso.distancia = 30f;
            cam.fieldOfView = 24f;
            iso.alvo = jogador.transform;
            movimento.camera_ = cam.transform;

            // rede: a CidadeOnline liga quando entra numa sala
            var rede = new GameObject("Rede").AddComponent<Unity.Netcode.NetworkManager>();
            var transporte = rede.gameObject.AddComponent<Unity.Netcode.Transports.UTP.UnityTransport>();
            rede.NetworkConfig = new Unity.Netcode.NetworkConfig { NetworkTransport = transporte, PlayerPrefab = JogadorDaRede(), EnableSceneManagement = false, TickRate = 10 };

            var online = new GameObject(taverna ? "Taverna online" : "Cidade online").AddComponent<CidadeOnline>();
            online.taverna = taverna;
            online.jogador = jogador.transform;
            online.herois = herois;
            online.modeloDeFollower = follower.modelo;
            online.modeloDeSombra = jogador.GetComponentInChildren<SombraDeContato>();

            CriarControlesDeToque(false);
            var janelas = new GameObject("Janelas");
            janelas.AddComponent<JanelaDeChat>();
            return new LugarOnline { jogador = jogador, janelas = janelas, movimento = movimento, herois = herois, iso = iso, online = online };
        }

        // Salão da taverna da praça: cena própria e sala online própria, com NPCs, atrações, mesas de xadrez e a cura da vida
        [MenuItem("A Lot of Damage/Criar cena: Taverna")]
        public static void CriarTaverna()
        {
            var cena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            new GameObject("Escopo da Cena").AddComponent<EscopoDaCena>();

            var salao = new GameObject("Salao", typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));
            var malha = SalvarAsset(ModeloDaTaverna.Criar(), $"{Pasta}/Mapa/Taverna.asset");
            salao.GetComponent<MeshFilter>().sharedMesh = malha;
            salao.GetComponent<MeshCollider>().sharedMesh = malha;
            var materiais = new Material[ModeloDaTaverna.Cores.Length];
            for (int i = 0; i < materiais.Length; i++)
            {
                materiais[i] = MaterialDoMapa($"Taverna {i}", "Universal Render Pipeline/Lit");
                ColorUtility.TryParseHtmlString(ModeloDaTaverna.Cores[i], out var cor);
                materiais[i].SetColor("_BaseColor", cor);
                materiais[i].SetFloat("_Smoothness", 0.05f);
                EditorUtility.SetDirty(materiais[i]);
            }
            salao.GetComponent<MeshRenderer>().sharedMaterials = materiais;
            var cenario = salao.AddComponent<CenarioDaCidade>();
            cenario.salaoDaTaverna = true;
            cenario.materialDosSprites = MaterialDosSprites();
            // paredes invisíveis um pouco para dentro das de pedra (a da frente também, menos o vão da porta)
            float l = RegrasDaTavernaDaCidade.MeiaLargura - 0.6f, f = RegrasDaTavernaDaCidade.MeioFundo - 0.6f;
            void Parede(Vector3 centro, Vector3 tamanho)
            {
                var p = new GameObject("Parede", typeof(BoxCollider));
                p.transform.position = centro;
                p.GetComponent<BoxCollider>().size = tamanho;
            }
            Parede(new Vector3(0, 2, f + 0.5f), new Vector3(l * 2 + 2, 6, 1));
            Parede(new Vector3(-l - 0.5f, 2, 0), new Vector3(1, 6, f * 2 + 2));
            Parede(new Vector3(l + 0.5f, 2, 0), new Vector3(1, 6, f * 2 + 2));
            Parede(new Vector3(0, 2, -f - 0.5f), new Vector3(l * 2 + 2, 6, 1));

            var lugar = CriarLugarOnline(new Vector3(RegrasDaTavernaDaCidade.ChegadaX, 1.1f, RegrasDaTavernaDaCidade.ChegadaZ), true);
            lugar.iso.distancia = 26f;
            cenario.cameraIsometrica = lugar.iso;

            // luz quente de dentro: sol fraco, ambiente âmbar, lareira e lustres
            var sol = Object.FindAnyObjectByType<Light>();
            sol.color = new Color(1f, 0.85f, 0.65f);
            sol.intensity = 0.55f;
            sol.transform.rotation = Quaternion.Euler(60, -30, 0);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.42f, 0.34f, 0.3f);
            RenderSettings.fog = false;
            void Luz(Vector3 onde, Color cor, float alcance, float forca)
            {
                var luz = new GameObject("Luz", typeof(Light)).GetComponent<Light>();
                luz.type = LightType.Point;
                luz.transform.position = onde;
                luz.color = cor;
                luz.range = alcance;
                luz.intensity = forca;
            }
            Luz(ModeloDaTaverna.Lareira + new Vector3(2, 1.2f, 0), new Color(1f, 0.55f, 0.25f), 12, 3.5f);
            for (int i = -1; i <= 1; i++) Luz(new Vector3(i * 8, ModeloDaTaverna.AlturaDaParede - 1.6f, 1), new Color(1f, 0.8f, 0.5f), 11, 2f);

            lugar.janelas.AddComponent<PortaDaTaverna>().saida = true;
            lugar.janelas.GetComponent<PortaDaTaverna>().movimento = lugar.movimento;
            lugar.janelas.AddComponent<DescansoNaTaverna>();
            var mesas = new GameObject("Mesas de xadrez").AddComponent<MesasDaTaverna>();
            mesas.sala = lugar.online;
            mesas.movimento = lugar.movimento;

            // NPCs: taverneiro atrás do balcão, bardo e dançarina no palco, garçonete entre as mesas, dois fregueses
            var npcs = new GameObject("NPCs").transform;
            var balcao = ModeloDaTaverna.Balcao;
            var mesasComuns = ModeloDaTaverna.MesasComuns;
            Npc(npcs, AparenciasDosHerois.NpcsDaTaverna[0].Id, RotinaDoNpc.Balcao, balcao + new Vector3(-3, 0, 1.4f), new[] { balcao + new Vector3(-3, 0, 1.4f), balcao + new Vector3(3, 0, 1.4f) });
            Npc(npcs, AparenciasDosHerois.NpcsDaTaverna[1].Id, RotinaDoNpc.Bardo, ModeloDaTaverna.Palco + new Vector3(1.6f, 0.5f, 1.2f), null);
            Npc(npcs, AparenciasDosHerois.NpcsDaTaverna[2].Id, RotinaDoNpc.Danca, ModeloDaTaverna.Palco + new Vector3(0, 0.5f, -0.8f), null);
            Npc(npcs, AparenciasDosHerois.NpcsDaTaverna[3].Id, RotinaDoNpc.Garcom, balcao + new Vector3(0, 0, -2.6f),
                new[] { balcao + new Vector3(0, 0, -2.6f), mesasComuns[0] + new Vector3(0, 0, 1.6f), mesasComuns[1] + new Vector3(1.6f, 0, 0), mesasComuns[3] + new Vector3(0, 0, -1.6f) });
            Npc(npcs, AparenciasDosHerois.NpcsDaTaverna[4].Id, RotinaDoNpc.Fregues, mesasComuns[2] + new Vector3(1.4f, 0, 0),
                new[] { mesasComuns[2] + new Vector3(1.4f, 0, 0), ModeloDaTaverna.Lareira + new Vector3(3, 0, -1) });
            Npc(npcs, AparenciasDosHerois.NpcsDaTaverna[5].Id, RotinaDoNpc.Fregues, mesasComuns[1] + new Vector3(-1.4f, 0, 0.4f),
                new[] { mesasComuns[1] + new Vector3(-1.4f, 0, 0.4f), balcao + new Vector3(-5, 0, -2.4f) });

            new GameObject("Presença").AddComponent<JanelaDaRecompensaAfk>().mostrarJanela = false;
            new GameObject("Nuvem").AddComponent<SincroniaDaNuvem>().mostrarTelas = false;
            Salvar(cena, "Taverna");
        }

        static void Npc(Transform pai, string nome, RotinaDoNpc rotina, Vector3 lugar, Vector3[] pontos)
        {
            var raiz = new GameObject(nome).transform;
            raiz.SetParent(pai, false);
            raiz.position = lugar;
            var visual = NovoSprite<PersonagemEmSprite>("Sprite", raiz);
            visual.aparencia = nome;
            visual.armado = rotina == RotinaDoNpc.Bardo;
            visual.olharInicial = Vector3.back;
            CriarSombra(raiz, new Vector3(0, 0.02f, 0), 0.9f, 0.5f, 0.6f);
            var npc = raiz.gameObject.AddComponent<NpcDaTaverna>();
            npc.nome = nome;
            npc.rotina = rotina;
            npc.sprite = visual;
            npc.pontos = pontos;
        }

        static GameObject JogadorDaRede()
        {
            var pronto = AssetDatabase.LoadAssetAtPath<GameObject>(CaminhoDoJogadorDaRede);
            if (pronto) return pronto;   // recriar mudaria o id do objeto na rede
            var go = new GameObject("JogadorNaCidade", typeof(Unity.Netcode.NetworkObject), typeof(JogadorNaCidade));
            pronto = PrefabUtility.SaveAsPrefabAsset(go, CaminhoDoJogadorDaRede);
            Object.DestroyImmediate(go);
            return pronto;
        }

        // Heróis que o jogador alterna no mapa (AparenciasDosHerois); o primeiro é o padrão.
        // O herói do jogador: um sprite com o visual do personagem ativo da conta (HeroiDoJogador)
        static HeroisDaCena CriarHerois(Transform pai, Vector3 pes, Vector3 olhar)
        {
            var grupo = new GameObject("Herois").AddComponent<HeroisDaCena>();
            grupo.gameObject.AddComponent<BrilhoDasArmas>();
            grupo.gameObject.AddComponent<HeroiDoJogador>();
            grupo.transform.SetParent(pai, false);
            var h = NovoSprite<PersonagemEmSprite>("Heroi", grupo.transform);
            h.transform.localPosition = pes;
            h.olharInicial = olhar;
            grupo.herois = new PersonagemVisual[] { h };
            return grupo;
        }

        // Ilha da primeira região, para fundo da abertura e da tela inicial (não consulta a campanha: ainda não há personagem)
        static CenarioDaRegiao IlhaDeFundo(Camera cam)
        {
            var parametros = new ParametrosDaIlha();
            var ilha = new GameObject("Ilha", typeof(MeshFilter), typeof(MeshRenderer));
            var material = MaterialDoMapa("Cenario", "Universal Render Pipeline/Lit");
            ilha.GetComponent<MeshRenderer>().sharedMaterials = new[] { material, material };
            var cenario = ilha.AddComponent<CenarioDaRegiao>();
            cenario.ilha = parametros;
            cenario.regiaoDaCampanha = false;
            cenario.materialBase = material;
            cenario.materialDosSprites = MaterialDosSprites();
            cenario.materialDoMar = MaterialDoMapa("Mar", "Universal Render Pipeline/Unlit");
            cenario.materialDasParticulas = MaterialDoMapa("Particulas", "Universal Render Pipeline/2D/Sprite-Unlit-Default");
            cenario.camera_ = cam;
            cenario.sol = Object.FindAnyObjectByType<Light>();
            return cenario;
        }

        // Abertura: a ilha, a coroa e os fragmentos no céu, monstros, o Rei Caído e o herói na praia
        [MenuItem("A Lot of Damage/Criar cena: Intro")]
        public static void CriarIntro()
        {
            var cena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            new GameObject("Escopo da Cena").AddComponent<EscopoDaCena>();
            var cam = Camera.main;
            cam.fieldOfView = 40;
            IlhaDeFundo(cam);
            var intro = new GameObject("Abertura").AddComponent<IntroDoJogo>();
            intro.cameraDaIntro = cam;
            intro.coroa = NovoSprite<SpriteAnimado>("Coroa", null);
            intro.coroa.transform.position = new Vector3(0, 18, 0);
            intro.fragmentos = new SpriteAnimado[8];
            for (int i = 0; i < intro.fragmentos.Length; i++) intro.fragmentos[i] = NovoSprite<SpriteAnimado>($"Fragmento {i + 1}", null);
            intro.monstros = new MonstroEmSprite[3];
            for (int i = 0; i < 3; i++)
            {
                intro.monstros[i] = NovoSprite<MonstroEmSprite>($"Monstro {i + 1}", null);
                intro.monstros[i].transform.position = new Vector3(9 + i * 3, 0, 8 + (i % 2) * 2);
                intro.monstros[i].olharInicial = Vector3.back;
            }
            intro.rei = NovoSprite<PersonagemEmSprite>("Rei Caído", null);
            intro.rei.transform.position = new Vector3(-14, 0, 8);
            intro.rei.olharInicial = Vector3.back;
            intro.heroi = NovoSprite<PersonagemEmSprite>("Herói", null);
            intro.heroi.transform.position = new Vector3(0, 0, -44);
            intro.heroi.olharInicial = Vector3.back;
            Salvar(cena, "Intro");
        }

        // Tela inicial: conta, personagens e criação, com a ilha ao fundo e um estúdio para a prévia do personagem
        [MenuItem("A Lot of Damage/Criar cena: Início")]
        public static void CriarInicio()
        {
            var cena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            new GameObject("Escopo da Cena").AddComponent<EscopoDaCena>();
            var cam = Camera.main;
            cam.fieldOfView = 30;
            cam.transform.position = new Vector3(-60, 34, -60);
            cam.transform.LookAt(new Vector3(0, 0, 0));
            IlhaDeFundo(cam);

            var estudio = new Vector3(0, -500, 0);
            var previa = NovoSprite<PersonagemEmSprite>("Prévia", null);
            previa.transform.position = estudio;
            var camPrevia = new GameObject("Câmera da prévia").AddComponent<Camera>();
            camPrevia.transform.position = estudio + new Vector3(0, 1.6f, -6);
            camPrevia.transform.LookAt(estudio + Vector3.up * 1.6f);
            camPrevia.fieldOfView = 30;
            camPrevia.clearFlags = CameraClearFlags.SolidColor;
            camPrevia.backgroundColor = new Color(0, 0, 0, 0);
            camPrevia.nearClipPlane = 0.1f;
            camPrevia.farClipPlane = 12;
            previa.GetComponent<SpriteAnimado>().cameraAlvo = camPrevia;

            var tela = new GameObject("Tela inicial").AddComponent<TelaInicial>();
            tela.previa = previa;
            tela.cameraDaPrevia = camPrevia;   // a sincronia com a nuvem é feita pela própria tela, depois de entrar na conta
            Salvar(cena, "Inicio");
        }

        static void Salvar(UnityEngine.SceneManagement.Scene cena, string nome)
        {
            if (!AssetDatabase.IsValidFolder(Pasta)) AssetDatabase.CreateFolder("Assets/_Project", "Scenes");
            EditorSceneManager.SaveScene(cena, $"{Pasta}/{nome}.unity");
        }
    }
}
