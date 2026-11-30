using ALotOfDamage.Core;
using ALotOfDamage.Infrastructure;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using ALotOfDamage.Visual;
using VContainer;

namespace ALotOfDamage.Combat
{
    // Combate clicker na arena: auto-ataque + click com combo + ponto fraco + ultimate,
    // com a passiva e a ultimate da classe e o follower lutando junto.
    // Lê input, chama as regras e os casos de uso, e entrega o resultado ao HUD e ao feedback.
    public class CombateClicker : MonoBehaviour
    {
        [Header("Jogador")]
        public float intervaloAutomatico = 1f;
        public double multiplicadorCritico = RegrasDePoder.MultiplicadorCriticoPadrao;
        public int cliquesPorSegundoMaximo = 15;

        [Header("Combo")]
        public float tempoDoCombo = 1f;
        public float bonusDeComboPorHit = 0.02f;

        [Header("Ponto fraco")]
        public float pontoFracoACada = 4f;
        public float duracaoDoPontoFraco = 1.2f;
        public double multiplicadorPontoFraco = 10;

        [Header("Ultimate")]
        public float cargaDaUltimatePorClick = 2f;
        public double multiplicadorDaUltimate = 50;

        public Transform visualDoInimigo;
        public MonstroEmSprite modeloDoInimigo;
        public FollowerEmSprite modeloDoFollower;
        [Tooltip("Segundos entre os ataques do inimigo (só animação: o herói não perde vida)")]
        public float ataqueDoInimigoACada = 3f;
        public HeroisDaCena herois;

        static readonly Color CorDoClick = new Color(1f, 0.85f, 0.3f);
        static readonly Color CorDoPontoFraco = new Color(0.4f, 1f, 1f);
        static readonly Color CorDoCritico = new Color(1f, 0.3f, 0.3f);
        static readonly Color CorDaUltimate = new Color(0.8f, 0.4f, 1f);
        static readonly Color CorDoFollower = new Color(0.55f, 0.8f, 1f);
        static readonly Color CorDoPreventivo = new Color(0.4f, 1f, 0.5f);

        FluxoDeEncontro encontro;
        IRepositorioDeProgresso repositorio;
        CalcularAtributos calcularAtributos;
        CalcularInimigo calcularInimigo;
        RegistrarVitoria registrarVitoria;

        HudDaBatalha hud;
        FeedbackDoGolpe feedback;
        LimitadorDeCliques limitador;

        // O progresso não muda durante a luta, então os atributos são calculados uma vez
        AtributosDeCombate atributos;
        InimigoDaBatalha inimigo;
        double vidaDoInimigo;
        int combo;
        float ultimoClick, timerAutomatico, timerFollower, timerAtaqueDoInimigo, timerPontoFraco, pontoFracoRestante, ultimate;
        float cliquesTravadosAte, automaticoComecaEm, voltarEm = -1;
        double ouroMostrado = -1;
        bool enviando;

        GuildaDoJogador guilda;
        ICatalogo catalogo;
        LutaDaGuilda luta;      // null numa luta comum

        EscolhaDeHeroi escolhaDeHeroi;
        PersonagemVisual heroi;

        bool EmEncontro => encontro.Ativo;
        string Tipo => EmEncontro ? encontro.TipoDoInimigo : null;
        bool Chefe => EmEncontro && encontro.Chefe;

        [Inject]
        public void Construir(FluxoDeEncontro encontro, IRepositorioDeProgresso repositorio, CalcularAtributos calcularAtributos,
            CalcularInimigo calcularInimigo, RegistrarVitoria registrarVitoria, EscolhaDeHeroi escolhaDeHeroi, GuildaDoJogador guilda, ICatalogo catalogo)
        {
            this.guilda = guilda;
            this.catalogo = catalogo;
            this.escolhaDeHeroi = escolhaDeHeroi;
            this.encontro = encontro;
            this.repositorio = repositorio;
            this.calcularAtributos = calcularAtributos;
            this.calcularInimigo = calcularInimigo;
            this.registrarVitoria = registrarVitoria;
        }

        void Start()
        {
            if (herois) heroi = herois.Mostrar(escolhaDeHeroi.Atual(herois.Nomes));
            limitador = new LimitadorDeCliques(cliquesPorSegundoMaximo);
            atributos = calcularAtributos.Executar(Tipo);
            hud = new HudDaBatalha(Fugir, PedirUltimate);
            feedback = gameObject.AddComponent<FeedbackDoGolpe>();
            feedback.alvo = visualDoInimigo;
            hud.PodeFugir(EmEncontro);
            if (EmEncontro && encontro.Guilda != null) luta = new LutaDaGuilda(encontro.Guilda, catalogo.Guilda);
            NovoInimigo();

            if (!EmEncontro || luta != null) return;
            switch (encontro.Vantagem)
            {
                case Vantagem.Preventivo:
                    hud.Faixa.Mostrar("ATAQUE PREVENTIVO!");
                    ultimate = 100;
                    Acertar(atributos.DanoDoClick * 20, TipoDeGolpe.Critico, CorDoPreventivo, 64);
                    break;
                case Vantagem.Emboscada:
                    hud.Faixa.Mostrar("EMBOSCADA!");
                    cliquesTravadosAte = Time.time + 1.5f;
                    automaticoComecaEm = Time.time + 2.5f;
                    break;
            }
        }

