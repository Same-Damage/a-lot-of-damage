using System.Collections.Generic;
using ALotOfDamage.Core;
using UnityEngine;

namespace ALotOfDamage.UI
{
    // Ícone de cada tipo de item. Com arte de verdade, ela fica em Resources/Icones/<id do tipo>.png e é usada no lugar;
    // até lá, o desenho em pixel art do slot (DesenhosDeIcones.DoItem), com a joia na cor da raridade.
    public static class IconesDosItens
    {
        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        public static Sprite Do(string tipoId, SlotDeItem slot, Color cor)
        {
            if (cache.TryGetValue(tipoId, out var arte)) return arte;
            arte = Resources.Load<Sprite>("Icones/" + tipoId);
            if (!arte && Resources.Load<Texture2D>("Icones/" + tipoId) is Texture2D t)
                arte = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100);
            if (arte) { cache[tipoId] = arte; return arte; }

            string chave = $"{slot}#{ColorUtility.ToHtmlStringRGB(cor)}";
            if (cache.TryGetValue(chave, out var desenho)) return desenho;
            var paleta = (Color[])IconesDoHud.Paleta.Clone();
            paleta[DesenhosDeIcones.TomDaRaridade] = cor;
            desenho = SpriteDeDesenho.Criar(DesenhosDeIcones.DoItem(slot), paleta);
            cache[chave] = desenho;
            return desenho;
        }
    }
}
