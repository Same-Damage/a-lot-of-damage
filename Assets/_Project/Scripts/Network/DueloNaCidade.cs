using ALotOfDamage.Core;
using ALotOfDamage.UI;
using ALotOfDamage.Visual;
using ALotOfDamage.World;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using VContainer;

namespace ALotOfDamage.Network
{
    // Duelo ao vivo na cidade (RegrasDoDuelo). Perto de outro jogador: "Desafiar" (V ou o botão). Quando os dois se
    // desafiam, começa uma contagem e cada um clica por 30 s (clique, Espaço ou A no controle); vale o combo.
    // Cada um escreve só os próprios dados na rede (JogadorNaCidade) e calcula o resultado com os do outro.
    // Durante o duelo os dois ficam no coliseu (longe da praça, na mesma cena) e depois voltam para onde estavam
    public class DueloNaCidade : MonoBehaviour
    {
        public Transform jogador;
        public MovimentoDoJogador movimento;
        public CameraIsometrica cameraIsometrica;
        public HeroisDaCena herois;
        public float distanciaParaDesafiar = 4f;
        public float segundosParaPerderOCombo = 1f;

        RegistrarDuelo registrar;
        Faixa faixa;
        Text texto;
        Button principal, cancelar;
        Text rotuloPrincipal;
        RectTransform painel;
        readonly LimitadorDeCliques limitador = new LimitadorDeCliques(RegrasDoDuelo.CliquesPorSegundo);

        JogadorNaCidade meu, outro;
        string meuDesafio = "";
        double meuPronto;
        int pontos, combo;
        float ultimoClique, limparEm = -1;
        bool resultadoGuardado, noColiseu;
        Vector3 voltarPara;
        string textoMostrado, rotuloMostrado;
        float proximoTexto;

        [Inject]
        public void Construir(RegistrarDuelo registrar) => this.registrar = registrar;

        void Start()
        {
            var canvas = KitDeInterface.Canvas();
            faixa = Faixa.DoCanvas(canvas);
            painel = KitDeInterface.Placa("Duelo", canvas);
            KitDeInterface.Ancorar(painel, new Vector2(0.5f, 0), new Vector2(0, 150), new Vector2(620, 120));
            texto = KitDeInterface.Texto("Situação do duelo", painel, EstiloDeTexto.Corpo.Com(negrito: true), TextAnchor.UpperCenter);
            texto.supportRichText = false;
            KitDeInterface.Ancorar((RectTransform)texto.transform, new Vector2(0.5f, 1), new Vector2(0, -10), new Vector2(600, 54));
            principal = KitDeInterface.Botao("Desafiar", painel, "Desafiar (V)", AoPrincipal, EstiloDeTexto.Corpo);
            KitDeInterface.Ancorar((RectTransform)principal.transform, new Vector2(0.5f, 0), new Vector2(-110, 12), new Vector2(220, 46));
            rotuloPrincipal = principal.GetComponentInChildren<Text>();
            cancelar = KitDeInterface.Botao("Cancelar", painel, "Cancelar", Limpar, EstiloDeTexto.Corpo);
            KitDeInterface.Ancorar((RectTransform)cancelar.transform, new Vector2(0.5f, 0), new Vector2(120, 12), new Vector2(180, 46));
            painel.gameObject.SetActive(false);
        }

        static double Agora => NetworkManager.Singleton && NetworkManager.Singleton.IsListening ? NetworkManager.Singleton.ServerTime.Time : -1;

