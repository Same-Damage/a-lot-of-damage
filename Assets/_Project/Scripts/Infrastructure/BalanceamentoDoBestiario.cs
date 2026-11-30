using System.Collections.Generic;
using ALotOfDamage.Core;
using UnityEngine;

namespace ALotOfDamage.Infrastructure
{
    // Monstros, materiais que dropam e bônus do bestiário. O asset fica em Data/Resources/BalanceamentoDoBestiario.
    [CreateAssetMenu(menuName = "A Lot of Damage/Balanceamento do Bestiário")]
    public class BalanceamentoDoBestiario : Balanceamento<BalanceamentoDoBestiario>
    {
        public ParametrosDoBestiario parametros = new ParametrosDoBestiario();
        public List<DefinicaoDeMonstro> monstros = Padrao();

        public static List<DefinicaoDeMonstro> Padrao() => new List<DefinicaoDeMonstro>
        {
            new DefinicaoDeMonstro { Id = "slime", Nome = "Slime", MaterialId = "gosma", NomeDoMaterial = "Gosma", MaterialPorVitoria = 2, MultiplicadorDeVida = 1, Cor = "#4CE64C", Escala = 0.8f, Forma = FormaDoMonstro.Gosma },
            new DefinicaoDeMonstro { Id = "lobo", Nome = "Lobo", MaterialId = "presa", NomeDoMaterial = "Presa", MaterialPorVitoria = 2, MultiplicadorDeVida = 4, Cor = "#9999A6", Escala = 1f, Forma = FormaDoMonstro.Quadrupede },
            new DefinicaoDeMonstro { Id = "golem", Nome = "Golem", MaterialId = "pedra_runica", NomeDoMaterial = "Pedra Rúnica", MaterialPorVitoria = 3, MultiplicadorDeVida = 20, Cor = "#8C5933", Escala = 1.6f, Forma = FormaDoMonstro.Golem },
            new DefinicaoDeMonstro { Id = "harpia", Nome = "Harpia", MaterialId = "pena_de_tempestade", NomeDoMaterial = "Pena de Tempestade", MaterialPorVitoria = 2, MultiplicadorDeVida = 8, Cor = "#B07A44", Escala = 1.4f, Forma = FormaDoMonstro.Ave },
            new DefinicaoDeMonstro { Id = "nuvem_viva", Nome = "Nuvem Viva", MaterialId = "vapor_celeste", NomeDoMaterial = "Vapor Celeste", MaterialPorVitoria = 2, MultiplicadorDeVida = 12, Cor = "#C9DDF2", Escala = 1.7f, Forma = FormaDoMonstro.Elemental },
        };
    }
}