        void NovoInimigo()
        {
            inimigo = luta != null ? luta.Inimigo : calcularInimigo.Executar(Tipo, Chefe);
            vidaDoInimigo = inimigo.Vida;
            if (modeloDoInimigo)
            {
                if (!ColorUtility.TryParseHtmlString(inimigo.Cor, out var cor)) cor = Color.magenta;
                if (inimigo.Chefe) cor = Color.Lerp(cor, new Color(0.7f, 0.1f, 0.1f), 0.5f);
                modeloDoInimigo.Montar(inimigo.Forma, cor);
            }
            hud.Inimigo(inimigo.Nome);
            AtualizarVida();
        }

        void Fugir()
        {
            if (!EmEncontro || voltarEm > 0) return;
            // a tentativa já foi gasta: sair antes vale o que foi feito até aqui
            if (luta != null) TerminarLuta(); else encontro.Encerrar(false);
        }

        void Update()
        {
            float agora = Time.time;

            if (enviando) return;
            if (voltarEm > 0)
            {
                if (Time.unscaledTime >= voltarEm) encontro.Encerrar(true);
                return;
            }

            if (luta != null)
            {
                luta.Avancar(Time.deltaTime);
                hud.Inimigo(luta.Titulo);
                if (luta.Acabou) { TerminarLuta(); return; }
            }

            var teclado = Keyboard.current;
            if (teclado != null && teclado.escapeKey.wasPressedThisFrame) { Fugir(); return; }

            timerAutomatico += Time.deltaTime;
            if (agora >= automaticoComecaEm && timerAutomatico >= intervaloAutomatico)
            {
                timerAutomatico = 0;
                Acertar(atributos.DanoAutomatico, TipoDeGolpe.Automatico, Color.white, 30);
            }

            var follower = atributos.Follower;
            if (follower != null && agora >= automaticoComecaEm)
            {
                timerFollower += Time.deltaTime;
                if (timerFollower >= follower.IntervaloDeAtaque)
                {
                    timerFollower = 0;
                    if (modeloDoFollower) modeloDoFollower.Atacar();
                    Acertar(atributos.DanoDoFollower, TipoDeGolpe.Follower, CorDoFollower, 28);
                }
            }

            // o inimigo também ataca de tempos em tempos: só animação, o herói não perde nada
            timerAtaqueDoInimigo += Time.deltaTime;
            if (timerAtaqueDoInimigo >= ataqueDoInimigoACada)
            {
                timerAtaqueDoInimigo = 0;
                if (modeloDoInimigo) modeloDoInimigo.Atacar();
                if (heroi) heroi.LevarDano();
            }

            if (combo > 0 && agora - ultimoClick > tempoDoCombo) combo = 0;

            timerPontoFraco += Time.deltaTime;
            if (pontoFracoRestante > 0) pontoFracoRestante -= Time.deltaTime;
            else if (timerPontoFraco >= pontoFracoACada)
            {
                timerPontoFraco = 0;
                pontoFracoRestante = RegrasDePersonagem.DuracaoDoPontoFraco(atributos.BonusNoPontoFraco, duracaoDoPontoFraco);
            }

            var ponteiro = Pointer.current;
            if (ponteiro != null && ponteiro.press.wasPressedThisFrame && !SobreAInterface()) AoClicar(agora);
            var controle = Gamepad.current;
            if ((teclado != null && teclado.spaceKey.wasPressedThisFrame) || (controle != null && controle.buttonNorth.wasPressedThisFrame)) PedirUltimate();

            hud.Combo(combo, RegrasDePersonagem.AcumulosDeFuria(atributos.Classe, combo), atributos.Classe?.NomeDaPassiva);
            hud.Ultimate(ultimate);
            hud.PontoFraco(pontoFracoRestante > 0);
            AtualizarOuro();
        }

        static bool SobreAInterface() => EventSystem.current && EventSystem.current.IsPointerOverGameObject();

        ParametrosDoClick Parametros() => new ParametrosDoClick
        {
            DanoBase = atributos.DanoDoClick,
            BonusDeComboPorHit = bonusDeComboPorHit,
            MultiplicadorCritico = multiplicadorCritico,
            MultiplicadorPontoFraco = multiplicadorPontoFraco,
        };

        void AoClicar(float agora)
        {
            if (agora < cliquesTravadosAte) return;
            if (!limitador.Registrar(Time.unscaledTime)) return;

            combo++;
            luta?.Clique(combo, pontoFracoRestante > 0);
            ultimoClick = agora;
            ultimate = Mathf.Min(100, ultimate + cargaDaUltimatePorClick);

            bool critico = Random.value < atributos.ChanceCritica;
            bool pontoFraco = pontoFracoRestante > 0;
            double dano = RegrasDoClick.Dano(Parametros(), combo, critico, pontoFraco)
                * RegrasDePersonagem.MultiplicadorDaClasse(atributos.Classe, combo);

            var tipo = TipoDeGolpe.Click;
            Color cor = CorDoClick;
            int tamanho = 40;
            if (pontoFraco) { tipo = TipoDeGolpe.PontoFraco; cor = CorDoPontoFraco; tamanho = 56; ultimate = Mathf.Min(100, ultimate + 10); }
            if (critico) { tipo = TipoDeGolpe.Critico; cor = CorDoCritico; tamanho += 14; }

            if (heroi) heroi.Golpear(1.6f);
            if (modeloDoInimigo) modeloDoInimigo.LevarDano();
            Acertar(dano, tipo, cor, tamanho);
        }

