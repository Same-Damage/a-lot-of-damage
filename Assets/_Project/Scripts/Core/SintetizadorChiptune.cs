using System;

namespace ALotOfDamage.Core
{
    // Música e sons da arena gerados por código, no estilo dos consoles de 8 bits: onda quadrada na melodia, triângulo
    // no baixo, arpejo em pulso fino e ruído na bateria. Tudo é determinístico (mesma entrada, mesmas amostras).
    // Até chegar o áudio de verdade, é isto que toca.
    public static class SintetizadorChiptune
    {
        public const int Taxa = 22050;

        // ---------- música ----------

        // Progressão em lá menor: i, VI, III, VII (lá, fá, dó, sol), dois compassos cada
        static readonly int[] Acordes = { 57, 53, 48, 55 };
        static readonly int[] Escala = { 0, 2, 3, 5, 7, 8, 10, 12, 14, 15 };

        // Melodias em graus da escala (−1 = pausa), uma nota por colcheia, 16 por compasso de 2
        static readonly int[] MelodiaDaArena =
        {
            4, -1, 4, 5, 4, 2, 0, -1, 2, -1, 3, 2, 0, -1, -1, -1,
            5, -1, 5, 7, 5, 4, 2, -1, 4, -1, 5, 4, 2, -1, 0, -1,
            7, -1, 7, 8, 7, 5, 4, -1, 5, -1, 4, 2, 4, -1, -1, -1,
            6, -1, 4, -1, 5, -1, 6, 7, 6, 4, 2, -1, 1, -1, -1, -1,
        };

        static readonly int[] MelodiaDoChefe =
        {
            0, 0, 7, 0, 6, 0, 5, 4, 0, 0, 7, 0, 8, 7, 5, -1,
            0, 0, 7, 0, 6, 0, 5, 4, 3, 4, 5, 7, 5, 4, 2, -1,
            2, 2, 9, 2, 8, 2, 7, 5, 2, 2, 9, 2, 8, 7, 5, -1,
            1, 1, 8, 1, 7, 6, 5, 4, 3, 2, 1, 0, -1, 0, -1, -1,
        };

        // chefe: fase 0, 1, 2 cada vez mais rápida e cheia; sem chefe, o tema da arena
        public static float[] Musica(bool chefe, int fase = 0)
        {
            double bpm = chefe ? 150 + fase * 12 : 128;
            var melodia = chefe ? MelodiaDoChefe : MelodiaDaArena;
            double colcheia = 60.0 / bpm / 2;
            int notas = melodia.Length;
            int n = (int)(notas * colcheia * Taxa);
            var a = new float[n];
            var rnd = new Ruido(77);

            for (int i = 0; i < notas; i++)
            {
                int inicio = (int)(i * colcheia * Taxa), dur = (int)(colcheia * Taxa);
                int acorde = Acordes[i / 16 % Acordes.Length];
                int raiz = chefe ? 45 + (i / 16 % 2 == 0 ? 0 : (i / 16 == 1 ? -1 : 2)) : acorde - 12;

                // melodia em onda quadrada, com vibrato leve e envelope de pluck
                int grau = melodia[i];
                if (grau >= 0)
                {
                    int nota = 69 + Escala[grau % Escala.Length] + (chefe && fase >= 1 ? 12 : 0);
                    Tom(a, inicio, dur * (melodia[(i + 1) % notas] < 0 ? 2 : 1), Freq(nota), 0.11f, 0.5, Onda.Quadrada, 0.3);
                    if (chefe && fase >= 2) Tom(a, inicio, dur, Freq(nota - 12), 0.06f, 0.25, Onda.Quadrada, 0.3);
                }

                // baixo em triângulo: colcheias pulsando (chefe) ou semínimas (arena)
                if (chefe || i % 2 == 0)
                    Tom(a, inicio, chefe ? dur : dur * 2, Freq(raiz - 12 + (chefe && i % 4 == 3 ? 12 : 0)), 0.2f, 0.5, Onda.Triangulo, 0.9);

                // arpejo rápido do acorde em pulso fino
                int[] arp = { 0, 3, 7, 12 };
                int passos = 4;
                for (int k = 0; k < passos; k++)
                {
                    int nota = (chefe ? raiz + 12 : acorde) + arp[(i * passos + k) % 4] + (chefe ? 0 : 0);
                    Tom(a, inicio + dur * k / passos, dur / passos, Freq(nota + 12), chefe ? 0.035f : 0.03f, 0.125, Onda.Quadrada, 1);
                }

                // bateria: bumbo nos tempos, caixa no 2 e 4, chimbal nas colcheias (e semicolcheias nas fases)
                if (i % 4 == 0 || (chefe && i % 8 == 6)) Bumbo(a, inicio);
                if (i % 8 == 4) Caixa(a, inicio, rnd);
                Chimbal(a, inicio, rnd, i % 2 == 0 ? 0.05f : 0.03f);
                if (chefe && fase >= 1) Chimbal(a, inicio + dur / 2, rnd, 0.025f);
                if (chefe && fase >= 2 && i % 16 == 15) for (int k = 0; k < 4; k++) Caixa(a, inicio + dur * k / 4, rnd, 0.6f);
            }
            Limitar(a, 0.9f);
            return a;
        }