        void Update()
        {
            if (!meu || !meu.IsSpawned) meu = Meu();
            if (!meu || Agora < 0) { Mostrar(false); return; }
            string meuId = meu.Presenca().JogadorId;

            if (limparEm > 0 && Time.unscaledTime >= limparEm) Limpar();

            // par formado com quem eu desafiei?
            outro = PorId(meuDesafio);
            bool pareados = outro && RegrasDoDuelo.Pareados(meuId, meuDesafio, outro.Presenca().JogadorId, outro.Desafio);
            if (!string.IsNullOrEmpty(meuDesafio) && !outro) { faixa.Mostrar("O outro jogador saiu da cidade", 1.5f); Limpar(); return; }

            if (pareados)
            {
                if (meuPronto <= 0) meuPronto = Agora;
                if (!noColiseu) IrAoColiseu(meuId, outro.Presenca().JogadorId);
                if (outro.ProntoEm > 0) { Lutar(); return; }
                Escrever();
                if (Pode(0.25f)) Situacao($"Preparando o duelo com {outro.Presenca().Nome}...", null, false);
                return;
            }

            if (!string.IsNullOrEmpty(meuDesafio))
            {
                if (Pode(0.25f)) Situacao($"Desafio enviado para {outro.Presenca().Nome}. Esperando ele aceitar...", null, true);
                return;
            }

            // alguém me desafiou?
            foreach (var j in JogadorNaCidade.Presentes)
                if (!j.EhMeu && j.Desafio == meuId)
                {
                    if (Pode(0.25f)) Situacao($"{j.Presenca().Nome} te desafiou para um duelo!", "Aceitar (V)", false);
                    if (ApertouV()) Desafiar(j);
                    return;
                }

            // alguém perto para desafiar?
            var perto = MaisPerto();
            if (perto)
            {
                if (Pode(0.25f)) Situacao($"{perto.Presenca().Nome} está por perto", "Desafiar (V)", false);
                if (ApertouV()) Desafiar(perto);
                return;
            }
            Mostrar(false);
        }

        void Lutar()
        {
            double inicio = RegrasDoDuelo.Inicio(meuPronto, outro.ProntoEm);
            double agora = Agora;
            var fase = RegrasDoDuelo.Fase(agora, inicio);
            if (fase == FaseDoDuelo.Contagem)
            {
                if (Pode(0.1f)) Situacao($"Duelo contra {outro.Presenca().Nome} em {System.Math.Ceiling(inicio - agora)}...", null, false);
            }
            else if (fase == FaseDoDuelo.Lutando)
            {
                if (Clicou() && limitador.Registrar(Time.unscaledTime))
                {
                    combo = Time.unscaledTime - ultimoClique <= segundosParaPerderOCombo ? combo + 1 : 1;
                    ultimoClique = Time.unscaledTime;
                    pontos += RegrasDoDuelo.PontosDoClique(combo);
                    var heroi = Heroi();
                    if (heroi) heroi.Golpear(1.6f);
                }
                int resta = (int)System.Math.Ceiling(inicio + RegrasDoDuelo.SegundosDeLuta - agora);
                if (Pode(0.1f)) Situacao($"Você {pontos}  ×  {outro.Pontos} {outro.Presenca().Nome}     {resta} s   (combo {combo})", null, false);
            }
            else if (!resultadoGuardado)
            {
                resultadoGuardado = true;
                var r = RegrasDoDuelo.Resultado(pontos, outro.Pontos);
                registrar.Executar(r);
                faixa.Mostrar(r == ResultadoDoDuelo.Vitoria ? "VITÓRIA NO DUELO!" : r == ResultadoDoDuelo.Derrota ? "Derrota no duelo" : "Empate!", 2.5f);
                Situacao($"Fim: você {pontos} × {outro.Pontos} {outro.Presenca().Nome}", null, false);
                limparEm = Time.unscaledTime + 4f;
            }
            Escrever();
        }

        void AoPrincipal()
        {
            if (!meu) return;
            string meuId = meu.Presenca().JogadorId;
            foreach (var j in JogadorNaCidade.Presentes)
                if (!j.EhMeu && j.Desafio == meuId) { Desafiar(j); return; }
            var perto = MaisPerto();
            if (perto) Desafiar(perto);
        }

