using ALotOfDamage.Core;
using ALotOfDamage.Visual;
using UnityEngine;
using VContainer;

namespace ALotOfDamage.World
{
    // Põe no herói da cena o visual do personagem ativo da conta (classe, penteado e cores)
    [RequireComponent(typeof(HeroisDaCena))]
    public class HeroiDoJogador : MonoBehaviour
    {
        ConsultarPersonagem personagem;

        [Inject]
        public void Construir(ConsultarPersonagem personagem) => this.personagem = personagem;

        void Start()
        {
            if (personagem != null) GetComponent<HeroisDaCena>().Aplicar(personagem.Executar().Aparencia);
        }
    }
}
