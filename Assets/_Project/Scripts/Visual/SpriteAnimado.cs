using System.Collections.Generic;
using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace ALotOfDamage.Visual
{
    // Sprite em pixel art de pé no chão, de frente para a câmera (inclinado com ela, como no HD-2D), que mostra
    // um quadro de cada vez de um atlas próprio. O pé do desenho fica na origem do objeto.
    // Trocar de quadro só muda o UV de 4 vértices; nada é criado por quadro
    public class SpriteAnimado : MonoBehaviour
    {
        public const float PixelsPorMetro = 12;
        const string NomeDoQuad = "Sprite";

        [Tooltip("URP Lit com recorte por alfa (o ConstrutorDeCenas cria o Sprites.mat)")]
        public Material material;
        [Tooltip("Câmera para a qual o sprite olha; vazio usa a principal")]
        public Camera cameraAlvo;

        MontadorDeAtlas atlas;
        Texture2D imagem;   // arte pronta (um quadro só ou uma folha em grade); é um asset, não se destrói
        int colunasDaFolha = 1, linhasDaFolha = 1;
        Mesh malha;
        Material instancia;
        Transform quad;
        readonly Vector2[] uv = new Vector2[4];
        int atual = -1;
        bool espelhadoAtual;
        float piscaAte = -1;
        Camera cam;

        public Camera Camera => cameraAlvo ? cameraAlvo : cam ? cam : cam = Camera.main;

        // Giro da câmera em torno de y, para saber se quem anda está de frente, de costas ou de lado
        public float GiroDaCamera => Camera ? Camera.transform.eulerAngles.y : 0;

        public Renderer Renderer { get; private set; }

        // Todos os quadros têm o mesmo tamanho; a escala aumenta o sprite sem mudar os pixels do desenho
        public void Montar(IReadOnlyList<DesenhoEmPixels> quadros, Color[] paleta, float escala = 1)
        {
            Limpar();
            atlas = new MontadorDeAtlas();
            foreach (var q in quadros) atlas.Adicionar(q, paleta);
            var textura = atlas.Criar(name);
            CriarQuad(textura, quadros[0].Largura / PixelsPorMetro * escala, quadros[0].Altura / PixelsPorMetro * escala);
        }

        // Arte pronta (Resources/Batalha) com essa altura no mundo, no lugar dos quadros desenhados por código
        public void MontarImagem(Texture2D arte, float alturaEmMetros)
        {
            Limpar();
            imagem = arte;
            colunasDaFolha = linhasDaFolha = 1;
            CriarQuad(arte, alturaEmMetros * arte.width / arte.height, alturaEmMetros);
        }

        // Folha de quadros pronta (FolhaDeAnimacao): uma grade de casas do mesmo tamanho, cada uma com essa altura no mundo
        public void MontarFolha(Texture2D arte, int colunas, int linhas, float alturaDaCasa)
        {
            Limpar();
            imagem = arte;
            colunasDaFolha = colunas;
            linhasDaFolha = linhas;
            float largura = alturaDaCasa * (arte.width / (float)colunas) / (arte.height / (float)linhas);
            CriarQuad(arte, largura, alturaDaCasa);
        }

        public static Texture2D ArteDeBatalha(string nome) => Resources.Load<Texture2D>("Batalha/" + nome);

        // Desloca e estica o quadro (animação de quem tem uma imagem só)
        public void Mover(float x, float escalaDaAltura)
        {
            if (!quad) return;
            quad.localPosition = new Vector3(x, 0, 0);
            quad.localScale = new Vector3(1, escalaDaAltura, 1);
        }

        void CriarQuad(Texture textura, float largura, float altura)
        {
            malha = new Mesh { name = name };
            malha.SetVertices(new[]
            {
                new Vector3(-largura / 2, 0, 0), new Vector3(-largura / 2, altura, 0),
                new Vector3(largura / 2, altura, 0), new Vector3(largura / 2, 0, 0),
            });
            // normal para cima: o sprite pega a mesma luz do chão onde pisa
            malha.SetNormals(new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up });
            malha.SetUVs(0, uv);
            malha.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
            malha.RecalculateBounds();

            instancia = new Material(material) { mainTexture = textura, name = name };
            var go = new GameObject(NomeDoQuad, typeof(MeshFilter), typeof(MeshRenderer));
            quad = go.transform;
            quad.SetParent(transform, false);
            go.GetComponent<MeshFilter>().sharedMesh = malha;
            Renderer = go.GetComponent<MeshRenderer>();
            Renderer.sharedMaterial = instancia;
            Renderer.shadowCastingMode = ShadowCastingMode.On;
            // o sprite inclinado receberia a própria sombra e a de quem está perto; a sombra de contato basta
            Renderer.receiveShadows = false;
            atual = -1;
            Mostrar(0, false);
            Orientar();
        }

        public void Mostrar(int indice, bool espelhar)
        {
            if ((atlas == null && !imagem) || (indice == atual && espelhar == espelhadoAtual)) return;
            atual = indice;
            espelhadoAtual = espelhar;
            var r = imagem ? CasaDaFolha(indice) : atlas.Uv(indice);
            float u0 = espelhar ? r.xMax : r.xMin, u1 = espelhar ? r.xMin : r.xMax;
            uv[0] = new Vector2(u0, r.yMin);
            uv[1] = new Vector2(u0, r.yMax);
            uv[2] = new Vector2(u1, r.yMax);
            uv[3] = new Vector2(u1, r.yMin);
            malha.SetUVs(0, uv);
        }

        // A casa da folha, contando da esquerda para a direita e de cima para baixo; a imagem simples tem uma casa só
        Rect CasaDaFolha(int indice)
        {
            float w = 1f / colunasDaFolha, h = 1f / linhasDaFolha;
            int coluna = indice % colunasDaFolha, linha = indice / colunasDaFolha % linhasDaFolha;
            return new Rect(coluna * w, 1 - (linha + 1) * h, w, h);
        }

        // Pisca numa cor (dano) por um instante
        public void Piscar(Color cor, float duracao)
        {
            if (!instancia) return;
            instancia.color = cor;
            piscaAte = Time.time + duracao;
        }

        void LateUpdate()
        {
            Orientar();
            if (piscaAte > 0 && Time.time >= piscaAte)
            {
                piscaAte = -1;
                if (instancia) instancia.color = Color.white;
            }
        }

        void Orientar()
        {
            if (quad && Camera) quad.rotation = Camera.transform.rotation;
        }

        void OnDestroy() => Limpar();

        // Também apaga o quad copiado junto quando alguém duplica o objeto (Instantiate)
        void Limpar()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                var filho = transform.GetChild(i);
                if (filho.name == NomeDoQuad) Destroy(filho.gameObject);
            }
            if (malha) Destroy(malha);
            if (instancia)
            {
                if (!imagem) Destroy(instancia.mainTexture);
                Destroy(instancia);
            }
            imagem = null;
            malha = null;
            instancia = null;
            atlas = null;
        }
    }
}
