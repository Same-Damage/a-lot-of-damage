using System.Collections.Generic;
using System.Text;
using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using VContainer;

namespace ALotOfDamage.UI
{
    // Followers e gacha: à esquerda os 40 followers (os que ainda não tem aparecem apagados), à direita o selecionado,
    // os botões de invocar com as taxas públicas e o pity, e o resultado da última invocação
    public class JanelaDosFollowers : JanelaDoJogo
    {
        // Grade de retratos com rolagem
        const int Colunas = 5;
        const float LadoDaCasa = 150, Espaco = 10, TopoDaGrade = -84, AlturaDaGrade = 760;

        protected override string Titulo => "Followers";
        protected override Key Tecla => Key.G;
        protected override CategoriaDoMenu Categoria => CategoriaDoMenu.Companheiros;
        protected override int Ordem => 3;
        protected override IconeDoHud Icone => IconeDoHud.Followers;
        protected override SistemaDoJogo? Sistema => SistemaDoJogo.Followers;
        protected override int Linhas => 0;
        protected override float AlturaDaLinha => 0;
        protected override Vector2 Tamanho => new Vector2(1520, 880);
        protected override void MontarLinha(int i, RectTransform linha) { }
        protected override void AtualizarLinha(int i) { }

        static readonly string[] NomesDosEfeitos = { "Dano extra", "Ponto fraco", "Ouro", "AFK", "Crítico", "Drop" };

        ListarFollowers listar;
        Invocar invocar;
        EscolherFollower escolher;

        Image[] molduras, retratos;
        Text[] nomesDasCasas, estrelas;
        IRetratosDoDuelo pintor;
        Text detalhes, cristais, taxas, resultado;
        Button escolherBotao, um, dez;
        string selecionado;

        [Inject]
        public void Construir(ListarFollowers listar, Invocar invocar, EscolherFollower escolher)
        {
            this.listar = listar;
            this.invocar = invocar;
            this.escolher = escolher;
        }

        // Retratos dos followers: o mesmo pintor dos sprites de batalha, que fica ao lado da janela da arena (Combat)
        IRetratosDoDuelo Pintor
        {
            get
            {
                if (pintor == null)
                {
                    var arena = FindAnyObjectByType<JanelaDaArena>();
                    if (arena) pintor = arena.GetComponent<IRetratosDoDuelo>();
                }
                return pintor;
            }
        }

        static Color CorDa(Raridade r)
        {
            ColorUtility.TryParseHtmlString(RegrasDosItens.CorDaRaridade(r), out var c);
            return c;
        }

        protected override void MontarConteudo(RectTransform painel)
        {
            int n = catalogo.Followers.Count;
            molduras = new Image[n];
            retratos = new Image[n];
            nomesDasCasas = new Text[n];
            estrelas = new Text[n];
            float larguraDaGrade = Colunas * (LadoDaCasa + Espaco);
            var conteudo = Rolagem(painel, new Vector2(30, TopoDaGrade), new Vector2(larguraDaGrade + 14, AlturaDaGrade),
                Mathf.CeilToInt(n / (float)Colunas) * (LadoDaCasa + Espaco));
            for (int i = 0; i < n; i++)
            {
                string id = catalogo.Followers[i].Id;
                var casa = KitDeInterface.Painel("Follower", conteudo, Color.white, false);
                KitDeInterface.Ancorar((RectTransform)casa.transform, new Vector2(0, 1),
                    new Vector2((i % Colunas) * (LadoDaCasa + Espaco), -(i / Colunas) * (LadoDaCasa + Espaco)), new Vector2(LadoDaCasa, LadoDaCasa));
                var botao = casa.gameObject.AddComponent<Button>();
                botao.transition = Selectable.Transition.None;
                botao.onClick.AddListener(() => { selecionado = id; AtualizarConteudo(); });
                MicrointeracaoDoBotao.Em(botao);
                molduras[i] = casa;

                var retrato = KitDeInterface.Novo("Retrato", casa.transform).gameObject.AddComponent<Image>();
                KitDeInterface.Esticar(retrato.rectTransform);
                retrato.rectTransform.offsetMin = new Vector2(14, 26);
                retrato.rectTransform.offsetMax = new Vector2(-14, -12);
                retrato.preserveAspect = true;
                retrato.raycastTarget = false;
                retratos[i] = retrato;

                var nome = KitDeInterface.Texto("Nome", casa.transform, EstiloDeTexto.Selo, TextAnchor.LowerCenter);
                var rn = (RectTransform)nome.transform;
                KitDeInterface.Esticar(rn);
                rn.offsetMin = new Vector2(8, 8);
                rn.offsetMax = new Vector2(-8, 0);
                nome.horizontalOverflow = HorizontalWrapMode.Wrap;
                nome.resizeTextForBestFit = true;
                nome.resizeTextMinSize = 10;
                nome.resizeTextMaxSize = EstiloDeTexto.Selo.Tamanho;
                nomesDasCasas[i] = nome;

                var est = KitDeInterface.Texto("Estrelas", casa.transform, EstiloDeTexto.Selo.Com(TemaVisual.Ouro), TextAnchor.UpperRight);
                var re = (RectTransform)est.transform;
                KitDeInterface.Esticar(re);
                re.offsetMin = new Vector2(8, 8);
                re.offsetMax = new Vector2(-10, -8);
                estrelas[i] = est;
            }

            float x0 = 30 + larguraDaGrade + 40, largura = 1520 - x0 - 40;
            detalhes = TextoEm(painel, x0, -84, largura, 220, EstiloDeTexto.Corpo);
            escolherBotao = BotaoEm(painel, "Usar este follower", x0, -310, 300, Escolher);

            cristais = TextoEm(painel, x0, -400, largura, 40, EstiloDeTexto.Subtitulo.Com(TemaVisual.Texto));
            cristais.color = TemaVisual.Destaque;
            um = BotaoEm(painel, "Invocar ×1", x0, -450, 230, () => Invocar(1));
            dez = BotaoEm(painel, "Invocar ×10", x0 + 250, -450, 230, () => Invocar(10));
            taxas = TextoEm(painel, x0, -530, largura, 90, EstiloDeTexto.Legenda);
            resultado = TextoEm(painel, x0, -630, largura, 230, EstiloDeTexto.Corpo);
        }

