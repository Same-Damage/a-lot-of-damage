using ALotOfDamage.Core;
using ALotOfDamage.Infrastructure;
using ALotOfDamage.UI;
using ALotOfDamage.Visual;
using UnityEngine;
using UnityEngine.AI;
using VContainer;

namespace ALotOfDamage.World
{
    // Ponto de monstro no mapa: o tipo vem da região atual da campanha, então o mapa muda conforme se avança.
    // O monstro vaga, persegue ao ver o jogador e inicia a batalha ao encostar, andando pelo NavMesh.
    [RequireComponent(typeof(NavMeshAgent))]
    public class InimigoDoMapa : MonoBehaviour
    {
        FluxoDeEncontro encontro;
        ConsultarCampanha consultarCampanha;
        ICatalogo catalogo;

        [Inject]
        public void Construir(FluxoDeEncontro encontro, ConsultarCampanha consultarCampanha, ICatalogo catalogo)
        {
            this.encontro = encontro;
            this.consultarCampanha = consultarCampanha;
            this.catalogo = catalogo;
        }

        public string idDoInimigo = "inimigo";
        public int indiceDoPonto;
        [Tooltip("Ponto do chefe: só aparece nos estágios de chefe")]
        public bool pontoDoChefe;
        public MonstroEmSprite modelo;

        public string Tipo { get; private set; }

        [Header("Movimento")]
        public float raioDeVagar = 5f;
        public float velocidadeVagando = 1.5f;

        // Para onde o monstro olha (a última direção em que andou): atacar pelas costas é preventivo
        public Vector3 Olhar { get; private set; } = Vector3.back;

        Transform jogador;
        Vector3 origem, destino;
        float espera;
        NavMeshAgent agente;
        bool escondido;
        Renderer[] visuais;
        DefinicaoDeMonstro definicao;
        // monstro dourado: raro, brilha e foge se o jogador não o atacar a tempo
        bool dourado;
        float fogeEm;

        void Start()
        {
            agente = GetComponent<NavMeshAgent>();
            agente.updateRotation = false;
            origem = transform.position;
            EscolherDestino();
            var j = GameObject.FindWithTag("Player");
            if (j) jogador = j.transform;
            var campanha = consultarCampanha.Executar();
            Tipo = RegrasDaCampanha.MonstroDoPonto(campanha.Regiao, indiceDoPonto, pontoDoChefe);
            var monstro = catalogo.Monstro(Tipo);
            if (monstro == null || (pontoDoChefe && !campanha.EstagioDeChefe))
            {
                gameObject.SetActive(false);
                return;
            }
            definicao = monstro;
            dourado = !pontoDoChefe && RegrasDoMonstroDourado.Nasce(Random.value);
            fogeEm = Time.time + RegrasDoMonstroDourado.SegundosAteFugir;
            Aparencia(monstro);
            visuais = GetComponentsInChildren<Renderer>();
            Mostrar(!encontro.EstaDerrotado(idDoInimigo));
        }

        void Aparencia(DefinicaoDeMonstro m)
        {
            float escala = m.Escala * (pontoDoChefe ? 1.6f : 1f);
            transform.localScale = Vector3.one * escala;
            agente.baseOffset = escala;
            if (!ColorUtility.TryParseHtmlString(m.Cor, out var cor)) cor = Color.magenta;
            if (pontoDoChefe) cor = Color.Lerp(cor, new Color(0.7f, 0.1f, 0.1f), 0.5f);
            if (modelo)
            {
                modelo.dourado = dourado;
                modelo.Montar(m.Forma, cor);
            }
            name = (pontoDoChefe ? "Chefe " : dourado ? "Dourado " : "") + m.Nome;
            var marcador = GetComponent<MarcadorNoMapa>();
            if (marcador) marcador.nome = name;
        }

        // Derrotado fica escondido até renascer
        void Mostrar(bool visivel)
        {
            escondido = !visivel;
            foreach (var r in visuais) r.enabled = visivel;
            var marcador = GetComponent<MarcadorNoMapa>();
            if (marcador)
            {
                marcador.oculto = !visivel;
                marcador.tipo = pontoDoChefe ? TipoDeMarcador.Chefe : TipoDeMarcador.Monstro;
                marcador.nome = name;
            }
        }

        void Update()
        {
            if (escondido)
            {
                if (encontro.EstaDerrotado(idDoInimigo)) { Parar(); return; }
                Mostrar(true);
            }
            if (modelo)
            {
                modelo.Andando = agente.velocity.sqrMagnitude > 0.04f;
                modelo.OlharPara(agente.velocity);
            }
            if (agente.velocity.sqrMagnitude > 0.04f) Olhar = new Vector3(agente.velocity.x, 0, agente.velocity.z).normalized;
            if (encontro.Ativo) { Parar(); return; }
            // o dourado que ninguém atacou foge: vira um monstro comum
            if (dourado && Time.time >= fogeEm)
            {
                dourado = false;
                Aparencia(definicao);
            }
            // só o jogador começa a batalha: o monstro vaga e não persegue
            Vagar();
        }

        public bool Disponivel => !escondido;

        string idBase;

        // Leva o ponto para outro lugar (troca de bloco do mundo); o id ganha o nome do bloco,
        // então o monstro vencido num bloco não some dos outros
        public void Reposicionar(Vector3 posicao, string bloco)
        {
            idBase ??= idDoInimigo;
            idDoInimigo = $"{bloco}_{idBase}";
            if (!agente) agente = GetComponent<NavMeshAgent>();
            if (!agente.Warp(posicao)) transform.position = posicao;
            origem = posicao;
            espera = 0;
            EscolherDestino();
            if (visuais != null) Mostrar(!encontro.EstaDerrotado(idDoInimigo));
        }

        // A luta começa depois da transição (impacto, clarão e cortina), com a tela já coberta
        public void Enfrentar(Vantagem vantagem)
        {
            if (!jogador || escondido || TransicaoDeBatalha.Tocando) return;
            var posicao = jogador.position;
            if (definicao != null) SomDeEntradaDoMonstro.Tocar(definicao.Forma);
            TrilhaDaBatalha.Comecar(FluxoDeEncontro.CenaDaBatalha, definicao?.Forma);
            TransicaoDeBatalha.Tocar(vantagem, () => encontro.Iniciar(idDoInimigo, Tipo, pontoDoChefe, vantagem, posicao, dourado));
        }

        void Vagar()
        {
            if (espera > 0) { espera -= Time.deltaTime; return; }
            MoverPara(destino, velocidadeVagando);
            if (agente.isOnNavMesh && !agente.pathPending && agente.remainingDistance < 0.3f)
            {
                espera = Random.Range(1f, 3f);
                EscolherDestino();
            }
        }

        void Parar()
        {
            if (agente.isOnNavMesh) agente.isStopped = true;
        }

        void MoverPara(Vector3 alvo, float velocidade)
        {
            if (!agente.isOnNavMesh) return;
            agente.isStopped = false;
            agente.speed = velocidade;
            agente.SetDestination(alvo);
        }

        void EscolherDestino()
        {
            Vector2 r = Random.insideUnitCircle * raioDeVagar;
            destino = origem + new Vector3(r.x, 0f, r.y);
            // Ponto sorteado em cima de um obstáculo vira o ponto andável mais próximo
            if (NavMesh.SamplePosition(destino, out var ponto, raioDeVagar, NavMesh.AllAreas)) destino = ponto.position;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.5f, 0f);
            Gizmos.DrawWireSphere(transform.position, raioDeVagar);
        }
    }
}
