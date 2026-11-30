using System.Collections.Generic;
using ALotOfDamage.Core;
using ALotOfDamage.Visual;
using UnityEngine;

namespace ALotOfDamage.World
{
    // Objetos do cenário como sprites em pixel art (DesenhosDoCenario) em pé no chão, de frente para a câmera fixa
    // do mapa. Um atlas e uma malha para todos (um draw call). O vento balança as plantas em degraus de um pixel:
    // cada passo do vento é uma malha pronta, e o cenário só troca qual delas mostra
    public sealed class SpritesDoCenario
    {
        public const float PixelsPorMetro = SpriteAnimado.PixelsPorMetro;

        struct Sprite
        {
            public Vector3 Pe, Lado, Alto;
            public Rect Uv;
            public bool Espelhar;
            public float Balanco;   // metros por pixel de vento
            public int Fase;
        }

        readonly Dictionary<(TipoDeItemDoCenario, int), int> indices = new Dictionary<(TipoDeItemDoCenario, int), int>();
        readonly List<Sprite> sprites = new List<Sprite>();
        readonly MontadorDeAtlas atlas = new MontadorDeAtlas();
        readonly Vector3 direita, cima;

        public Texture2D Atlas { get; }

        // As cores vêm da região; "direita" e "cima" são os eixos da câmera no espaço da malha. O sprite fica de frente
        // para a câmera (inclinado junto com ela), como no HD-2D, para não aparecer achatado visto de cima
        public SpritesDoCenario(VisualDaRegiao v, Vector3 direita, Vector3 cima)
        {
            direita.y = 0;
            this.direita = direita.sqrMagnitude > 0 ? direita.normalized : Vector3.right;
            this.cima = cima.y > 0.1f ? cima.normalized : Vector3.up;

            foreach (TipoDeItemDoCenario tipo in System.Enum.GetValues(typeof(TipoDeItemDoCenario)))
            {
                var paleta = Paleta(v, tipo);
                for (int variacao = 0; variacao < DesenhosDoCenario.Variacoes; variacao++)
                    indices[(tipo, variacao)] = atlas.Adicionar(DesenhosDoCenario.Criar(tipo, variacao), paleta);
            }
            Atlas = atlas.Criar("Atlas do Cenario");
        }

        static Color[] Paleta(VisualDaRegiao v, TipoDeItemDoCenario tipo)
        {
            Color C(string hex) => Paletas.Cor(hex, Color.magenta);
            var escuro = new Color(0.1f, 0.1f, 0.12f);
            switch (tipo)
            {
                case TipoDeItemDoCenario.Grama: return Paletas.Criar(C(v.CorDaGrama) * 1.1f, C(v.CorDoTronco), escuro);
                case TipoDeItemDoCenario.Pedra: return Paletas.Criar(C(v.CorDaRocha), C(v.CorDaRocha) * 0.8f, escuro);
                case TipoDeItemDoCenario.Ruina: return Paletas.Criar(Color.Lerp(C(v.CorDaRocha), Color.white, 0.25f), C(v.CorDaRocha), escuro);
                case TipoDeItemDoCenario.Cristal:
                    return Paletas.Criar(C(v.CorDaRocha), Paletas.Sombra(C(v.CorDoCristal), 0.7f), escuro, brilho: C(v.CorDoCristal));
                default: return Paletas.Criar(C(v.CorDaFolhagem), C(v.CorDoTronco), escuro);
            }
        }

        public void Adicionar(ItemDoCenario item, int semente)
        {
            int s = semente * 7919 + Mathf.RoundToInt(item.X * 13) * 131 + Mathf.RoundToInt(item.Z * 17);
            int variacao = (s & 0x7FFFFFFF) % DesenhosDoCenario.Variacoes;
            int i = indices[(item.Tipo, variacao)];
            var tamanho = atlas.Tamanho(i);
            float metro = item.Escala / PixelsPorMetro;
            sprites.Add(new Sprite
            {
                Pe = new Vector3(item.X, item.Y - 0.08f, item.Z),
                Lado = direita * (tamanho.x * metro * 0.5f),
                Alto = cima * (tamanho.y * metro),
                Uv = atlas.Uv(i),
                Espelhar = ((s >> 3) & 1) == 1,
                Balanco = DesenhosDoCenario.Balanco(item.Tipo) * metro,
                Fase = (s >> 5) & 3,
            });
        }

        // Uma malha por passo do vento, todas com os mesmos triângulos e UVs
        public Mesh[] Criar()
        {
            int n = sprites.Count;
            var uvs = new Vector2[n * 4];
            var normais = new Vector3[n * 4];
            var triangulos = new int[n * 6];
            for (int k = 0; k < n; k++)
            {
                var sp = sprites[k];
                float u0 = sp.Espelhar ? sp.Uv.xMax : sp.Uv.xMin, u1 = sp.Espelhar ? sp.Uv.xMin : sp.Uv.xMax;
                uvs[k * 4] = new Vector2(u0, sp.Uv.yMin);
                uvs[k * 4 + 1] = new Vector2(u0, sp.Uv.yMax);
                uvs[k * 4 + 2] = new Vector2(u1, sp.Uv.yMax);
                uvs[k * 4 + 3] = new Vector2(u1, sp.Uv.yMin);
                // normal para cima: o sprite pega a mesma luz do chão onde está
                for (int j = 0; j < 4; j++) normais[k * 4 + j] = Vector3.up;
                int v = k * 4, t = k * 6;
                triangulos[t] = v; triangulos[t + 1] = v + 1; triangulos[t + 2] = v + 2;
                triangulos[t + 3] = v; triangulos[t + 4] = v + 2; triangulos[t + 5] = v + 3;
            }

            var malhas = new Mesh[RegrasDoSprite.PassosDoVento];
            var vertices = new Vector3[n * 4];
            for (int passo = 0; passo < malhas.Length; passo++)
            {
                for (int k = 0; k < n; k++)
                {
                    var sp = sprites[k];
                    var topo = sp.Pe + sp.Alto + direita * (RegrasDoSprite.Vento(passo, sp.Fase, 1) * sp.Balanco);
                    vertices[k * 4] = sp.Pe - sp.Lado;
                    vertices[k * 4 + 1] = topo - sp.Lado;
                    vertices[k * 4 + 2] = topo + sp.Lado;
                    vertices[k * 4 + 3] = sp.Pe + sp.Lado;
                }
                var malha = new Mesh { name = $"Sprites do Cenario {passo}", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
                malha.vertices = vertices;
                malha.normals = normais;
                malha.uv = uvs;
                malha.triangles = triangulos;
                malha.RecalculateBounds();
                malhas[passo] = malha;
            }
            return malhas;
        }
    }
}
