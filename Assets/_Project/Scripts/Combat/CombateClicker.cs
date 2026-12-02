using ALotOfDamage.Core;
using ALotOfDamage.Infrastructure;
using ALotOfDamage.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using ALotOfDamage.Visual;
using VContainer;

namespace ALotOfDamage.Combat
{
    // Combate na arena: ataque automático + três habilidades com recarga + ultimate, com a passiva da classe e o
    // follower lutando junto. A luta da guilda ainda é por clique (combo e ponto fraco).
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

        [Header("Habilidades")]
        public float cargaDaUltimatePorAtaque = 6f;
        public float cargaDaUltimatePorHabilidade = 8f;
        [Tooltip("Com o AFK ligado, intervalo mínimo entre duas habilidades")]
        public float intervaloDoAutomatico = 0.8f;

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
        GuardarVidaDoHeroi guardarVida;
        bool guardarVidaAoSair;              // o encontro já pode ter se encerrado quando a cena descarrega

        HudDaBatalha hud;
        FeedbackDoGolpe feedback;
        LimitadorDeCliques limitador;

        // O progresso não muda durante a luta, então os atributos são calculados uma vez
        AtributosDeCombate atributos;
        InimigoDaBatalha inimigo;
        double vidaDoInimigo;
        int combo;
        bool rosnou;
        float ultimoClick, timerAutomatico, timerFollower, timerAtaqueDoInimigo, timerPontoFraco, pontoFracoRestante, ultimate;
        float cliquesTravadosAte, automaticoComecaEm, voltarEm = -1;
        double ouroMostrado = -1;
        bool enviando;

        GuildaDoJogador guilda;
        ICatalogo catalogo;
        LutaDaGuilda luta;      // null numa luta comum

        PersonagemVisual heroi;
        PreferenciaDeCombate preferencia;
        CombateDeHabilidades habilidades;
        RecursoDeCombate recurso;
        VidaDoHeroi vidaDoHeroi;             // null na luta da guilda
        CombateDeHabilidades doFollower;     // null sem follower
        System.Collections.Generic.IReadOnlyList<DefinicaoDeHabilidade> habilidadesDoFollower;
        int recursoMostrado = -1;
        double vidaDoHeroiMostrada = -1;
        bool derrota;
        bool afk;
        float proximaHabilidadeAutomatica;
        int golpesDados;   // faz as vezes do combo nas passivas de fúria e perfuração
        readonly EfeitosNoInimigo efeitos = new EfeitosNoInimigo();
        ArvoreDeHabilidades arvore;
        // as 3 habilidades equipadas na árvore (casas 1 a 3)
        System.Collections.Generic.IReadOnlyList<DefinicaoDeHabilidade> equipadas;
        bool Dourado => EmEncontro && encontro.Dourado;
        EfeitosDaArena animacoes;
        MusicaDaArena musica;
        int faseDoChefe;
        static readonly Color CorDoVeneno = new Color(0.55f, 1f, 0.35f);
        static readonly Color CorDoSangue = new Color(1f, 0.3f, 0.3f);
        static readonly Color CorDoFogo = new Color(1f, 0.6f, 0.2f);

        bool EmEncontro => encontro.Ativo;
        string Tipo => EmEncontro ? encontro.TipoDoInimigo : null;
        bool Chefe => EmEncontro && encontro.Chefe;

        [Inject]
        public void Construir(FluxoDeEncontro encontro, IRepositorioDeProgresso repositorio, CalcularAtributos calcularAtributos,
            CalcularInimigo calcularInimigo, RegistrarVitoria registrarVitoria, GuildaDoJogador guilda, ICatalogo catalogo, PreferenciaDeCombate preferencia,
            ArvoreDeHabilidades arvore, GuardarVidaDoHeroi guardarVida)
        {
            this.guardarVida = guardarVida;
            this.arvore = arvore;
            this.preferencia = preferencia;
            this.guilda = guilda;
            this.catalogo = catalogo;
            this.encontro = encontro;
            this.repositorio = repositorio;
            this.calcularAtributos = calcularAtributos;
            this.calcularInimigo = calcularInimigo;
            this.registrarVitoria = registrarVitoria;
        }

