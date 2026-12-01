using ALotOfDamage.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ALotOfDamage.World
{
    // NPC parado na praça (sprite em pixel art) com o nome em cima. Perto dele, F (A no controle, ou tocar no aviso)
    // abre as missões do dia
    public class NpcDaCidade : MonoBehaviour
    {
        public string nome;
        public JanelaDasMissoes janela;
        public float distanciaParaFalar = 3.2f;

        Transform jogador;
        Camera cam;
        Canvas tela;
        Text rotulo;
        Button aviso;
        bool perto;

        void Start()
        {
            var j = GameObject.FindWithTag("Player");
            if (j) jogador = j.transform;
            cam = Camera.main;
            var canvas = KitDeInterface.Canvas();
            tela = canvas.GetComponent<Canvas>();
            rotulo = KitDeInterface.Texto("Nome do NPC", canvas, EstiloDeTexto.Corpo.Com(TemaVisual.Ouro, true), TextAnchor.LowerCenter);
            var rt = KitDeInterface.Ancorar((RectTransform)rotulo.transform, Vector2.zero, Vector2.zero, new Vector2(400, 30));
            rt.pivot = new Vector2(0.5f, 0);
            rt.SetAsFirstSibling();
            rotulo.text = nome;
            aviso = KitDeInterface.Botao("Falar", canvas, "F: falar", Falar, EstiloDeTexto.Corpo);
            KitDeInterface.Ancorar((RectTransform)aviso.transform, new Vector2(0.5f, 0), new Vector2(0, 260), new Vector2(220, 52));
            aviso.gameObject.SetActive(false);
        }

        void Update()
        {
            if (!jogador || !cam) return;
            var ponto = cam.WorldToScreenPoint(transform.position + Vector3.up * 3.1f);
            bool visivel = ponto.z > 0;
            if (rotulo.enabled != visivel) rotulo.enabled = visivel;
            if (visivel) ((RectTransform)rotulo.transform).anchoredPosition = new Vector2(ponto.x, ponto.y) / tela.scaleFactor;

            var d = jogador.position - transform.position;
            d.y = 0;
            bool agora = d.magnitude <= distanciaParaFalar && !JanelaDoJogo.MenuAberto;
            if (agora != perto)
            {
                perto = agora;
                aviso.gameObject.SetActive(perto);
                if (perto) aviso.GetComponentInChildren<Text>().text = $"F: falar com {nome}";
            }
            if (!perto) return;
            var k = KitDeInterface.Teclado;
            if ((k != null && k.fKey.wasPressedThisFrame) || (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame)) Falar();
        }

        void Falar()
        {
            if (janela && !janela.Aberta) janela.Alternar();
        }

        void OnDestroy()
        {
            if (rotulo) Destroy(rotulo.gameObject);
            if (aviso) Destroy(aviso.gameObject);
        }
    }
}
