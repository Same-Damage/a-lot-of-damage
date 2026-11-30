using ALotOfDamage.Core;
using ALotOfDamage.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

namespace ALotOfDamage.World
{
    // Câmera isométrica que só se move quando o alvo sai da zona morta central.
    // Gira em passos com Q e E (ombros do controle; botões na tela em aparelho com toque); o giro fica no progresso
    // (GiroDaCamera), para a câmera voltar igual depois da batalha, na cidade e ao abrir o jogo.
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
        public float distancia = 18f;

        [Header("Zona morta (unidades do mundo no plano XZ)")]
        public Vector2 zonaMorta = new Vector2(4f, 2.5f);
        public float suavizacao = 0.25f;

        Vector3 foco;
        Vector3 velocidade;
        float rotacaoAlvo, velocidadeDoGiro;
        GiroDaCamera giroSalvo;

        [Inject]
        public void Construir(GiroDaCamera giroSalvo) => this.giroSalvo = giroSalvo;

        void Start()
        {
            if (giroSalvo != null) rotacao = giroSalvo.Atual();
            rotacaoAlvo = rotacao;
            if (alvo) foco = alvo.position;
            Posicionar(true);
            if (Application.isMobilePlatform || Touchscreen.current != null) CriarBotoesDeGiro();
        }

        public void Girar(int sentido)
        {
            rotacaoAlvo += sentido * passoDoGiro;
            giroSalvo?.Guardar(rotacaoAlvo);
        }

        void CriarBotoesDeGiro()
        {
            var canvas = KitDeInterface.Canvas();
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
            if ((k != null && k.qKey.wasPressedThisFrame) || (g != null && g.leftShoulder.wasPressedThisFrame)) Girar(-1);
            if ((k != null && k.eKey.wasPressedThisFrame) || (g != null && g.rightShoulder.wasPressedThisFrame)) Girar(1);
            rotacao = Mathf.SmoothDampAngle(rotacao, rotacaoAlvo, ref velocidadeDoGiro, tempoDoGiro * 0.4f);
            if (Mathf.Abs(Mathf.DeltaAngle(rotacao, rotacaoAlvo)) < 0.05f) rotacao = rotacaoAlvo;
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
            // girando, a posição acompanha o ângulo na hora (sem atraso da suavização)
            if (velocidadeDoGiro * velocidadeDoGiro > 0.01f) { transform.position = desejado; return; }
            transform.position = imediato ? desejado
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