        void Start()
        {
            if (herois) heroi = herois.Heroi;
            if (heroi is PersonagemEmSprite emSprite) emSprite.UsarDetalheDeBatalha();
            if (modeloDoInimigo) modeloDoInimigo.detalhado = true;
            if (modeloDoFollower) modeloDoFollower.detalhado = true;
            limitador = new LimitadorDeCliques(cliquesPorSegundoMaximo);
            atributos = calcularAtributos.Executar(Tipo);
            hud = new HudDaBatalha(Fugir, PedirUltimate);
            recurso = new RecursoDeCombate(RegrasDoRecurso.DaClasse(atributos.Classe?.Id));
            equipadas = arvore.Equipadas();
            habilidades = new CombateDeHabilidades(equipadas, recurso);
            afk = preferencia.Automatico;
            feedback = gameObject.AddComponent<FeedbackDoGolpe>();
            feedback.alvo = visualDoInimigo;
            animacoes = gameObject.AddComponent<EfeitosDaArena>();
            animacoes.heroi = heroi ? heroi.transform : null;
            animacoes.follower = modeloDoFollower ? modeloDoFollower.transform : null;
            animacoes.inimigo = modeloDoInimigo ? modeloDoInimigo.transform : visualDoInimigo;
            animacoes.feedback = feedback;
            musica = gameObject.AddComponent<MusicaDaArena>();
            hud.PodeFugir(EmEncontro);
            if (EmEncontro && encontro.Guilda != null) luta = new LutaDaGuilda(encontro.Guilda, catalogo.Guilda);
            if (luta == null)
            {
                var nomes = new string[habilidades.Quantidade];
                var icones = new IconeDoHud[habilidades.Quantidade];
                var lista = equipadas;
                for (int i = 0; i < nomes.Length; i++)
                {
                    nomes[i] = lista[i].Nome;
                    icones[i] = IconeDa(lista[i].Tipo);
                }
                string[] nomesDoFollower = null;
                IconeDoHud[] iconesDoFollower = null;
                if (atributos.Follower != null)
                {
                    habilidadesDoFollower = RegrasDasHabilidades.DoFollower(atributos.Follower.Familia);
                    doFollower = new CombateDeHabilidades(habilidadesDoFollower);
                    nomesDoFollower = new string[habilidadesDoFollower.Count];
                    iconesDoFollower = new IconeDoHud[nomesDoFollower.Length];
                    for (int i = 0; i < nomesDoFollower.Length; i++)
                    {
                        nomesDoFollower[i] = habilidadesDoFollower[i].Nome;
                        iconesDoFollower[i] = IconeDa(habilidadesDoFollower[i].Tipo);
                    }
                }
                // em encontro, a vida perdida antes continua perdida; na cena aberta direto, começa cheia
                vidaDoHeroi = new VidaDoHeroi(RegrasDaVidaDoHeroi.Maxima(atributos.DanoDoClick, atributos.DanoAutomatico),
                    EmEncontro ? guardarVida.Fracao : 1);
                guardarVidaAoSair = EmEncontro;
                hud.Habilidades(nomes, icones, UsarHabilidade, nomesDoFollower, iconesDoFollower, UsarDoFollower, CorDoRecurso(recurso.Tipo), AlternarAfk);
                hud.Barra.Auto(afk);
                hud.PontoFraco(false);
            }
            NovoInimigo();

            if (!EmEncontro || luta != null) return;
            switch (encontro.Vantagem)
            {
                case Vantagem.Preventivo:
                    hud.Faixa.Mostrar("ATAQUE PREVENTIVO!");
                    habilidades.Carregar(CombateDeHabilidades.UltimateCheia);
                    Acertar(atributos.DanoDoClick * 20, TipoDeGolpe.Critico, CorDoPreventivo, 64);
                    break;
            }
        }

