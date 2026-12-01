using ALotOfDamage.Core;
using UnityEngine;

namespace ALotOfDamage.UI
{
    // Transforma um desenho em pixel art do Core num sprite da interface: cada tom ganha a cor da paleta,
    // filtro Point e cada pixel ocupa Escala unidades do canvas, no mesmo grão dos personagens
    public static class SpriteDeDesenho
    {
        public const float Escala = 3;

        public static Sprite Criar(DesenhoEmPixels d, Color[] paleta)
        {
            var px = new Color32[d.Largura * d.Altura];
            for (int i = 0; i < px.Length; i++) px[i] = d.Pixels[i] == Tons.Vazio ? new Color32(0, 0, 0, 0) : (Color32)paleta[d.Pixels[i]];
            var t = new Texture2D(d.Largura, d.Altura, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontSave,
            };
            t.SetPixels32(px);
            t.Apply(false, true);
            var s = Sprite.Create(t, new Rect(0, 0, d.Largura, d.Altura), new Vector2(0.5f, 0.5f), 100 / Escala);
            s.hideFlags = HideFlags.DontSave;
            return s;
        }

        public static Color Hex(int rgb) => new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f);
    }
}
