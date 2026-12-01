using System.Collections.Generic;
using ALotOfDamage.Core;
using UnityEngine;

namespace ALotOfDamage.UI
{
    public enum IconeDoHud { Inventario, Upgrades, Forja, Followers, Conquistas, Bestiario, Ascensao, Reliquias, Taverna, Expedicoes, Alquimia, Ranking, Conta, Guilda, Arena, Cidade, Conversa, Menu, Heroi, Ouro, Espada, Ultimate, Fugir, Missoes,
        HabilidadeGolpe, HabilidadeReforco, HabilidadeCritico, HabilidadeGolpeDuplo, HabilidadeVeneno, Grade,
        StatusEnvenenado, StatusSangrando, StatusQueimando, StatusAtordoado, StatusCongelado, Arvore, Posicao }

    // Ícones do HUD em pixel art (DesenhosDeIcones); arte de verdade em Resources/Icones/hud_<nome>.png é usada no lugar
    public static class IconesDoHud
    {
        static readonly Dictionary<IconeDoHud, Sprite> cache = new Dictionary<IconeDoHud, Sprite>();
        static Color[] paleta;
        internal static Color[] Paleta => paleta ??= CriarPaleta();

        public static Sprite Do(IconeDoHud icone)
        {
            if (cache.TryGetValue(icone, out var s) && s) return s;
            var t = Resources.Load<Texture2D>("Icones/hud_" + icone.ToString().ToLowerInvariant());
            s = t ? Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100)
                : SpriteDeDesenho.Criar(DesenhosDeIcones.Do(icone.ToString()), Paleta);
            cache[icone] = s;
            return s;
        }

        public static IconeDoHud DaHabilidade(TipoDeHabilidade tipo) =>
            System.Enum.TryParse(DesenhosDeIcones.DaHabilidade(tipo), out IconeDoHud i) ? i : IconeDoHud.HabilidadeGolpe;

        public static IconeDoHud DoStatus(EfeitoDeStatus e) => IconeDoHud.StatusEnvenenado + (int)e;

        static Color[] CriarPaleta()
        {
            int[] hex = { 0, 0x140a06, 0x6b6f7c, 0x3e4150, 0xb4b9c6, 0x8a5a2b, 0x4f3015, 0xecd3a6, 0xb08d62, 0x3fae4a, 0x1f6a2a, 0xe2ac3f, 0xc42032, 0xff6d6d, 0x3a7de0, 0xfff0b0, 0xffffff };
            var p = new Color[Tons.Quantidade];
            for (int i = 1; i < p.Length; i++) p[i] = SpriteDeDesenho.Hex(hex[i]);
            return p;
        }
    }
}
