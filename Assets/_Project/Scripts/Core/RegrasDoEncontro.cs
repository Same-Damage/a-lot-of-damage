using System;

namespace ALotOfDamage.Core
{
    public enum Vantagem { Normal, Preventivo }

    // Só o jogador começa a batalha: os monstros vagam e não perseguem. Atacar pelas costas (sem ser visto) é preventivo
    public static class RegrasDoEncontro
    {
        // O monstro ataca a primeira vez logo no começo da luta, para sempre mostrar o golpe; os seguintes seguem o intervalo
        public const float SegundosAteOPrimeiroAtaque = 1.2f;

        // Valor inicial do contador de ataque do inimigo, que conta até o intervalo
        public static float ContadorInicialDoAtaque(float intervalo) => Math.Max(0, intervalo - SegundosAteOPrimeiroAtaque);

        // (olharX, olharZ) é para onde o monstro olha; (paraOJogadorX, paraOJogadorZ) vai do monstro até o jogador
        public static Vantagem AoAtacar(float olharX, float olharZ, float paraOJogadorX, float paraOJogadorZ)
        {
            if (olharX * olharX + olharZ * olharZ < 1e-6f) return Vantagem.Preventivo;
            return olharX * paraOJogadorX + olharZ * paraOJogadorZ < 0 ? Vantagem.Preventivo : Vantagem.Normal;
        }

        // Monstro derrotado volta ao mapa depois de um tempo, para o bestiário poder ser completado
        public static bool Renasceu(float momentoDaDerrota, float agora, float segundosParaRenascer) =>
            agora - momentoDaDerrota >= segundosParaRenascer;
    }
}