        // Área com rolagem vertical (roda do mouse, arrastar e barra), com o conteúdo cortado na borda
        static RectTransform Rolagem(RectTransform painel, Vector2 posicao, Vector2 tamanho, float alturaDoConteudo)
        {
            var vista = KitDeInterface.Novo("Rolagem", painel);
            KitDeInterface.Ancorar(vista, new Vector2(0, 1), posicao, tamanho);
            vista.gameObject.AddComponent<RectMask2D>();
            var alvo = vista.gameObject.AddComponent<Image>();
            alvo.color = TemaVisual.Invisivel;   // recebe a roda do mouse entre as casas
            var conteudo = KitDeInterface.Novo("Conteúdo", vista);
            KitDeInterface.Ancorar(conteudo, new Vector2(0, 1), Vector2.zero, new Vector2(tamanho.x - 14, alturaDoConteudo));
            var rolagem = vista.gameObject.AddComponent<ScrollRect>();
            rolagem.content = conteudo;
            rolagem.horizontal = false;
            rolagem.movementType = ScrollRect.MovementType.Clamped;
            rolagem.scrollSensitivity = 40;

            var barra = KitDeInterface.Painel("Barra", vista, Color.white, false);
            barra.sprite = TemaVisual.FundoDaBarra;
            barra.type = Image.Type.Sliced;
            barra.rectTransform.anchorMin = new Vector2(1, 0);
            barra.rectTransform.anchorMax = Vector2.one;
            barra.rectTransform.pivot = new Vector2(1, 0.5f);
            barra.rectTransform.sizeDelta = new Vector2(10, 0);
            var puxador = KitDeInterface.Painel("Puxador", barra.transform, TemaVisual.OuroEscuro, false);
            KitDeInterface.Esticar(puxador.rectTransform);
            var scroll = barra.gameObject.AddComponent<Scrollbar>();
            scroll.direction = Scrollbar.Direction.BottomToTop;
            scroll.handleRect = puxador.rectTransform;
            scroll.targetGraphic = puxador;
            rolagem.verticalScrollbar = scroll;
            rolagem.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
            return conteudo;
        }

        static Text TextoEm(RectTransform painel, float x, float y, float largura, float altura, EstiloDeTexto estilo)
        {
            var t = KitDeInterface.Texto("Texto", painel, estilo, TextAnchor.UpperLeft);
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            KitDeInterface.Ancorar((RectTransform)t.transform, new Vector2(0, 1), new Vector2(x, y), new Vector2(largura, altura));
            return t;
        }

        static Button BotaoEm(RectTransform painel, string rotulo, float x, float y, float largura, System.Action aoClicar)
        {
            var b = KitDeInterface.Botao(rotulo, painel, rotulo, aoClicar);
            KitDeInterface.Ancorar((RectTransform)b.transform, new Vector2(0, 1), new Vector2(x, y), new Vector2(largura, 60));
            return b;
        }

        void Escolher()
        {
            if (selecionado != null && escolher.Executar(selecionado)) faixa.Mostrar($"{catalogo.Follower(selecionado).Nome} luta com você!", 1.5f);
            AtualizarConteudo();
        }

