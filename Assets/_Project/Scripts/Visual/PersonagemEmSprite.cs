using ALotOfDamage.Core;
using UnityEngine;

namespace ALotOfDamage.Visual
{
    // Herói em pixel art (DesenhosDePersonagem): anda nas 4 direções, golpeia e leva dano. A arma aparece só com item
    // equipado, na cor da raridade (MostrarArma, chamado pela BrilhoDasArmas)
    [RequireComponent(typeof(SpriteAnimado))]
    public class PersonagemEmSprite : PersonagemVisual
    {
        [Tooltip("Id da aparência (AparenciasDosHerois), o mesmo nome salvo em Progresso.HeroiId")]
        public string aparencia = "Cavaleiro";
        [Tooltip("Para onde olha ao nascer (no mundo); zero = de frente para a câmera")]
        public Vector3 olharInicial;
        public float duracaoDoGolpe = 0.3f;
        [Tooltip("NPCs não mostram arma")]
        public bool armado = true;

        static readonly Color Metal = new Color(0.72f, 0.75f, 0.8f);
        static readonly Color CorDoDano = new Color(1f, 0.45f, 0.45f);

        readonly AnimacaoDoSprite animacao = new AnimacaoDoSprite();
        SpriteAnimado sprite;
        bool comArma = true, montado;
        AparenciaDeHeroi propria;   // visual do personagem da conta (senão, o da lista pelo id)
        Color corDaArma = Metal;
        float brilhoDaArma;

        void Awake() => sprite = GetComponent<SpriteAnimado>();

        void Start()
        {
            if (olharInicial.sqrMagnitude > 0) animacao.Olhar(olharInicial.x, olharInicial.z, sprite.GiroDaCamera);
            Montar();
        }

        void Montar()
        {
            var a = propria ?? AparenciasDosHerois.Por(aparencia);
            var quadros = RegrasDoSprite.TodosOsQuadros((d, p, q) => DesenhosDePersonagem.Criar(a, comArma && armado, d, p, q));
            var armaClara = Color.Lerp(Metal, corDaArma, 0.6f) * (1 + 0.25f * Mathf.Clamp01(brilhoDaArma));
            var paleta = Paletas.Criar(Paletas.Cor(a.Roupa, Color.gray), Paletas.Cor(a.Segunda, Color.gray), new Color(0.12f, 0.1f, 0.18f),
                Paletas.Cor(a.Pele, Color.white), Paletas.Cor(a.Cabelo, Color.black), armaClara);
            sprite.Montar(quadros, paleta);
            montado = true;
        }

        // Sem item a mão fica vazia; com item, a arma ganha a cor da raridade e clareia com o refino
        public void MostrarArma(bool tem, Color cor, float brilho)
        {
            if (montado && tem == comArma && cor == corDaArma && Mathf.Approximately(brilho, brilhoDaArma)) return;
            comArma = tem;
            corDaArma = cor;
            brilhoDaArma = brilho;
            if (montado) Montar();
        }

        public void UsarAparencia(AparenciaDeHeroi a)
        {
            propria = a;
            if (montado) Montar();
        }

        public void OlharPara(Vector3 direcao) => animacao.Olhar(direcao.x, direcao.z, sprite.GiroDaCamera);

        public override void Mover(Vector3 velocidadeNoMundo, float velocidadeMaxima, Vector2 entrada)
        {
            velocidadeNoMundo.y = 0;
            animacao.Andando = velocidadeNoMundo.sqrMagnitude > 0.04f;
            if (animacao.Andando) OlharPara(velocidadeNoMundo);
        }

        public override void Golpear(float velocidade = 1f) => animacao.Golpear(Time.time, duracaoDoGolpe / Mathf.Max(0.1f, velocidade));

        public override void LevarDano()
        {
            animacao.Ferir(Time.time);
            sprite.Piscar(CorDoDano, AnimacaoDoSprite.DuracaoDoDano);
        }

        void Update()
        {
            if (!montado) return;
            animacao.Girar(sprite.GiroDaCamera);
            sprite.Mostrar(animacao.Indice(Time.time), animacao.Espelhar);
        }
    }
}
