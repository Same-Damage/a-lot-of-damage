using System.Collections.Generic;
using ALotOfDamage.Core;
using ALotOfDamage.Visual;
using UnityEngine;

namespace ALotOfDamage.World
{
    // Objetos do cenário como sprites em pixel art (DesenhosDoCenario) em pé no chão, de frente para a câmera
    // (inclinados com ela, como no HD-2D). Um atlas e uma malha para todos (um draw call). A malha é reescrita
    // só quando a câmera gira ou o vento passa de um passo para o outro (as plantas balançam em degraus de um pixel)
    public sealed class SpritesDoCenario
    {
        public const float PixelsPorMetro = SpriteAnimado.PixelsPorMetro;

        struct Sprite
        {
            public Vector3 Pe;
            public float MeiaLargura, Altura;
            public Rect Uv;
            public bool Espelhar;
            public float Balanco;   // metros por pixel de vento
            public int Fase;
        }

        readonly Dictionary<(TipoDeItemDoCenario, int), int> indices = new Dictionary<(TipoDeItemDoCenario, int), int>();
        readonly List<Sprite> sprites = new List<Sprite>();
        readonly MontadorDeAtlas atlas = new MontadorDeAtlas();
        Vector3[] vertices;
        Mesh malha;
        int passo;
        float proximoPasso, giroAplicado = float.NaN;
        const float SegundosPorPasso = 0.35f;

        public Texture2D Atlas { get; }

        // As cores vêm da região
        public SpritesDoCenario(VisualDaRegiao v)
        {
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
                MeiaLargura = tamanho.x * metro * 0.5f,
                Altura = tamanho.y * metro,
                Uv = atlas.Uv(i),
                Espelhar = ((s >> 3) & 1) == 1,
                Balanco = DesenhosDoCenario.Balanco(item.Tipo) * metro,
                Fase = (s >> 5) & 3,
            });
        }

        // Triângulos e UVs não mudam; os vértices vêm do Posicionar
        public Mesh Criar()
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
            vertices = new Vector3[n * 4];
            malha = new Mesh { name = "Sprites do Cenario", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            malha.MarkDynamic();
            malha.vertices = vertices;
            malha.normals = normais;
            malha.uv = uvs;
            malha.triangles = triangulos;
            return malha;
        }

        // Chamado todo quadro: só reescreve a malha quando o vento passa de passo ou a câmera gira.
        // "olhar" é a orientação da câmera; "dono" é o objeto que tem a malha
        public void Atualizar(float agora, Quaternion olhar, Transform dono)
        {
            float giro = olhar.eulerAngles.y;
            bool virou = giro != giroAplicado;
            if (agora >= proximoPasso)
            {
                proximoPasso = agora + SegundosPorPasso;
                passo = (passo + 1) % RegrasDoSprite.PassosDoVento;
            }
            else if (!virou) return;
            giroAplicado = giro;
            Posicionar(passo, dono.InverseTransformDirection(olhar * Vector3.right), dono.InverseTransformDirection(olhar * Vector3.up));
        }

        // Põe cada sprite de frente para a câmera ("direita" e "cima" dela, no espaço da malha) no passo do vento
        public void Posicionar(int passoDoVento, Vector3 direita, Vector3 cima)
        {
            direita.y = 0;
            direita = direita.sqrMagnitude > 0 ? direita.normalized : Vector3.right;
            cima = cima.y > 0.1f ? cima.normalized : Vector3.up;
            for (int k = 0; k < sprites.Count; k++)
            {
                var sp = sprites[k];
                var lado = direita * sp.MeiaLargura;
                var topo = sp.Pe + cima * sp.Altura + direita * (RegrasDoSprite.Vento(passoDoVento, sp.Fase, 1) * sp.Balanco);
                vertices[k * 4] = sp.Pe - lado;
                vertices[k * 4 + 1] = topo - lado;
                vertices[k * 4 + 2] = topo + lado;
                vertices[k * 4 + 3] = sp.Pe + lado;
            }
            malha.SetVertices(vertices);
            malha.RecalculateBounds();
        }
    }
}
