using ALotOfDamage.Core;
using ALotOfDamage.UI;
using ALotOfDamage.Visual;
using UnityEngine;
using VContainer;

namespace ALotOfDamage.World
{
    // Ponto de coleta no mapa (erva, cogumelo ou minério): o ataque do mapa golpeia; depois dos golpes da definição
    // entrega o material (ColetarRecurso), some e rebrota depois de um tempo. O desenho em pixel art vem de DesenhosDoCenario.Recurso.
    public class PontoDeColeta : MonoBehaviour
    {
        public string recursoId;
        public Material materialBase;   // URP Lit com recorte por alfa (Sprites.mat)

        ColetarRecurso coletar;
        ICatalogo catalogo;
        DefinicaoDeRecurso recurso;
        Transform modelo;
        int golpes;
        float rebrotaEm = -1, tremorAte;

        public bool Disponivel => modelo && modelo.gameObject.activeSelf;

        [Inject]
        public void Construir(ColetarRecurso coletar, ICatalogo catalogo)
        {
            this.coletar = coletar;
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

        public void Golpear()
        {
            if (!Disponivel) return;
            golpes++;
            tremorAte = Time.time + 0.15f;
            if (!RegrasDaColeta.Esgotou(recurso, golpes)) return;

            int quantidade = coletar.Executar(recursoId);
            Faixa.DoCanvas(KitDeInterface.Canvas()).Mostrar($"+{quantidade} {recurso.NomeDoMaterial}", 1.2f);
            modelo.gameObject.SetActive(false);
            Marcar(false);
            rebrotaEm = Time.time + recurso.SegundosParaRebrotar;
        }

        void Update()
        {
            if (!modelo) return;
            if (!modelo.gameObject.activeSelf)
            {
                if (Time.time >= rebrotaEm)
                {
                    golpes = 0;
                    modelo.gameObject.SetActive(true);
                    Marcar(true);
                }
                return;
            }
            // treme a cada golpe e encolhe conforme se esgota
            float restante = 1 - 0.35f * golpes / Mathf.Max(1, recurso.Golpes);
            float tremor = Time.time < tremorAte ? Mathf.Sin(Time.time * 80f) * 0.08f : 0;
            modelo.localScale = Vector3.one * (restante + tremor);
        }

        void Marcar(bool disponivel)
        {
            var m = GetComponent<MarcadorNoMapa>();
            if (m) m.oculto = !disponivel;
        }

        void Montar()
        {
            ColorUtility.TryParseHtmlString(recurso.Cor, out var cor);
            var pedra = recurso.Forma == FormaDoRecurso.Minerio ? new Color(0.45f, 0.45f, 0.5f) : new Color(0.85f, 0.8f, 0.65f);
            var go = new GameObject("Modelo");
            go.transform.SetParent(transform, false);
            var sprite = go.AddComponent<SpriteAnimado>();
            sprite.material = materialBase;
            sprite.Montar(new[] { DesenhosDoCenario.Recurso(recurso.Forma) }, Paletas.Criar(cor, pedra, Color.black));
            modelo = go.transform;
        }
    }
}
