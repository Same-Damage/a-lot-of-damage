using ALotOfDamage.Core;
using ALotOfDamage.UI;
using ALotOfDamage.Visual;
using UnityEngine;
using VContainer;

namespace ALotOfDamage.World
{
    // Ponto de coleta no mapa (erva, cogumelo ou minério): o ataque do mapa golpeia; depois dos golpes da definição
    // entrega o material (ColetarRecurso), some e rebrota depois de um tempo. O desenho em pixel art vem de DesenhosDoCenario.Recurso.
    // Veio: o primeiro golpe começa a mineração longa (RegrasDaMineracao): o herói pica sozinho enquanto fica perto,
    // cada ciclo entrega uma fração (MinerarVeio), clicar adianta o ciclo e o veio some ao gastar a reserva.
    public class PontoDeColeta : MonoBehaviour
    {
        public string recursoId;
        public Material materialBase;   // URP Lit com recorte por alfa (Sprites.mat)

        const int PassosDaBarra = 12;
        static DesenhoEmPixels[] barras;

        ColetarRecurso coletar;
        MinerarVeio minerar;
        ICatalogo catalogo;
        Transform mineiro;
        PersonagemVisual bonecoDoMineiro;
        SpriteAnimado barra;
        ParticleSystem lascas;
        double andamento;
        int reserva, cliques;
        DefinicaoDeRecurso recurso;
        Transform modelo;
        int golpes;
        float rebrotaEm = -1, tremorAte;

        public bool Disponivel => modelo && modelo.gameObject.activeSelf;

        [Inject]
        public void Construir(ColetarRecurso coletar, MinerarVeio minerar, ICatalogo catalogo)
        {
            this.coletar = coletar;
            this.minerar = minerar;
            this.catalogo = catalogo;
        }

        void Start()
        {
            recurso = catalogo?.Recurso(recursoId);
            if (recurso == null) { enabled = false; return; }
            Pisar();
            Montar();
        }

        // pisa no chão, onde quer que o construtor (ou a troca de bloco) tenha posto
        void Pisar()
        {
            if (Physics.Raycast(transform.position + Vector3.up * 30, Vector3.down, out var chao, 80f))
                transform.position = chao.point;
        }

        public void Reposicionar(Vector3 posicao)
        {
            transform.position = posicao;
            Pisar();
        }

        public bool Minerando => mineiro;
        // cor do material, usada nas faíscas do golpe
        public Color Cor { get; private set; } = Color.white;
        public bool EVeio => RegrasDaMineracao.EVeio(recurso);

        // Golpe do ataque do mapa; no veio, começa a mineração ou conta um clique que adianta o ciclo
        // Devolve true quando o golpe esgota o ponto
        public bool Golpear(Transform heroi = null, PersonagemVisual boneco = null)
        {
            if (!Disponivel) return false;
            if (EVeio)
            {
                if (!mineiro && heroi) Comecar(heroi, boneco);
                else cliques++;
                tremorAte = Time.time + 0.15f;
                if (lascas) lascas.Emit(3);
                return false;
            }
            golpes++;
            tremorAte = Time.time + 0.15f;
            if (!RegrasDaColeta.Esgotou(recurso, golpes)) return false;

            int quantidade = coletar.Executar(recursoId);
            Faixa.DoCanvas(KitDeInterface.Canvas()).Mostrar($"+{quantidade} {recurso.NomeDoMaterial}", 1.2f);
            modelo.gameObject.SetActive(false);
            Marcar(false);
            rebrotaEm = Time.time + recurso.SegundosParaRebrotar;
            return true;
        }

        void Comecar(Transform heroi, PersonagemVisual boneco)
        {
            mineiro = heroi;
            bonecoDoMineiro = boneco;
            if (boneco is PersonagemEmSprite p) p.Minerar(true, transform.position);
            barra.gameObject.SetActive(true);
            Faixa.DoCanvas(KitDeInterface.Canvas()).Mostrar($"Minerando: {recurso.Nome}", 1.2f);
        }

        void Parar()
        {
            mineiro = null;
            if (bonecoDoMineiro is PersonagemEmSprite p) p.Minerar(false);
            barra.gameObject.SetActive(false);
        }

        void Minerar()
        {
            Vector3 d = mineiro.position - transform.position; d.y = 0;
            if (d.magnitude > 3f) { Parar(); return; }   // afastar-se para; o andamento do ciclo fica guardado
            var passo = RegrasDaMineracao.Avancar(andamento, Time.deltaTime, cliques,
                RegrasDaMineracao.SegundosPorCiclo(recurso, minerar.NivelDaPicareta));
            cliques = 0;
            andamento = passo.Andamento;
            barra.Mostrar(Mathf.Min(PassosDaBarra - 1, (int)(andamento * PassosDaBarra)), false);
            if (passo.Ciclos <= 0) return;

            int fracoes = RegrasDaMineracao.FracoesDoCiclo(passo.Ciclos, reserva);
            reserva -= fracoes;
            if (bonecoDoMineiro is PersonagemEmSprite heroi) heroi.Minerar(true, transform.position);
            if (bonecoDoMineiro) bonecoDoMineiro.Golpear();
            tremorAte = Time.time + 0.25f;
            lascas.Emit(10);
            var r = minerar.Executar(recursoId, fracoes);
            var faixa = Faixa.DoCanvas(KitDeInterface.Canvas());
            // todo golpe mostra o ganho: a fração e quanto falta para a unidade, ou a unidade inteira quando fecha
            if (r.Cristais > 0) faixa.Mostrar($"+{r.Unidades} x {recurso.NomeDoMaterial}  +{r.Cristais} cristais", 1.6f);
            else if (r.Unidades > 0) faixa.Mostrar($"+{r.Unidades} x {recurso.NomeDoMaterial}", 1.2f);
            else faixa.Mostrar($"+{fracoes}/{RegrasDaMineracao.FracoesPorUnidade} {recurso.NomeDoMaterial}  ({r.Fracoes}/{RegrasDaMineracao.FracoesPorUnidade})", 0.8f);
            if (reserva > 0) return;

            Parar();
            modelo.gameObject.SetActive(false);
            Marcar(false);
            rebrotaEm = Time.time + recurso.SegundosParaRebrotar;
        }