        static Color CorDoRecurso(TipoDeRecurso tipo) =>
            tipo == TipoDeRecurso.Mana ? new Color(0.2f, 0.45f, 0.95f) :
            tipo == TipoDeRecurso.Energia ? new Color(1f, 0.6f, 0.1f) : new Color(0.95f, 0.35f, 0.05f);

        static IconeDoHud IconeDa(TipoDeHabilidade tipo) => IconesDoHud.DaHabilidade(tipo);

        void NovoInimigo()
        {
            inimigo = luta != null ? luta.Inimigo : calcularInimigo.Executar(Tipo, Chefe);
            vidaDoInimigo = inimigo.Vida;
            efeitos.Limpar();
            faseDoChefe = 0;
            timerAtaqueDoInimigo = RegrasDoEncontro.ContadorInicialDoAtaque(ataqueDoInimigoACada);
            rosnou = false;
            if (modeloDoInimigo)
            {
                if (!ColorUtility.TryParseHtmlString(inimigo.Cor, out var cor)) cor = Color.magenta;
                if (inimigo.Chefe) cor = Color.Lerp(cor, new Color(0.7f, 0.1f, 0.1f), 0.5f);
                modeloDoInimigo.dourado = Dourado;
                modeloDoInimigo.Esconder(false);
                modeloDoInimigo.Montar(inimigo.Forma, cor);
                if (animacoes) animacoes.Dourado(Dourado);
            }
            hud.Inimigo(Dourado ? inimigo.Nome + " Dourado" : inimigo.Nome);
            AtualizarVida();
        }

        // Toda saída da arena (vitória, fuga, queda) passa por aqui ao descarregar a cena
        void OnDestroy()
        {
            if (guardarVidaAoSair) guardarVida.Executar(vidaDoHeroi.Fracao);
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
                if (Time.unscaledTime >= voltarEm) encontro.Encerrar(!derrota);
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
                if (luta != null) Acertar(atributos.DanoAutomatico, TipoDeGolpe.Automatico, Color.white, 30);
                else
                {
                    if (heroi) heroi.Golpear(1.2f);
                    habilidades.Carregar(cargaDaUltimatePorAtaque);
                    recurso.AoAtacar();
                    GolpeDoHeroi(atributos.DanoAutomatico + atributos.DanoDoClick, TipoDeGolpe.Automatico, Color.white, 36);
                }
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

            // efeitos de status: dano por segundo e, atordoado ou congelado, o inimigo não ataca
            if (luta == null)
            {
                AvancarEfeitos(Time.deltaTime);
                if (voltarEm > 0) return;
            }

            // o inimigo ataca de tempos em tempos e, fora da luta da guilda, tira vida do herói;
            // o chefe enfurecido (fases) ataca mais rápido e mais forte
            if (!efeitos.Parado) timerAtaqueDoInimigo += Time.deltaTime;
            float intervaloDoInimigo = ataqueDoInimigoACada * RegrasDasFasesDoChefe.IntervaloDeAtaque(faseDoChefe);
            // meio segundo antes do golpe o monstro se prepara (só muda a animação, não o tempo do ataque)
            if (timerAtaqueDoInimigo >= intervaloDoInimigo - 0.5f && !rosnou)
            {
                rosnou = true;
                if (modeloDoInimigo) modeloDoInimigo.Preparar();
            }
            if (timerAtaqueDoInimigo >= intervaloDoInimigo)
            {
                timerAtaqueDoInimigo = 0;
                rosnou = false;
                if (modeloDoInimigo) modeloDoInimigo.Atacar();
                if (heroi) heroi.LevarDano();
                if (vidaDoHeroi != null)
                {
                    recurso.AoLevarDano();
                    if (vidaDoHeroi.LevarGolpe(inimigo.Chefe, RegrasDasFasesDoChefe.Forca(faseDoChefe))) { HeroiCaiu(); return; }
                }
            }

            if (luta == null) AtualizarHabilidades(teclado);
            else AtualizarCliques(agora, teclado);
            AtualizarOuro();
        }

