using System;

namespace ALotOfDamage.Core
{
    // Entrada na batalha em duas partes. No mapa: o golpe congela o jogo e a tela clareia até o branco,
    // e a cena troca por trás. Na arena: o branco some e a abertura explode no meio da tela (risco de luz,
    // clarão em estrela, pinceladas de tinta para os lados, anel de choque) com o grito da luta.
    public static class RegrasDaTransicao
    {
        public const float SegundosDoImpacto = 0.12f, SegundosParaClarear = 0.38f, SegundosParaRevelar = 0.15f;

        // Cada parte da abertura: quando começa e quando termina, em segundos desde a revelação da arena
        public static readonly (float Inicio, float Fim)
            Risco = (0f, 0.12f),
            Estrela = (0.08f, 0.3f),
            Pinceladas = (0.12f, 0.6f),
            Anel = (0.3f, 0.65f),
            Grito = (0.1f, 1.35f);

        public const float DuracaoDaAbertura = 1.35f;

        // Andamento (0 a 1) de uma parte no tempo t; antes do início é 0 e depois do fim é 1
        public static float Andamento((float Inicio, float Fim) parte, float t) =>
            Math.Max(0, Math.Min(1, (t - parte.Inicio) / (parte.Fim - parte.Inicio)));

        // Opacidade de quem aparece cheio e some no último terço da parte
        public static float Opacidade((float Inicio, float Fim) parte, float t)
        {
            float a = Andamento(parte, t);
            if (a <= 0 || a >= 1) return 0;
            return a < 2f / 3 ? 1 : (1 - a) * 3;
        }

        // O grito chega grande e assenta no tamanho certo em 0,15 s (o "carimbo" na tela)
        public static float EscalaDoGrito(float t)
        {
            float a = Math.Max(0, Math.Min(1, (t - Grito.Inicio) / 0.15f));
            return 1.8f - 0.8f * a;
        }

        // ---------- câmera ----------

        // Pose extra da câmera por cima da que o jogo já pôs: giro em volta do ponto que ela olha (graus),
        // aproximação (fração da distância até esse ponto), inclinação para baixo (graus) e rolagem (graus)
        public readonly struct PoseDaCamera
        {
            public readonly float Orbita, Aproximar, Baixar, Rolar;
            public PoseDaCamera(float orbita, float aproximar, float baixar, float rolar)
            {
                Orbita = orbita; Aproximar = aproximar; Baixar = baixar; Rolar = rolar;
            }
        }

        // No mapa, enquanto clareia: a câmera rola e mergulha no golpe
        public static PoseDaCamera MergulhoNoMapa(float andamento)
        {
            float a = Math.Max(0, Math.Min(1, andamento));
            float e = a * a;   // acelera, como quem é puxado para dentro da luta
            return new PoseDaCamera(30 * e, 0.5f * e, 0, 60 * e);
        }

        public const float SegundosDoGiro = 0.95f;

        // Na arena, antes da explosão: a câmera começa baixa, perto e girada de lado e varre em volta da luta
        // até o enquadramento travado, freando no fim
        public static PoseDaCamera GiroNaArena(float t)
        {
            float a = Math.Max(0, Math.Min(1, t / SegundosDoGiro));
            float falta = (1 - a) * (1 - a) * (1 - a);
            return new PoseDaCamera(160 * falta, 0.55f * falta, -12 * falta, -14 * falta);
        }

        // Tremor da câmera logo depois da explosão: forte no estouro e somindo em 0,35 s
        public static float Tremor(float tDaExplosao) =>
            tDaExplosao < 0 || tDaExplosao > 0.35f ? 0 : 0.35f * (1 - tDaExplosao / 0.35f);

        public static bool Dourada(Vantagem v) => v == Vantagem.Preventivo;

        public static string TextoDoGrito(Vantagem v) => v == Vantagem.Preventivo ? "ATAQUE PREVENTIVO!" : "À LUTA!";
    }
}
