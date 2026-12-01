using ALotOfDamage.Infrastructure;
using ALotOfDamage.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ALotOfDamage.Ferramentas
{
    // Cena dos blocos dos Campos Verdes: o MundoDosBlocos monta em jogo o bloco atual, começando na G3.
    // Ainda não entra no build
    public static partial class ConstrutorDeCenas
    {
        const string ArteDosCampos = "Assets/_Project/Art/Sprites/CamposVerdes";

        [MenuItem("A Lot of Damage/Criar cena: Blocos dos Campos Verdes")]
        public static void CriarBlocos()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var cena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            new GameObject("Escopo da Cena").AddComponent<EscopoDaCena>();

            var jogador = new GameObject("Jogador") { tag = "Player" };
            jogador.transform.position = new Vector3(0, 1, 0);
            jogador.AddComponent<CharacterController>();
            var movimento = jogador.AddComponent<MovimentoDoJogador>();
            movimento.voltaAoPonto = false;
            movimento.boneco = CriarHerois(jogador.transform, new Vector3(0, -1f, 0), Vector3.zero).herois[0];
            CriarSombra(jogador.transform, new Vector3(0, -0.98f, 0), 0.9f, 0.5f, 0.6f);

            var cam = Camera.main;
            var iso = cam.gameObject.AddComponent<CameraIsometrica>();
            iso.inclinacao = 32f;
            iso.distancia = 45f;
            iso.alvo = jogador.transform;
            cam.fieldOfView = 24f;
            movimento.camera_ = cam.transform;

            var sol = Object.FindAnyObjectByType<Light>();
            sol.shadows = LightShadows.Soft;
            sol.transform.rotation = Quaternion.Euler(48, -35, 0);

            var mundo = new GameObject("Mundo").AddComponent<MundoDosBlocos>();
            mundo.jogador = jogador.transform;
            mundo.movimento = movimento;
            mundo.camera_ = iso;
            mundo.materialBase = MaterialDoMapa("Cenario", "Universal Render Pipeline/Lit");
            mundo.materialDosSprites = MaterialDosSprites();
            mundo.grama = Pixel($"{ArteDosCampos}/Terrenos/grama_escura.png");
            mundo.terra = Pixel($"{ArteDosCampos}/Terrenos/terra.png");
            mundo.rocha = Pixel($"{ArteDosCampos}/Terrenos/rocha.png");
            mundo.agua = Pixel($"{ArteDosCampos}/Terrenos/agua_funda.png");
            mundo.trigo = Pixel($"{ArteDosCampos}/Terrenos/trigo.png");
            mundo.areia = Pixel($"{ArteDosCampos}/Terrenos/areia.png");
            var pecas = AssetDatabase.FindAssets("t:Texture2D", new[] { $"{ArteDosCampos}/Natureza" });
            mundo.pecas = new Texture2D[pecas.Length];
            for (int i = 0; i < pecas.Length; i++) mundo.pecas[i] = Pixel(AssetDatabase.GUIDToAssetPath(pecas[i]));
            mundo.mapaDoMundo = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Project/Art/Blocos/mundo.jpg");

            CriarControlesDeToque(false);
            Salvar(cena, "BlocosDosCamposVerdes");
        }

        // Textura em pixel art: sem filtro, sem compressão e no tamanho original
        static Texture2D Pixel(string caminho)
        {
            var importador = (TextureImporter)AssetImporter.GetAtPath(caminho);
            importador.filterMode = FilterMode.Point;
            importador.textureCompression = TextureImporterCompression.Uncompressed;
            importador.npotScale = TextureImporterNPOTScale.None;
            importador.alphaIsTransparency = true;
            importador.mipmapEnabled = false;
            importador.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(caminho);
        }
    }
}
