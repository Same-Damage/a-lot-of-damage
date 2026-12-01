using System.IO;
using ALotOfDamage.Core;
using ALotOfDamage.Visual;
using UnityEditor;
using UnityEngine;

namespace ALotOfDamage.Ferramentas
{
    // Gera um PNG com a picaretada (três quadros do golpe, picareta na mão) de cada herói, o veio e a barra do ciclo, para revisar a arte
    public static class PreviaDaMineracao
    {
        const int Zoom = 4;

        [MenuItem("A Lot of Damage/Prévia da mineração")]
        public static void Gerar()
        {
            string caminho = System.Environment.GetEnvironmentVariable("PREVIA_MINERACAO") ?? "previa-mineracao.png";
            var herois = AparenciasDosHerois.Todas;
            int celula = 48, largura = celula * 4, altura = celula * herois.Count + 24;
            var px = new Color[largura * altura];
            for (int i = 0; i < px.Length; i++) px[i] = new Color(0.16f, 0.2f, 0.16f);

            for (int h = 0; h < herois.Count; h++)
            {
                var original = herois[h];
                var a = new AparenciaDeHeroi { Id = original.Id, Arma = TipoDeArma.Picareta, Penteado = original.Penteado, Tunica = original.Tunica,
                    Pele = original.Pele, Cabelo = original.Cabelo, Roupa = original.Roupa, Segunda = original.Segunda };
                var paleta = Paletas.Criar(Paletas.Cor(a.Roupa, Color.gray), Paletas.Cor(a.Segunda, Color.gray), new Color(0.12f, 0.1f, 0.18f),
                    Paletas.Cor(a.Pele, Color.white), Paletas.Cor(a.Cabelo, Color.black), new Color(0.72f, 0.75f, 0.8f));
                int y0 = 24 + (herois.Count - 1 - h) * celula;
                for (int q = 0; q < 3; q++)
                {
                    var corpo = DesenhosDePersonagem.Criar(a, true, DirecaoDoSprite.Lado, PoseDoSprite.Golpe, q);
                    Desenhar(px, largura, corpo, paleta, q * celula + 2, y0);
                }
            }
            var veio = Paletas.Criar(new Color(0.79f, 0.64f, 0.48f), new Color(0.45f, 0.45f, 0.5f), Color.black);
            Desenhar(px, largura, DesenhosDoCenario.Recurso(FormaDoRecurso.Veio), veio, 3 * celula + 10, 24 + celula);
            var raro = Paletas.Criar(new Color(0.77f, 0.48f, 0.94f), new Color(0.45f, 0.45f, 0.5f), Color.black);
            Desenhar(px, largura, DesenhosDoCenario.Recurso(FormaDoRecurso.Veio), raro, 3 * celula + 10, 24 + celula * 3);
            var corDaBarra = Paletas.Criar(new Color(0.95f, 0.78f, 0.35f), new Color(0.45f, 0.3f, 0.18f), Color.black);
            for (int i = 0; i < 3; i++) Desenhar(px, largura, DesenhosDaMineracao.Barra(i * 0.45f + 0.1f), corDaBarra, 4 + i * 62, 6);

            var t = new Texture2D(largura * Zoom, altura * Zoom, TextureFormat.RGBA32, false);
            for (int y = 0; y < altura * Zoom; y++)
            for (int x = 0; x < largura * Zoom; x++) t.SetPixel(x, y, px[(y / Zoom) * largura + x / Zoom]);
            File.WriteAllBytes(caminho, t.EncodeToPNG());
            Object.DestroyImmediate(t);
            Debug.Log($"Prévia da mineração em {Path.GetFullPath(caminho)}");
        }

        static void Desenhar(Color[] px, int largura, DesenhoEmPixels d, Color[] paleta, int ox, int oy)
        {
            int altura = px.Length / largura;
            for (int y = 0; y < d.Altura; y++)
            for (int x = 0; x < d.Largura; x++)
            {
                var c = paleta[d.Em(x, y)];
                int X = ox + x, Y = oy + y;
                if (c.a <= 0 || X < 0 || Y < 0 || X >= largura || Y >= altura) continue;
                px[Y * largura + X] = c;
            }
        }
    }
}