        void Desafiar(JogadorNaCidade j)
        {
            meuDesafio = j.Presenca().JogadorId;
            meuPronto = 0;
            pontos = combo = 0;
            resultadoGuardado = false;
            limparEm = -1;
            Escrever();
        }

        // Os dois vão para lados opostos da areia, de frente um para o outro; a câmera vai junto
        void IrAoColiseu(string meuId, string idDoOutro)
        {
            noColiseu = true;
            voltarPara = jogador.position;
            var (x, z) = RegrasDaCidade.LugarNoColiseu(meuId, idDoOutro);
            Levar(new Vector3(x, voltarPara.y, z), true);
            var heroi = Heroi() as PersonagemEmSprite;
            if (heroi) heroi.OlharPara(new Vector3(RegrasDaCidade.CentroDoColiseuX - x, 0, 0));
        }

        void Levar(Vector3 ponto, bool travar)
        {
            if (movimento)
            {
                movimento.Teletransportar(ponto);
                movimento.travado = travar;
            }
            else jogador.position = ponto;
            if (cameraIsometrica) cameraIsometrica.Saltar();
        }

        void Limpar()
        {
            if (noColiseu)
            {
                noColiseu = false;
                Levar(voltarPara, false);
            }
            meuDesafio = "";
            meuPronto = 0;
            pontos = combo = 0;
            resultadoGuardado = false;
            limparEm = -1;
            Escrever();
        }

        void Escrever()
        {
            if (meu) meu.EscreverDuelo(meuDesafio, meuPronto, pontos);
        }

        static JogadorNaCidade Meu()
        {
            foreach (var j in JogadorNaCidade.Presentes) if (j.EhMeu) return j;
            return null;
        }

        static JogadorNaCidade PorId(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            foreach (var j in JogadorNaCidade.Presentes) if (!j.EhMeu && j.Presenca().JogadorId == id) return j;
            return null;
        }

        JogadorNaCidade MaisPerto()
        {
            JogadorNaCidade melhor = null;
            float menor = distanciaParaDesafiar;
            foreach (var j in JogadorNaCidade.Presentes)
            {
                if (j.EhMeu) continue;
                var d = j.Destino - jogador.position;
                d.y = 0;
                if (d.magnitude <= menor) { menor = d.magnitude; melhor = j; }
            }
            return melhor;
        }

        PersonagemVisual Heroi()
        {
            foreach (var h in herois.herois) if (h && h.gameObject.activeInHierarchy) return h;
            return null;
        }

        static bool ApertouV()
        {
            var k = KitDeInterface.Teclado;
            return k != null && k.vKey.wasPressedThisFrame;
        }

        static bool Clicou()
        {
            var k = KitDeInterface.Teclado;
            var p = Pointer.current;
            bool ponteiro = p != null && p.press.wasPressedThisFrame && !(EventSystem.current && EventSystem.current.IsPointerOverGameObject());
            return ponteiro || (k != null && k.spaceKey.wasPressedThisFrame) || (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);
        }

        // O texto do painel muda no máximo algumas vezes por segundo (nada de texto novo a cada quadro)
        bool Pode(float intervalo)
        {
            if (Time.unscaledTime < proximoTexto) return false;
            proximoTexto = Time.unscaledTime + intervalo;
            return true;
        }

        void Situacao(string mensagem, string botao, bool podeCancelar)
        {
            Mostrar(true);
            if (mensagem != textoMostrado) texto.text = textoMostrado = mensagem;
            bool comBotao = botao != null;
            if (principal.gameObject.activeSelf != comBotao) principal.gameObject.SetActive(comBotao);
            if (comBotao && botao != rotuloMostrado) rotuloPrincipal.text = rotuloMostrado = botao;
            if (cancelar.gameObject.activeSelf != podeCancelar) cancelar.gameObject.SetActive(podeCancelar);
        }

        void Mostrar(bool sim)
        {
            if (painel && painel.gameObject.activeSelf != sim) painel.gameObject.SetActive(sim);
        }
    }
}
