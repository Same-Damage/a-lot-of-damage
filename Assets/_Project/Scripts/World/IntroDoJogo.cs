using ALotOfDamage.Core;
using ALotOfDamage.UI;
using ALotOfDamage.Visual;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VContainer;

namespace ALotOfDamage.World
{
    // Abertura do jogo (RegrasDaIntro): a câmera passeia pela ilha, a Coroa Celeste se parte, os monstros despertam,
    // o Rei Caído aparece e o herói acorda na praia, com o texto aparecendo letra por letra. Pula com Esc, Enter,
    // Espaço, B no controle ou o botão. Só na primeira vez (AberturaDoJogo); depois vai direto para a tela inicial
    public class IntroDoJogo : MonoBehaviour
    {
        public const string CenaInicial = "Inicio";

        public Camera cameraDaIntro;
        public SpriteAnimado coroa;
        public SpriteAnimado[] fragmentos;
        public MonstroEmSprite[] monstros;
        public PersonagemEmSprite rei, heroi;

        AberturaDoJogo abertura;
        Text texto, titulo;
        int cena = -1;
        float inicioDaCena, inicioDaIntro;
        Vector3[] rumoDosFragmentos;
        string textoMostrado;

        [Inject]
        public void Construir(AberturaDoJogo abertura) => this.abertura = abertura;

        void Start()
        {
            if (abertura != null && !abertura.Mostrar) { Terminar(); return; }
            var canvas = KitDeInterface.Canvas();
            var faixa = KitDeInterface.Placa("Texto da abertura", canvas);
            KitDeInterface.Ancorar(faixa, new Vector2(0.5f, 0), new Vector2(0, 90), new Vector2(1300, 120));
            texto = KitDeInterface.Texto("Texto", faixa, EstiloDeTexto.Subtitulo.Com(TemaVisual.Texto, false), TextAnchor.MiddleCenter);
            texto.horizontalOverflow = HorizontalWrapMode.Wrap;
            KitDeInterface.Esticar((RectTransform)texto.transform);
            titulo = KitDeInterface.Texto("Título", canvas, EstiloDeTexto.TituloDaAbertura, TextAnchor.MiddleCenter);
            KitDeInterface.Ancorar((RectTransform)titulo.transform, new Vector2(0.5f, 0.5f), new Vector2(0, 160), new Vector2(1400, 140));
            titulo.text = "";
            var pular = KitDeInterface.Botao("Pular", canvas, "Pular ▶", Terminar, EstiloDeTexto.Corpo);
            KitDeInterface.Ancorar((RectTransform)pular.transform, new Vector2(1, 1), new Vector2(-110, -50), new Vector2(180, 56));

            if (coroa)
                coroa.Montar(new[] { DesenhosDaIntro.Coroa(0), DesenhosDaIntro.Coroa(1), DesenhosDaIntro.Coroa(2) },
                    Paletas.Criar(new Color(0.85f, 0.65f, 0.25f), new Color(0.6f, 0.45f, 0.2f), Color.white, brilho: new Color(0.55f, 0.9f, 1f)), 3f);
            rumoDosFragmentos = new Vector3[fragmentos.Length];
            for (int i = 0; i < fragmentos.Length; i++)
            {
                fragmentos[i].Montar(new[] { DesenhosDaIntro.Fragmento() },
                    Paletas.Criar(new Color(0.85f, 0.65f, 0.25f), Color.white, Color.white, brilho: new Color(0.55f, 0.9f, 1f)), 1.5f);
                float a = i * Mathf.PI * 2 / fragmentos.Length;
                rumoDosFragmentos[i] = new Vector3(Mathf.Cos(a) * 9, -6 - i % 3 * 2, Mathf.Sin(a) * 9);
            }
            var formas = new[] { (FormaDoMonstro.Gosma, "#4CE64C"), (FormaDoMonstro.Quadrupede, "#9999A6"), (FormaDoMonstro.Golem, "#8C5933") };
            for (int i = 0; i < monstros.Length; i++)
            {
                var (forma, cor) = formas[i % formas.Length];
                monstros[i].Montar(forma, Paletas.Cor(cor, Color.green));
                monstros[i].Andando = true;
            }
            if (rei) rei.UsarAparencia(AparenciasDosHerois.ReiCaido);
            inicioDaIntro = Time.time;
            Mostrar(0);
        }