        // Teclas 1 a 3, 4 ou Espaço para o ultimate, Z e X para o follower e T para o Auto;
        // no controle, X, A, B, Y para o ultimate, LB e RB para o follower e Select para o Auto
        void AtualizarHabilidades(Keyboard teclado)
        {
            double veneno = habilidades.Avancar(Time.deltaTime);
            if (veneno > 0) Acertar(atributos.DanoDoClick * veneno, TipoDeGolpe.Follower, CorDoPreventivo, 30);
            if (doFollower != null)
            {
                double brasas = doFollower.Avancar(Time.deltaTime);
                if (brasas > 0) Acertar(atributos.DanoDoFollower * brasas, TipoDeGolpe.Follower, CorDoFollower, 28);
            }

            var controle = Gamepad.current;
            if (teclado != null)
            {
                if (teclado.digit1Key.wasPressedThisFrame) UsarHabilidade(0);
                if (teclado.digit2Key.wasPressedThisFrame) UsarHabilidade(1);
                if (teclado.digit3Key.wasPressedThisFrame) UsarHabilidade(2);
                if (teclado.digit4Key.wasPressedThisFrame) PedirUltimate();
                if (teclado.zKey.wasPressedThisFrame) UsarDoFollower(0);
                if (teclado.xKey.wasPressedThisFrame) UsarDoFollower(1);
                if (teclado.tKey.wasPressedThisFrame) AlternarAfk();
                if (teclado.spaceKey.wasPressedThisFrame) PedirUltimate();
            }
            if (controle != null)
            {
                if (controle.buttonWest.wasPressedThisFrame) UsarHabilidade(0);
                if (controle.buttonSouth.wasPressedThisFrame) UsarHabilidade(1);
                if (controle.buttonEast.wasPressedThisFrame) UsarHabilidade(2);
                if (controle.leftShoulder.wasPressedThisFrame) UsarDoFollower(0);
                if (controle.rightShoulder.wasPressedThisFrame) UsarDoFollower(1);
                if (controle.selectButton.wasPressedThisFrame) AlternarAfk();
                if (controle.buttonNorth.wasPressedThisFrame) PedirUltimate();
            }

            if (afk && Time.time >= automaticoComecaEm && Time.time >= proximaHabilidadeAutomatica)
            {
                if (habilidades.Ultimate >= CombateDeHabilidades.UltimateCheia) PedirUltimate();
                else UsarHabilidade(habilidades.PrimeiraPronta());
                if (doFollower != null) UsarDoFollower(doFollower.PrimeiraPronta());
                proximaHabilidadeAutomatica = Time.time + intervaloDoAutomatico;
            }

            AtualizarBarra();
        }

        void UsarHabilidade(int i)
        {
            if (voltarEm >= 0 || enviando || !habilidades.Usar(i, out double golpe)) return;
            var h = equipadas[i];
            hud.Faixa.Mostrar(h.Nome.ToUpperInvariant());
            habilidades.Carregar(cargaDaUltimatePorHabilidade);
            if (heroi) heroi.Golpear(0.8f);
            var animacao = AnimacoesDeHabilidade.DaHabilidade(atributos.Classe?.Id, h);
            musica.Som(animacao);
            animacoes.Tocar(animacao, heroi ? heroi.transform : null, () =>
            {
                if (golpe > 0) GolpeDoHeroi(atributos.DanoDoClick * golpe, TipoDeGolpe.PontoFraco, CorDoClick, 60);
                var efeito = RegrasDosEfeitos.DaHabilidade(h.Tipo);
                if (efeito == EfeitoDeStatus.Envenenado) Aplicar(EfeitoDeStatus.Envenenado, h.Duracao, 0);   // o dano do veneno vem da habilidade
                else if (efeito == EfeitoDeStatus.Atordoado) Aplicar(EfeitoDeStatus.Atordoado, RegrasDosEfeitos.DuracaoDoAtordoamento, 0);
            });
        }