        // ---------- sons das habilidades ----------

        // Som de cada animação, pelo tipo de efeito da etapa principal; as ultimates ganham um "braaam" grave por baixo
        public static float[] Som(AnimacaoDeHabilidade animacao)
        {
            string principal = animacao.Etapas[0].Quadros;
            foreach (var e in animacao.Etapas) if (e.Impacto) { principal = e.Quadros; break; }
            float dura = animacao.Cinematica ? 1.6f : 0.55f;
            var a = new float[(int)(dura * Taxa)];
            var rnd = new Ruido(principal.GetHashCode());
            int impacto = (int)(animacao.Impacto * Taxa);

            switch (principal)
            {
                case "corte": case "corte_pesado": case "laminas":
                    Varrida(a, impacto, 0.16f, 3000, 600, 0.5f, rnd);
                    Tom(a, impacto, (int)(0.25 * Taxa), 1760, 0.12f, 0.5, Onda.Quadrada, 0.2);
                    Tom(a, impacto, (int)(0.3 * Taxa), 2637, 0.06f, 0.5, Onda.Quadrada, 0.2);
                    if (principal == "laminas") for (int k = 1; k < 8; k++) Varrida(a, impacto + k * Taxa / 14, 0.1f, 3500, 900, 0.3f, rnd);
                    break;
                case "bola_de_fogo": case "explosao": case "meteoro":
                    Varrida(a, 0, Math.Max(0.15f, animacao.Impacto), 400, 2000, 0.25f, rnd);
                    Explosao(a, impacto, animacao.Cinematica ? 0.9f : 0.45f, rnd);
                    break;
                case "raio": case "pilar":
                    Zap(a, impacto, 0.35f, rnd);
                    Explosao(a, impacto, 0.3f, rnd);
                    break;
                case "flecha": case "chuva_de_flechas":
                    for (int k = 0; k < (principal == "flecha" ? 1 : 10); k++)
                        Varrida(a, k * Taxa / 16, 0.12f, 4000, 1500, 0.35f, rnd);
                    Tom(a, impacto, (int)(0.08 * Taxa), 180, 0.3f, 0.5, Onda.Triangulo, 0.1);
                    break;
                case "aura": case "runas":
                    for (int k = 0; k < 6; k++) Tom(a, k * Taxa / 22, Taxa / 10, Freq(69 + new[] { 0, 3, 7, 12, 15, 19 }[k]), 0.09f, 0.25, Onda.Quadrada, 0.5);
                    Varrida(a, 0, 0.4f, 300, 3000, 0.1f, rnd);
                    break;
                case "nuvem":
                    for (int k = 0; k < 7; k++) Tom(a, k * Taxa / 16, Taxa / 18, 300 + rnd.Proximo() * 500, 0.12f, 0.5, Onda.Triangulo, 0.3);
                    Varrida(a, 0, 0.4f, 800, 400, 0.12f, rnd);
                    break;
                case "sombras":
                    Varrida(a, 0, 0.2f, 500, 3500, 0.35f, rnd);
                    Varrida(a, impacto + Taxa / 10, 0.16f, 3000, 600, 0.4f, rnd);
                    Tom(a, 0, (int)(0.3 * Taxa), 110, 0.15f, 0.5, Onda.Quadrada, 0.5);
                    break;
                case "gelo":
                    for (int k = 0; k < 5; k++) Tom(a, k * Taxa / 30, Taxa / 4, Freq(88 + new[] { 0, 7, 12, 16, 19 }[k]), 0.07f, 0.5, Onda.Triangulo, 0.15);
                    Varrida(a, 0, 0.2f, 5000, 2000, 0.2f, rnd);
                    break;
                case "mandibula":
                    Explosao(a, impacto + Taxa / 30, 0.15f, rnd);
                    Tom(a, impacto, (int)(0.1 * Taxa), 90, 0.4f, 0.5, Onda.Quadrada, 0.1);
                    break;
                default: // onda de choque
                    Bumbo(a, impacto, 0.9f);
                    Explosao(a, impacto, 0.35f, rnd);
                    break;
            }
            if (animacao.Cinematica)
            {
                // subida de tensão antes do golpe e acorde grave no impacto
                Varrida(a, 0, Math.Max(0.1f, animacao.Impacto), 200, 4000, 0.15f, rnd);
                foreach (int nota in new[] { 33, 40, 45 }) Tom(a, impacto, (int)(1.1 * Taxa), Freq(nota), 0.18f, 0.5, Onda.Quadrada, 0.8);
                Bumbo(a, impacto, 1);
            }
            Limitar(a, 0.95f);
            return a;
        }

        // ---------- instrumentos ----------

        enum Onda { Quadrada, Triangulo }

        static double Freq(int midi) => 440 * Math.Pow(2, (midi - 69) / 12.0);