        void Mostrar(int i)
        {
            cena = i;
            inicioDaCena = Time.time;
            var c = RegrasDaIntro.Cenas[i].Cena;
            if (coroa) coroa.gameObject.SetActive(c == CenaDaIntro.Coroa || c == CenaDaIntro.CoroaPartida);
            foreach (var f in fragmentos) f.gameObject.SetActive(c == CenaDaIntro.CoroaPartida || c == CenaDaIntro.Monstros);
            textoMostrado = null;
        }

        void Update()
        {
            if (cena < 0) return;
            var k = KitDeInterface.Teclado;
            var g = Gamepad.current;
            if ((k != null && (k.escapeKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame))
                || (g != null && g.buttonEast.wasPressedThisFrame)) { Terminar(); return; }

            var trecho = RegrasDaIntro.Cenas[cena];
            float t = Time.time - inicioDaCena;
            if (t >= trecho.Segundos)
            {
                if (cena + 1 >= RegrasDaIntro.Cenas.Count) { Terminar(); return; }
                Mostrar(cena + 1);
                return;
            }
            string agora = RegrasDaIntro.TextoAte(trecho.Texto, t);
            if (agora != textoMostrado) texto.text = textoMostrado = agora;
            Filmar(trecho.Cena, t);
        }

        // Onde a câmera fica e o que se mexe em cada cena
        void Filmar(CenaDaIntro c, float t)
        {
            var cam = cameraDaIntro.transform;
            switch (c)
            {
                case CenaDaIntro.Ilhas:
                {
                    float a = (Time.time - inicioDaIntro) * 0.12f;
                    cam.position = new Vector3(Mathf.Sin(a) * 75, 42, -Mathf.Cos(a) * 75);
                    cam.LookAt(Vector3.zero);
                    break;
                }
                case CenaDaIntro.Coroa:
                    cam.position = new Vector3(0, 10 + t * 0.4f, -30);
                    cam.LookAt(new Vector3(0, 22, 0));
                    coroa.Mostrar(0, false);
                    break;
                case CenaDaIntro.CoroaPartida:
                    cam.position = new Vector3(0, 12, -30);
                    cam.LookAt(new Vector3(0, 20, 0));
                    coroa.Mostrar(t < 1.2f ? 1 : 2, false);
                    for (int i = 0; i < fragmentos.Length; i++)
                        fragmentos[i].transform.position = new Vector3(0, 22, 0) + rumoDosFragmentos[i] * Mathf.Clamp01((t - 1.2f) / 3f);
                    break;
                case CenaDaIntro.Monstros:
                    cam.position = new Vector3(12, 5, -4);
                    cam.LookAt(new Vector3(12, 1, 8));
                    for (int i = 0; i < fragmentos.Length; i++)
                        fragmentos[i].transform.position = new Vector3(8 + i % 4 * 2.5f, 0.3f, 6 + i / 4 * 3f);
                    break;
                case CenaDaIntro.ReiCaido:
                    cam.position = new Vector3(-14, 3 + t * 0.1f, -2);
                    cam.LookAt(new Vector3(-14, 2.2f, 8));
                    break;
                default:
                    cam.position = new Vector3(0, 4, -56 + t * 0.8f);
                    cam.LookAt(new Vector3(0, 1.5f, -44));
                    if (t > 3 && titulo.text.Length == 0) titulo.text = "A Lot of Damage";
                    break;
            }
        }

        void Terminar()
        {
            if (cena >= 0 || abertura == null || abertura.Mostrar) abertura?.Terminou();
            cena = -1;
            SceneManager.LoadScene(CenaInicial);
        }
    }
}
