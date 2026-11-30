using ALotOfDamage.Core;
using ALotOfDamage.Visual;
using UnityEngine;
using VContainer;

namespace ALotOfDamage.World
{
    // Mostra nos heróis em sprite a arma equipada (ConsultarVisualDoHeroi): sem item a mão fica vazia; com item, cor da raridade, mais clara com o refino.
    // Confere de tempos em tempos, porque o equipamento muda pelo inventário e pela forja.
    public class BrilhoDasArmas : MonoBehaviour
    {
        public float intervalo = 0.5f;

        ConsultarVisualDoHeroi consulta;
        PersonagemEmSprite[] herois;
        float proximaConsulta;
        VisualDoHeroi atual;

        // Muda a cada troca do visual: quem copia o herói (a vitrine do inventário) sabe que precisa copiar de novo
        public int Versao { get; private set; }

        [Inject]
        public void Construir(ConsultarVisualDoHeroi consulta) => this.consulta = consulta;

        void Start() => herois = GetComponentsInChildren<PersonagemEmSprite>(true);

        void Update()
        {
            if (consulta == null || Time.unscaledTime < proximaConsulta) return;
            proximaConsulta = Time.unscaledTime + intervalo;
            var v = consulta.Executar();
            if (Versao > 0 && v.Equals(atual)) return;
            atual = v;
            Versao++;
            foreach (var h in herois) Aplicar(h, v);
        }

        // Também usado nas cópias do herói (a cópia não leva o MaterialPropertyBlock)
        public void AplicarEm(GameObject raiz)
        {
            foreach (var h in raiz.GetComponentsInChildren<PersonagemEmSprite>(true)) Aplicar(h, atual);
        }

        static void Aplicar(PersonagemEmSprite h, VisualDoHeroi v)
        {
            ColorUtility.TryParseHtmlString(RegrasDosItens.CorDaRaridade(v.RaridadeDaArma), out var cor);
            h.MostrarArma(v.TemArma, cor, v.Brilho, v.EvolucaoDaArma);
        }
    }
}
