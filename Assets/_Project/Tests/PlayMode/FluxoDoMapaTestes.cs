using System.Collections;
using ALotOfDamage.Combat;
using ALotOfDamage.Core;
using ALotOfDamage.Infrastructure;
using ALotOfDamage.UI;
using ALotOfDamage.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using VContainer;

namespace ALotOfDamage.Testes
{
    // Fluxos que precisam das cenas: composiÃ§Ã£o (VContainer) e ida e volta da batalha
    public class FluxoDoMapaTestes
    {
        static IEnumerator Carregar(string cena)
        {
            // O EscopoDoJogo sobrevive entre os testes: um encontro deixado aberto por outro teste Ã© fechado aqui
            var fluxo = EscopoDoJogo.Instancia ? EscopoDoJogo.Instancia.Container.Resolve<FluxoDeEncontro>() : null;
            if (fluxo != null && fluxo.Ativo) fluxo.Encerrar(false);
            yield return null;
            SceneManager.LoadScene(cena);
            yield return null;
            yield return null;
        }

        // Os sistemas abrem por estÃ¡gio (histÃ³ria): leva o maior estÃ¡gio alcanÃ§ado atÃ© depois de todas as liberaÃ§Ãµes
        static IEnumerator LiberarTodosOsSistemas()
        {
            var p = EscopoDoJogo.Instancia.Container.Resolve<IRepositorioDeProgresso>().Carregar();
            var parametros = new ParametrosDaCampanha { VitoriasParaAvancar = 1, ChefeACada = 0 };
            while (p.EstagioMaximo < 60) p.AvancarCampanha(parametros, false);
            // as janelas conferem a liberaÃ§Ã£o uma vez por segundo
            yield return new WaitForSecondsRealtime(1.2f);
        }

