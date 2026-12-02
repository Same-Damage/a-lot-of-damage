using ALotOfDamage.Core;
using ALotOfDamage.UI;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace ALotOfDamage.World
{
    // Dentro do salão a vida guardada volta aos poucos (7 min do zero ao cheio). Só conta com o jogo aberto:
    // o tempo de um quadro é limitado, então voltar de segundo plano não cura de uma vez
    public class DescansoNaTaverna : MonoBehaviour
    {
        const float Intervalo = 1f, MaximoPorQuadro = 0.5f;

        DescansarNaTaverna descansar;
        Text texto;
        Barra barra;
        float acumulado, mostrada = -1;
        double fracao;

        [Inject]
        public void Construir(DescansarNaTaverna descansar) => this.descansar = descansar;

        void Start()
        {
            var canvas = KitDeInterface.Canvas();
            var placa = KitDeInterface.Placa("Descanso", canvas);
            KitDeInterface.Ancorar(placa, new Vector2(0.5f, 1), new Vector2(0, -84), new Vector2(520, 64));
            texto = KitDeInterface.Texto("Vida", placa, EstiloDeTexto.Legenda, TextAnchor.UpperCenter);
            KitDeInterface.Ancorar((RectTransform)texto.transform, new Vector2(0.5f, 1), new Vector2(0, -6), new Vector2(500, 24));
            barra = KitDeInterface.NovaBarra("Barra da vida", placa, TemaVisual.Vida);
            KitDeInterface.Ancorar(barra.Rect, new Vector2(0.5f, 0), new Vector2(0, 8), new Vector2(480, 18));
            fracao = descansar.Executar(0);
            Mostrar();
        }

        void Update()
        {
            acumulado += Mathf.Min(Time.unscaledDeltaTime, MaximoPorQuadro);
            if (acumulado < Intervalo) return;
            fracao = descansar.Executar(acumulado);
            acumulado = 0;
            Mostrar();
        }

        void Mostrar()
        {
            float f = (float)fracao;
            if (Mathf.Approximately(f, mostrada)) return;
            mostrada = f;
            int falta = Mathf.CeilToInt((float)RegrasDaVidaGuardada.SegundosParaCurar(fracao));
            texto.text = f >= 1 ? "Vida cheia: pronto para a próxima batalha" : $"Descansando · vida {f * 100:0}% · cheia em {falta / 60}:{falta % 60:00}";
            barra.Definir(f);
        }
    }
}
