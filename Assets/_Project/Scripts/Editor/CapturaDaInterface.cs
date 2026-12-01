using System.IO;
using System.Reflection;
using ALotOfDamage.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ALotOfDamage.Ferramentas
{
    // Tira prints das janelas principais no jogo de verdade, para mostrar mudanças de interface no chat.
    // Pela linha de comando (editor com janela, não batchmode):
    //   Unity.exe -projectPath <proj> -executeMethod ALotOfDamage.Ferramentas.CapturaDaInterface.Capturar
    // Os PNGs vão para a pasta da variável CAPTURA_PASTA (ou "capturas", na raiz do projeto) e o editor fecha no fim.
    [InitializeOnLoad]
    public static class CapturaDaInterface
    {
        const string Chave = "ALotOfDamage.CapturaDaInterface";
        static readonly string[] Janelas = { "JanelaDeInventario", "JanelaDeUpgrades", "JanelaDaForja", "JanelaDaArena", "JanelaDosFollowers", "JanelaDaTaverna", "JanelaDaAlquimia", "JanelaDasConquistas", "JanelaDaGuilda", "JanelaDoRanking", "JanelaDasExpedicoes" };
        const double Espera = 2.5;

        static int passo;
        static double proximo;
        static bool fecharNoFim;

        [MenuItem("A Lot of Damage/Capturar a interface")]
        public static void CapturarPeloMenu() => Iniciar(false);

        public static void Capturar() => Iniciar(true);

        static void Iniciar(bool fechar)
        {
            string pasta = System.Environment.GetEnvironmentVariable("CAPTURA_PASTA") ?? "capturas";
            Directory.CreateDirectory(pasta);
            SessionState.SetString(Chave, Path.GetFullPath(pasta) + (fechar ? "|fechar" : ""));
            Assinar();
            FixarResolucao(1920, 1080);
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Mapa.unity");
            EditorApplication.isPlaying = true;
        }

        // A aba Game fica em resolução fixa de tela cheia, para o print não depender do tamanho da janela do editor
        static void FixarResolucao(int largura, int altura)
        {
            var editor = typeof(Editor).Assembly;
            var tipoDosTamanhos = editor.GetType("UnityEditor.GameViewSizes");
            var tamanhos = typeof(ScriptableSingleton<>).MakeGenericType(tipoDosTamanhos).GetProperty("instance").GetValue(null);
            var grupo = tipoDosTamanhos.GetMethod("GetGroup").Invoke(tamanhos, new object[] { (int)GameViewSizeGroupType.Standalone });
            var tipoDoTamanho = editor.GetType("UnityEditor.GameViewSize");
            var tipoDaMedida = editor.GetType("UnityEditor.GameViewSizeType");
            var novo = tipoDoTamanho.GetConstructor(new[] { tipoDaMedida, typeof(int), typeof(int), typeof(string) })
                .Invoke(new object[] { System.Enum.ToObject(tipoDaMedida, 1), largura, altura, "Captura" });
            grupo.GetType().GetMethod("AddCustomSize").Invoke(grupo, new[] { novo });
            int indice = (int)grupo.GetType().GetMethod("GetTotalCount").Invoke(grupo, null) - 1;
            var aba = EditorWindow.GetWindow(editor.GetType("UnityEditor.GameView"));
            aba.maximized = true;
            aba.GetType().GetMethod("SizeSelectionCallback", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Invoke(aba, new object[] { indice, null });
        }

        // Com o recarregamento de domínio ligado, o Play recria as estáticas: o construtor assina de novo
        static CapturaDaInterface()
        {
            if (!string.IsNullOrEmpty(SessionState.GetString(Chave, ""))) Assinar();
        }

        static void Assinar()
        {
            EditorApplication.playModeStateChanged -= AoMudarOPlay;
            EditorApplication.playModeStateChanged += AoMudarOPlay;
        }

        static void AoMudarOPlay(PlayModeStateChange estado)
        {
            if (estado != PlayModeStateChange.EnteredPlayMode) return;
            passo = 0;
            proximo = EditorApplication.timeSinceStartup + Espera * 2;
            EditorApplication.update -= Avancar;
            EditorApplication.update += Avancar;
        }

        static void Avancar()
        {
            if (EditorApplication.timeSinceStartup < proximo) return;
            proximo = EditorApplication.timeSinceStartup + Espera;
            var valor = SessionState.GetString(Chave, "");
            string pasta = valor.Split('|')[0];
            fecharNoFim = valor.EndsWith("|fechar");

            // passo par: abre a janela; passo ímpar: fotografa o que está na tela
            int i = passo / 2;
            if (i > Janelas.Length)
            {
                EditorApplication.update -= Avancar;
                SessionState.EraseString(Chave);
                EditorApplication.isPlaying = false;
                Debug.Log($"Capturas em {pasta}");
                if (fecharNoFim) EditorApplication.delayCall += () => EditorApplication.Exit(0);
                return;
            }
            string nome = i == 0 ? "Hud" : Janelas[i - 1];
            if (passo % 2 == 0)
            {
                JanelaDoJogo.FecharAberta();
                // cena salva antes da arena simulada: sem o pintor dos retratos, põe um só para a captura
                var arena = Object.FindAnyObjectByType<JanelaDaArena>();
                if (arena && arena.GetComponent<IRetratosDoDuelo>() == null) arena.gameObject.AddComponent<ALotOfDamage.Combat.RetratosDoDuelo>();
                // o aviso da recompensa AFK some sem coletar, para não cobrir as janelas nem mexer no save
                var afk = GameObject.Find("Recompensa AFK");
                if (afk) afk.SetActive(false);
                if (i > 0)
                    foreach (var j in Object.FindObjectsByType<JanelaDoJogo>())
                        if (j.GetType().Name == nome) j.Alternar();
            }
            else ScreenCapture.CaptureScreenshot(Path.Combine(pasta, nome + ".png"));
            passo++;
        }
    }
}
