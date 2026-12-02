using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ALotOfDamage.UI
{
    // Aviso "F: ..." no pé da tela quando o herói está perto de algo (NPC, porta, mesa). F, A no controle ou tocar no aviso
    public class AvisoDeInteracao
    {
        readonly Button botao;
        readonly Text rotulo;
        string texto;

        public AvisoDeInteracao(RectTransform canvas, Action aoUsar, float altura = 260)
        {
            botao = KitDeInterface.Botao("Aviso", canvas, "", aoUsar, EstiloDeTexto.Corpo);
            KitDeInterface.Ancorar((RectTransform)botao.transform, new Vector2(0.5f, 0), new Vector2(0, altura), new Vector2(380, 52));
            rotulo = botao.GetComponentInChildren<Text>();
            botao.gameObject.SetActive(false);
        }

        public bool Visivel => botao && botao.gameObject.activeSelf;

        // null esconde
        public void Mostrar(string novo)
        {
            if (!botao) return;
            bool ver = !string.IsNullOrEmpty(novo);
            if (botao.gameObject.activeSelf != ver) botao.gameObject.SetActive(ver);
            if (ver && novo != texto) rotulo.text = texto = novo;
        }

        // Apertou a tecla de usar neste quadro (o toque vai pelo próprio botão)
        public bool Apertou()
        {
            if (!Visivel) return false;
            var k = KitDeInterface.Teclado;
            return (k != null && k.fKey.wasPressedThisFrame) || (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);
        }

        public void Destruir()
        {
            if (botao) UnityEngine.Object.Destroy(botao.gameObject);
        }
    }
}
