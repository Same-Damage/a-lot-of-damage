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
        static readonly Color CorDoEncaixe = new Color(0.02f, 0.02f, 0.03f, 1);
        static readonly Color CorDoEncaixeFechado = new Color(0.02f, 0.02f, 0.03f, 0.25f);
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
        Image[] faixasDosSlots, pipsDosSlots, encaixes;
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
            var miolo = KitDeInterface.Painel("Miolo", painel, new Color(0.06f, 0.045f, 0.035f, 1), false);
            var rtMiolo = (RectTransform)miolo.transform;
            KitDeInterface.Esticar(rtMiolo);
            rtMiolo.offsetMin = new Vector2(16, 16);
            rtMiolo.offsetMax = new Vector2(-16, -16);
            miolo.raycastTarget = false;
            rtMiolo.SetAsFirstSibling();   // atrás do título e do botão de fechar
            if (TemaVisual.ArtePintada("Painel")) miolo.enabled = false;

            MontarSlots(painel);
            MontarCartao(painel);
            MontarGuardados(painel);
            MontarHeroi(painel);
            MontarResumo(painel);
        }

        // Esquerda: uma linha por slot, com faixa clara no escolhido, a raridade num ponto ao lado e o nome
        void MontarSlots(RectTransform painel)
        {
            int n = NomesDosSlots.Length;
            slots = new Casa[n];
            faixasDosSlots = new Image[n];
            pipsDosSlots = new Image[n];
            nomesDosSlots = new Text[n];
            for (int i = 0; i < n; i++)
            {
                var slot = (SlotDeItem)i;
                float y = -90 - i * 90;
                var faixaDoSlot = KitDeInterface.Painel("Seleção", painel, CorDaSelecao, false);
                KitDeInterface.Ancorar(faixaDoSlot.rectTransform, new Vector2(0, 1), new Vector2(XSlots + 30 + Celula, y - 6), new Vector2(190, Celula - 12));
                faixaDoSlot.raycastTarget = false;
                faixasDosSlots[i] = faixaDoSlot;

                pipsDosSlots[i] = KitDeInterface.Painel("Raridade", painel, Color.clear, false);
                KitDeInterface.Ancorar(pipsDosSlots[i].rectTransform, new Vector2(0, 1), new Vector2(XSlots + 6, y - 32), new Vector2(12, 12));
                pipsDosSlots[i].raycastTarget = false;

                slots[i] = NovaCasa(painel, new Vector2(XSlots + 30, y), Celula, () => SelecionarSlot(slot));
                slots[i].EhSlot = true;

                nomesDosSlots[i] = TextoEm(painel, 22, KitDeInterface.TextoClaro, TextAnchor.MiddleLeft, true,
                    new Vector2(XSlots + 30 + Celula + 14, y), new Vector2(170, Celula));
                nomesDosSlots[i].text = NomesDosSlots[i];
            }
        }

        // Centro: cartão do item com nome, raridade, atributos, descrição, encaixes e as ações embaixo
        void MontarCartao(RectTransform painel)
        {
            var cartao = KitDeInterface.Painel("Cartão do item", painel, CorDoCartao);
            KitDeInterface.Ancorar(cartao.rectTransform, new Vector2(0, 1), new Vector2(XCartao, -86), new Vector2(LarguraDoCartao, 420));
            var c = cartao.transform;

            nomeDoItem = TextoEm(c, 30, KitDeInterface.TextoClaro, TextAnchor.MiddleCenter, true, new Vector2(0, -20), new Vector2(LarguraDoCartao, 40));
            raridadeDoItem = TextoEm(c, 22, KitDeInterface.Azul, TextAnchor.MiddleCenter, true, new Vector2(0, -58), new Vector2(LarguraDoCartao, 30));
            Divisoria(c, -98, 24, LarguraDoCartao - 48);
            atributosDoItem = TextoEm(c, 22, KitDeInterface.TextoClaro, TextAnchor.UpperLeft, true, new Vector2(28, -112), new Vector2(LarguraDoCartao - 56, 130));
            atributosDoItem.lineSpacing = 1.25f;
            ganhosDoItem = TextoEm(c, 22, KitDeInterface.TextoClaro, TextAnchor.UpperRight, true, new Vector2(28, -112), new Vector2(LarguraDoCartao - 56, 130));
            ganhosDoItem.lineSpacing = 1.25f;
            Divisoria(c, -246, 24, LarguraDoCartao - 48);
            descricao = TextoEm(c, 19, KitDeInterface.DouradoClaro, TextAnchor.UpperLeft, false, new Vector2(28, -258), new Vector2(LarguraDoCartao - 56, 60));
            Divisoria(c, -322, 24, LarguraDoCartao - 48);

            var tituloDosEncaixes = TextoEm(c, 19, KitDeInterface.TextoClaro, TextAnchor.MiddleCenter, true, new Vector2(0, -334), new Vector2(LarguraDoCartao, 24));
            tituloDosEncaixes.text = "ENCAIXES";
            encaixes = new Image[3];
            for (int i = 0; i < encaixes.Length; i++)
            {
                encaixes[i] = KitDeInterface.Painel("Encaixe", c, CorDoEncaixe, false);
                encaixes[i].sprite = Circulo;
                KitDeInterface.Ancorar(encaixes[i].rectTransform, new Vector2(0, 1), new Vector2(LarguraDoCartao / 2 - 80 + i * 60, -364), new Vector2(40, 40));
                encaixes[i].raycastTarget = false;
            }

            const float yBotoes = -522, largura = 122;
            equipar = BotaoEm(painel, "Equipar", XCartao, yBotoes, largura, Equipar);
            rotuloDoEquipar = equipar.GetComponentInChildren<Text>();
            vender = BotaoEm(painel, "Vender", XCartao + (largura + 10), yBotoes, largura, Vender);
            desmontar = BotaoEm(painel, "Desmontar", XCartao + 2 * (largura + 10), yBotoes, largura, Desmontar);
            BotaoEm(painel, "Organizar", XCartao + 3 * (largura + 10), yBotoes, largura, Organizar);
        }

        // Itens guardados do slot escolhido, para trocar o que está equipado
        void MontarGuardados(RectTransform painel)
        {
            tituloDosGuardados = TextoEm(painel, 20, KitDeInterface.Dourado, TextAnchor.MiddleLeft, true, new Vector2(XCartao, -592), new Vector2(360, 28));
            ocupacao = TextoEm(painel, 20, KitDeInterface.TextoClaro, TextAnchor.MiddleRight, false, new Vector2(XCartao + LarguraDoCartao - 160, -592), new Vector2(160, 28));

            guardados = new Casa[ColunasGuardados * LinhasGuardados];
            for (int i = 0; i < guardados.Length; i++)
            {
                int indice = i;
                var posicao = new Vector2(XCartao + (i % ColunasGuardados) * (Celula + Espaco + 4), -626 - (i / ColunasGuardados) * (Celula + Espaco));
                guardados[i] = NovaCasa(painel, posicao, Celula, () => SelecionarGuardado(indice));
            }
        }

        // Direita: o herói em pé num pedestal (arrastar gira)
        void MontarHeroi(RectTransform painel)
        {
            Oval(painel, "Luz do pedestal", new Color(0.35f, 0.55f, 0.6f, 0.12f), new Vector2(XHeroi - 10, -150), new Vector2(360, 540));
            var pedestal = Oval(painel, "Pedestal", new Color(0.18f, 0.2f, 0.22f, 1), new Vector2(XHeroi + 10, -640), new Vector2(320, 64));
            Oval(pedestal.transform, "Topo", new Color(0.3f, 0.34f, 0.36f, 1), new Vector2(12, -4), new Vector2(296, 44));

            vitrine = KitDeInterface.Novo("Herói", painel).gameObject.AddComponent<RawImage>();
            KitDeInterface.Ancorar(vitrine.rectTransform, new Vector2(0, 1), new Vector2(XHeroi, -90), new Vector2(340, 580));
            vitrine.texture = texturaDaVitrine;
            vitrine.color = texturaDaVitrine ? Color.white : Color.clear;
            vitrine.gameObject.AddComponent<ArrastoDaVitrine>().AoArrastar = dx => AoGirarVitrine?.Invoke(-dx * 0.5f);
        }

        // Poder num losango dourado e as barras dos atributos de combate
        void MontarResumo(RectTransform painel)
        {
            const float lado = 128;
            var losango = KitDeInterface.Painel("Losango", painel, KitDeInterface.Dourado, false);
            var rt = losango.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(lado, lado);
            rt.anchoredPosition = new Vector2(XResumo + LarguraDoResumo / 2, -180);
            rt.localRotation = Quaternion.Euler(0, 0, 45);
            losango.raycastTarget = false;
            var miolo = KitDeInterface.Painel("Miolo", losango.transform, new Color(0.1f, 0.08f, 0.05f, 1), false);
            KitDeInterface.Esticar(miolo.rectTransform);
            miolo.rectTransform.offsetMin = new Vector2(8, 8);
            miolo.rectTransform.offsetMax = new Vector2(-8, -8);
            miolo.raycastTarget = false;

            TextoEm(painel, 16, KitDeInterface.DouradoEscuro, TextAnchor.MiddleCenter, true, new Vector2(XResumo, -140), new Vector2(LarguraDoResumo, 22)).text = "PODER";
            poder = TextoEm(painel, 30, KitDeInterface.Dourado, TextAnchor.MiddleCenter, true, new Vector2(XResumo, -160), new Vector2(LarguraDoResumo, 44));

            TextoEm(painel, 24, KitDeInterface.TextoClaro, TextAnchor.MiddleCenter, true, new Vector2(XResumo, -300), new Vector2(LarguraDoResumo, 32)).text = "Resumo de Atributos";
            Divisoria(painel, -336, XResumo, LarguraDoResumo);

            int n = NomesDosAtributos.Length;
            barras = new Barra[n];
            valoresDosAtributos = new Text[n];
            for (int i = 0; i < n; i++)
            {
                float y = -354 - i * 72;
                TextoEm(painel, 18, KitDeInterface.TextoClaro, TextAnchor.MiddleLeft, true, new Vector2(XResumo, y), new Vector2(LarguraDoResumo, 26)).text = NomesDosAtributos[i];
                valoresDosAtributos[i] = TextoEm(painel, 18, KitDeInterface.TextoClaro, TextAnchor.MiddleRight, true, new Vector2(XResumo, y), new Vector2(LarguraDoResumo, 26));
                barras[i] = KitDeInterface.NovaBarra("Barra", painel, KitDeInterface.DouradoClaro);
                KitDeInterface.Ancorar(barras[i].Rect, new Vector2(0, 1), new Vector2(XResumo, y - 30), new Vector2(LarguraDoResumo, 18));
            }
        }

        static Text TextoEm(Transform pai, int tamanho, Color cor, TextAnchor alinhamento, bool negrito, Vector2 posicao, Vector2 area)
        {
            var t = KitDeInterface.Texto("Texto", pai, tamanho, cor, alinhamento, negrito);
            KitDeInterface.Ancorar((RectTransform)t.transform, new Vector2(0, 1), posicao, area);
            t.raycastTarget = false;
            return t;
        }

        static void Divisoria(Transform pai, float y, float x, float largura)
        {
            var d = KitDeInterface.DouradoEscuro;
            var linha = KitDeInterface.Painel("Divisória", pai, new Color(d.r, d.g, d.b, 0.6f), false);
            KitDeInterface.Ancorar(linha.rectTransform, new Vector2(0, 1), new Vector2(x, y), new Vector2(largura, 2));
            linha.raycastTarget = false;
        }

        static Image Oval(Transform pai, string nome, Color cor, Vector2 posicao, Vector2 tamanho)
        {
            var img = KitDeInterface.Painel(nome, pai, cor, false);
            img.sprite = Circulo;
            img.raycastTarget = false;
            KitDeInterface.Ancorar(img.rectTransform, new Vector2(0, 1), posicao, tamanho);
            return img;
        }

        // Círculo em pixel art (encaixes, pedestal e luz): gerado uma vez e esticado sem filtro
        static Sprite circulo;
        static Sprite Circulo
        {
            get
            {
                if (circulo) return circulo;
                const int t = 24;
                var tex = new Texture2D(t, t, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "Círculo" };
                var px = new Color32[t * t];
                float r = t / 2f;
                for (int y = 0; y < t; y++)
                for (int x = 0; x < t; x++)
                {
                    float dx = x + 0.5f - r, dy = y + 0.5f - r;
                    px[y * t + x] = dx * dx + dy * dy <= r * r ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
                }
                tex.SetPixels32(px);
                tex.Apply();
                return circulo = Sprite.Create(tex, new Rect(0, 0, t, t), new Vector2(0.5f, 0.5f), t);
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
            var b = KitDeInterface.Botao(rotulo, painel, rotulo, aoClicar, 20);
            KitDeInterface.Ancorar((RectTransform)b.transform, new Vector2(0, 1), new Vector2(x, y), new Vector2(largura, 52));
            return b;
        }

        protected override void AoAbrir()
        {
            if (slots != null) SelecionarSlot(slotAtual);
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
            SelecionarSlot(slotAtual);
        }

        void Desmontar()
        {
            var d = consultarItem.Executar(selecionado);
            int material = desmontarItem.Executar(selecionado);
            if (material <= 0) return;
            faixa.Mostrar($"+{material} {d.Material}", 1.2f);
            SelecionarSlot(slotAtual);
        }

        void Organizar()
        {
            organizarInventario.Executar();
            AtualizarConteudo();
        }

        protected override void AtualizarConteudo()
        {
            var p = Progresso;
            for (int i = 0; i < slots.Length; i++)
            {
                var item = p.Equipado((SlotDeItem)i);
                bool atual = i == (int)slotAtual;
                Mostrar(slots[i], item);
                faixasDosSlots[i].enabled = atual;
                pipsDosSlots[i].color = item == null ? Color.clear : CoresDasRaridades[(int)item.Raridade];
                nomesDosSlots[i].color = atual ? TextoEscuro : KitDeInterface.TextoClaro;
            }

            RegrasDaTelaDeEquipamento.ItensDoSlot(p.Inventario, slotAtual, idsDoSlot);
            for (int i = 0; i < guardados.Length; i++)
                Mostrar(guardados[i], i < idsDoSlot.Count ? p.BuscarItem(idsDoSlot[i]) : null);
            Escrever(tituloDosGuardados, $"Guardados · {NomesDosSlots[(int)slotAtual]} ({idsDoSlot.Count})");
            Escrever(ocupacao, $"{p.Inventario.Count}/{catalogo.ParametrosDosItens.LimiteDoInventario}");

            AtualizarResumo();
            AtualizarCartao(p);
        }

        void AtualizarCartao(Progresso p)
        {
            var d = consultarItem.Executar(selecionado);
            if (d.Nome == null)
            {
                selecionado = 0;
                Escrever(nomeDoItem, NomesDosSlots[(int)slotAtual].ToUpperInvariant());
                Escrever(raridadeDoItem, "VAZIO");
                raridadeDoItem.color = KitDeInterface.DouradoEscuro;
                Escrever(atributosDoItem, "Nenhum item neste slot.");
                Escrever(ganhosDoItem, "");
                Escrever(descricao, "Monstros e chefes deixam cair itens, e a forja fabrica do slot que quiser.");
                MostrarEncaixes(0);
                equipar.interactable = vender.interactable = desmontar.interactable = false;
                Escrever(rotuloDoEquipar, "Equipar");
                return;
            }

            Escrever(nomeDoItem, d.Nome.ToUpperInvariant());
            Escrever(raridadeDoItem, $"{d.NomeDaRaridade.ToUpperInvariant()} | REFINO +{d.Nivel}");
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
            Escrever(atributosDoItem, d.Equipado
                ? $"DANO DO {alvo}\nREFINO\nSITUAÇÃO"
                : $"DANO DO {alvo}\nREFINO\nVENDA\nDESMONTAR");
            Escrever(ganhosDoItem,
                $"<color=#73ff80>×{FormatadorDeNumeros.Formatar(d.Multiplicador)}</color>{ganho}\n+{d.Nivel}\n" +
                (d.Equipado ? "Equipado" : $"{FormatadorDeNumeros.Formatar(d.PrecoDeVenda)} ouro\n{d.MaterialAoDesmontar} {d.Material}"));
            Escrever(descricao, RegrasDaTelaDeEquipamento.Descricao(d.Slot, d.Alvo));
            MostrarEncaixes(RegrasDaTelaDeEquipamento.Encaixes(d.Raridade));

            equipar.interactable = true;
            Escrever(rotuloDoEquipar, d.Equipado ? "Desequipar" : "Equipar");
            vender.interactable = desmontar.interactable = !d.Equipado;
        }

        void MostrarEncaixes(int abertos)
        {
            for (int i = 0; i < encaixes.Length; i++)
                encaixes[i].color = i < abertos ? CorDoEncaixe : CorDoEncaixeFechado;
        }

        void AtualizarResumo()
        {
            Escrever(poder, FormatadorDeNumeros.Formatar(calcularPoder.Executar()));
            var a = calcularAtributos.Executar(null);
            double maior = Math.Max(a.DanoDoClick, Math.Max(a.DanoAutomatico, a.DanoDoFollower));
            MostrarAtributo(0, a.DanoDoClick, maior);
            MostrarAtributo(1, a.DanoAutomatico, maior);
            MostrarAtributo(2, a.DanoDoFollower, maior);
            Escrever(valoresDosAtributos[3], $"{Math.Round(a.ChanceCritica * 100)}%");
            barras[3].Definir((float)a.ChanceCritica);
        }

        void MostrarAtributo(int i, double valor, double maior)
        {
            Escrever(valoresDosAtributos[i], FormatadorDeNumeros.Formatar(valor));
            barras[i].Definir(RegrasDaTelaDeEquipamento.FracaoDaBarra(valor, maior));
        }

        static void Escrever(Text t, string texto)
        {
            if (t.text != texto) t.text = texto;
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
