using System;
using System.Collections.Generic;
using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using VContainer;

namespace ALotOfDamage.UI
{
    // Inventário em tela de equipamento: à esquerda os 8 slots, no centro o cartão do item escolhido com as ações
    // e os itens guardados daquele slot, à direita o herói no pedestal e o resumo de atributos com o Poder.
    public class JanelaDeInventario : JanelaDoJogo
    {
        const float Celula = 76, Espaco = 8;
        const int ColunasGuardados = 6, LinhasGuardados = 2;
        const float XSlots = 30, XCartao = 350, LarguraDoCartao = 520, XHeroi = 900, XResumo = 1250, LarguraDoResumo = 240;

        protected override string Titulo => "Inventário";
        protected override Key Tecla => Key.I;
        protected override CategoriaDoMenu Categoria => CategoriaDoMenu.Equipamento;
        protected override int Ordem => 0;
        protected override IconeDoHud Icone => IconeDoHud.Inventario;
        protected override SistemaDoJogo? Sistema => SistemaDoJogo.Inventario;
        protected override int Linhas => 0;
        protected override float AlturaDaLinha => 0;
        protected override Vector2 Tamanho => new Vector2(1520, 880);
        protected override void MontarLinha(int i, RectTransform linha) { }
        protected override void AtualizarLinha(int i) { }

        static readonly string[] NomesDosSlots = { "Arma", "Elmo", "Peitoral", "Luvas", "Botas", "Cinto", "Anel", "Colar" };
        static readonly string[] NomesDosAtributos = { "DANO DO CLICK", "DANO AUTOMÁTICO", "DANO DO FOLLOWER", "CHANCE CRÍTICA" };
        static readonly Color CorDaSelecao = new Color(0.95f, 0.85f, 0.6f, 0.85f);
        static readonly Color CorDoCartao = new Color(0.07f, 0.06f, 0.08f, 1);
        static readonly Color TextoEscuro = new Color(0.1f, 0.07f, 0.04f);

        static readonly Color[] CoresDasRaridades = CoresDoDominio();

        static Color[] CoresDoDominio()
        {
            var cores = new Color[RegrasDosItens.NomesDasRaridades.Length];
            for (int i = 0; i < cores.Length; i++) ColorUtility.TryParseHtmlString(RegrasDosItens.CorDaRaridade((Raridade)i), out cores[i]);
            return cores;
        }

        CalcularPoder calcularPoder;
        CalcularAtributos calcularAtributos;
        ConsultarItem consultarItem;
        EquiparItem equiparItem;
        DesequiparItem desequiparItem;
        VenderItem venderItem;
        DesmontarItem desmontarItem;
        OrganizarInventario organizarInventario;

        Casa[] slots, guardados;
        Image[] faixasDosSlots, encaixes;
        Text tituloDosEncaixes, textoDaGrade;
        RectTransform grupoEquipamento, grupoGrade;
        Casa[] casasDaGrade;
        Image botaoDaGrade;
        bool modoGrade;   // grade com todos os itens no lugar dos slots e do cartão
        Text[] nomesDosSlots, valoresDosAtributos;
        Barra[] barras;
        Text poder, nomeDoItem, raridadeDoItem, atributosDoItem, ganhosDoItem, descricao, tituloDosGuardados, ocupacao, rotuloDoEquipar;
        Button equipar, vender, desmontar;
        RawImage vitrine;
        Texture texturaDaVitrine;
        readonly List<int> idsDoSlot = new List<int>();
        SlotDeItem slotAtual = SlotDeItem.Arma;
        int selecionado;   // id do item selecionado (0 = nenhum)

        // O herói ativo (sprite) é filmado fora da interface (World, VitrineDoHeroi) e entregue aqui como textura
        public Texture TexturaDaVitrine
        {
            set
            {
                texturaDaVitrine = value;
                if (!vitrine) return;
                vitrine.texture = value;
                vitrine.color = value ? Color.white : Color.clear;
            }
        }