        void Update()
        {
            if (!modelo) return;
            if (mineiro) Minerar();
            if (!modelo.gameObject.activeSelf)
            {
                if (Time.time >= rebrotaEm)
                {
                    golpes = 0;
                    reserva = recurso.ReservaEmFracoes;
                    andamento = 0;
                    modelo.gameObject.SetActive(true);
                    Marcar(true);
                }
                return;
            }
            // treme a cada golpe e encolhe conforme se esgota
            float restante = EVeio ? 1 - 0.3f * (1 - reserva / (float)Mathf.Max(1, recurso.ReservaEmFracoes))
                                   : 1 - 0.35f * golpes / Mathf.Max(1, recurso.Golpes);
            float tremor = Time.time < tremorAte ? Mathf.Sin(Time.time * 80f) * 0.08f : 0;
            modelo.localScale = Vector3.one * (restante + tremor);
            if (!EVeio) return;
            // o veio dá um tranco: pula e inclina a cada golpe, e respira devagar enquanto alguém minera
            float golpe = Mathf.Clamp01((tremorAte - Time.time) / 0.25f);
            float respiro = mineiro ? Mathf.Sin(Time.time * 3f) * 0.02f : 0;
            modelo.localPosition = new Vector3(Mathf.Sin(Time.time * 70f) * 0.06f * golpe, 0.12f * golpe * golpe, 0);
            modelo.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * 55f) * 6f * golpe);
            modelo.localScale = new Vector3(restante + tremor - respiro, restante + tremor + respiro, 1);
        }

        // Lascas em pixel (quadradinhos sem filtro) da cor do minério e da rocha, pulando e caindo
        ParticleSystem CriarLascas(Color minerio, Color rocha)
        {
            var go = new GameObject("Lascas");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = Vector3.up * 0.7f;
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var m = ps.main;
            m.playOnAwake = false;
            m.loop = false;
            m.maxParticles = 64;
            m.startLifetime = new ParticleSystem.MinMaxCurve(0.4f, 0.8f);
            m.startSpeed = new ParticleSystem.MinMaxCurve(2f, 4.5f);
            m.startSize = new ParticleSystem.MinMaxCurve(1 / 12f, 2.5f / 12f);   // 1 a 2 pixels do mundo
            m.startColor = new ParticleSystem.MinMaxGradient(minerio, rocha);
            m.gravityModifier = 1.6f;
            m.simulationSpace = ParticleSystemSimulationSpace.World;
            var e = ps.emission; e.enabled = false;
            var forma = ps.shape;
            forma.shapeType = ParticleSystemShapeType.Cone;
            forma.angle = 35;
            forma.radius = 0.3f;
            forma.rotation = new Vector3(-90, 0, 0);
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.material = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")) { mainTexture = Texture2D.whiteTexture };
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return ps;
        }

        void Marcar(bool disponivel)
        {
            var m = GetComponent<MarcadorNoMapa>();
            if (m) m.oculto = !disponivel;
        }

        void Montar()
        {
            ColorUtility.TryParseHtmlString(recurso.Cor, out var cor);
            Cor = cor;
            var pedra = recurso.Forma >= FormaDoRecurso.Minerio ? new Color(0.45f, 0.45f, 0.5f) : new Color(0.85f, 0.8f, 0.65f);
            var go = new GameObject("Modelo");
            go.transform.SetParent(transform, false);
            var sprite = go.AddComponent<SpriteAnimado>();
            sprite.material = materialBase;
            sprite.Montar(new[] { DesenhosDoCenario.Recurso(recurso.Forma) }, Paletas.Criar(cor, pedra, Color.black));
            modelo = go.transform;
            if (!EVeio) return;

            reserva = recurso.ReservaEmFracoes;
            if (barras == null)
            {
                barras = new DesenhoEmPixels[PassosDaBarra];
                for (int i = 0; i < PassosDaBarra; i++) barras[i] = DesenhosDaMineracao.Barra(i / (float)(PassosDaBarra - 1));
            }
            var b = new GameObject("Barra da mineração");
            b.transform.SetParent(transform, false);
            b.transform.localPosition = Vector3.up * 2.4f;
            barra = b.AddComponent<SpriteAnimado>();
            barra.material = materialBase;
            barra.Montar(barras, Paletas.Criar(new Color(0.95f, 0.78f, 0.35f), new Color(0.45f, 0.3f, 0.18f), Color.black));
            b.SetActive(false);
            lascas = CriarLascas(cor, pedra);
        }
    }
}
