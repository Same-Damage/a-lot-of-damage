using ALotOfDamage.Core;
using ALotOfDamage.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using VContainer;

namespace ALotOfDamage.World
{
    // Câmera isométrica que só se move quando o alvo sai da zona morta central.
    // Gira em passos com Q e E (ombros do controle; botões na tela no toque) e aproxima com a roda do mouse,
    // os botões + e − na tela ou o direcional do controle. Giro e zoom ficam no progresso (CameraDoJogador).
    // Começa depois dos outros Start, para enquadrar o jogador já no ponto de retorno da batalha
    [DefaultExecutionOrder(100)]
    public class CameraIsometrica : MonoBehaviour
    {
        public Transform alvo;

        [Header("Ângulo")]
        public float inclinacao = 45f;
        public float rotacao = 45f;
        [Tooltip("Graus de cada giro com Q / E")]
        public float passoDoGiro = 45f;
        [Tooltip("Segundos para completar um giro")]
        public float tempoDoGiro = 0.25f;

        // Ângulo atual da câmera, já valendo antes do primeiro LateUpdate
        public Quaternion Orientacao => Quaternion.Euler(inclinacao, rotacao, 0f);

        [Header("Zoom")]
        public float distancia = RegrasDaCamera.DistanciaPadrao;
        [Tooltip("Segundos para chegar ao zoom novo")]
        public float tempoDoZoom = 0.15f;

        [Header("Zona morta (unidades do mundo no plano XZ)")]
        public Vector2 zonaMorta = new Vector2(4f, 2.5f);
        public float suavizacao = 0.25f;

        Vector3 foco;
        Vector3 velocidade;
        float rotacaoAlvo, velocidadeDoGiro, distanciaAlvo, velocidadeDoZoom, salvarZoomEm = -1;
        Camera cam;
        CameraDoJogador salvo;
        RectTransform botoes;

        [Inject]
        public void Construir(CameraDoJogador salvo) => this.salvo = salvo;

        void Start()
        {
            if (salvo != null)
            {
                rotacao = salvo.Giro;
                distancia = salvo.Distancia;
            }
            rotacaoAlvo = rotacao;
            distanciaAlvo = distancia = RegrasDaCamera.Limitar(distancia);
            if (alvo) foco = alvo.position;
            Posicionar(true);
            CriarBotoes();
        }

        public void Girar(int sentido)
        {
            rotacaoAlvo += sentido * passoDoGiro;
            salvo?.GuardarGiro(rotacaoAlvo);
        }

        // Passos positivos aproximam
        public void Aproximar(float passos)
        {
            distanciaAlvo = RegrasDaCamera.Zoom(distanciaAlvo, passos);
            salvarZoomEm = Time.unscaledTime + 0.5f;   // salva quando parar de mexer
        }

        // Vai direto para o alvo, sem deslizar (o alvo foi teletransportado)
        public void Saltar()
        {
            if (alvo) foco = alvo.position;
            Posicionar(true);
        }

        void CriarBotoes()
        {
            // os botões ficam num grupo, que some com o menu de pausa aberto
            var raiz = KitDeInterface.Canvas();
            botoes = KitDeInterface.Novo("Botões da câmera", raiz);
            KitDeInterface.Esticar(botoes);
            var canvas = botoes;
            var mais = KitDeInterface.Botao("Aproximar", canvas, "+", () => Aproximar(1), 34);
            KitDeInterface.Ancorar((RectTransform)mais.transform, new Vector2(1, 0.5f), new Vector2(-70, 20), new Vector2(64, 64));
            var menos = KitDeInterface.Botao("Afastar", canvas, "−", () => Aproximar(-1), 34);
            KitDeInterface.Ancorar((RectTransform)menos.transform, new Vector2(1, 0.5f), new Vector2(-70, -52), new Vector2(64, 64));
            if (!Application.isMobilePlatform && Touchscreen.current == null) return;
            var esquerda = KitDeInterface.Botao("GirarEsquerda", canvas, "↺", () => Girar(-1), 34);
            KitDeInterface.Ancorar((RectTransform)esquerda.transform, new Vector2(1, 0.5f), new Vector2(-160, 120), new Vector2(72, 72));
            var direita = KitDeInterface.Botao("GirarDireita", canvas, "↻", () => Girar(1), 34);
            KitDeInterface.Ancorar((RectTransform)direita.transform, new Vector2(1, 0.5f), new Vector2(-70, 120), new Vector2(72, 72));
        }

