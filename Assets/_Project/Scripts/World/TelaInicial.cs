using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ALotOfDamage.Core;
using ALotOfDamage.Infrastructure;
using ALotOfDamage.UI;
using ALotOfDamage.Visual;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VContainer;

namespace ALotOfDamage.World
{
    // Tela inicial: entrar ou criar a conta (usuário e senha), escolher um dos até 6 personagens e criar personagem
    // (nome, classe e visual, com prévia girando). Sem online configurado, só no editor e em build de teste dá para
    // seguir offline
    public class TelaInicial : MonoBehaviour
    {
        public PersonagemEmSprite previa;
        public Camera cameraDaPrevia;

        IContaOnline conta;
        SincronizarProgresso sincronia;
        ListarPersonagens listar;
        CriarPersonagem criar;
        ExcluirPersonagem excluir;
        EscolherPersonagem escolher;
        AberturaDoJogo abertura;
        ICatalogo catalogo;

        RectTransform canvas, telaDeEntrada, telaDePersonagens, telaDeCriacao;
        InputField usuario, senha, nome;
        Text aviso, avisoDaCriacao, descricaoDaClasse;
        Button offline;
        readonly Text[] linhas = new Text[RegrasDaConta.MaximoDePersonagens];
        readonly Button[] jogar = new Button[RegrasDaConta.MaximoDePersonagens], apagar = new Button[RegrasDaConta.MaximoDePersonagens];
        Button novo;
        List<ResumoDoPersonagem> personagens = new List<ResumoDoPersonagem>();
        string confirmandoExclusao;
        bool ocupado;

        // escolha da criação
        string classe = "guerreiro";
        readonly AparenciaEscolhida escolha = new AparenciaEscolhida { Cabelo = 2 };
        readonly Dictionary<string, Image> botoesDeClasse = new Dictionary<string, Image>();
        readonly List<(Image img, Func<bool> marcado)> marcaveis = new List<(Image, Func<bool>)>();
        float proximoGiro;
        int giro;
        RenderTexture texturaDaPrevia;

        [Inject]
        public void Construir(IContaOnline conta, SincronizarProgresso sincronia, ListarPersonagens listar, CriarPersonagem criar,
            ExcluirPersonagem excluir, EscolherPersonagem escolher, AberturaDoJogo abertura, ICatalogo catalogo)
        {
            this.conta = conta;
            this.sincronia = sincronia;
            this.listar = listar;
            this.criar = criar;
            this.excluir = excluir;
            this.escolher = escolher;
            this.abertura = abertura;
            this.catalogo = catalogo;
        }

        void Start()
        {
            canvas = KitDeInterface.Canvas();
            var titulo = KitDeInterface.Texto("Título", canvas, EstiloDeTexto.TituloDeTela, TextAnchor.MiddleCenter);
            KitDeInterface.Ancorar((RectTransform)titulo.transform, new Vector2(0.5f, 1), new Vector2(0, -90), new Vector2(1200, 110));
            titulo.text = "A Lot of Damage";
            MontarEntrada();
            MontarPersonagens();
            MontarCriacao();
            Mostrar(telaDeEntrada);
            _ = Abrir();
        }

        // ---------- conta ----------

        void MontarEntrada()
        {
            telaDeEntrada = Tela("Entrar", new Vector2(620, 520));
            Rotulo(telaDeEntrada, "Entre na sua conta ou crie uma", new Vector2(0, -40), EstiloDeTexto.Numero);
            usuario = KitDeInterface.Campo("Usuário", telaDeEntrada, "usuário", false, 20);
            KitDeInterface.Ancorar((RectTransform)usuario.transform, new Vector2(0.5f, 1), new Vector2(0, -110), new Vector2(460, 56));
            senha = KitDeInterface.Campo("Senha", telaDeEntrada, "senha", true, 30);
            KitDeInterface.Ancorar((RectTransform)senha.transform, new Vector2(0.5f, 1), new Vector2(0, -180), new Vector2(460, 56));
            Botao(telaDeEntrada, "Entrar", new Vector2(-120, -260), new Vector2(220, 58), () => _ = Entrar());
            Botao(telaDeEntrada, "Criar conta", new Vector2(120, -260), new Vector2(220, 58), () => _ = CriarConta());
            Botao(telaDeEntrada, "Ver a abertura", new Vector2(0, -330), new Vector2(260, 50), VerIntro);
            offline = Botao(telaDeEntrada, "Jogar offline (teste)", new Vector2(0, -395), new Vector2(320, 50), MostrarPersonagens);
            offline.gameObject.SetActive(false);
            aviso = Rotulo(telaDeEntrada, "", new Vector2(0, -460), EstiloDeTexto.Corpo);
            aviso.color = TemaVisual.Ouro;
            ((RectTransform)aviso.transform).sizeDelta = new Vector2(580, 40);
        }

