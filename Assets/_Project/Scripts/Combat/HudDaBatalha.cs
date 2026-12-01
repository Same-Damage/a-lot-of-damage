using System;
using ALotOfDamage.Core;
using ALotOfDamage.UI;
using UnityEngine;
using UnityEngine.UI;

namespace ALotOfDamage.Combat
{
    // Interface da arena, só com o essencial: inimigo e vida no alto, combo e ultimate na direita, ouro no canto,
    // faixa de destaque e números de dano. Só desenha; quem decide é o CombateClicker.
    public class HudDaBatalha
    {
        readonly Text nome, vida, ouro, combo, furia, pontoFraco;
        readonly Barra barraDeVida;
        readonly BotaoDeIcone botaoDaUltimate, botaoDeFugir;
        readonly Image cargaDaUltimate;
        readonly Image[] status = new Image[RegrasDosEfeitos.Quantidade];
        public readonly Faixa Faixa;
        public readonly NumerosFlutuantes Numeros;

        readonly RectTransform canvasDaArena;
        public BarraDeBatalha Barra { get; private set; }   // null na luta da guilda, que ainda é por clique

        int comboMostrado = -1, furiaMostrada = -1;
        float ultimateMostrada = -1;

        readonly Action PedirUltimate;

        public HudDaBatalha(Action fugir, Action dispararUltimate)
        {
            PedirUltimate = dispararUltimate;
            var canvas = KitDeInterface.Canvas();
            canvasDaArena = (RectTransform)canvas.transform;

            var topo = KitDeInterface.Placa("Inimigo", canvas);
            KitDeInterface.Ancorar(topo, new Vector2(0.5f, 1), new Vector2(0, -24), new Vector2(640, 78));
            nome = KitDeInterface.Texto("Nome", topo, EstiloDeTexto.Numero.Com(TemaVisual.Ouro), TextAnchor.MiddleCenter);
            KitDeInterface.Ancorar((RectTransform)nome.transform, new Vector2(0.5f, 1), new Vector2(0, -6), new Vector2(600, 34));
            barraDeVida = KitDeInterface.NovaBarra("Vida", topo, TemaVisual.Negativo);
            KitDeInterface.Ancorar(barraDeVida.Rect, new Vector2(0.5f, 0), new Vector2(0, 11), new Vector2(596, 24));
            vida = KitDeInterface.Texto("Vida", barraDeVida.Rect, EstiloDeTexto.Legenda.Com(TemaVisual.Branco, true), TextAnchor.MiddleCenter);
            KitDeInterface.Esticar((RectTransform)vida.transform);

            // efeitos de status no inimigo, em fila logo abaixo da vida
            for (int i = 0; i < status.Length; i++)
            {
                status[i] = KitDeInterface.Icone("Status", topo, IconesDoHud.DoStatus((EfeitoDeStatus)i));
                status[i].raycastTarget = false;
                status[i].gameObject.SetActive(false);
            }

            var canto = KitDeInterface.Placa("Ouro", canvas);
            KitDeInterface.Ancorar(canto, new Vector2(0, 1), new Vector2(24, -24), new Vector2(190, 44));
            var moeda = KitDeInterface.Icone("Moeda", canto, IconeDoHud.Ouro);
            KitDeInterface.Ancorar((RectTransform)moeda.transform, new Vector2(0, 0.5f), new Vector2(16, 0), new Vector2(22, 22));
            ouro = KitDeInterface.Texto("Ouro", canto, EstiloDeTexto.Corpo.Com(negrito: true), TextAnchor.MiddleLeft);
            KitDeInterface.Ancorar((RectTransform)ouro.transform, new Vector2(0, 0.5f), new Vector2(48, 0), new Vector2(136, 32));

            botaoDeFugir = new BotaoDeIcone("Fugir", canvas, IconeDoHud.Fugir, "Fugir", 64, fugir);
            KitDeInterface.Ancorar(botaoDeFugir.Rect, new Vector2(1, 1), new Vector2(-24, -24), Vector2.one * 64);

            pontoFraco = KitDeInterface.Texto("Ponto Fraco", canvas, EstiloDeTexto.Subtitulo.Com(TemaVisual.Destaque), TextAnchor.MiddleCenter);
            KitDeInterface.Ancorar((RectTransform)pontoFraco.transform, new Vector2(0.5f, 1), new Vector2(0, -112), new Vector2(600, 44));
            pontoFraco.text = "PONTO FRACO!";

            // ultimate: o disco enche e acende quando está pronta (toque, clique ou Espaço)
            botaoDaUltimate = new BotaoDeIcone("Ultimate", canvas, IconeDoHud.Ultimate, "", 124, dispararUltimate);
            KitDeInterface.Ancorar(botaoDaUltimate.Rect, new Vector2(1, 0), new Vector2(-48, 64), Vector2.one * 124);
            cargaDaUltimate = KitDeInterface.Painel("Carga", botaoDaUltimate.Rect, CorDaCarga, false);
            cargaDaUltimate.sprite = TemaVisual.Circulo;
            cargaDaUltimate.raycastTarget = false;
            cargaDaUltimate.type = Image.Type.Filled;
            cargaDaUltimate.fillMethod = Image.FillMethod.Vertical;
            KitDeInterface.Ancorar((RectTransform)cargaDaUltimate.transform, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.one * 112);
            cargaDaUltimate.transform.SetAsFirstSibling();

            combo = KitDeInterface.Texto("Combo", canvas, EstiloDeTexto.Destaque, TextAnchor.MiddleRight);
            KitDeInterface.Ancorar((RectTransform)combo.transform, new Vector2(1, 0.5f), new Vector2(-48, 40), new Vector2(400, 60));
            furia = KitDeInterface.Texto("Furia", canvas, EstiloDeTexto.Numero.Com(TemaVisual.Negativo), TextAnchor.MiddleRight);
            KitDeInterface.Ancorar((RectTransform)furia.transform, new Vector2(1, 0.5f), new Vector2(-48, -6), new Vector2(400, 36));

            Faixa = Faixa.DoCanvas(canvas, 0.72f);
            Numeros = NumerosFlutuantes.Criar(canvas);
        }

