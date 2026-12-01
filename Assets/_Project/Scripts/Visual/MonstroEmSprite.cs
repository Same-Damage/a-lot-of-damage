using System.Collections.Generic;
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
        [Tooltip("Monstro dourado: corpo em ouro e piscando")]
        public bool dourado;

        static readonly Color CorDoOuro = new Color(1f, 0.82f, 0.29f);
        IReadOnlyList<DesenhoEmPixels> quadros;
        float proximoBrilho;

        // O quadro na tela e as cores dele (o golpe final desfaz o monstro em pixels a partir deles)
        public DesenhoEmPixels QuadroAtual => quadros != null && quadros.Count > 0 ? quadros[Mathf.Clamp(animacao.Indice(Time.time), 0, quadros.Count - 1)] : null;
        public Color[] PaletaAtual { get; private set; }
        public bool Espelhado => animacao.Espelhar;
        public float Escala { get; private set; } = 1;

        public void Esconder(bool escondido)
        {
            foreach (var r in GetComponentsInChildren<Renderer>(true)) r.enabled = !escondido;
        }

        static readonly Color CorDoDano = new Color(1f, 0.55f, 0.55f);

        readonly AnimacaoDoSprite animacao = new AnimacaoDoSprite();
        SpriteAnimado sprite;
        bool montado, emImagem;
        // folha de quadros pronta (arena): o que está tocando e desde quando
        FolhaDeAnimacao folha;
        float inicioDoGolpe = -1, inicioDoDano = -1, inicioDaMorte = -1, inicioDoUivo = -1, inicioDoPreparo = -1;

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
            if (dourado) cor = CorDoOuro;
            folha = detalhado && !dourado ? FolhasDeAnimacao.Do(forma) : null;
            var arteDaFolha = folha != null ? SpriteAnimado.ArteDeBatalha(folha.Arquivo) : null;
            if (arteDaFolha)
            {
                sprite.MontarFolha(arteDaFolha, folha.Colunas, folha.Linhas, folha.Altura);
                emImagem = false;
                inicioDoGolpe = inicioDoDano = inicioDaMorte = inicioDoPreparo = -1;
                // entra na arena uivando
                inicioDoUivo = folha.Tem(AnimacaoDaFolha.Uivo) ? Time.time : -1;
                montado = true;
                return;
            }
            folha = null;
            var arte = detalhado && !dourado && forma == FormaDoMonstro.Quadrupede ? SpriteAnimado.ArteDeBatalha("monstro_Quadrupede") : null;
            emImagem = arte;
            if (arte)
            {
                sprite.MontarImagem(arte, 2.4f);
                montado = true;
                return;
            }
            quadros = RegrasDoSprite.TodosOsQuadros((d, p, q) => detalhado
                ? DesenhosDeBatalha.Monstro(forma, p, q)
                : DesenhosDeMonstro.Criar(forma, d, p, q));
            PaletaAtual = Paleta(forma, cor);
            if (dourado) { PaletaAtual[Tons.Olho] = Color.white; PaletaAtual[Tons.Brilho] = Color.white; PaletaAtual[Tons.Segunda] = new Color(0.85f, 0.55f, 0.12f); }
            Escala = detalhado ? 0.5f : 1;
            sprite.Montar(quadros, PaletaAtual, Escala);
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

        public void Atacar()
        {
            animacao.Golpear(Time.time, duracaoDoAtaque);
            inicioDoGolpe = Time.time;
            inicioDoPreparo = -1;
        }

        // Aviso do ataque que vem: agacha e rosna até o golpe (só quem tem folha de quadros)
        public void Preparar()
        {
            if (folha != null && inicioDoPreparo < 0) inicioDoPreparo = Time.time;
        }

        // Cai derrotado e fica deitado (só quem tem folha de quadros; os outros somem como antes)
        public void Morrer()
        {
            if (folha != null && inicioDaMorte < 0) inicioDaMorte = Time.time;
        }

        public void LevarDano()
        {
            animacao.Ferir(Time.time);
            inicioDoDano = Time.time;
            sprite.Piscar(CorDoDano, AnimacaoDoSprite.DuracaoDoDano);
        }

        void Update()
        {
            if (!montado) return;
            // o dourado pisca em branco de tempos em tempos, como uma joia
            if (dourado && Time.time >= proximoBrilho)
            {
                proximoBrilho = Time.time + 0.7f;
                sprite.Piscar(new Color(1.6f, 1.5f, 1.1f), 0.12f);
            }
            animacao.Girar(sprite.GiroDaCamera);
            if (folha != null) sprite.Mostrar(QuadroDaFolha(Time.time), animacao.Espelhar);
            else if (emImagem)
            {
                var (avanco, altura) = animacao.Movimento(Time.time);
                sprite.Mostrar(0, animacao.Espelhar);
                sprite.Mover(animacao.Espelhar ? -avanco : avanco, altura);
            }
            else sprite.Mostrar(animacao.Indice(Time.time), animacao.Espelhar);
        }

        // A animação da folha por prioridade: morte, golpe, dano, preparo do bote, uivo da entrada e, por fim, andar ou parado
        int QuadroDaFolha(float agora)
        {
            if (inicioDaMorte >= 0) return folha.Quadro(AnimacaoDaFolha.Morte, agora - inicioDaMorte);
            if (inicioDoGolpe >= 0 && agora - inicioDoGolpe < duracaoDoAtaque)
                return folha.QuadroPorProgresso(AnimacaoDaFolha.Golpe, (agora - inicioDoGolpe) / duracaoDoAtaque);
            if (inicioDoDano >= 0 && agora - inicioDoDano < AnimacaoDoSprite.DuracaoDoDano)
                return folha.QuadroPorProgresso(AnimacaoDaFolha.Dano, (agora - inicioDoDano) / AnimacaoDoSprite.DuracaoDoDano);
            if (inicioDoPreparo >= 0) return folha.Quadro(AnimacaoDaFolha.Preparo, agora - inicioDoPreparo);
            if (inicioDoUivo >= 0)
            {
                float t = agora - inicioDoUivo;
                if (t < folha.Quadros(AnimacaoDaFolha.Uivo).Length / folha.QuadrosPorSegundo(AnimacaoDaFolha.Uivo))
                    return folha.Quadro(AnimacaoDaFolha.Uivo, t);
                inicioDoUivo = -1;
            }
            var a = Andando ? AnimacaoDaFolha.Andar : AnimacaoDaFolha.Parado;
            return folha.Quadro(a, agora + animacao.Desfase);
        }
    }
}