        async Task Abrir()
        {
            if (!conta.Disponivel)
            {
                aviso.text = "O online não está configurado nesta versão.";
                offline.gameObject.SetActive(Application.isEditor || Debug.isDebugBuild);
                return;
            }
            await Tentar("Conectando...", async () =>
            {
                if (!conta.Conectada) await conta.Entrar();
                // entrou na conta da última vez: segue direto para os personagens
                if (conta.Vinculada)
                {
                    await sincronia.Abrir();
                    MostrarPersonagens();
                }
                else aviso.text = "";
            });
        }

        Task Entrar() => Tentar("Entrando...", async () =>
        {
            await sincronia.EntrarComConta(usuario.text, senha.text);
            MostrarPersonagens();
        });

        Task CriarConta()
        {
            string problema = RegrasDaConta.ProblemaDoUsuario(usuario.text) ?? RegrasDaConta.ProblemaDaSenha(senha.text);
            if (problema != null) { aviso.text = problema; return Task.CompletedTask; }
            return Tentar("Criando a conta...", async () =>
            {
                if (!conta.Conectada) await conta.Entrar();
                await conta.Vincular(usuario.text, senha.text);
                await sincronia.Abrir();
                MostrarPersonagens();
            });
        }

        async Task Tentar(string mensagem, Func<Task> acao)
        {
            if (ocupado) return;
            ocupado = true;
            aviso.text = mensagem;
            try { await acao(); }
            catch (FalhaOnline e) { if (this) aviso.text = e.Message; }
            finally { ocupado = false; }
        }

        void VerIntro()
        {
            abertura.VerDeNovo();
            SceneManager.LoadScene("Intro");
        }

        // ---------- personagens ----------

        void MontarPersonagens()
        {
            telaDePersonagens = Tela("Personagens", new Vector2(900, 640));
            Rotulo(telaDePersonagens, "Seus personagens", new Vector2(0, -40), EstiloDeTexto.Subtitulo);
            for (int i = 0; i < linhas.Length; i++)
            {
                float y = -100 - i * 72;
                linhas[i] = Rotulo(telaDePersonagens, "", new Vector2(-170, y), EstiloDeTexto.Corpo);
                ((RectTransform)linhas[i].transform).sizeDelta = new Vector2(520, 60);
                linhas[i].alignment = TextAnchor.MiddleLeft;
                int k = i;
                jogar[i] = Botao(telaDePersonagens, "Jogar", new Vector2(190, y), new Vector2(150, 52), () => Jogar(k));
                apagar[i] = Botao(telaDePersonagens, "Excluir", new Vector2(350, y), new Vector2(150, 52), () => Excluir(k));
            }
            novo = Botao(telaDePersonagens, "Novo personagem", new Vector2(0, -560), new Vector2(320, 58), MostrarCriacao);
        }

        void MostrarPersonagens()
        {
            personagens = listar.Executar();
            confirmandoExclusao = null;
            for (int i = 0; i < linhas.Length; i++)
            {
                bool tem = i < personagens.Count;
                linhas[i].text = tem ? $"{personagens[i].Nome}   ·   {personagens[i].Classe}   ·   estágio {personagens[i].Estagio}" : "— vaga livre —";
                linhas[i].color = tem ? TemaVisual.Texto : TemaVisual.OuroEscuro;
                jogar[i].gameObject.SetActive(tem);
                apagar[i].gameObject.SetActive(tem);
                apagar[i].GetComponentInChildren<Text>().text = "Excluir";
            }
            novo.gameObject.SetActive(personagens.Count < RegrasDaConta.MaximoDePersonagens);
            Mostrar(telaDePersonagens);
        }

        void Jogar(int i)
        {
            if (i >= personagens.Count) return;
            escolher.Executar(personagens[i].Id);
            _ = sincronia.EnviarSeMudou();
            SceneManager.LoadScene(FluxoDeEncontro.CenaDoMapa);
        }

        // Excluir pede confirmação: o primeiro toque troca o botão por "Confirmar"
        void Excluir(int i)
        {
            if (i >= personagens.Count) return;
            string id = personagens[i].Id;
            if (confirmandoExclusao != id)
            {
                confirmandoExclusao = id;
                apagar[i].GetComponentInChildren<Text>().text = "Confirmar";
                return;
            }
            excluir.Executar(id);
            _ = sincronia.EnviarSeMudou();
            MostrarPersonagens();
        }