        // Arrastar a vitrine gira o herói (graus de giro pedidos)
        public event Action<float> AoGirarVitrine;

        public bool EstaAberta => Aberta;

        [Inject]
        public void Construir(CalcularPoder calcularPoder, CalcularAtributos calcularAtributos, ConsultarItem consultarItem, EquiparItem equiparItem,
            DesequiparItem desequiparItem, VenderItem venderItem, DesmontarItem desmontarItem, OrganizarInventario organizarInventario)
        {
            this.calcularPoder = calcularPoder;
            this.calcularAtributos = calcularAtributos;
            this.consultarItem = consultarItem;
            this.equiparItem = equiparItem;
            this.desequiparItem = desequiparItem;
            this.venderItem = venderItem;
            this.desmontarItem = desmontarItem;
            this.organizarInventario = organizarInventario;
        }

        // Uma moldura de item: cor da raridade, ícone e o +N
        class Casa
        {
            public Image Moldura, Fundo, Icone;
            public Text Nivel;
            public int ItemId = -1;
            public string TipoId;
            public Raridade Raridade;
            public int NivelMostrado = -1;
            public bool Selecionada, EhSlot;
        }

        protected override void MontarConteudo(RectTransform painel)
        {
            // Fundo opaco por dentro da moldura: o mapa não aparece atrás
            var miolo = KitDeInterface.Painel("Miolo", painel, new Color(0.05f, 0.045f, 0.05f, 0.94f), false);
            var rtMiolo = (RectTransform)miolo.transform;
            KitDeInterface.Esticar(rtMiolo);
            rtMiolo.offsetMin = new Vector2(16, 16);
            rtMiolo.offsetMax = new Vector2(-16, -16);
            miolo.raycastTarget = false;
            rtMiolo.SetAsFirstSibling();   // atrás do título e do botão de fechar

            grupoEquipamento = Grupo("Equipamento", painel);
            grupoGrade = Grupo("Grade", painel);
            MontarSlots(grupoEquipamento);
            MontarCartao(painel);
            MontarGuardados(grupoEquipamento);
            MontarGrade(grupoGrade);
            MontarBotaoDaGrade(painel);
            grupoGrade.gameObject.SetActive(false);
            MontarHeroi(painel);
            MontarResumo(painel);
        }

        static RectTransform Grupo(string nome, RectTransform painel)
        {
            var g = KitDeInterface.Novo(nome, painel);
            KitDeInterface.Esticar(g);
            return g;
        }

        // Modo grade: todos os itens guardados, como o inventário antigo, com o resumo do item escolhido embaixo
        void MontarGrade(RectTransform grupo)
        {
            const int colunas = 10;
            const float passo = Celula + Espaco;
            int limite = catalogo.ParametrosDosItens.LimiteDoInventario;
            casasDaGrade = new Casa[limite];
            for (int i = 0; i < limite; i++)
            {
                int indice = i;
                casasDaGrade[i] = NovaCasa(grupo, new Vector2(XSlots + (i % colunas) * passo, -90 - (i / colunas) * passo), Celula, () => SelecionarDaGrade(indice));
            }
            float y = -90 - ((limite + colunas - 1) / colunas) * passo - 10;
            textoDaGrade = JanelaDeCartoes.TextoEm(grupo, 22, KitDeInterface.TextoClaro, TextAnchor.UpperLeft, false, new Vector2(XSlots, y), new Vector2(colunas * passo, 120));
        }

        // Ícone de grade ao lado do título: alterna entre a tela de equipamento e a grade de todos os itens
        void MontarBotaoDaGrade(RectTransform painel)
        {
            botaoDaGrade = PecasDasJanelas.Imagem("Ver em grade", painel, IconesDoHud.Do(IconeDoHud.Grade), new Vector2(330, -16), new Vector2(42, 42));
            botaoDaGrade.color = new Color(0.75f, 0.7f, 0.6f);
            botaoDaGrade.raycastTarget = true;
            var b = botaoDaGrade.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            b.onClick.AddListener(AlternarGrade);
        }