        void Aplicar(EfeitoDeStatus e, float duracao, double danoPorSegundo)
        {
            bool novo = !efeitos.Tem(e);
            efeitos.Aplicar(e, duracao, danoPorSegundo);
            if (novo) hud.Numeros.Mostrar(RegrasDosEfeitos.Nome(e), CorDoEfeito(e), 30, new Vector2(0, 120));
        }

        static Color CorDoEfeito(EfeitoDeStatus e) =>
            e == EfeitoDeStatus.Envenenado ? CorDoVeneno : e == EfeitoDeStatus.Sangrando ? CorDoSangue : e == EfeitoDeStatus.Queimando ? CorDoFogo
            : e == EfeitoDeStatus.Atordoado ? CorDoClick : CorDoPontoFraco;

        void AvancarEfeitos(float dt)
        {
            double dano = efeitos.Avancar(dt);
            if (dano > 0) Acertar(dano, TipoDeGolpe.Follower, efeitos.Tem(EfeitoDeStatus.Queimando) ? CorDoFogo : CorDoSangue, 30);
            animacoes.Status(efeitos, faseDoChefe);
            hud.Status(efeitos);
        }

        // Em 2/3 e 1/3 da vida o chefe se enfurece: anúncio, tremor e a fúria em volta dele
        void ConferirFaseDoChefe()
        {
            if (luta != null || !inimigo.Chefe || vidaDoInimigo <= 0) return;
            int fase = RegrasDasFasesDoChefe.Fase(vidaDoInimigo / inimigo.Vida);
            if (fase <= faseDoChefe) return;
            faseDoChefe = fase;
            hud.Faixa.Mostrar(RegrasDasFasesDoChefe.Anuncio(fase));
            feedback.Tremer(0.15f + fase * 0.05f, 0.5f);
            if (modeloDoInimigo && ColorUtility.TryParseHtmlString(inimigo.Cor, out var cor))
                modeloDoInimigo.Montar(inimigo.Forma, Color.Lerp(cor, new Color(0.85f, 0.08f, 0.08f), 0.5f + fase * 0.2f));
        }

        void AtualizarBarra()
        {
            var barra = hud.Barra;
            var lista = equipadas;
            for (int i = 0; i < habilidades.Quantidade; i++) barra.Recarga(i, habilidades.FracaoDaRecarga(i), recurso.Pode(lista[i].Custo));
            barra.Ultimate(habilidades.Ultimate);
            if (doFollower != null)
                for (int i = 0; i < doFollower.Quantidade; i++)
                {
                    float f = doFollower.FracaoDaRecarga(i);
                    barra.RecargaDoFollower(i, f, f * habilidadesDoFollower[i].Recarga);
                }
            int r = (int)recurso.Atual;
            if (r != recursoMostrado)
            {
                recursoMostrado = r;
                barra.Recurso(recurso.Atual, RecursoDeCombate.Maximo, r.ToString());
            }
            if (vidaDoHeroi.Atual != vidaDoHeroiMostrada)
            {
                vidaDoHeroiMostrada = vidaDoHeroi.Atual;
                barra.Vida(vidaDoHeroi.Atual, vidaDoHeroi.Maxima, FormatadorDeNumeros.Formatar(vidaDoHeroi.Atual));
            }
        }

