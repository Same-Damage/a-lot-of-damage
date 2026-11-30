using UnityEngine;

namespace ALotOfDamage.World
{
    public enum TipoDeMarcador { Jogador, Monstro, Chefe, Coleta, Npc, OutroJogador, Coliseu }

    // O que aparece no mini mapa. Quem é dono do objeto esconde o marcador quando ele some (monstro derrotado, coleta esgotada)
    public class MarcadorNoMapa : MonoBehaviour
    {
        public TipoDeMarcador tipo;
        public string nome;
        public bool oculto;

        public static Color Cor(TipoDeMarcador t)
        {
            switch (t)
            {
                case TipoDeMarcador.Jogador: return Color.white;
                case TipoDeMarcador.Monstro: return new Color(0.95f, 0.3f, 0.25f);
                case TipoDeMarcador.Chefe: return new Color(0.75f, 0.15f, 0.9f);
                case TipoDeMarcador.Coleta: return new Color(0.4f, 0.95f, 0.45f);
                case TipoDeMarcador.Npc: return new Color(1f, 0.85f, 0.3f);
                case TipoDeMarcador.OutroJogador: return new Color(0.4f, 0.75f, 1f);
                default: return new Color(1f, 0.6f, 0.2f);
            }
        }

        public static float Tamanho(TipoDeMarcador t) => t == TipoDeMarcador.Jogador || t == TipoDeMarcador.Chefe || t == TipoDeMarcador.Coliseu ? 12 : 8;
    }
}
