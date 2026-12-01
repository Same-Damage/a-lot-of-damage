using System;
using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ALotOfDamage.UI
{
    // Botão redondo do HUD: disco escuro com aro dourado, ícone, rótulo pequeno embaixo e selo vermelho de pendência
    public class BotaoDeIcone
    {
        public readonly RectTransform Rect;
        public readonly Text Rotulo;
        readonly Image disco;
        readonly GameObject selo;
        readonly Text textoDoSelo;
        readonly Sprite arte;
        int seloMostrado = -1;

        public BotaoDeIcone(string nome, Transform pai, IconeDoHud icone, string rotulo, float tamanho, Action aoClicar)
        {
            disco = KitDeInterface.Painel(nome, pai, Color.white, false);
            // ícone pintado no anel de ouro (Resources/Interface/Icone<Nome>.png); sem ele, o disco com o desenho do Core
            arte = TemaVisual.Arte("Icone" + icone);
            disco.sprite = arte ? arte : TemaVisual.Disco;
            Rect = (RectTransform)disco.transform;
            Rect.sizeDelta = new Vector2(tamanho, tamanho);

            var botao = disco.gameObject.AddComponent<Button>();
            if (arte)
            {
                botao.transition = Selectable.Transition.ColorTint;
                botao.colors = new ColorBlock { normalColor = new Color(0.9f, 0.9f, 0.9f), highlightedColor = Color.white, selectedColor = new Color(0.9f, 0.9f, 0.9f),
                    pressedColor = new Color(0.7f, 0.7f, 0.7f), disabledColor = new Color(0.5f, 0.5f, 0.5f), colorMultiplier = 1, fadeDuration = 0.08f };
            }
            else
            {
                botao.transition = Selectable.Transition.SpriteSwap;
                botao.spriteState = new SpriteState { highlightedSprite = TemaVisual.DiscoClaro, selectedSprite = TemaVisual.Disco, pressedSprite = TemaVisual.DiscoClaro };
            }
            // teclado e controle não navegam pelo HUD: espaço e Enter são do jogo
            botao.navigation = new Navigation { mode = Navigation.Mode.None };
            botao.onClick.AddListener(() => aoClicar());
            MicrointeracaoDoBotao.Em(botao);

            var img = KitDeInterface.Icone("Icone", Rect, icone);
            KitDeInterface.Ancorar((RectTransform)img.transform, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.one * tamanho * 0.56f);
            img.enabled = !arte;

            Rotulo = KitDeInterface.Texto("Rotulo", Rect, EstiloDeTexto.Legenda.Com(negrito: true), TextAnchor.MiddleCenter);
            KitDeInterface.Ancorar((RectTransform)Rotulo.transform, new Vector2(0.5f, 0), new Vector2(0, -20), new Vector2(tamanho + 20, 20));
            Rotulo.text = rotulo;

            var fundoDoSelo = KitDeInterface.Painel("Selo", Rect, TemaVisual.Negativo, false);
            fundoDoSelo.sprite = TemaVisual.Circulo;
            fundoDoSelo.raycastTarget = false;
            KitDeInterface.Ancorar((RectTransform)fundoDoSelo.transform, new Vector2(1, 1), new Vector2(4, 4), new Vector2(26, 26));
            textoDoSelo = KitDeInterface.Texto("Quantas", fundoDoSelo.transform, EstiloDeTexto.Selo, TextAnchor.MiddleCenter);
            KitDeInterface.Esticar((RectTransform)textoDoSelo.transform);
            selo = fundoDoSelo.gameObject;
            Selo(0);
        }

        public bool ComSelo => selo.activeSelf;

        public void Selo(int quantas)
        {
            if (quantas == seloMostrado) return;
            seloMostrado = quantas;
            textoDoSelo.text = RegrasDasPendencias.Selo(quantas);
            selo.SetActive(quantas > 0);
        }

        public void Destacar(bool sim)
        {
            if (arte) disco.color = sim ? Color.white : new Color(0.9f, 0.9f, 0.9f);
            else disco.sprite = sim ? TemaVisual.DiscoClaro : TemaVisual.Disco;
        }
    }
}