        void AlternarGrade()
        {
            modoGrade = !modoGrade;
            grupoGrade.gameObject.SetActive(modoGrade);
            grupoEquipamento.gameObject.SetActive(!modoGrade);
            botaoDaGrade.color = modoGrade ? Color.white : new Color(0.75f, 0.7f, 0.6f);
            if (modoGrade) AtualizarConteudo(); else SelecionarSlot(slotAtual);
        }

        void SelecionarDaGrade(int indice)
        {
            var inventario = Progresso.Inventario;
            selecionado = indice < inventario.Count ? inventario[indice].Id : 0;
            AtualizarConteudo();
        }

        // Depois de vender ou desmontar: na grade, nada escolhido; na tela de equipamento, o slot de novo
        void DepoisDeRemover()
        {
            if (modoGrade) { selecionado = 0; AtualizarConteudo(); }
            else SelecionarSlot(slotAtual);
        }

        // Esquerda: uma linha por slot, com faixa clara no escolhido, a raridade num ponto ao lado e o nome
        void MontarSlots(RectTransform painel)
        {
            int n = NomesDosSlots.Length;
            slots = new Casa[n];
            faixasDosSlots = new Image[n];
            nomesDosSlots = new Text[n];
            for (int i = 0; i < n; i++)
            {
                var slot = (SlotDeItem)i;
                float y = -90 - i * 90;
                var faixaDoSlot = KitDeInterface.Painel("Seleção", painel, CorDaSelecao, false);
                KitDeInterface.Ancorar(faixaDoSlot.rectTransform, new Vector2(0, 1), new Vector2(XSlots + 30 + Celula, y - 6), new Vector2(190, Celula - 12));
                faixaDoSlot.raycastTarget = false;
                faixasDosSlots[i] = faixaDoSlot;

                slots[i] = NovaCasa(painel, new Vector2(XSlots + 30, y), Celula, () => SelecionarSlot(slot));
                slots[i].EhSlot = true;

                nomesDosSlots[i] = JanelaDeCartoes.TextoEm(painel, 22, KitDeInterface.TextoClaro, TextAnchor.MiddleLeft, true,
                    new Vector2(XSlots + 30 + Celula + 14, y), new Vector2(170, Celula));
                nomesDosSlots[i].text = NomesDosSlots[i];
            }
        }