        // ---------- criação ----------

        void MontarCriacao()
        {
            telaDeCriacao = Tela("Novo personagem", new Vector2(1380, 820));
            Rotulo(telaDeCriacao, "Novo personagem", new Vector2(0, -36), EstiloDeTexto.Subtitulo);

            // prévia à esquerda
            texturaDaPrevia = new RenderTexture(384, 512, 16) { filterMode = FilterMode.Point };
            if (cameraDaPrevia) cameraDaPrevia.targetTexture = texturaDaPrevia;
            var imagem = new GameObject("Prévia", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            imagem.transform.SetParent(telaDeCriacao, false);
            imagem.texture = texturaDaPrevia;
            KitDeInterface.Ancorar((RectTransform)imagem.transform, new Vector2(0, 1), new Vector2(190, -400), new Vector2(270, 360));

            nome = KitDeInterface.Campo("Nome", telaDeCriacao, "nome do personagem", false, RegrasDaConta.TamanhoMaximoDoNome);
            KitDeInterface.Ancorar((RectTransform)nome.transform, new Vector2(0, 1), new Vector2(760, -100), new Vector2(560, 54));
            nome.onValueChanged.AddListener(_ => AtualizarPrevia());

            Rotulo(telaDeCriacao, "Classe", new Vector2(-190, -160), EstiloDeTexto.Corpo);
            for (int i = 0; i < RegrasDaConta.ClassesJogaveis.Length; i++)
            {
                string id = RegrasDaConta.ClassesJogaveis[i];
                var b = Botao(telaDeCriacao, catalogo.Classe(id)?.Nome ?? id, new Vector2(-40 + i * 150, -200), new Vector2(140, 48), () => { classe = id; AtualizarPrevia(); });
                botoesDeClasse[id] = b.GetComponent<Image>();
            }
            descricaoDaClasse = Rotulo(telaDeCriacao, "", new Vector2(260, -250), EstiloDeTexto.Legenda);
            ((RectTransform)descricaoDaClasse.transform).sizeDelta = new Vector2(760, 40);

            Rotulo(telaDeCriacao, "Penteado", new Vector2(-190, -300), EstiloDeTexto.Corpo);
            var penteados = new[] { (Penteado.Curto, "Curto"), (Penteado.Longo, "Longo"), (Penteado.Capuz, "Capuz"), (Penteado.Chapeu, "Chapéu") };
            for (int i = 0; i < penteados.Length; i++)
            {
                var (p, rotulo) = penteados[i];
                var b = Botao(telaDeCriacao, rotulo, new Vector2(-40 + i * 150, -340), new Vector2(140, 46), () => { escolha.Penteado = p; AtualizarPrevia(); });
                marcaveis.Add((b.GetComponent<Image>(), () => escolha.Penteado == p));
            }
            Cores("Pele", RegrasDaConta.CoresDePele, -420, i => escolha.Pele = i, () => escolha.Pele);
            Cores("Cabelo", RegrasDaConta.CoresDeCabelo, -500, i => escolha.Cabelo = i, () => escolha.Cabelo);
            Cores("Roupa", RegrasDaConta.CoresDeRoupa, -580, i => escolha.Roupa = i, () => escolha.Roupa);
            Rotulo(telaDeCriacao, "Roupa longa", new Vector2(-190, -650), EstiloDeTexto.Corpo);
            var calca = Botao(telaDeCriacao, "Calça e botas", new Vector2(-10, -650), new Vector2(200, 46), () => { escolha.Tunica = false; AtualizarPrevia(); });
            var tunica = Botao(telaDeCriacao, "Túnica", new Vector2(200, -650), new Vector2(200, 46), () => { escolha.Tunica = true; AtualizarPrevia(); });
            marcaveis.Add((calca.GetComponent<Image>(), () => !escolha.Tunica));
            marcaveis.Add((tunica.GetComponent<Image>(), () => escolha.Tunica));

            avisoDaCriacao = Rotulo(telaDeCriacao, "", new Vector2(260, -710), EstiloDeTexto.Corpo);
            avisoDaCriacao.color = TemaVisual.Ouro;
            ((RectTransform)avisoDaCriacao.transform).sizeDelta = new Vector2(760, 40);
            Botao(telaDeCriacao, "Criar", new Vector2(360, -770), new Vector2(220, 56), CriarOPersonagem);
            Botao(telaDeCriacao, "Voltar", new Vector2(120, -770), new Vector2(200, 56), MostrarPersonagens);
        }

        void Cores(string rotulo, string[] cores, float y, Action<int> escolher, Func<int> atual)
        {
            Rotulo(telaDeCriacao, rotulo, new Vector2(-190, y), EstiloDeTexto.Corpo);
            for (int i = 0; i < cores.Length; i++)
            {
                int k = i;
                var b = Botao(telaDeCriacao, "", new Vector2(-60 + i * 70, y), new Vector2(58, 58), () => { escolher(k); AtualizarPrevia(); });
                // a amostra é um quadrado liso na cor, por cima do botão (a cor no próprio botão tingiria o bronze)
                var amostra = new GameObject("Cor", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                amostra.transform.SetParent(b.transform, false);
                KitDeInterface.Ancorar((RectTransform)amostra.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(42, 42));
                amostra.color = Paletas.Cor(cores[i], Color.white);
                amostra.raycastTarget = false;
                marcaveis.Add((b.GetComponent<Image>(), () => atual() == k));
            }
        }

        void MostrarCriacao()
        {
            nome.text = "";
            avisoDaCriacao.text = "";
            Mostrar(telaDeCriacao);
            AtualizarPrevia();
        }

        void CriarOPersonagem()
        {
            string erro = criar.Executar(nome.text, classe, new AparenciaEscolhida
            {
                Penteado = escolha.Penteado, Pele = escolha.Pele, Cabelo = escolha.Cabelo, Roupa = escolha.Roupa, Tunica = escolha.Tunica,
            });
            if (erro != null) { avisoDaCriacao.text = erro; return; }
            _ = sincronia.EnviarSeMudou();
            MostrarPersonagens();
        }

        void AtualizarPrevia()
        {
            foreach (var kv in botoesDeClasse) kv.Value.color = kv.Key == classe ? TemaVisual.Ouro : Color.white;
            foreach (var (img, marcado) in marcaveis) img.transform.localScale = marcado() ? Vector3.one * 1.15f : Vector3.one;
            var c = catalogo.Classe(classe);
            descricaoDaClasse.text = c == null ? "" : $"Passiva: {c.NomeDaPassiva}   ·   Ultimate: {c.NomeDaUltimate}";
            if (previa) previa.UsarAparencia(RegrasDaConta.Aparencia(nome.text, classe, escolha));
        }

        void Update()
        {
            // a prévia gira entre frente, lado, costas e o outro lado
            if (!previa || !telaDeCriacao.gameObject.activeSelf || Time.unscaledTime < proximoGiro) return;
            proximoGiro = Time.unscaledTime + 1.4f;
            giro = (giro + 1) % 4;
            var rumos = new[] { Vector3.back, Vector3.right, Vector3.forward, Vector3.left };
            previa.OlharPara(rumos[giro]);
        }

        // ---------- montagem ----------

        RectTransform Tela(string nome, Vector2 tamanho)
        {
            var rt = (RectTransform)KitDeInterface.Painel(nome, canvas).transform;
            KitDeInterface.Ancorar(rt, new Vector2(0.5f, 0.5f), new Vector2(0, -40), tamanho);
            return rt;
        }

        void Mostrar(RectTransform tela)
        {
            telaDeEntrada.gameObject.SetActive(tela == telaDeEntrada);
            telaDePersonagens.gameObject.SetActive(tela == telaDePersonagens);
            telaDeCriacao.gameObject.SetActive(tela == telaDeCriacao);
            if (cameraDaPrevia) cameraDaPrevia.enabled = tela == telaDeCriacao;
        }

        static Text Rotulo(RectTransform pai, string texto, Vector2 posicao, EstiloDeTexto estilo)
        {
            var t = KitDeInterface.Texto(texto, pai, estilo.Com(TemaVisual.Texto, true), TextAnchor.MiddleCenter);
            KitDeInterface.Ancorar((RectTransform)t.transform, new Vector2(0.5f, 1), posicao, new Vector2(estilo.Tamanho >= 24 ? 700 : 220, 40));
            t.text = texto;
            return t;
        }

        static Button Botao(RectTransform pai, string rotulo, Vector2 posicao, Vector2 tamanho, Action acao)
        {
            var b = KitDeInterface.Botao(rotulo, pai, rotulo, acao, EstiloDeTexto.Corpo);
            KitDeInterface.Ancorar((RectTransform)b.transform, new Vector2(0.5f, 1), posicao, tamanho);
            return b;
        }

        void OnDestroy()
        {
            if (texturaDaPrevia) texturaDaPrevia.Release();
        }
    }
}
