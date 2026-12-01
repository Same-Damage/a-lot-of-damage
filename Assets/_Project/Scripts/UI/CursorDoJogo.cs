using UnityEngine;
using UnityEngine.InputSystem;

namespace ALotOfDamage.UI
{
    // Cursor do mouse com a luva (Resources/Cursor): uma imagem parada e outra enquanto o botão está apertado.
    // Liga uma vez ao abrir o jogo e vale em todas as cenas; no celular não entra.
    public sealed class CursorDoJogo : MonoBehaviour
    {
        // a ponta do indicador nas duas imagens (64×64), medida a partir do canto de cima
        static readonly Vector2 Ponta = new Vector2(2, 12);

        Texture2D normal, clique;
        bool apertado;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Ligar()
        {
            if (Application.isMobilePlatform) return;
            var go = new GameObject("Cursor do Jogo") { hideFlags = HideFlags.HideInHierarchy };
            DontDestroyOnLoad(go);
            go.AddComponent<CursorDoJogo>();
        }

        void Awake()
        {
            normal = Legivel("Cursor/cursor_normal");
            clique = Legivel("Cursor/cursor_clique");
            if (!normal) { enabled = false; return; }
            Cursor.SetCursor(normal, Ponta, CursorMode.Auto);
        }

        void Update()
        {
            var mouse = Mouse.current;
            if (mouse == null || !clique) return;
            bool agora = mouse.leftButton.isPressed;
            if (agora == apertado) return;
            apertado = agora;
            Cursor.SetCursor(agora ? clique : normal, Ponta, CursorMode.Auto);
        }

        // O cursor exige textura legível: copia a imagem importada para uma que o jogo pode ler
        static Texture2D Legivel(string caminho)
        {
            var original = Resources.Load<Texture2D>(caminho);
            if (!original) return null;
            var temporaria = RenderTexture.GetTemporary(original.width, original.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(original, temporaria);
            var anterior = RenderTexture.active;
            RenderTexture.active = temporaria;
            var copia = new Texture2D(original.width, original.height, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave };
            copia.ReadPixels(new Rect(0, 0, original.width, original.height), 0, 0);
            copia.Apply();
            RenderTexture.active = anterior;
            RenderTexture.ReleaseTemporary(temporaria);
            return copia;
        }
    }
}