        // Centro: cartão do item com nome, raridade, atributos, descrição, encaixes e as ações embaixo
        void MontarCartao(RectTransform painel)
        {
            var cartao = KitDeInterface.Painel("Cartão do item", grupoEquipamento, CorDoCartao);
            KitDeInterface.Ancorar(cartao.rectTransform, new Vector2(0, 1), new Vector2(XCartao, -86), new Vector2(LarguraDoCartao, 420));
            var c = cartao.transform;

            nomeDoItem = JanelaDeCartoes.TextoEm(c, 30, KitDeInterface.DouradoClaro, TextAnchor.MiddleCenter, true, new Vector2(0, -20), new Vector2(LarguraDoCartao, 40));
            raridadeDoItem = JanelaDeCartoes.TextoEm(c, 22, KitDeInterface.Azul, TextAnchor.MiddleCenter, true, new Vector2(0, -58), new Vector2(LarguraDoCartao, 30));
            JanelaDeCartoes.Divisoria(c, 24, -98, LarguraDoCartao - 48);
            atributosDoItem = JanelaDeCartoes.TextoEm(c, 22, KitDeInterface.TextoClaro, TextAnchor.UpperLeft, true, new Vector2(28, -112), new Vector2(LarguraDoCartao - 56, 130));
            atributosDoItem.lineSpacing = 1.25f;
            ganhosDoItem = JanelaDeCartoes.TextoEm(c, 22, KitDeInterface.TextoClaro, TextAnchor.UpperRight, true, new Vector2(28, -112), new Vector2(LarguraDoCartao - 56, 130));
            ganhosDoItem.lineSpacing = 1.25f;
            JanelaDeCartoes.Divisoria(c, 24, -246, LarguraDoCartao - 48);
            descricao = JanelaDeCartoes.TextoEm(c, 19, KitDeInterface.DouradoClaro, TextAnchor.UpperLeft, false, new Vector2(28, -258), new Vector2(LarguraDoCartao - 56, 60));
            JanelaDeCartoes.Divisoria(c, 24, -322, LarguraDoCartao - 48);

            tituloDosEncaixes = JanelaDeCartoes.TextoEm(c, 19, KitDeInterface.TextoClaro, TextAnchor.MiddleCenter, true, new Vector2(0, -334), new Vector2(LarguraDoCartao, 24));
            tituloDosEncaixes.text = "ENCAIXES DISPONÍVEIS";
            encaixes = new Image[3];
            for (int i = 0; i < encaixes.Length; i++)
            {
                encaixes[i] = PecasDasJanelas.Imagem("Encaixe", c, PecasDasJanelas.Encaixe, new Vector2(LarguraDoCartao / 2 - 82 + i * 60, -362), Vector2.one * DesenhosDasJanelas.LadoDoEncaixe * SpriteDeDesenho.Escala);
            }

            // Rodapé: ações à esquerda, atalhos à direita
            JanelaDeCartoes.Divisoria(painel, 24, -790, 1472);
            const float yBotoes = -804, largura = 150, x0 = XCartao;
            equipar = BotaoEm(painel, "Equipar", x0, yBotoes, largura, Equipar);
            rotuloDoEquipar = equipar.GetComponentInChildren<Text>();
            vender = BotaoEm(painel, "Vender", x0 + (largura + 10), yBotoes, largura, Vender);
            desmontar = BotaoEm(painel, "Desmontar", x0 + 2 * (largura + 10), yBotoes, largura, Desmontar);
            BotaoEm(painel, "Organizar", x0 + 3 * (largura + 10), yBotoes, largura, Organizar);
        }

        // Itens guardados do slot escolhido, para trocar o que está equipado
        void MontarGuardados(RectTransform painel)
        {
            tituloDosGuardados = JanelaDeCartoes.TextoEm(painel, 20, KitDeInterface.Dourado, TextAnchor.MiddleLeft, true, new Vector2(XCartao, -526), new Vector2(360, 28));
            ocupacao = JanelaDeCartoes.TextoEm(painel, 20, KitDeInterface.TextoClaro, TextAnchor.MiddleRight, false, new Vector2(XCartao + LarguraDoCartao - 160, -526), new Vector2(160, 28));

            guardados = new Casa[ColunasGuardados * LinhasGuardados];
            for (int i = 0; i < guardados.Length; i++)
            {
                int indice = i;
                var posicao = new Vector2(XCartao + (i % ColunasGuardados) * (Celula + Espaco + 4), -560 - (i / ColunasGuardados) * (Celula + Espaco));
                guardados[i] = NovaCasa(painel, posicao, Celula, () => SelecionarGuardado(indice));
            }
        }

        // Direita: o herói em pé num pedestal (arrastar gira)
        void MontarHeroi(RectTransform painel)
        {
            PecasDasJanelas.Imagem("Pedestal", painel, PecasDasJanelas.Pedestal, new Vector2(XHeroi - 6, -606), new Vector2(DesenhosDasJanelas.LarguraDoPedestal, DesenhosDasJanelas.AlturaDoPedestal) * SpriteDeDesenho.Escala);

            vitrine = KitDeInterface.Novo("Herói", painel).gameObject.AddComponent<RawImage>();
            KitDeInterface.Ancorar(vitrine.rectTransform, new Vector2(0, 1), new Vector2(XHeroi, -90), new Vector2(340, 580));
            vitrine.texture = texturaDaVitrine;
            vitrine.color = texturaDaVitrine ? Color.white : Color.clear;
            vitrine.gameObject.AddComponent<ArrastoDaVitrine>().AoArrastar = dx => AoGirarVitrine?.Invoke(-dx * 0.5f);
        }