        // Botão do HUD, Espaço ou Y no controle
        void PedirUltimate()
        {
            if (voltarEm < 0 && !enviando && ultimate >= 100) DispararUltimate();
        }

        void DispararUltimate()
        {
            ultimate = 0;
            luta?.Ultimate();
            var classe = atributos.Classe;
            double multiplicador = classe?.MultiplicadorDaUltimate ?? multiplicadorDaUltimate;
            if (!string.IsNullOrEmpty(classe?.NomeDaUltimate)) hud.Faixa.Mostrar(classe.NomeDaUltimate.ToUpperInvariant() + "!");
            if (heroi) heroi.Golpear(0.8f);
            if (modeloDoInimigo) modeloDoInimigo.LevarDano();
            Acertar(atributos.DanoDoClick * multiplicador * (1 + combo * bonusDeComboPorHit), TipoDeGolpe.Ultimate, CorDaUltimate, 84);
        }

        void Acertar(double dano, TipoDeGolpe tipo, Color cor, int tamanho)
        {
            if (voltarEm > 0 || enviando) return;
            // contra o chefe da guilda o dano mostrado é o de sempre, mas quem tira vida são os pontos
            if (luta == null) vidaDoInimigo -= dano;

            feedback.Golpe(tipo, cor);
            var desvio = new Vector2(Random.Range(-160f, 160f), Random.Range(-40f, 60f));
            hud.Numeros.Mostrar(FormatadorDeNumeros.Formatar(dano), cor, tamanho, desvio);
            AtualizarVida();

            if (luta != null || vidaDoInimigo > 0) return;

            var v = registrarVitoria.Executar(Tipo, Chefe);
            if (EmEncontro)
            {
                string texto = $"VITÓRIA!  +{FormatadorDeNumeros.Formatar(v.Ouro)} ouro";
                if (v.MaterialGanho > 0) texto += $"  +{v.MaterialGanho} {v.Monstro.NomeDoMaterial}";
                if (v.AtingiuMarcoDoBestiario) texto += $"\nBESTIÁRIO: {v.Monstro.Nome} ×{v.Derrotas}!";
                if (v.AvancouEstagio) texto += $"\nESTÁGIO {v.Estagio}!";
                if (v.ItemGanho != null)
                    texto += $"\nITEM: {v.NomeDoItem} {RegrasDosItens.Nome(v.ItemGanho.Raridade)}" +
                             (v.ItemVendidoPorFaltaDeEspaco ? " (inventário cheio: vendido)" : "");
                hud.Faixa.Fixar(texto);
                voltarEm = Time.unscaledTime + 1.8f;
            }
            else
            {
                // Cena Batalha aberta direto: luta em sequência seguindo a campanha
                if (v.AvancouEstagio) hud.Faixa.Mostrar($"ESTÁGIO {v.Estagio}!");
                NovoInimigo();
            }
        }

        async void TerminarLuta()
        {
            enviando = true;
            hud.PodeFugir(false);
            hud.Faixa.Fixar("Enviando o resultado...");
            string texto;
            try
            {
                double pontos = await guilda.TerminarLuta(encontro.Guilda.LutaId, luta.Contagem);
                texto = $"{FormatadorDeNumeros.Formatar(pontos)} PONTOS PARA A GUILDA!";
            }
            catch (FalhaOnline e) { texto = $"O resultado não foi enviado.\n{e.Message}"; }
            catch (System.Exception e) { Debug.LogException(e); texto = "O resultado não foi enviado."; }
            if (!this) return;
            enviando = false;
            hud.Faixa.Fixar(texto);
            voltarEm = Time.unscaledTime + 2.5f;
        }

        void AtualizarVida()
        {
            if (luta != null)
            {
                hud.Vida(luta.VidaRestante, luta.Vida, $"{FormatadorDeNumeros.Formatar(luta.VidaRestante)} / {FormatadorDeNumeros.Formatar(luta.Vida)}  ·  {FormatadorDeNumeros.Formatar(luta.Pontos)} pontos");
                return;
            }
            hud.Vida(vidaDoInimigo, inimigo.Vida,
                $"{FormatadorDeNumeros.Formatar(System.Math.Max(0, vidaDoInimigo))} / {FormatadorDeNumeros.Formatar(inimigo.Vida)}");
        }

        void AtualizarOuro()
        {
            double ouro = repositorio.Carregar().Ouro;
            if (ouro == ouroMostrado) return;
            ouroMostrado = ouro;
            hud.Ouro(FormatadorDeNumeros.Formatar(ouro));
        }
    }
}
