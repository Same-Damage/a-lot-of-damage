using ALotOfDamage.Core;
using UnityEngine;

namespace ALotOfDamage.Visual
{
    // Follower em pixel art (DesenhosDeFollower): o desenho da família com as cores da definição, a joia na cor
    // da raridade e o tamanho da Escala. Quem voa bate as asas também parado
    [RequireComponent(typeof(SpriteAnimado))]
    public class FollowerEmSprite : MonoBehaviour
    {
        public float duracaoDoAtaque = 0.35f;
        [Tooltip("Usa o desenho de batalha")]
        public bool detalhado;

        readonly AnimacaoDoSprite animacao = new AnimacaoDoSprite();
        SpriteAnimado sprite;
        bool voa;

        public string IdMontado { get; private set; }

        public bool Andando { get => animacao.Andando; set => animacao.Andando = value || voa; }

        void Awake() => sprite = GetComponent<SpriteAnimado>();

        public void Montar(DefinicaoDeFollower f)
        {
            IdMontado = f.Id;
            voa = DesenhosDeFollower.Voa(f.Familia);
            animacao.Andando = voa;
            var quadros = RegrasDoSprite.TodosOsQuadros((d, p, q) => detalhado
                ? DesenhosDeBatalha.Follower(f.Familia, p, q)
                : DesenhosDeFollower.Criar(f.Familia, d, p, q));
            var joia = Paletas.Cor(RegrasDosItens.CorDaRaridade(f.Raridade), Color.white);
            var paleta = Paletas.Criar(Paletas.Cor(f.Cor, Color.gray), Paletas.Cor(f.CorSecundaria, Color.white), new Color(0.1f, 0.08f, 0.12f),
                brilho: joia);
            // o desenho de batalha tem mais pixels e ocupa a mesma largura do comum
            float ajuste = detalhado
                ? DesenhosDeFollower.Criar(f.Familia, DirecaoDoSprite.Lado, PoseDoSprite.Parado, 0).Largura / (float)quadros[0].Largura
                : 1;
            sprite.Montar(quadros, paleta, Mathf.Max(0.5f, f.Escala) * ajuste);
        }

        public void OlharPara(Vector3 direcao) => animacao.Olhar(direcao.x, direcao.z, sprite.GiroDaCamera);

        public void Atacar() => animacao.Golpear(Time.time, duracaoDoAtaque);

        void Update()
        {
            if (IdMontado == null) return;
            animacao.Girar(sprite.GiroDaCamera);
            sprite.Mostrar(animacao.Indice(Time.time), animacao.Espelhar);
        }
    }
}