        // Poder num losango dourado e as barras dos atributos de combate
        void MontarResumo(RectTransform painel)
        {
            var moldura = KitDeInterface.Painel("Painel do resumo", painel, CorDoCartao);
            KitDeInterface.Ancorar(moldura.rectTransform, new Vector2(0, 1), new Vector2(XResumo - 16, -86), new Vector2(LarguraDoResumo + 32, 580));
            moldura.raycastTarget = false;

            PecasDasJanelas.Imagem("Losango", painel, PecasDasJanelas.Losango, new Vector2(XResumo + LarguraDoResumo / 2 - 61.5f, -118), Vector2.one * DesenhosDasJanelas.LadoDoLosango * SpriteDeDesenho.Escala);

            JanelaDeCartoes.TextoEm(painel, 16, KitDeInterface.DouradoEscuro, TextAnchor.MiddleCenter, true, new Vector2(XResumo, -140), new Vector2(LarguraDoResumo, 22)).text = "PODER";
            poder = JanelaDeCartoes.TextoEm(painel, 30, KitDeInterface.Dourado, TextAnchor.MiddleCenter, true, new Vector2(XResumo, -160), new Vector2(LarguraDoResumo, 44));

            JanelaDeCartoes.TextoEm(painel, 24, KitDeInterface.TextoClaro, TextAnchor.MiddleCenter, true, new Vector2(XResumo, -300), new Vector2(LarguraDoResumo, 32)).text = "Resumo de Atributos";
            JanelaDeCartoes.Divisoria(painel, XResumo, -336, LarguraDoResumo);

            int n = NomesDosAtributos.Length;
            barras = new Barra[n];
            valoresDosAtributos = new Text[n];
            for (int i = 0; i < n; i++)
            {
                float y = -354 - i * 72;
                JanelaDeCartoes.TextoEm(painel, 18, KitDeInterface.TextoClaro, TextAnchor.MiddleLeft, true, new Vector2(XResumo, y), new Vector2(LarguraDoResumo, 26)).text = NomesDosAtributos[i];
                valoresDosAtributos[i] = JanelaDeCartoes.TextoEm(painel, 18, KitDeInterface.TextoClaro, TextAnchor.MiddleRight, true, new Vector2(XResumo, y), new Vector2(LarguraDoResumo, 26));
                barras[i] = KitDeInterface.NovaBarra("Barra", painel, KitDeInterface.DouradoClaro);
                KitDeInterface.Ancorar(barras[i].Rect, new Vector2(0, 1), new Vector2(XResumo, y - 30), new Vector2(LarguraDoResumo, 18));
            }
        }


        static Casa NovaCasa(RectTransform painel, Vector2 posicao, float tamanho, Action aoClicar)
        {
            var moldura = KitDeInterface.Painel("Casa", painel, CoresDasRaridades[0], false);
            KitDeInterface.Ancorar(moldura.rectTransform, new Vector2(0, 1), posicao, new Vector2(tamanho, tamanho));
            var fundo = KitDeInterface.Painel("Fundo", moldura.transform, new Color(0.08f, 0.06f, 0.05f, 1), false);
            KitDeInterface.Esticar(fundo.rectTransform);
            fundo.rectTransform.offsetMin = new Vector2(3, 3);
            fundo.rectTransform.offsetMax = new Vector2(-3, -3);
            fundo.raycastTarget = false;

            var icone = KitDeInterface.Novo("Ícone", moldura.transform).gameObject.AddComponent<Image>();
            KitDeInterface.Esticar(icone.rectTransform);
            icone.rectTransform.offsetMin = new Vector2(8, 8);
            icone.rectTransform.offsetMax = new Vector2(-8, -8);
            icone.preserveAspect = true;
            icone.raycastTarget = false;

            var nivel = KitDeInterface.Texto("Nível", moldura.transform, 18, KitDeInterface.TextoClaro, TextAnchor.LowerRight, true);
            KitDeInterface.Esticar((RectTransform)nivel.transform);
            ((RectTransform)nivel.transform).offsetMax = new Vector2(-5, 0);

            var botao = moldura.gameObject.AddComponent<Button>();
            botao.transition = Selectable.Transition.None;
            botao.onClick.AddListener(() => aoClicar());
            return new Casa { Moldura = moldura, Fundo = fundo, Icone = icone, Nivel = nivel };
        }