        void Update()
        {
            var k = KitDeInterface.Teclado;
            var g = Gamepad.current;
            if (JanelaDoJogo.MenuAberto) { k = null; g = null; }   // Q/E trocam a categoria do menu
            if (botoes && botoes.gameObject.activeSelf == JanelaDoJogo.MenuAberto) botoes.gameObject.SetActive(!JanelaDoJogo.MenuAberto);
            if ((k != null && k.qKey.wasPressedThisFrame) || (g != null && g.leftShoulder.wasPressedThisFrame)) Girar(-1);
            if ((k != null && k.eKey.wasPressedThisFrame) || (g != null && g.rightShoulder.wasPressedThisFrame)) Girar(1);
            if (g != null && g.dpad.up.wasPressedThisFrame) Aproximar(1);
            if (g != null && g.dpad.down.wasPressedThisFrame) Aproximar(-1);
            // a roda do mouse vale só fora da interface (no mini mapa ela é do mini mapa)
            var mouse = Mouse.current;
            if (mouse != null && !(EventSystem.current && EventSystem.current.IsPointerOverGameObject()))
            {
                float roda = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(roda) > 0.01f) Aproximar(Mathf.Sign(roda));
            }

            rotacao = Mathf.SmoothDampAngle(rotacao, rotacaoAlvo, ref velocidadeDoGiro, tempoDoGiro * 0.4f);
            if (Mathf.Abs(Mathf.DeltaAngle(rotacao, rotacaoAlvo)) < 0.05f) rotacao = rotacaoAlvo;
            distancia = Mathf.SmoothDamp(distancia, distanciaAlvo, ref velocidadeDoZoom, tempoDoZoom);
            if (Mathf.Abs(distancia - distanciaAlvo) < 0.01f) distancia = distanciaAlvo;
            if (salvarZoomEm > 0 && Time.unscaledTime >= salvarZoomEm)
            {
                salvarZoomEm = -1;
                salvo?.GuardarDistancia(distanciaAlvo);
            }
        }

        void LateUpdate()
        {
            if (!alvo) return;

            // Diferença no espaço da câmera (direita / frente no chão)
            Quaternion plano = Quaternion.Euler(0f, rotacao, 0f);
            Vector3 local = Quaternion.Inverse(plano) * (alvo.position - foco);

            Vector3 desvio = Vector3.zero;
            if (local.x > zonaMorta.x) desvio.x = local.x - zonaMorta.x;
            else if (local.x < -zonaMorta.x) desvio.x = local.x + zonaMorta.x;
            if (local.z > zonaMorta.y) desvio.z = local.z - zonaMorta.y;
            else if (local.z < -zonaMorta.y) desvio.z = local.z + zonaMorta.y;

            foco += plano * desvio;
            foco.y = alvo.position.y;
            Posicionar(false);
        }

        void Posicionar(bool imediato)
        {
            Quaternion rot = Orientacao;
            Vector3 desejado = foco - rot * Vector3.forward * distancia;
            transform.rotation = rot;
            // com o zoom livre, o plano de corte acompanha a distância para a ilha não sumir ao afastar
            if (!cam) cam = GetComponent<Camera>();
            if (cam && cam.farClipPlane < distancia + 400) cam.farClipPlane = distancia + 400;
            // girando ou aproximando, a posição acompanha na hora (sem atraso da suavização)
            bool mexendo = velocidadeDoGiro * velocidadeDoGiro > 0.01f || velocidadeDoZoom * velocidadeDoZoom > 0.0001f;
            transform.position = imediato || mexendo ? desejado
                : Vector3.SmoothDamp(transform.position, desejado, ref velocidade, suavizacao);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.matrix = Matrix4x4.TRS(foco, Quaternion.Euler(0f, rotacao, 0f), Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, new Vector3(zonaMorta.x * 2, 0.1f, zonaMorta.y * 2));
        }
    }
}
