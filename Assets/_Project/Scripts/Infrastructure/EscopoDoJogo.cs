using ALotOfDamage.Core;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace ALotOfDamage.Infrastructure
{
    // Raiz da composição: serviços que vivem o jogo inteiro (progresso, catálogo, encontro, casos de uso).
    // Criada antes da primeira cena e mantida entre as trocas de cena.
    public class EscopoDoJogo : LifetimeScope
    {
        public static EscopoDoJogo Instancia { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void CriarAoIniciar()
        {
            if (Instancia) return;
            var go = new GameObject(nameof(EscopoDoJogo));
            DontDestroyOnLoad(go);
            Instancia = go.AddComponent<EscopoDoJogo>();
        }

        // No editor o save fica separado do da build
        public static string CaminhoDoSave => System.IO.Path.Combine(Application.persistentDataPath,
            Application.isEditor ? "progresso-editor.json" : "progresso.json");

        public static string CaminhoDaConta => System.IO.Path.Combine(Application.persistentDataPath,
            Application.isEditor ? "conta-editor.json" : "conta.json");

        static bool RodandoTestes => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-runTests") >= 0;

        protected override void Configure(IContainerBuilder builder)
        {
            // A conta (personagens, cristais, followers); o jogo vê o progresso do personagem ativo.
            // Testes automáticos não podem mexer no save de quem está desenvolvendo
            IArmazemDaConta armazem = RodandoTestes ? new ArmazemDaContaEmMemoria() : new ArmazemDaContaEmArquivo(CaminhoDaConta, CaminhoDoSave);
            builder.RegisterInstance(new ContaEmUso(armazem)).As<IRepositorioDeProgresso, IRepositorioDaConta>();
            builder.RegisterInstance<IPreferenciasDoAparelho>(new PreferenciasDoAparelho(RodandoTestes ? null
                : System.IO.Path.Combine(Application.persistentDataPath, "aparelho.json")));
            builder.Register<ICatalogo, CatalogoDeBalanceamento>(Lifetime.Singleton);
            builder.Register<ISorteio, SorteioDaUnity>(Lifetime.Singleton);
            builder.Register<IRelogio, RelogioDoSistema>(Lifetime.Singleton);
            RegistrarOnline(builder);
            builder.Register<FluxoDeEncontro>(Lifetime.Singleton).AsSelf().As<IEntradaNaArena, IPortaoDaCidade>();

            builder.Register<ComprarUpgrade>(Lifetime.Singleton);
            builder.Register<RefinarItem>(Lifetime.Singleton);
            builder.Register<FabricarItem>(Lifetime.Singleton);
            builder.Register<VenderItem>(Lifetime.Singleton);
            builder.Register<DesmontarItem>(Lifetime.Singleton);
            builder.Register<EquiparItem>(Lifetime.Singleton);
            builder.Register<DesequiparItem>(Lifetime.Singleton);
            builder.Register<OrganizarInventario>(Lifetime.Singleton);
            builder.Register<ConsultarItem>(Lifetime.Singleton);
            builder.Register<RegistrarVitoria>(Lifetime.Singleton);
            builder.Register<CalcularAtributos>(Lifetime.Singleton);
            builder.Register<CalcularPoder>(Lifetime.Singleton);
            builder.Register<CalcularInimigo>(Lifetime.Singleton);
            builder.Register<ConsultarCampanha>(Lifetime.Singleton);
            builder.Register<ConsultarVisualDoHeroi>(Lifetime.Singleton);
            builder.Register<RegistrarPresenca>(Lifetime.Singleton);
            builder.Register<ConsultarAscensao>(Lifetime.Singleton);
            builder.Register<Ascender>(Lifetime.Singleton);
            builder.Register<ListarConquistas>(Lifetime.Singleton);
            builder.Register<ListarReliquias>(Lifetime.Singleton);
            builder.Register<ConsultarTaverna>(Lifetime.Singleton);
            builder.Register<ListarExpedicoes>(Lifetime.Singleton);
            builder.Register<ColetarRecurso>(Lifetime.Singleton);
            builder.Register<MinerarVeio>(Lifetime.Singleton);
            builder.Register<MelhorarPicareta>(Lifetime.Singleton);
            builder.Register<GuardarVidaDoHeroi>(Lifetime.Singleton);
            builder.Register<DescansarNaTaverna>(Lifetime.Singleton);
            builder.Register<ConsultarLiberacao>(Lifetime.Singleton);
            builder.Register<ProximaCena>(Lifetime.Singleton);
            builder.Register<MarcarCenaVista>(Lifetime.Singleton);
            builder.Register<ListarPocoes>(Lifetime.Singleton);
            builder.Register<PrepararPocao>(Lifetime.Singleton);
            builder.Register<IniciarExpedicao>(Lifetime.Singleton);
            builder.Register<ColetarExpedicao>(Lifetime.Singleton);
            builder.Register<ColetarTaverna>(Lifetime.Singleton);
            builder.Register<MelhorarPredio>(Lifetime.Singleton);
            builder.Register<MelhorarReliquia>(Lifetime.Singleton);
            builder.Register<ArvoreDeHabilidades>(Lifetime.Singleton);
            builder.Register<Invocar>(Lifetime.Singleton);
            builder.Register<EscolherFollower>(Lifetime.Singleton);
            builder.Register<ListarFollowers>(Lifetime.Singleton);
            builder.Register<ColetarConquista>(Lifetime.Singleton);
            builder.Register<ConsultarRecompensaAfk>(Lifetime.Singleton);
            builder.Register<ColetarRecompensaAfk>(Lifetime.Singleton);
            builder.Register<ListarPendencias>(Lifetime.Singleton);
            builder.Register<CameraDoJogador>(Lifetime.Singleton);
            builder.Register<BlocoDoJogador>(Lifetime.Singleton);
            builder.Register<PreferenciaDeCombate>(Lifetime.Singleton);
            builder.Register<AberturaDoJogo>(Lifetime.Singleton);
            builder.Register<ListarPersonagens>(Lifetime.Singleton);
            builder.Register<CriarPersonagem>(Lifetime.Singleton);
            builder.Register<ExcluirPersonagem>(Lifetime.Singleton);
            builder.Register<EscolherPersonagem>(Lifetime.Singleton);
            builder.Register<ConsultarPersonagem>(Lifetime.Singleton);
            builder.Register<ViajarParaRegiao>(Lifetime.Singleton);
            builder.Register<ListarMissoesDiarias>(Lifetime.Singleton);
            builder.Register<ColetarMissaoDiaria>(Lifetime.Singleton);
            builder.Register<RegistrarDuelo>(Lifetime.Singleton);
            builder.Register<SincronizarProgresso>(Lifetime.Singleton);
            builder.Register<GuildaDoJogador>(Lifetime.Singleton);
            builder.Register<XadrezDoJogador>(Lifetime.Singleton);
            builder.Register<ArenaDoJogador>(Lifetime.Singleton);
            builder.Register<ConversaDoJogador>(Lifetime.Singleton);
            builder.Register<IBloqueados, BloqueadosNoAparelho>(Lifetime.Singleton);
        }

        // Sem projeto da Unity vinculado, e nos testes, o jogo não fala com a nuvem
        static void RegistrarOnline(IContainerBuilder builder)
        {
            builder.Register<ISerializadorDeProgresso, SerializadorDeProgresso>(Lifetime.Singleton);
            builder.RegisterInstance<IGuardaDaSincronia>(new GuardaDaSincroniaEmArquivo(CaminhoDoSave, SystemInfo.deviceModel));
            if (RodandoTestes || string.IsNullOrEmpty(Application.cloudProjectId))
            {
                builder.Register<OnlineDesligado>(Lifetime.Singleton).As<IContaOnline, INuvemDeProgresso, IRanking, IServicoDeGuilda>().As<IServicoDaArena, ITransporteDeChat, IServicoDeDenuncias>().As<IServicoDoXadrez>();
                return;
            }
            builder.Register<IContaOnline, ContaDaUnity>(Lifetime.Singleton);
            builder.Register<INuvemDeProgresso, NuvemDaUnity>(Lifetime.Singleton);
            builder.Register<IRanking, RankingDaUnity>(Lifetime.Singleton);
            builder.Register<IServicoDeGuilda, GuildaDaUnity>(Lifetime.Singleton);
            builder.Register<IServicoDaArena, ArenaDaUnity>(Lifetime.Singleton);
            builder.Register<IServicoDoXadrez, XadrezDaUnity>(Lifetime.Singleton);
            builder.Register<ITransporteDeChat, ChatDaUnity>(Lifetime.Singleton);
            builder.Register<IServicoDeDenuncias, DenunciasDaUnity>(Lifetime.Singleton);
        }
    }
}