        static Button BotaoEm(RectTransform painel, string rotulo, float x, float y, float largura, Action aoClicar)
        {
            var b = KitDeInterface.Botao(rotulo, painel, rotulo, aoClicar, 18);
            KitDeInterface.Ancorar((RectTransform)b.transform, new Vector2(0, 1), new Vector2(x, y), new Vector2(largura, 52));
            return b;
        }

        protected override void AoAbrir()
        {
            if (slots != null && !modoGrade) SelecionarSlot(slotAtual);
        }

        // Escolher um slot mostra o item equipado nele; sem item, o primeiro guardado daquele slot
        void SelecionarSlot(SlotDeItem slot)
        {
            slotAtual = slot;
            var p = Progresso;
            selecionado = p.Equipado(slot)?.Id ?? 0;
            if (selecionado == 0)
            {
                RegrasDaTelaDeEquipamento.ItensDoSlot(p.Inventario, slot, idsDoSlot);
                if (idsDoSlot.Count > 0) selecionado = idsDoSlot[0];
            }
            AtualizarConteudo();
        }

        void SelecionarGuardado(int indice)
        {
            if (indice >= idsDoSlot.Count) return;
            selecionado = idsDoSlot[indice];
            AtualizarConteudo();
        }

        void Equipar()
        {
            var d = consultarItem.Executar(selecionado);
            if (d.Nome == null) return;
            bool ok = d.Equipado ? desequiparItem.Executar(d.Slot) : equiparItem.Executar(selecionado);
            if (!ok && d.Equipado) faixa.Mostrar("Inventário cheio", 1.2f);
            AtualizarConteudo();
        }

        void Vender()
        {
            double ouro = venderItem.Executar(selecionado);
            if (ouro <= 0) return;
            faixa.Mostrar($"+{FormatadorDeNumeros.Formatar(ouro)} ouro", 1.2f);
            DepoisDeRemover();
        }

        void Desmontar()
        {
            var d = consultarItem.Executar(selecionado);
            int material = desmontarItem.Executar(selecionado);
            if (material <= 0) return;
            faixa.Mostrar($"+{material} {d.Material}", 1.2f);
            DepoisDeRemover();
        }

        void Organizar()
        {
            organizarInventario.Executar();
            AtualizarConteudo();
        }

        protected override void AtualizarConteudo()
        {
            var p = Progresso;
            if (modoGrade)
            {
                var inventario = p.Inventario;
                for (int i = 0; i < casasDaGrade.Length; i++) Mostrar(casasDaGrade[i], i < inventario.Count ? inventario[i] : null);
                JanelaDeCartoes.Escrever(ocupacao, $"{inventario.Count}/{casasDaGrade.Length}");
                AtualizarResumo();
                AtualizarCartao(p);
                JanelaDeCartoes.Escrever(textoDaGrade, TextoDaGrade());
                return;
            }
            for (int i = 0; i < slots.Length; i++)
            {
                var item = p.Equipado((SlotDeItem)i);
                bool atual = i == (int)slotAtual;
                Mostrar(slots[i], item);
                faixasDosSlots[i].enabled = atual;
                nomesDosSlots[i].color = atual ? TextoEscuro : KitDeInterface.TextoClaro;
            }

            RegrasDaTelaDeEquipamento.ItensDoSlot(p.Inventario, slotAtual, idsDoSlot);
            for (int i = 0; i < guardados.Length; i++)
            {
                bool tem = i < idsDoSlot.Count;
                guardados[i].Moldura.gameObject.SetActive(tem);
                if (tem) Mostrar(guardados[i], p.BuscarItem(idsDoSlot[i]));
            }
            JanelaDeCartoes.Escrever(tituloDosGuardados, $"Guardados · {NomesDosSlots[(int)slotAtual]} ({idsDoSlot.Count})");
            JanelaDeCartoes.Escrever(ocupacao, $"{p.Inventario.Count}/{catalogo.ParametrosDosItens.LimiteDoInventario}");

            AtualizarResumo();
            AtualizarCartao(p);
        }