        // A luta começa depois da transição de entrada (impacto, clarão e cortina)
        static IEnumerator EsperarABatalha(FluxoDeEncontro fluxo)
        {
            float limite = Time.realtimeSinceStartup + 3f;
            while (!fluxo.Ativo && Time.realtimeSinceStartup < limite) yield return null;
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator Atacar_monstro_passa_pela_transicao_e_ela_some_na_arena()
        {
            yield return Carregar(FluxoDeEncontro.CenaDoMapa);
            var fluxo = EscopoDoJogo.Instancia.Container.Resolve<FluxoDeEncontro>();
            var monstro = System.Array.Find(Object.FindObjectsByType<InimigoDoMapa>(FindObjectsSortMode.None), m => m.Tipo == "slime");

            monstro.Enfrentar(Vantagem.Normal);
            yield return null;
            Assert.IsTrue(TransicaoDeBatalha.Tocando);
            Assert.IsFalse(fluxo.Ativo, "a cena trocou antes de a cortina cobrir a tela");

            float limite = Time.realtimeSinceStartup + 6f;
            while (TransicaoDeBatalha.Tocando && Time.realtimeSinceStartup < limite) yield return null;
            Assert.IsFalse(TransicaoDeBatalha.Tocando, "a transição não terminou");
            Assert.AreEqual(FluxoDeEncontro.CenaDaBatalha, SceneManager.GetActiveScene().name);
            Assert.AreEqual(1f, Time.timeScale, "a pausa do impacto ficou presa");
            fluxo.Encerrar(false);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Mapa_abre_com_o_escopo_do_jogo_montado()
        {
            yield return Carregar(FluxoDeEncontro.CenaDoMapa);

            Assert.IsNotNull(EscopoDoJogo.Instancia);
            Assert.IsNotNull(EscopoDoJogo.Instancia.Container.Resolve<IRepositorioDeProgresso>());
            Assert.IsNotNull(Object.FindAnyObjectByType<AtaqueNoMapa>());
        }

        // RegressÃ£o: um caso de uso sem registro no EscopoDoJogo quebrava o HUD do mapa
        [UnityTest]
        public IEnumerator Todos_os_casos_de_uso_estao_registrados()
        {
            yield return Carregar(FluxoDeEncontro.CenaDoMapa);
            var container = EscopoDoJogo.Instancia.Container;
            foreach (var tipo in typeof(CasoDeUso).Assembly.GetTypes())
            {
                bool ehCasoDeUso = typeof(CasoDeUso).IsAssignableFrom(tipo) || tipo == typeof(CalcularPoder);
                if (!ehCasoDeUso || tipo.IsAbstract) continue;
                Assert.IsNotNull(container.Resolve(tipo), tipo.Name);
            }
        }

        [UnityTest]
        public IEnumerator Sem_online_configurado_as_janelas_abrem_e_o_jogo_segue()
        {
            yield return Carregar(FluxoDeEncontro.CenaDoMapa);
            Assert.AreEqual(SituacaoDaNuvem.Desligada, EscopoDoJogo.Instancia.Container.Resolve<SincronizarProgresso>().Situacao);
            Assert.IsFalse(SincroniaDaNuvem.Bloqueando);
            foreach (var janela in new JanelaDoJogo[] { Object.FindAnyObjectByType<JanelaDaConta>(), Object.FindAnyObjectByType<JanelaDaGuilda>(), Object.FindAnyObjectByType<JanelaDoRanking>() })
            {
                janela.Alternar();
                yield return null;
                Assert.IsTrue(janela.Aberta);
                janela.Alternar();
            }
        }

        [UnityTest]
        public IEnumerator Luta_da_guilda_nao_da_vitoria_e_volta_ao_mapa_mesmo_sem_rede()
        {
            yield return Carregar(FluxoDeEncontro.CenaDoMapa);
            var container = EscopoDoJogo.Instancia.Container;
            var fluxo = container.Resolve<FluxoDeEncontro>();
            int vitorias = container.Resolve<IRepositorioDeProgresso>().Carregar().Vitorias;

            fluxo.LutarPelaGuilda(new DesafioDaGuilda { LutaId = "teste", Fase = 1, VidaDaFase = 1 });
            yield return null;
            yield return null;
            var combate = Object.FindAnyObjectByType<CombateClicker>();
            Assert.IsNotNull(combate);
            combate.SendMessage("Fugir");   // encerra a luta: sem rede, o envio falha e o jogo volta
            yield return new WaitForSecondsRealtime(7f);
            Assert.AreEqual(FluxoDeEncontro.CenaDoMapa, SceneManager.GetActiveScene().name);
            Assert.IsNull(fluxo.Guilda);
            Assert.AreEqual(vitorias, container.Resolve<IRepositorioDeProgresso>().Carregar().Vitorias);
        }

        [UnityTest]
        public IEnumerator Follower_acompanha_o_jogador_no_mapa()
        {
            yield return Carregar(FluxoDeEncontro.CenaDoMapa);
            var follower = Object.FindAnyObjectByType<SeguidorNoMapa>();
            Assert.IsNotNull(follower);

            // Alvo de teste longe do ponto inicial (o jogador tem CharacterController e nÃ£o pode ser teletransportado assim)
            follower.alvo = new GameObject("alvo de teste").transform;
            follower.alvo.position = follower.transform.position + new Vector3(10, 0, 0);
            float limite = Time.realtimeSinceStartup + 3f;
            while (Time.realtimeSinceStartup < limite) yield return null;

            Vector3 d = follower.transform.position - follower.alvo.position;
            d.y = 0;
            Assert.Less(d.magnitude, follower.distancia + 0.5f);
        }

        [UnityTest]
        public IEnumerator Atacar_monstro_leva_para_a_batalha_e_a_vitoria_volta_ao_mapa()
        {
            yield return Carregar(FluxoDeEncontro.CenaDoMapa);
            var fluxo = EscopoDoJogo.Instancia.Container.Resolve<FluxoDeEncontro>();
            var repositorio = EscopoDoJogo.Instancia.Container.Resolve<IRepositorioDeProgresso>();
            double ouroAntes = repositorio.Carregar().Ouro;

            var monstro = System.Array.Find(Object.FindObjectsByType<InimigoDoMapa>(FindObjectsSortMode.None), m => m.Tipo == "slime");
            monstro.Enfrentar(Vantagem.Preventivo);
            yield return EsperarABatalha(fluxo);

            Assert.AreEqual(FluxoDeEncontro.CenaDaBatalha, SceneManager.GetActiveScene().name);
            Assert.IsTrue(fluxo.Ativo);
            Assert.IsNotNull(Object.FindAnyObjectByType<CombateClicker>());

            // Slime tem pouca vida: o golpe preventivo e o auto-ataque vencem sozinhos
            float limite = Time.realtimeSinceStartup + 30f;
            while (fluxo.Ativo && Time.realtimeSinceStartup < limite) yield return null;
            yield return null;

            Assert.IsFalse(fluxo.Ativo, "a batalha nÃ£o terminou sozinha em 30 s");
            Assert.AreEqual(FluxoDeEncontro.CenaDoMapa, SceneManager.GetActiveScene().name);
            Assert.Greater(repositorio.Carregar().Ouro, ouroAntes);
        }

        // RegressÃ£o: a cÃ¢mera voltava da batalha no giro padrÃ£o e comeÃ§ava longe do jogador
        [UnityTest]
        public IEnumerator Giro_da_camera_e_posicao_do_jogador_voltam_iguais_depois_da_batalha()
        {
            yield return Carregar(FluxoDeEncontro.CenaDoMapa);
            var fluxo = EscopoDoJogo.Instancia.Container.Resolve<FluxoDeEncontro>();
            var iso = Object.FindAnyObjectByType<CameraIsometrica>();
            iso.Girar(1);
            iso.Girar(1);
            float giro = EscopoDoJogo.Instancia.Container.Resolve<CameraDoJogador>().Giro;
            yield return new WaitForSecondsRealtime(0.6f);

            var jogador = GameObject.FindWithTag("Player");
            var monstro = System.Array.Find(Object.FindObjectsByType<InimigoDoMapa>(FindObjectsSortMode.None), m => m.Tipo == "slime");
            var antes = jogador.transform.position;
            monstro.Enfrentar(Vantagem.Preventivo);
            yield return EsperarABatalha(fluxo);
            float limite = Time.realtimeSinceStartup + 30f;
            while (fluxo.Ativo && Time.realtimeSinceStartup < limite) yield return null;
            Assert.IsFalse(fluxo.Ativo, "a batalha nÃ£o terminou sozinha em 30 s");
            yield return null;
            yield return null;

            Assert.AreEqual(FluxoDeEncontro.CenaDoMapa, SceneManager.GetActiveScene().name);
            iso = Object.FindAnyObjectByType<CameraIsometrica>();
            Assert.AreEqual(giro, iso.rotacao, 0.01f, "a cÃ¢mera voltou em outro giro");
            Assert.AreEqual(giro, Camera.main.transform.eulerAngles.y, 0.5f);
            jogador = GameObject.FindWithTag("Player");
            var depois = jogador.transform.position;
            Assert.Less(Vector2.Distance(new Vector2(antes.x, antes.z), new Vector2(depois.x, depois.z)), 0.5f, "o jogador nÃ£o voltou ao ponto da batalha");
            // a cÃ¢mera jÃ¡ comeÃ§a enquadrando o jogador (o centro da tela fica perto dele)
            var cam = Camera.main.transform;
            var centro = cam.position + cam.forward * iso.distancia;
            Assert.Less(Vector2.Distance(new Vector2(centro.x, centro.z), new Vector2(depois.x, depois.z)), 5f, "a cÃ¢mera comeÃ§ou longe do jogador");
        }

        // RegressÃ£o: AtualizarConteudo chamava a si mesmo nas janelas de linhas (Upgrades, Forja, BestiÃ¡rio),
        // estourando a pilha a cada atualizaÃ§Ã£o: FPS caÃ­a e a janela abria vazia
        [UnityTest]
        public IEnumerator Todas_as_janelas_do_mapa_abrem_sem_erro()
        {
            yield return Carregar(FluxoDeEncontro.CenaDoMapa);
            yield return LiberarTodosOsSistemas();
            var janelas = Object.FindObjectsByType<JanelaDoJogo>();
            Assert.Greater(janelas.Length, 1);
            foreach (var janela in janelas)
            {
                janela.Alternar();
                for (int i = 0; i < 5; i++) yield return null;
                Assert.IsTrue(janela.Aberta, janela.GetType().Name);
                janela.Alternar();
                yield return null;
            }
            LogAssert.NoUnexpectedReceived();
        }

        // O HUD fica limpo: sÃ³ os botÃµes HerÃ³i e Mundo Ã  vista, os sistemas dentro do menu
        [UnityTest]
        public IEnumerator Menu_fechado_mostra_so_heroi_e_mundo()
        {
            yield return Carregar(FluxoDeEncontro.CenaDoMapa);
            yield return LiberarTodosOsSistemas();
            var menu = Object.FindAnyObjectByType<MenuDoMapa>();
            Assert.AreEqual(2, menu.GetComponentsInChildren<UnityEngine.UI.Button>().Length);
            Assert.AreEqual(Object.FindObjectsByType<JanelaDoJogo>().Length + 1, menu.Sistemas);   // mais o portÃ£o da cidade

            menu.Abrir(CategoriaDoMenu.Mundo);
            yield return null;
            Assert.IsTrue(menu.Aberto);
            Assert.IsTrue(JanelaDoJogo.MenuAberto);
            Assert.AreEqual(CategoriaDoMenu.Mundo, menu.Categoria);

            menu.Alternar(CategoriaDoMenu.Mundo);
            yield return null;
            Assert.IsFalse(menu.Aberto);
            Assert.IsFalse(JanelaDoJogo.MenuAberto);
        }

        [UnityTest]
        public IEnumerator Follower_ativo_aparece_com_o_modelo_dele()
        {
            yield return Carregar(FluxoDeEncontro.CenaDoMapa);
            for (int i = 0; i < 5; i++) yield return null;
            var follower = Object.FindAnyObjectByType<FollowerDaCena>();
            Assert.IsNotNull(follower);
            Assert.AreEqual(Progresso.FollowerPadrao, follower.modelo.IdMontado);
            Assert.Greater(follower.modelo.GetComponentsInChildren<MeshRenderer>().Length, 0);
        }

        [UnityTest]
        public IEnumerator Golpear_ponto_de_coleta_ate_esgotar_da_material()
        {
            yield return Carregar(FluxoDeEncontro.CenaDoMapa);
            yield return null;
            var ponto = Object.FindAnyObjectByType<PontoDeColeta>();
            Assert.IsNotNull(ponto);
            Assert.IsTrue(ponto.Disponivel);
            var catalogo = EscopoDoJogo.Instancia.Container.Resolve<ICatalogo>();
            var recurso = catalogo.Recurso(ponto.recursoId);
            var progresso = EscopoDoJogo.Instancia.Container.Resolve<IRepositorioDeProgresso>().Carregar();
            int antes = progresso.Material(recurso.MaterialId);

            for (int i = 0; i < recurso.Golpes; i++) ponto.Golpear();
            Assert.Greater(progresso.Material(recurso.MaterialId), antes);
            Assert.IsFalse(ponto.Disponivel, "esgotado atÃ© rebrotar");
        }
        // RegressÃ£o: a posiÃ§Ã£o de volta da batalha, tirada no mundo em blocos, deixava o jogador fora da ilha
        // (caindo no vazio) quando a campanha passava para outra regiÃ£o, e vice-versa
        [UnityTest]
        public IEnumerator Voltar_da_batalha_em_outra_regiao_deixa_o_jogador_no_chao()
        {
            yield return Carregar(FluxoDeEncontro.CenaDoMapa);
            var container = EscopoDoJogo.Instancia.Container;
            var viajar = container.Resolve<ViajarParaRegiao>();
            var fluxo = container.Resolve<FluxoDeEncontro>();

            foreach (var (de, para) in new[] { (0, 1), (1, 0) })
            {
                viajar.Executar(de);
                yield return Carregar(FluxoDeEncontro.CenaDoMapa);
                for (int i = 0; i < 5; i++) yield return null;
                // longe do centro: dentro de um bloco, mas fora da ilha
                Object.FindAnyObjectByType<MovimentoDoJogador>().Teletransportar(new Vector3(0, 1.1f, -110));
                fluxo.Iniciar("teste", "slime", false, Vantagem.Normal, GameObject.FindWithTag("Player").transform.position);
                yield return null;
                yield return null;
                viajar.Executar(para);
                fluxo.Encerrar(false);
                yield return null;
                yield return new WaitForSeconds(1.5f);

                var jogador = GameObject.FindWithTag("Player").transform.position;
                Assert.IsTrue(Physics.Raycast(jogador + Vector3.up, Vector3.down, 5f), $"regiÃ£o {de} â†’ {para}: sem chÃ£o embaixo em {jogador}");
            }
            viajar.Executar(0);
        }

        // Regressão: no mundo em blocos o cenário só monta o ambiente e o desfoque não seguia o zoom,
        // deixando a tela inteira borrada
        [UnityTest]
        public IEnumerator No_mundo_em_blocos_o_desfoque_acompanha_o_zoom()
        {
            yield return Carregar(FluxoDeEncontro.CenaDoMapa);
            EscopoDoJogo.Instancia.Container.Resolve<ViajarParaRegiao>().Executar(0);
            yield return Carregar(FluxoDeEncontro.CenaDoMapa);
            for (int i = 0; i < 3; i++) yield return null;

            var camera = Object.FindAnyObjectByType<CameraIsometrica>();
            var cenario = Object.FindAnyObjectByType<CenarioDaRegiao>();
            float antes = camera.distancia;
            camera.distancia = 80;
            yield return null;
            yield return null;

            Assert.AreEqual(80, cenario.FocoDoDesfoque, 0.5f);
            camera.distancia = antes;
        }
    }
}
