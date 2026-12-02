using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ALotOfDamage.UI
{
    // Balão de fala em pixel art (DesenhosDoBalao) sobre a cabeça de quem falou no chat ou de um NPC; some sozinho
    public class BalaoDeFala
    {
        static Sprite corpo, rabicho;
        static Color[] paleta;

        readonly RectTransform raiz;
        readonly Text texto;
        float ate;

        public BalaoDeFala(RectTransform canvas)
        {
            paleta ??= TemaVisual.PaletaDeTons(PaletaDoJogo.Breu, PaletaDoJogo.Pergaminho, PaletaDoJogo.Areia, PaletaDoJogo.Pergaminho,
                PaletaDoJogo.Areia, PaletaDoJogo.Mostarda, PaletaDoJogo.Pergaminho, PaletaDoJogo.Areia, PaletaDoJogo.Mostarda,
                PaletaDoJogo.Ferrugem, PaletaDoJogo.Cobre, PaletaDoJogo.Ceu, PaletaDoJogo.Areia, PaletaDoJogo.Pergaminho);
            if (!corpo) corpo = SpriteDeDesenho.Criar(DesenhosDoBalao.Balao(), paleta, fatia: DesenhosDoBalao.Fatia);
            if (!rabicho) rabicho = SpriteDeDesenho.Criar(DesenhosDoBalao.Rabicho(), paleta);

            raiz = KitDeInterface.Novo("Balao", canvas);
            raiz.pivot = new Vector2(0.5f, 0);
            raiz.anchorMin = raiz.anchorMax = Vector2.zero;
            raiz.SetAsFirstSibling();
            var fundo = raiz.gameObject.AddComponent<Image>();
            fundo.sprite = corpo;
            fundo.type = Image.Type.Sliced;
            fundo.raycastTarget = false;
            var ajuste = raiz.gameObject.AddComponent<ContentSizeFitter>();
            ajuste.horizontalFit = ajuste.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var layout = raiz.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(16, 16, 10, 12);
            layout.childAlignment = TextAnchor.MiddleCenter;
            texto = KitDeInterface.Texto("Fala", raiz, EstiloDeTexto.Legenda.Com(TemaVisual.TextoEscuro), TextAnchor.MiddleCenter);
            texto.supportRichText = false;   // texto de outra pessoa nunca usa rich text
            foreach (var efeito in texto.GetComponents<Shadow>()) efeito.enabled = false;
            var ponta = KitDeInterface.Novo("Rabicho", raiz).gameObject.AddComponent<Image>();
            ponta.sprite = rabicho;
            ponta.raycastTarget = false;
            ponta.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var rp = (RectTransform)ponta.transform;
            rp.anchorMin = rp.anchorMax = new Vector2(0.5f, 0);
            rp.pivot = new Vector2(0.4f, 1);
            rp.sizeDelta = new Vector2(DesenhosDoBalao.LarguraDoRabicho, DesenhosDoBalao.AlturaDoRabicho + 1) * SpriteDeDesenho.Escala;
            rp.anchoredPosition = new Vector2(0, SpriteDeDesenho.Escala * 2);
            raiz.gameObject.SetActive(false);
        }

        public void Mostrar(string fala, float agora)
        {
            texto.text = RegrasDoBalaoDeFala.Quebrar(fala);
            ate = agora + RegrasDoBalaoDeFala.Duracao(fala);
            raiz.gameObject.SetActive(true);
        }

        // Ponto na tela (já dividido pela escala do canvas) logo acima da cabeça; z < 0 = atrás da câmera
        public void Atualizar(Vector3 pontoNaTela, float escala, float agora)
        {
            bool ver = ate > agora && pontoNaTela.z > 0;
            if (raiz.gameObject.activeSelf != ver) raiz.gameObject.SetActive(ver);
            if (ver) raiz.anchoredPosition = new Vector2(pontoNaTela.x, pontoNaTela.y) / escala;
        }

        public void Destruir()
        {
            if (raiz) Object.Destroy(raiz.gameObject);
        }
    }
}