        void AtualizarCartao(Progresso p)
        {
            var d = consultarItem.Executar(selecionado);
            if (d.Nome == null)
            {
                selecionado = 0;
                JanelaDeCartoes.Escrever(nomeDoItem, NomesDosSlots[(int)slotAtual].ToUpperInvariant());
                JanelaDeCartoes.Escrever(raridadeDoItem, "VAZIO");
                raridadeDoItem.color = KitDeInterface.DouradoEscuro;
                JanelaDeCartoes.Escrever(atributosDoItem, "Nenhum item neste slot.");
                JanelaDeCartoes.Escrever(ganhosDoItem, "");
                JanelaDeCartoes.Escrever(descricao, "Monstros e chefes deixam cair itens, e a forja fabrica do slot que quiser.");
                MostrarEncaixes(0);
                equipar.interactable = vender.interactable = desmontar.interactable = false;
                JanelaDeCartoes.Escrever(rotuloDoEquipar, "Equipar");
                return;
            }

            JanelaDeCartoes.Escrever(nomeDoItem, d.Nome.ToUpperInvariant());
            JanelaDeCartoes.Escrever(raridadeDoItem, $"{d.NomeDaRaridade.ToUpperInvariant()} | NÍVEL {d.Nivel}");
            raridadeDoItem.color = CoresDasRaridades[(int)d.Raridade];

            // comparado com o que está no slot; o próprio item equipado não mostra ganho
            string ganho = "";
            if (!d.Equipado)
            {
                var equipado = p.Equipado(d.Slot);
                double atual = equipado == null ? 1 : consultarItem.Executar(equipado.Id).Multiplicador;
                double g = RegrasDaTelaDeEquipamento.Ganho(d.Multiplicador, atual);
                string texto = RegrasDaTelaDeEquipamento.TextoDoGanho(g);
                if (texto.Length > 0) ganho = $" <color={(g > 0 ? "#73ff80" : "#d9333f")}>({texto})</color>";
            }
            string alvo = d.Alvo == AlvoDoItem.Click ? "CLICK" : "AUTO-ATAQUE";
            JanelaDeCartoes.Escrever(atributosDoItem, d.Equipado
                ? $"DANO DO {alvo}\nREFINO\nSITUAÇÃO"
                : $"DANO DO {alvo}\nREFINO\nVENDA\nDESMONTAR");
            JanelaDeCartoes.Escrever(ganhosDoItem,
                $"<color=#73ff80>×{FormatadorDeNumeros.Formatar(d.Multiplicador)}</color>{ganho}\n+{d.Nivel}\n" +
                (d.Equipado ? "Equipado" : $"{FormatadorDeNumeros.Formatar(d.PrecoDeVenda)} ouro\n{d.MaterialAoDesmontar} {d.Material}"));
            JanelaDeCartoes.Escrever(descricao, RegrasDaTelaDeEquipamento.Descricao(d.Slot, d.Alvo));
            MostrarEncaixes(RegrasDaTelaDeEquipamento.Encaixes(d.Raridade));

            equipar.interactable = true;
            JanelaDeCartoes.Escrever(rotuloDoEquipar, d.Equipado ? "Desequipar" : "Equipar");
            vender.interactable = desmontar.interactable = !d.Equipado;
        }

