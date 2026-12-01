using System.Collections.Generic;
using ALotOfDamage.Core;
using UnityEngine;

namespace ALotOfDamage.Visual
{
    // Junta desenhos em pixel art numa textura só (filtro Point, sem mipmaps), cada um com a sua paleta de tons
    public sealed class MontadorDeAtlas
    {
        const int Margem = 1;

        readonly List<(DesenhoEmPixels desenho, Color[] paleta)> itens = new List<(DesenhoEmPixels, Color[])>();
        RectInt[] lugares;

        public Texture2D Textura { get; private set; }

        public int Adicionar(DesenhoEmPixels desenho, Color[] paleta)
        {
            itens.Add((desenho, paleta));
            return itens.Count - 1;
        }

        // Retângulo do desenho na textura, em coordenadas de UV
        public Rect Uv(int i)
        {
            var r = lugares[i];
            return new Rect(r.x / (float)Textura.width, r.y / (float)Textura.height, r.width / (float)Textura.width, r.height / (float)Textura.height);
        }

        public Vector2Int Tamanho(int i) => new Vector2Int(itens[i].desenho.Largura, itens[i].desenho.Altura);

        // Um desenho só, no tamanho exato e ladrilhando (texturas de chão e de parede)
        public static Texture2D Ladrilho(DesenhoEmPixels d, Color[] paleta, string nome)
        {
            var t = new Texture2D(d.Largura, d.Altura, TextureFormat.RGBA32, true)
            {
                name = nome, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat,
            };
            var px = new Color32[d.Largura * d.Altura];
            for (int i = 0; i < px.Length; i++) px[i] = paleta[d.Pixels[i]];
            t.SetPixels32(px);
            t.Apply(true);
            return t;
        }

        public Texture2D Criar(string nome)
        {
            // prateleiras da esquerda para a direita, numa largura de potência de 2
            int maior = 0, area = 0;
            foreach (var (d, _) in itens) { maior = Mathf.Max(maior, d.Largura + Margem); area += (d.Largura + Margem) * (d.Altura + Margem); }
            int largura = Mathf.NextPowerOfTwo(Mathf.Max(maior, Mathf.CeilToInt(Mathf.Sqrt(area) * 1.2f)));
            lugares = new RectInt[itens.Count];
            int x = 0, y = 0, alturaDaLinha = 0;
            for (int i = 0; i < itens.Count; i++)
            {
                var d = itens[i].desenho;
                if (x + d.Largura > largura) { x = 0; y += alturaDaLinha + Margem; alturaDaLinha = 0; }
                lugares[i] = new RectInt(x, y, d.Largura, d.Altura);
                x += d.Largura + Margem;
                alturaDaLinha = Mathf.Max(alturaDaLinha, d.Altura);
            }
            int altura = Mathf.NextPowerOfTwo(y + alturaDaLinha);

            Textura = new Texture2D(largura, altura, TextureFormat.RGBA32, false)
            {
                name = nome, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp,
            };
            var px = new Color32[largura * altura];
            for (int i = 0; i < itens.Count; i++)
            {
                var (d, paleta) = itens[i];
                var r = lugares[i];
                for (int py = 0; py < d.Altura; py++)
                for (int pxl = 0; pxl < d.Largura; pxl++)
                {
                    byte tom = d.Em(pxl, py);
                    if (tom == Tons.Vazio) continue;
                    px[(r.y + py) * largura + r.x + pxl] = paleta[tom];
                }
            }
            Textura.SetPixels32(px);
            Textura.Apply(false);
            return Textura;
        }
    }

    // Cores de cada tom a partir de poucas cores; a sombra puxa para o azul e a luz para o amarelo, como na pixel art
    public static class Paletas
    {
        public static Color Cor(string hex, Color padrao) => ColorUtility.TryParseHtmlString(hex, out var c) ? c : padrao;

        public static Color Sombra(Color c, float f = 0.62f) => new Color(c.r * f, c.g * f * 1.04f, Mathf.Min(1, c.b * f * 1.25f + 0.03f), 1);

        public static Color Luz(Color c) => Color.Lerp(c * 1.2f, new Color(1f, 0.96f, 0.75f), 0.22f);

        // Paleta de um herói pelo visual dele; a arma entra com a cor que estiver usando
        public static Color[] DoHeroi(AparenciaDeHeroi a, Color arma) =>
            Criar(Cor(a.Roupa, Color.gray), Cor(a.Segunda, Color.gray), new Color(0.12f, 0.1f, 0.18f), Cor(a.Pele, Color.white), Cor(a.Cabelo, Color.black), arma);

        // Paleta de um follower pelas cores da definição; a joia tem a cor da raridade
        public static Color[] DoFollower(DefinicaoDeFollower f) =>
            Criar(Cor(f.Cor, Color.gray), Cor(f.CorSecundaria, Color.white), new Color(0.1f, 0.08f, 0.12f),
                brilho: Cor(RegrasDosItens.CorDaRaridade(f.Raridade), Color.white));

        public static Color[] Criar(Color principal, Color segunda, Color olho,
            Color? pele = null, Color? cabelo = null, Color? arma = null, Color? brilho = null)
        {
            var p = new Color[Tons.Quantidade];
            var pl = pele ?? new Color(0.94f, 0.78f, 0.63f);
            var cb = cabelo ?? segunda;
            var ar = arma ?? new Color(0.72f, 0.75f, 0.8f);
            p[Tons.Vazio] = Color.clear;
            p[Tons.Contorno] = Sombra(principal, 0.22f);
            p[Tons.Base] = principal;
            p[Tons.BaseSombra] = Sombra(principal);
            p[Tons.BaseLuz] = Luz(principal);
            p[Tons.Segunda] = segunda;
            p[Tons.SegundaSombra] = Sombra(segunda);
            p[Tons.Pele] = pl;
            p[Tons.PeleSombra] = Sombra(pl, 0.8f);
            p[Tons.Cabelo] = cb;
            p[Tons.CabeloSombra] = Sombra(cb, 0.72f);
            p[Tons.Dourado] = new Color(0.91f, 0.75f, 0.38f);
            p[Tons.Arma] = ar;
            p[Tons.ArmaLuz] = Color.Lerp(ar, Color.white, 0.55f);
            p[Tons.Olho] = olho;
            p[Tons.Brilho] = brilho ?? new Color(0.5f, 0.9f, 1f);
            p[Tons.Branco] = new Color(0.97f, 0.97f, 0.93f);
            for (int i = 1; i < p.Length; i++) p[i].a = 1;
            return p;
        }
    }
}
