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
        int evolucaoDaArma;   // a arma muda de desenho com o refino (só na arena, onde ela aparece grande)
        bool detalhado, emImagem, minerando;

        void Awake() => sprite = GetComponent<SpriteAnimado>();

        void Start()
        {
            if (olharInicial.sqrMagnitude > 0) animacao.Olhar(olharInicial.x, olharInicial.z, sprite.GiroDaCamera);
            Montar();
        }

        void Montar()
        {
            var a = propria ?? AparenciasDosHerois.Por(aparencia);
            if (minerando) a = ComPicareta(a);
            var arte = detalhado && a.Arma == TipoDeArma.Cajado ? SpriteAnimado.ArteDeBatalha("heroi_Mago") : null;
            emImagem = arte;
            if (arte)
            {
                sprite.MontarImagem(arte, DesenhosDePersonagem.Altura / SpriteAnimado.PixelsPorMetro);
                montado = true;
                return;
            }
            var quadros = RegrasDoSprite.TodosOsQuadros((d, p, q) => detalhado
                ? DesenhosDeBatalha.Heroi(a, comArma && armado, p, q, evolucaoDaArma)
                : DesenhosDePersonagem.Criar(a, minerando || comArma && armado, d, p, q));
            var armaClara = minerando ? Metal : Color.Lerp(Metal, corDaArma, 0.6f) * (1 + 0.25f * Mathf.Clamp01(brilhoDaArma));
            var paleta = Paletas.Criar(Paletas.Cor(a.Roupa, Color.gray), Paletas.Cor(a.Segunda, Color.gray), new Color(0.12f, 0.1f, 0.18f), Paletas.Cor(a.Pele, Color.white), Paletas.Cor(a.Cabelo, Color.black), armaClara);
            sprite.Montar(quadros, paleta, detalhado ? 0.5f : 1);
            montado = true;
        }

        // Sem item a mão fica vazia; com item, a arma ganha a cor da raridade e clareia com o refino
        public void MostrarArma(bool tem, Color cor, float brilho, int evolucao = 0)
        {
            if (montado && tem == comArma && cor == corDaArma && Mathf.Approximately(brilho, brilhoDaArma) && evolucao == evolucaoDaArma) return;
            comArma = tem;
            corDaArma = cor;
            brilhoDaArma = brilho;
            evolucaoDaArma = evolucao;
            if (montado) Montar();
        }

        public void UsarAparencia(AparenciaDeHeroi a)
        {
            propria = a;
            if (montado) Montar();
        }

        // Na arena, troca para o desenho de batalha
        public void UsarDetalheDeBatalha()
        {
            detalhado = true;
            if (montado) Montar();
        }

        static AparenciaDeHeroi ComPicareta(AparenciaDeHeroi a) => new AparenciaDeHeroi
        {
            Id = a.Id, Arma = TipoDeArma.Picareta, Penteado = a.Penteado, Tunica = a.Tunica,
            Pele = a.Pele, Cabelo = a.Cabelo, Roupa = a.Roupa, Segunda = a.Segunda, Detalhe = a.Detalhe,
        };

        // Minerando, a picareta entra no lugar da arma (desenhada na mão como ela) e o herói vira de lado para o veio
        public void Minerar(bool ligado, Vector3 alvo = default)
        {
            if (ligado)
            {
                var direita = sprite.Camera ? sprite.Camera.transform.right : Vector3.right;
                OlharPara(direita * (Vector3.Dot(alvo - transform.position, direita) >= 0 ? 1 : -1));
            }
            if (ligado == minerando) return;
            minerando = ligado;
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
