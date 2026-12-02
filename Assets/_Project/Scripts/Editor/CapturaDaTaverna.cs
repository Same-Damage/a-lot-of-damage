using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using ALotOfDamage.Core;
using ALotOfDamage.Infrastructure;
using ALotOfDamage.UI;
using ALotOfDamage.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALotOfDamage.Ferramentas
{
    // Prints da taverna e do xadrez para mostrar no chat: o salão, a mesa, a aposta, uma partida em andamento e o fim,
    // e a porta na praça. A partida é de exemplo (um servidor de mentira), sem mexer no save.
    //   Unity.exe -projectPath <proj> -executeMethod ALotOfDamage.Ferramentas.CapturaDaTaverna.Capturar
    [InitializeOnLoad]
    public static class CapturaDaTaverna
    {
        const string Chave = "ALotOfDamage.CapturaDaTaverna";
        const double Espera = 2.5;
        static int passo;
        static double proximo;
        static JanelaDoXadrez janela;
        static XadrezDoJogador xadrez;
        static readonly ServidorDeExemplo servidor = new ServidorDeExemplo();

        [MenuItem("A Lot of Damage/Capturar a taverna")]
        public static void CapturarPeloMenu() => Iniciar(false);

        public static void Capturar() => Iniciar(true);

        static void Iniciar(bool fechar)
        {
            string pasta = System.Environment.GetEnvironmentVariable("CAPTURA_PASTA") ?? "capturas";
            Directory.CreateDirectory(pasta);
            SessionState.SetString(Chave, Path.GetFullPath(pasta) + (fechar ? "|fechar" : ""));
            Assinar();
            typeof(CapturaDaInterface).GetMethod("FixarResolucao", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new object[] { 1920, 1080 });
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Taverna.unity");
            EditorApplication.isPlaying = true;
        }

        static CapturaDaTaverna()
        {
            if (!string.IsNullOrEmpty(SessionState.GetString(Chave, ""))) Assinar();
        }

        static void Assinar()
        {
            EditorApplication.playModeStateChanged -= AoMudarOPlay;
            EditorApplication.playModeStateChanged += AoMudarOPlay;
        }

        static void AoMudarOPlay(PlayModeStateChange estado)
        {
            if (estado != PlayModeStateChange.EnteredPlayMode) return;
            passo = 0;
            proximo = EditorApplication.timeSinceStartup + Espera * 3;
            EditorApplication.update -= Avancar;
            EditorApplication.update += Avancar;
        }

        static void Foto(string pasta, string nome) => ScreenCapture.CaptureScreenshot(Path.Combine(pasta, nome + ".png"));

        static void Levar(Vector3 lugar)
        {
            var m = Object.FindAnyObjectByType<MovimentoDoJogador>();
            if (m) m.Teletransportar(lugar);
        }

        static void Avancar()
        {
            janela?.Atualizar();
            if (EditorApplication.timeSinceStartup < proximo) return;
            proximo = EditorApplication.timeSinceStartup + Espera;
            var valor = SessionState.GetString(Chave, "");
            string pasta = valor.Split('|')[0];
            switch (passo++)
            {
                case 0: Foto(pasta, "Taverna_Salao"); break;
                case 1:
                {
                    var a = RegrasDaTavernaDaCidade.Assento(1, CorNoXadrez.Brancas);
                    Levar(new Vector3(a.x - 0.4f, 1.1f, a.z));
                    break;
                }
                case 2: Foto(pasta, "Taverna_Mesa"); break;
                case 3:
                    xadrez = servidor.Montar();
                    janela = new JanelaDoXadrez(KitDeInterface.Canvas(), xadrez);
                    janela.AbrirParaApostar();
                    break;
                case 4: Foto(pasta, "Xadrez_Aposta"); break;
                case 5:
                    servidor.Partida();
                    _ = xadrez.Pedir(AcaoDoXadrez.Ver, "exemplo-1");
                    janela.AbrirPartida();
                    break;
                case 6:
                    // peça escolhida, com os pontos dos lances possíveis (o cavalo de f3)
                    typeof(JanelaDoXadrez).GetMethod("Clicou", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(janela, new object[] { 45 });
                    break;
                case 7: Foto(pasta, "Xadrez_Partida"); break;
                case 8:
                    servidor.Mate();
                    _ = xadrez.Pedir(AcaoDoXadrez.Ver, "exemplo-1");
                    break;
                case 9: Foto(pasta, "Xadrez_Fim"); break;
                case 10:
                    janela.Destruir();
                    janela = null;
                    SceneManager.LoadScene("Cidade");
                    break;
                case 11:
                    Levar(new Vector3(RegrasDaTavernaDaCidade.SaidaNaCidadeX, 1.1f, RegrasDaTavernaDaCidade.SaidaNaCidadeZ));
                    break;
                case 12: Foto(pasta, "Cidade_PortaDaTaverna"); break;
                default:
                    EditorApplication.update -= Avancar;
                    SessionState.EraseString(Chave);
                    EditorApplication.isPlaying = false;
                    Debug.Log($"Capturas em {pasta}");
                    if (valor.EndsWith("|fechar")) EditorApplication.delayCall += () => EditorApplication.Exit(0);
                    break;
            }
        }

        // Responde como o servidor, com uma mesa montada à mão
        class ServidorDeExemplo : IServicoDoXadrez, IContaOnline
        {
            MesaDeXadrez mesa = new MesaDeXadrez();

            public XadrezDoJogador Montar()
            {
                var repo = new RepositorioDeProgressoEmMemoria();
                var p = repo.Carregar();
                p.ReceberEssencia(120);
                repo.Salvar(p);
                return new XadrezDoJogador(repo, this, this, new RelogioDoSistema());
            }

            public void Partida()
            {
                long agora = (long)(System.DateTime.UtcNow - new System.DateTime(1970, 1, 1)).TotalMilliseconds;
                mesa = new MesaDeXadrez { Brancas = "eu", Pretas = "outro", NomeDasBrancas = "Aventureira", NomeDasPretas = "Marujo Tonho", Aposta = 40, InicioMs = agora - 200000 };
                string[] lances = { "e2e4", "e7e5", "g1f3", "b8c6", "f1c4", "g8f6", "d2d3", "f8c5", "c2c3", "d7d6" };
                for (int i = 0; i < lances.Length; i++) { mesa.Lances.Add(lances[i]); mesa.Tempos.Add(agora - 180000 + i * 15000); }
            }

            public void Mate()
            {
                long agora = (long)(System.DateTime.UtcNow - new System.DateTime(1970, 1, 1)).TotalMilliseconds;
                mesa = new MesaDeXadrez { Brancas = "eu", Pretas = "outro", NomeDasBrancas = "Aventureira", NomeDasPretas = "Marujo Tonho", Aposta = 40, InicioMs = agora - 90000 };
                foreach (var l in new[] { "e2e4", "e7e5", "f1c4", "b8c6", "d1h5", "g8f6", "h5f7" }) { mesa.Lances.Add(l); mesa.Tempos.Add(agora - 60000); }
                mesa.Fim = FimDoXadrez.XequeMate;
                mesa.Vencedor = "eu";
                mesa.FimMs = agora;
            }

            public Task<VistaDoXadrez> Pedir(PedidoDoXadrez pedido) =>
                Task.FromResult(new VistaDoXadrez { Mesa = mesa, AgoraMs = (long)(System.DateTime.UtcNow - new System.DateTime(1970, 1, 1)).TotalMilliseconds });

            public bool Disponivel => true;
            public bool Conectada => true;
            public string JogadorId => "eu";
            public string Apelido => "Aventureira";
            public bool Vinculada => false;
            public Task Entrar() => Task.CompletedTask;
            public Task Vincular(string usuario, string senha) => Task.CompletedTask;
            public Task EntrarComConta(string usuario, string senha) => Task.CompletedTask;
            public Task TrocarApelido(string apelido) => Task.CompletedTask;
            public Task Apagar() => Task.CompletedTask;
        }
    }
}
