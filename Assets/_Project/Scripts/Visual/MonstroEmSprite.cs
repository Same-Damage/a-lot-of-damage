using ALotOfDamage.Core;
using UnityEngine;

namespace ALotOfDamage.Visual
{
    // Monstro em pixel art (DesenhosDeMonstro) na cor da definição: anda, ataca e leva dano.
    // O dono liga Andando e diz para onde olhar
    [RequireComponent(typeof(SpriteAnimado))]
    public class MonstroEmSprite : MonoBehaviour
    {
        [Tooltip("Para onde olha ao nascer (no mundo); zero = de frente para a câmera")]
        public Vector3 olharInicial;
        public float duracaoDoAtaque = 0.45f;
        [Tooltip("Usa o desenho de batalha")]
        public bool detalhado;

        static readonly Color CorDoDano = new Color(1f, 0.55f, 0.55f);

        readonly AnimacaoDoSprite animacao = new AnimacaoDoSprite();
        SpriteAnimado sprite;
        bool montado, emImagem;

        public bool Andando { get => animacao.Andando; set => animacao.Andando = value; }

        void Awake()
        {
            sprite = GetComponent<SpriteAnimado>();
            // cada monstro começa o ciclo num ponto diferente, para o bando não andar sincronizado
            animacao.Desfase = Ruido.Valor(Mathf.RoundToInt(transform.position.x * 10), Mathf.RoundToInt(transform.position.z * 10)) * 3;
        }

        void Start()
        {
            if (olharInicial.sqrMagnitude > 0) OlharPara(olharInicial);
        }

        public void Montar(FormaDoMonstro forma, Color cor)
        {
            var arte = detalhado && forma == FormaDoMonstro.Quadrupede ? SpriteAnimado.ArteDeBatalha("monstro_Quadrupede") : null;
            emImagem = arte;
            if (arte)
            {
                sprite.MontarImagem(arte, 2.4f);
                montado = true;
                return;
            }
            var quadros = RegrasDoSprite.TodosOsQuadros((d, p, q) => detalhado
                ? DesenhosDeBatalha.Monstro(forma, p, q)
                : DesenhosDeMonstro.Criar(forma, d, p, q));
            sprite.Montar(quadros, Paleta(forma, cor), detalhado ? 0.5f : 1);
            montado = true;
        }

        // Olhos e detalhes de cada forma: brasa nos mortos-vivos, verde fantasma nos piratas, folhas nas plantas
        static Color[] Paleta(FormaDoMonstro forma, Color cor)
        {
            var olho = forma == FormaDoMonstro.Golem ? new Color(1f, 0.85f, 0.4f) : new Color(0.97f, 0.97f, 0.93f);
            Color? cabelo = null, arma = null, pele = null;
            var brilho = new Color(0.45f, 0.9f, 1f);
            switch (forma)
            {
                case FormaDoMonstro.MortoVivo: case FormaDoMonstro.CavaleiroMorto:
                    olho = new Color(1f, 0.35f, 0.15f); brilho = new Color(1f, 0.75f, 0.3f); arma = new Color(0.55f, 0.5f, 0.48f); break;
                case FormaDoMonstro.Pirata: case FormaDoMonstro.CapitaoFantasma:
                    olho = new Color(0.55f, 1f, 0.75f); pele = new Color(0.72f, 0.18f, 0.22f); break;   // pele = lenço vermelho
                case FormaDoMonstro.Besouro: case FormaDoMonstro.Escorpiao:
                    olho = new Color(1f, 0.9f, 0.3f); brilho = new Color(0.6f, 1f, 0.4f); break;
                case FormaDoMonstro.Planta: case FormaDoMonstro.Espinheira:
                    olho = new Color(1f, 0.95f, 0.4f); cabelo = new Color(0.32f, 0.62f, 0.25f); pele = new Color(0.95f, 0.55f, 0.6f); break;
            }
            return Paletas.Criar(cor, Paletas.Sombra(cor, 0.62f), olho, pele, cabelo, arma, brilho);
        }

        public void OlharPara(Vector3 direcao) => animacao.Olhar(direcao.x, direcao.z, sprite.GiroDaCamera);

        public void Atacar() => animacao.Golpear(Time.time, duracaoDoAtaque);

        public void LevarDano()
        {
            animacao.Ferir(Time.time);
            sprite.Piscar(CorDoDano, AnimacaoDoSprite.DuracaoDoDano);
        }

        void Update()
        {
            if (!montado) return;
            animacao.Girar(sprite.GiroDaCamera);
            if (emImagem)
            {
                var (avanco, altura) = animacao.Movimento(Time.time);
                sprite.Mostrar(0, animacao.Espelhar);
                sprite.Mover(animacao.Espelhar ? -avanco : avanco, altura);
            }
            else sprite.Mostrar(animacao.Indice(Time.time), animacao.Espelhar);
        }
    }
}