        // Z e X: habilidades do follower ativo, sem custo
        void UsarDoFollower(int i)
        {
            if (doFollower == null || voltarEm >= 0 || enviando || !doFollower.Usar(i, out double golpe)) return;
            var h = habilidadesDoFollower[i];
            hud.Faixa.Mostrar(h.Nome.ToUpperInvariant());
            if (modeloDoFollower) modeloDoFollower.Atacar();
            var familia = atributos.Follower.Familia;
            var animacao = AnimacoesDeHabilidade.DoFollower(familia, i);
            musica.Som(animacao);
            animacoes.Tocar(animacao, modeloDoFollower ? modeloDoFollower.transform : null, () =>
            {
                if (golpe > 0)
                {
                    if (modeloDoInimigo) modeloDoInimigo.LevarDano();
                    Acertar(atributos.DanoDoFollower * golpe, TipoDeGolpe.Follower, CorDoFollower, 48);
                }
                var efeito = RegrasDosEfeitos.DoFollower(familia, h.Tipo);
                if (efeito == EfeitoDeStatus.Queimando) Aplicar(EfeitoDeStatus.Queimando, h.Duracao, 0);   // o dano das brasas vem da habilidade
                else if (efeito == EfeitoDeStatus.Congelado) Aplicar(EfeitoDeStatus.Congelado, RegrasDosEfeitos.DuracaoDoCongelamento, 0);
            });
        }

        // Cair não tira nada: volta ao mapa sem a recompensa; na cena aberta direto, recomeça a luta
        void HeroiCaiu()
        {
            if (!EmEncontro)
            {
                hud.Faixa.Mostrar("DERROTA!");
                vidaDoHeroi.Restaurar();
                NovoInimigo();
                return;
            }
            derrota = true;
            hud.PodeFugir(false);
            hud.Faixa.Fixar("DERROTA!  Voltando ao mapa...");
            voltarEm = Time.unscaledTime + 1.8f;
        }

        void AlternarAfk()
        {
            afk = !afk;
            preferencia.Guardar(afk);
            hud.Barra?.Auto(afk);
        }

        // Golpe do herói: passiva da classe, efeitos ativos, crítico e golpe duplo
        void GolpeDoHeroi(double dano, TipoDeGolpe tipo, Color cor, int tamanho)
        {
            golpesDados++;
            dano *= RegrasDePersonagem.MultiplicadorDaClasse(atributos.Classe, golpesDados) * habilidades.MultiplicadorDeDano
                * (doFollower?.MultiplicadorDeDano ?? 1);
            if (Random.value < atributos.ChanceCritica + habilidades.CriticoExtra + (doFollower?.CriticoExtra ?? 0))
            {
                dano *= multiplicadorCritico;
                tipo = TipoDeGolpe.Critico;
                cor = CorDoCritico;
                tamanho += 14;
            }
            bool duplo = RegrasDePersonagem.GolpeDuplo(atributos.Classe, Random.value) || Random.value < habilidades.ChanceDeGolpeDuplo + (doFollower?.ChanceDeGolpeDuplo ?? 0);
            // com Sombras (golpe duplo) ativa, cada golpe deixa o inimigo sangrando
            if (habilidades.ChanceDeGolpeDuplo > 0)
                Aplicar(EfeitoDeStatus.Sangrando, RegrasDosEfeitos.DuracaoDoSangramento, atributos.DanoDoClick * RegrasDosEfeitos.SangramentoPorSegundo);
            if (modeloDoInimigo) modeloDoInimigo.LevarDano();
            Acertar(dano, tipo, cor, tamanho);
            if (duplo) Acertar(dano, tipo, cor, tamanho - 6);
        }

        void AtualizarCliques(float agora, Keyboard teclado)
        {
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
                * RegrasDePersonagem.MultiplicadorDaClasse(atributos.Classe, combo, pontoFraco);

            var tipo = TipoDeGolpe.Click;
            Color cor = CorDoClick;
            int tamanho = 40;
            if (pontoFraco) { tipo = TipoDeGolpe.PontoFraco; cor = CorDoPontoFraco; tamanho = 56; ultimate = Mathf.Min(100, ultimate + 10); }
            if (critico) { tipo = TipoDeGolpe.Critico; cor = CorDoCritico; tamanho += 14; }

            if (heroi) heroi.Golpear(1.6f);
            if (modeloDoInimigo) modeloDoInimigo.LevarDano();
            Acertar(dano, tipo, cor, tamanho);
            // Ladino: às vezes o click acerta de novo
            if (RegrasDePersonagem.GolpeDuplo(atributos.Classe, Random.value)) Acertar(dano, tipo, cor, tamanho - 6);
        }

