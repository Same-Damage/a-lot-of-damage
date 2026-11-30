using System;
using ALotOfDamage.Core;
using UnityEngine;

namespace ALotOfDamage.Visual
{
    // O herói do jogador na cena: um sprite com o visual do personagem ativo da conta (classe, penteado e cores).
    // Quem monta a cena passa a aparência por Aplicar
    public class HeroisDaCena : MonoBehaviour
    {
        public PersonagemVisual[] herois;

        public PersonagemVisual Heroi => herois.Length > 0 ? herois[0] : null;

        public void Aplicar(AparenciaDeHeroi aparencia)
        {
            foreach (var h in herois)
                if (h is PersonagemEmSprite s) s.UsarAparencia(aparencia);
        }
    }
}