        static readonly Color CorDaCarga = TemaVisual.ComAlfa(TemaVisual.Magia, 0.55f);
        static readonly Color CorDaCargaPronta = TemaVisual.ComAlfa(TemaVisual.Magia, 0.85f);

        public void Inimigo(string nomeDoInimigo) => nome.text = nomeDoInimigo;

        public void Ouro(string texto) => ouro.text = texto;

        public void Vida(double atual, double maxima, string texto)
        {
            barraDeVida.Definir((float)(Math.Max(0, atual) / maxima));
            vida.text = texto;
        }

        public void Combo(int valor, int acumulosDeFuria, string nomeDaPassiva)
        {
            if (valor == comboMostrado && acumulosDeFuria == furiaMostrada) return;
            comboMostrado = valor;
            furiaMostrada = acumulosDeFuria;
            combo.text = valor > 1 ? $"×{valor}" : "";
            furia.text = valor > 1 && acumulosDeFuria > 0 ? $"{nomeDaPassiva} ×{acumulosDeFuria}" : "";
        }

        public void Ultimate(float carga)
        {
            if (Barra != null) { Barra.Ultimate(carga); return; }
            if (Mathf.Approximately(carga, ultimateMostrada)) return;
            ultimateMostrada = carga;
            bool pronta = carga >= 100;
            cargaDaUltimate.fillAmount = carga / 100f;
            cargaDaUltimate.color = pronta ? CorDaCargaPronta : CorDaCarga;
            botaoDaUltimate.Destacar(pronta);
            botaoDaUltimate.Rotulo.text = pronta ? "ULTIMATE!" : "";
            botaoDaUltimate.Rotulo.color = TemaVisual.Ouro;
        }

        public void PontoFraco(bool ativo)
        {
            if (pontoFraco.gameObject.activeSelf != ativo) pontoFraco.gameObject.SetActive(ativo);
        }

        // Barra de baixo no lugar do disco da ultimate: habilidades, ultimate, follower, orbes e Auto
        public void Habilidades(string[] nomes, IconeDoHud[] icones, Action<int> usar, string[] nomesDoFollower, IconeDoHud[] iconesDoFollower,
            Action<int> usarDoFollower, Color corDoRecurso, Action alternarAfk)
        {
            botaoDaUltimate.Rect.gameObject.SetActive(false);
            Barra = new BarraDeBatalha(canvasDaArena, nomes, icones, usar, PedirUltimate, nomesDoFollower, iconesDoFollower, usarDoFollower, corDoRecurso, alternarAfk);
        }

        // Mostra só os efeitos ativos, centralizados sob a barra de vida; só mexe no que mudou
        public void Status(EfeitosNoInimigo efeitos)
        {
            int ativos = 0;
            for (int i = 0; i < status.Length; i++) if (efeitos.Tem((EfeitoDeStatus)i)) ativos++;
            const float lado = 36, espaco = 6;
            float x = -(ativos * lado + (ativos - 1) * espaco) / 2 + lado / 2;
            for (int i = 0; i < status.Length; i++)
            {
                bool tem = efeitos.Tem((EfeitoDeStatus)i);
                var go = status[i].gameObject;
                if (go.activeSelf != tem) go.SetActive(tem);
                if (!tem) continue;
                var rt = (RectTransform)status[i].transform;
                var pos = new Vector2(x, -lado - 6);
                if (rt.anchoredPosition != pos || rt.sizeDelta.x != lado) KitDeInterface.Ancorar(rt, new Vector2(0.5f, 0), pos, Vector2.one * lado);
                x += lado + espaco;
            }
        }

        public void PodeFugir(bool pode)
        {
            var botao = botaoDeFugir.Rect.gameObject;
            if (botao.activeSelf != pode) botao.SetActive(pode);
        }
    }
}