        string TextoDaGrade()
        {
            var d = consultarItem.Executar(selecionado);
            if (d.Nome == null) return $"{Progresso.Inventario.Count}/{casasDaGrade.Length} itens guardados. Clique num item para ver os detalhes.";
            string cor = RegrasDosItens.CorDaRaridade(d.Raridade);
            string alvo = d.Alvo == AlvoDoItem.Click ? "dano do click" : "dano automático";
            return $"<color={cor}>{d.Nome} {d.NomeDaRaridade} +{d.Nivel}</color>  ({NomesDosSlots[(int)d.Slot]})\n" +
                   $"×{FormatadorDeNumeros.Formatar(d.Multiplicador)} no {alvo}\n" +
                   $"Vende por {FormatadorDeNumeros.Formatar(d.PrecoDeVenda)} ouro · desmonta em {d.MaterialAoDesmontar} {d.Material}";
        }

        void MostrarEncaixes(int abertos)
        {
            // sem encaixe, a área some para o cartão ficar limpo
            tituloDosEncaixes.enabled = abertos > 0;
            for (int i = 0; i < encaixes.Length; i++)
                encaixes[i].enabled = i < abertos;
        }

        void AtualizarResumo()
        {
            JanelaDeCartoes.Escrever(poder, FormatadorDeNumeros.Formatar(calcularPoder.Executar()));
            var a = calcularAtributos.Executar(null);
            double maior = Math.Max(a.DanoDoClick, Math.Max(a.DanoAutomatico, a.DanoDoFollower));
            MostrarAtributo(0, a.DanoDoClick, maior);
            MostrarAtributo(1, a.DanoAutomatico, maior);
            MostrarAtributo(2, a.DanoDoFollower, maior);
            JanelaDeCartoes.Escrever(valoresDosAtributos[3], $"{Math.Round(a.ChanceCritica * 100)}%");
            barras[3].Definir((float)a.ChanceCritica);
        }

        void MostrarAtributo(int i, double valor, double maior)
        {
            JanelaDeCartoes.Escrever(valoresDosAtributos[i], FormatadorDeNumeros.Formatar(valor));
            barras[i].Definir(RegrasDaTelaDeEquipamento.FracaoDaBarra(valor, maior));
        }


        // Só reescreve o que mudou (a tela atualiza várias vezes por segundo)
        void Mostrar(Casa casa, ItemDoJogador item)
        {
            int id = item?.Id ?? 0;
            bool selecionada = id != 0 && id == selecionado;
            int nivel = item?.Nivel ?? -1;
            if (casa.ItemId == id && casa.NivelMostrado == nivel && casa.Selecionada == selecionada
                && (item == null || (casa.TipoId == item.TipoId && casa.Raridade == item.Raridade))) return;

            casa.ItemId = id;
            casa.NivelMostrado = nivel;
            casa.Selecionada = selecionada;
            casa.TipoId = item?.TipoId;
            casa.Raridade = item?.Raridade ?? Raridade.Comum;

            var cor = item == null ? new Color(0.25f, 0.2f, 0.15f) : CoresDasRaridades[(int)item.Raridade];
            // moldura pintada por raridade (Resources/Interface/Moldura<Raridade>.png, ou MolduraVazia); sem ela, a cor chapada
            var arte = TemaVisual.Arte(item == null ? (casa.EhSlot ? "MolduraDoSlot" : "MolduraVazia") : "Moldura" + item.Raridade);
            casa.Moldura.sprite = arte;
            casa.Fundo.enabled = !arte;
            casa.Moldura.color = arte ? (selecionada ? new Color(1.4f, 1.4f, 1.4f) : Color.white) : (selecionada ? Color.white : cor);
            casa.Icone.enabled = item != null;
            if (item != null) casa.Icone.sprite = IconesDosItens.Do(item.TipoId, item.Slot, cor);
            casa.Nivel.text = item != null && item.Nivel > 0 ? $"+{item.Nivel}" : "";
        }
    }

    // Arrastar com mouse ou dedo; devolve o deslocamento horizontal em pixels
    public class ArrastoDaVitrine : MonoBehaviour, IDragHandler
    {
        public Action<float> AoArrastar;

        public void OnDrag(PointerEventData e) => AoArrastar?.Invoke(e.delta.x);
    }
}