        void Invocar(int quantidade)
        {
            var r = invocar.Executar(quantidade);
            if (r.Count == 0) return;
            var sb = new StringBuilder("Invocados:\n");
            var melhor = r[0];
            foreach (var x in r)
            {
                sb.Append(TemaVisual.Colorir(x.Nome, CorDa(x.Raridade)));
                sb.Append(x.Novo ? " NOVO!" : x.CristaisDevolvidos > 0 ? $" (+{x.CristaisDevolvidos} cristais, +{x.EssenciaRecebida} essência)" : $" ★{x.Estrelas}");
                sb.Append("   ");
                if (x.Raridade > melhor.Raridade) melhor = x;
            }
            resultado.text = sb.ToString();
            selecionado = melhor.FollowerId;
            if (melhor.Raridade >= Raridade.Epico) faixa.Mostrar($"{RegrasDosItens.Nome(melhor.Raridade).ToUpperInvariant()}! {melhor.Nome}", 3f);
            AtualizarConteudo();
        }

        protected override void AtualizarConteudo()
        {
            var lista = listar.Executar();
            var p = Progresso;
            SituacaoDoFollower atual = default;
            for (int i = 0; i < lista.Count && i < molduras.Length; i++)
            {
                var s = lista[i];
                var cor = CorDa(s.Definicao.Raridade);
                bool tem = s.Estrelas > 0;
                bool escolhido = s.Definicao.Id == selecionado || (selecionado == null && s.Ativo);
                molduras[i].sprite = TemaVisual.MolduraDaCasa(tem ? s.Definicao.Raridade : (Raridade?)null, false);
                molduras[i].color = escolhido ? TemaVisual.Realcar : Color.white;
                if (!retratos[i].sprite && Pintor != null) retratos[i].sprite = Pintor.QuadroDoFollower(s.Definicao, PoseDoSprite.Parado, 0);
                // quem ainda não tem aparece só como silhueta
                retratos[i].color = tem ? Color.white : TemaVisual.Cor(PaletaDoJogo.Sombra);
                nomesDasCasas[i].text = (s.Ativo ? "► " : "") + (tem ? s.Definicao.Nome : "?");
                nomesDasCasas[i].color = tem ? TemaVisual.Texto : TemaVisual.TextoApagado;
                estrelas[i].text = tem ? new string('★', s.Estrelas) : "";
                if (s.Definicao.Id == selecionado || (selecionado == null && s.Ativo)) atual = s;
            }

            if (atual.Definicao != null)
            {
                var d = atual.Definicao;
                string efeito = d.Efeito == EfeitoDoFollower.Critico
                    ? $"+{atual.Efeito * 100:0.#}% de chance crítica"
                    : d.Efeito == EfeitoDoFollower.DanoExtra ? "ataque mais forte" : $"+{atual.Efeito * 100:0}%";
                detalhes.text = $"<color=#{ColorUtility.ToHtmlStringRGB(CorDa(d.Raridade))}><b>{d.Nome}</b>  {RegrasDosItens.Nome(d.Raridade)}</color>" +
                                $"  {(atual.Estrelas > 0 ? new string('★', atual.Estrelas) : "(ainda não tem)")}\n" +
                                $"{d.Descricao}\n{NomesDosEfeitos[(int)d.Efeito]}: {efeito}\n" +
                                $"Ataca a cada {d.IntervaloDeAtaque:0.#} s com {atual.FracaoDoAutoAtaque * 100:0}% do seu auto-ataque" +
                                (atual.Ativo ? $"\n<color={TemaVisual.HexPositivo}>Lutando com você</color>" : "");
                escolherBotao.interactable = atual.Estrelas > 0 && !atual.Ativo;
            }

            var g = catalogo.Gacha;
            cristais.text = $"Cristais: {FormatadorDeNumeros.Formatar(p.Cristais)}";
            um.interactable = p.Cristais >= global::ALotOfDamage.Core.Invocar.Custo(g, 1);
            dez.interactable = p.Cristais >= global::ALotOfDamage.Core.Invocar.Custo(g, 10);
            taxas.text = $"×1: {g.CustoPorInvocacao} · ×10: {g.CustoDeDez} cristais\n" +
                         $"Taxas: Comum {g.Taxas[0]}% · Incomum {g.Taxas[1]}% · Raro {g.Taxas[2]}% · Épico {g.Taxas[3]}% · Lendário {g.Taxas[4]}%\n" +
                         $"Épico garantido em {g.PityEpico - p.InvocacoesSemEpico} · Lendário garantido em {g.PityLendario - p.InvocacoesSemLendario}";
        }
    }
}