        // Botão do HUD, Espaço ou Y no controle
        void PedirUltimate()
        {
            if (voltarEm >= 0 || enviando) return;
            if (luta != null)
            {
                if (ultimate >= 100) DispararUltimate();
                return;
            }
            if (!habilidades.GastarUltimate()) return;
            var classe = atributos.Classe;
            if (!string.IsNullOrEmpty(classe?.NomeDaUltimate)) hud.Faixa.Mostrar(classe.NomeDaUltimate.ToUpperInvariant() + "!");
            if (heroi) heroi.Golpear(0.8f);
            var animacao = AnimacoesDeHabilidade.DaUltimate(classe?.Id);
            musica.Som(animacao);
            animacoes.Tocar(animacao, heroi ? heroi.transform : null, () =>
            {
                GolpeDoHeroi(atributos.DanoDoClick * (classe?.MultiplicadorDaUltimate ?? multiplicadorDaUltimate), TipoDeGolpe.Ultimate, CorDaUltimate, 84);
                if (RegrasDosEfeitos.DaUltimate(classe?.Id) is EfeitoDeStatus e)
                    Aplicar(e, RegrasDosEfeitos.DuracaoDaQueimadura, atributos.DanoDoClick * RegrasDosEfeitos.QueimaduraPorSegundo);
            });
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
            ConferirFaseDoChefe();

            if (luta != null || vidaDoInimigo > 0) return;

            var v = registrarVitoria.Executar(Tipo, Chefe, Dourado);
            // chefe: golpe final de cinema, o monstro se desfaz em pixels antes da faixa de vitória
            bool finalDeChefe = inimigo.Chefe && modeloDoInimigo;
            if (finalDeChefe) animacoes.GolpeFinal(modeloDoInimigo);
            else if (modeloDoInimigo) modeloDoInimigo.Morrer();
            if (EmEncontro)
            {
                string texto = $"VITÓRIA!  +{FormatadorDeNumeros.Formatar(v.Ouro)} ouro";
                if (v.CristaisGanhos > 0) texto += $"  +{v.CristaisGanhos} cristais";
                texto += $"  +{FormatadorDeNumeros.Formatar(v.Experiencia)} XP";
                if (v.NiveisSubidos > 0) texto += $"\nNÍVEL {v.Nivel}!  +{v.NiveisSubidos} ponto{(v.NiveisSubidos > 1 ? "s" : "")} de habilidade";
                if (v.MaterialGanho > 0) texto += $"  +{v.MaterialGanho} {v.Monstro.NomeDoMaterial}";
                if (v.AtingiuMarcoDoBestiario) texto += $"\nBESTIÁRIO: {v.Monstro.Nome} ×{v.Derrotas}!";
                if (v.AvancouEstagio) texto += $"\nESTÁGIO {v.Estagio}!";
                if (v.ItemGanho != null)
                    texto += $"\nITEM: {v.NomeDoItem} {RegrasDosItens.Nome(v.ItemGanho.Raridade)}" +
                             (v.ItemVendidoPorFaltaDeEspaco ? " (inventário cheio: vendido)" : "");
                hud.Faixa.Fixar(texto);
                voltarEm = Time.unscaledTime + (finalDeChefe ? 3.2f : 1.8f);
            }
            else
            {
                // Cena Batalha aberta direto: luta em sequência seguindo a campanha
                if (v.NiveisSubidos > 0) hud.Faixa.Mostrar($"NÍVEL {v.Nivel}!");
                else if (v.AvancouEstagio) hud.Faixa.Mostrar($"ESTÁGIO {v.Estagio}!");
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
