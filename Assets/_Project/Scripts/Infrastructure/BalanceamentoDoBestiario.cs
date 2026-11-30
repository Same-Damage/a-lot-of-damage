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
            // mortos-vivos, insetos, plantas e piratas fantasmas, cada linhagem com um comum e um forte
            new DefinicaoDeMonstro { Id = "esqueleto", Nome = "Esqueleto", MaterialId = "osso_antigo", NomeDoMaterial = "Osso Antigo", MaterialPorVitoria = 2, MultiplicadorDeVida = 5, Cor = "#E6DCC0", Escala = 1.1f, Forma = FormaDoMonstro.MortoVivo },
            new DefinicaoDeMonstro { Id = "cavaleiro_morto", Nome = "Cavaleiro Morto", MaterialId = "osso_antigo", NomeDoMaterial = "Osso Antigo", MaterialPorVitoria = 4, MultiplicadorDeVida = 16, Cor = "#D8CCA8", Escala = 1.35f, Forma = FormaDoMonstro.CavaleiroMorto },
            new DefinicaoDeMonstro { Id = "besouro", Nome = "Besouro Couraçado", MaterialId = "carapaca", NomeDoMaterial = "Carapaça", MaterialPorVitoria = 2, MultiplicadorDeVida = 6, Cor = "#3E6FA8", Escala = 1f, Forma = FormaDoMonstro.Besouro },
            new DefinicaoDeMonstro { Id = "escorpiao", Nome = "Escorpião Gigante", MaterialId = "carapaca", NomeDoMaterial = "Carapaça", MaterialPorVitoria = 3, MultiplicadorDeVida = 10, Cor = "#B0662E", Escala = 1.2f, Forma = FormaDoMonstro.Escorpiao },
            new DefinicaoDeMonstro { Id = "planta_carnivora", Nome = "Planta Carnívora", MaterialId = "seiva_rubra", NomeDoMaterial = "Seiva Rubra", MaterialPorVitoria = 2, MultiplicadorDeVida = 3, Cor = "#C8384A", Escala = 1f, Forma = FormaDoMonstro.Planta },
            new DefinicaoDeMonstro { Id = "espinheira", Nome = "Espinheira Anciã", MaterialId = "seiva_rubra", NomeDoMaterial = "Seiva Rubra", MaterialPorVitoria = 4, MultiplicadorDeVida = 18, Cor = "#7A5A3A", Escala = 1.5f, Forma = FormaDoMonstro.Espinheira },
            new DefinicaoDeMonstro { Id = "marujo_fantasma", Nome = "Marujo Fantasma", MaterialId = "ectoplasma", NomeDoMaterial = "Ectoplasma", MaterialPorVitoria = 2, MultiplicadorDeVida = 7, Cor = "#7FD8C0", Escala = 1.1f, Forma = FormaDoMonstro.Pirata },
            new DefinicaoDeMonstro { Id = "capitao_fantasma", Nome = "Capitão Fantasma", MaterialId = "ectoplasma", NomeDoMaterial = "Ectoplasma", MaterialPorVitoria = 4, MultiplicadorDeVida = 20, Cor = "#6CC4B0", Escala = 1.4f, Forma = FormaDoMonstro.CapitaoFantasma },
        };
    }
}
