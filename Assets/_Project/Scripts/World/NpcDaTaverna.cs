using ALotOfDamage.Core;
using ALotOfDamage.UI;
using ALotOfDamage.Visual;
using UnityEngine;
using UnityEngine.UI;

namespace ALotOfDamage.World
{
    public enum RotinaDoNpc { Balcao, Bardo, Danca, Garcom, Fregues }

    // NPC animado do salão: segue uma rotina simples (anda, toca, dança, serve, cambaleia), tem o nome em cima
    // e de vez em quando fala num balão. Nada é alocado por quadro
    public class NpcDaTaverna : MonoBehaviour
    {
        public string nome;
        public RotinaDoNpc rotina;
        public PersonagemEmSprite sprite;
        public Vector3[] pontos;              // por onde anda (garçom, balcão, freguês)
        public float velocidade = 1.6f;

        Camera cam;
        Canvas tela;
        Text rotulo;
        BalaoDeFala balao;
        int alvo;
        float esperaAte, proximaFala, proximoGolpe;
        Vector3 inicio;

        void Start()
        {
            cam = Camera.main;
            var canvas = KitDeInterface.Canvas();
            tela = canvas.GetComponent<Canvas>();
            rotulo = KitDeInterface.Texto("Nome do NPC", canvas, EstiloDeTexto.Legenda.Com(TemaVisual.Ouro, true), TextAnchor.LowerCenter);
            var rt = KitDeInterface.Ancorar((RectTransform)rotulo.transform, Vector2.zero, Vector2.zero, new Vector2(300, 26));
            rt.pivot = new Vector2(0.5f, 0);
            rt.SetAsFirstSibling();
            rotulo.text = nome;
            balao = new BalaoDeFala(canvas);
            inicio = transform.position;
            // cada NPC começa a falar num momento diferente
            proximaFala = Time.time + 3 + Mathf.Abs(nome.GetHashCode() % 9);
        }

        void Update()
        {
            float t = Time.time;
            switch (rotina)
            {
                case RotinaDoNpc.Bardo:
                    Parar();
                    if (t >= proximoGolpe) { sprite.Golpear(0.6f); proximoGolpe = t + 0.8f; }
                    sprite.OlharPara(Mathf.Sin(t * 0.7f) > 0 ? Vector3.back : Vector3.left);
                    break;
                case RotinaDoNpc.Danca:
                {
                    // roda em volta do ponto, olhando para os quatro lados, com pulinhos
                    float a = t * 2.2f;
                    var lugar = inicio + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * 0.8f;
                    var antes = transform.position;
                    transform.position = lugar;
                    sprite.transform.localPosition = new Vector3(0, Mathf.Abs(Mathf.Sin(t * 6)) * 0.25f, 0);
                    sprite.Mover((lugar - antes) / Mathf.Max(Time.deltaTime, 0.0001f), 2, Vector2.zero);
                    break;
                }
                default:
                    Andar(t);
                    break;
            }
            Falar(t);
            Posicionar();
        }

        void Parar() => sprite.Mover(Vector3.zero, velocidade, Vector2.zero);

        void Andar(float t)
        {
            if (pontos == null || pontos.Length == 0 || t < esperaAte) { Parar(); return; }
            var destino = pontos[alvo];
            var p = transform.position;
            var d = destino - p;
            d.y = 0;
            float v = rotina == RotinaDoNpc.Fregues ? velocidade * 0.5f : velocidade;
            if (d.magnitude < 0.05f)
            {
                alvo = (alvo + 1) % pontos.Length;
                esperaAte = t + (rotina == RotinaDoNpc.Garcom ? 2.5f : 4f);
                if (rotina == RotinaDoNpc.Balcao) sprite.Golpear(0.5f);   // limpa o balcão
                Parar();
                return;
            }
            var passo = d.normalized * v;
            // o freguês cambaleia de um lado para o outro
            if (rotina == RotinaDoNpc.Fregues) passo += Vector3.Cross(Vector3.up, d.normalized) * Mathf.Sin(t * 3) * 0.6f;
            transform.position = Vector3.MoveTowards(p, p + passo, v * Time.deltaTime * 1.2f);
            sprite.Mover(passo, v, Vector2.zero);
        }

        void Falar(float t)
        {
            if (t < proximaFala) return;
            proximaFala = t + Random.Range(9f, 18f);
            balao.Mostrar(FalasDaTaverna.Escolher(nome, Random.value), Time.unscaledTime);
        }

        void Posicionar()
        {
            if (!cam) return;
            float escala = tela.scaleFactor;
            var ponto = cam.WorldToScreenPoint(transform.position + Vector3.up * 3.1f);
            bool visivel = ponto.z > 0;
            if (rotulo.enabled != visivel) rotulo.enabled = visivel;
            if (visivel) ((RectTransform)rotulo.transform).anchoredPosition = new Vector2(ponto.x, ponto.y) / escala;
            balao.Atualizar(cam.WorldToScreenPoint(transform.position + Vector3.up * 3.6f), escala, Time.unscaledTime);
        }

        void OnDestroy()
        {
            if (rotulo) Destroy(rotulo.gameObject);
            balao?.Destruir();
        }
    }
}
