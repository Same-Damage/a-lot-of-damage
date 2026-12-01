using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ALotOfDamage.UI
{
    // Resposta do botão ao toque, ao mouse e ao controle: cresce sob o cursor, afunda ao apertar,
    // dá um pulinho e um clique curto ao soltar. A regra está em RegrasDaMicrointeracao;
    // parado, o componente se desliga e não roda Update.
    public class MicrointeracaoDoBotao : MonoBehaviour,
        IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
    {
        Selectable alvo;
        RectTransform rt;
        bool sobre, apertado;
        float escala = 1, desdeOClique = 10;

        static AudioClip som;
        static AudioSource fonteDoSom;

        public static MicrointeracaoDoBotao Em(Selectable botao)
        {
            if (!botao.TryGetComponent<MicrointeracaoDoBotao>(out var m)) m = botao.gameObject.AddComponent<MicrointeracaoDoBotao>();
            m.alvo = botao;
            if (botao is Button b) b.onClick.AddListener(m.AoClicar);
            return m;
        }

        void Awake()
        {
            rt = (RectTransform)transform;
            enabled = false;
        }

        EstadoDoBotao Estado =>
            alvo && !alvo.IsInteractable() ? EstadoDoBotao.Desabilitado
            : apertado ? EstadoDoBotao.Pressionado
            : sobre ? EstadoDoBotao.Sobre
            : EstadoDoBotao.Normal;

        public void OnPointerEnter(PointerEventData e) { sobre = true; Acordar(); }
        public void OnPointerExit(PointerEventData e) { sobre = false; apertado = false; Acordar(); }
        public void OnPointerDown(PointerEventData e) { apertado = true; Acordar(); }
        public void OnPointerUp(PointerEventData e) { apertado = false; Acordar(); }
        public void OnSelect(BaseEventData e) { sobre = true; Acordar(); }
        public void OnDeselect(BaseEventData e) { sobre = false; Acordar(); }

        void AoClicar()
        {
            desdeOClique = 0;
            Tocar();
            Acordar();
        }

        void Acordar() => enabled = true;

        void OnDisable()
        {
            // janela fechada no meio da animação: volta ao tamanho normal
            if (gameObject.activeInHierarchy) return;
            sobre = apertado = false;
            escala = 1;
            desdeOClique = 10;
            if (rt) rt.localScale = Vector3.one;
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            desdeOClique += dt;
            var estado = Estado;
            escala = (float)RegrasDaMicrointeracao.Seguir(escala, RegrasDaMicrointeracao.EscalaAlvo(estado), dt);
            float s = escala + (float)RegrasDaMicrointeracao.Pulo(desdeOClique);
            rt.localScale = new Vector3(s, s, 1);
            if (RegrasDaMicrointeracao.Parado(escala, estado, desdeOClique))
            {
                escala = (float)RegrasDaMicrointeracao.EscalaAlvo(estado);
                rt.localScale = new Vector3(escala, escala, 1);
                enabled = false;
            }
        }

        // Clique curto gerado por código até chegar o áudio de verdade
        static void Tocar()
        {
            if (!fonteDoSom)
            {
                var go = new GameObject("Som da interface");
                DontDestroyOnLoad(go);
                fonteDoSom = go.AddComponent<AudioSource>();
                fonteDoSom.playOnAwake = false;
                fonteDoSom.volume = 0.35f;
            }
            if (!som)
            {
                const int taxa = 22050, n = taxa / 25;
                var amostras = new float[n];
                for (int i = 0; i < n; i++)
                {
                    float t = (float)i / taxa, fim = 1f - (float)i / n;
                    amostras[i] = Mathf.Sin(2 * Mathf.PI * Mathf.Lerp(1400, 700, (float)i / n) * t) * fim * fim;
                }
                som = AudioClip.Create("Clique", n, 1, taxa, false);
                som.SetData(amostras, 0);
            }
            fonteDoSom.PlayOneShot(som);
        }
    }
}