        // decai: 0 = nota cheia até o fim, 1 = some rápido
        static void Tom(float[] a, int inicio, int dur, double freq, float vol, double ciclo, Onda onda, double decai)
        {
            double fase = 0;
            for (int i = 0; i < dur && inicio + i < a.Length; i++)
            {
                if (inicio + i < 0) continue;
                double t = (double)i / dur;
                double env = Math.Min(1, i / (Taxa * 0.004)) * Math.Pow(1 - t, 0.5 + decai * 3) * (1 - Math.Max(0, (i - dur + Taxa * 0.004) / (Taxa * 0.004)));
                double vib = 1 + Math.Sin(i * 2 * Math.PI * 6 / Taxa) * 0.004 * t;
                fase += freq * vib / Taxa;
                double f = fase - Math.Floor(fase);
                double v = onda == Onda.Quadrada ? (f < ciclo ? 1 : -1) : 4 * Math.Abs(f - 0.5) - 1;
                a[inicio + i] += (float)(v * vol * env);
            }
        }

        static void Bumbo(float[] a, int inicio, float vol = 0.5f)
        {
            int dur = (int)(0.16 * Taxa);
            double fase = 0;
            for (int i = 0; i < dur && inicio + i < a.Length; i++)
            {
                double t = (double)i / dur;
                fase += (150 * Math.Pow(0.25, t * 3) + 40) / Taxa;
                a[inicio + i] += (float)(Math.Sin(fase * 2 * Math.PI) * vol * (1 - t) * (1 - t));
            }
        }

        static void Caixa(float[] a, int inicio, Ruido rnd, float vol = 0.25f)
        {
            int dur = (int)(0.12 * Taxa);
            for (int i = 0; i < dur && inicio + i < a.Length; i++)
            {
                double t = (double)i / dur;
                a[inicio + i] += (float)((rnd.Proximo() * 2 - 1) * vol * Math.Pow(1 - t, 2) + Math.Sin(i * 2 * Math.PI * 190 / Taxa) * vol * 0.5 * (1 - t));
            }
        }

        static void Chimbal(float[] a, int inicio, Ruido rnd, float vol)
        {
            int dur = (int)(0.03 * Taxa);
            float anterior = 0;
            for (int i = 0; i < dur && inicio + i < a.Length; i++)
            {
                float r = (float)(rnd.Proximo() * 2 - 1);
                a[inicio + i] += (r - anterior) * vol * (1 - (float)i / dur);   // diferença = só o agudo
                anterior = r;
            }
        }

        // Ruído com filtro que corre de uma frequência a outra (whoosh)
        static void Varrida(float[] a, int inicio, float dura, double de, double para, float vol, Ruido rnd)
        {
            int dur = (int)(dura * Taxa);
            double y = 0;
            for (int i = 0; i < dur && inicio + i < a.Length; i++)
            {
                if (inicio + i < 0) continue;
                double t = (double)i / dur;
                double corte = de + (para - de) * t;
                double k = Math.Min(1, corte / Taxa * 2 * Math.PI);
                y += (rnd.Proximo() * 2 - 1 - y) * k;
                a[inicio + i] += (float)(y * vol * Math.Sin(Math.PI * t) * 1.5);
            }
        }

        // Estouro: ruído grave que decai devagar, com um pulo de grave no começo
        static void Explosao(float[] a, int inicio, float dura, Ruido rnd)
        {
            int dur = (int)(dura * Taxa);
            double y = 0;
            for (int i = 0; i < dur && inicio + i < a.Length; i++)
            {
                double t = (double)i / dur;
                y += (rnd.Proximo() * 2 - 1 - y) * (0.25 * (1 - t) + 0.03);
                a[inicio + i] += (float)(y * 0.9 * Math.Pow(1 - t, 1.5));
            }
            Bumbo(a, inicio, 0.6f);
        }

        // Choque elétrico: quadrada que despenca de tom misturada com estalos
        static void Zap(float[] a, int inicio, float dura, Ruido rnd)
        {
            int dur = (int)(dura * Taxa);
            double fase = 0;
            for (int i = 0; i < dur && inicio + i < a.Length; i++)
            {
                double t = (double)i / dur;
                fase += (1800 * Math.Pow(0.1, t) + 60) / Taxa;
                double q = fase - Math.Floor(fase) < 0.5 ? 1 : -1;
                double estalo = rnd.Proximo() < 0.08 ? rnd.Proximo() * 2 - 1 : 0;
                a[inicio + i] += (float)((q * 0.15 + estalo * 0.4) * (1 - t));
            }
        }

        static void Limitar(float[] a, float teto)
        {
            float pico = 0;
            foreach (var v in a) pico = Math.Max(pico, Math.Abs(v));
            if (pico <= teto) return;
            float k = teto / pico;
            for (int i = 0; i < a.Length; i++) a[i] *= k;
        }

        sealed class Ruido
        {
            uint estado;
            public Ruido(int semente) => estado = (uint)semente * 2654435761u + 1;
            public double Proximo()
            {
                estado ^= estado << 13;
                estado ^= estado >> 17;
                estado ^= estado << 5;
                return (estado & 0xFFFFFF) / (double)0x1000000;
            }
        }
    }
}
