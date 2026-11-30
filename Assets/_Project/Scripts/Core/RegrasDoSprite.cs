using System;

namespace ALotOfDamage.Core
{
    // Lado é desenhado olhando para a direita; para a esquerda o sprite é espelhado
    public enum DirecaoDoSprite { Frente, Costas, Lado }

    public enum PoseDoSprite { Parado, Andar, Golpe, Dano }

    public readonly struct OlharDoSprite
    {
        public readonly DirecaoDoSprite Direcao;
        public readonly bool Espelhar;
        public OlharDoSprite(DirecaoDoSprite direcao, bool espelhar) { Direcao = direcao; Espelhar = espelhar; }
    }

    // Animação dos sprites em pixel art: qual desenho mostrar para a direção, a pose e o tempo, e o balanço do vento
    public static class RegrasDoSprite
    {
        public const int PassosDoVento = 4;

        static readonly int[] quadros = { 2, 4, 3, 1 };
        static readonly int[] inicio = { 0, 2, 6, 9 };
        const int PorDirecao = 10;

        public static int TotalDeQuadros => PorDirecao * 3;

        public static int Quadros(PoseDoSprite pose) => quadros[(int)pose];

        // Posição do quadro na lista de todos os desenhos de uma entidade (direção, depois pose, depois quadro)
        public static int Indice(DirecaoDoSprite direcao, PoseDoSprite pose, int quadro) =>
            (int)direcao * PorDirecao + inicio[(int)pose] + Math.Max(0, Math.Min(quadro, Quadros(pose) - 1));

        public static float QuadrosPorSegundo(PoseDoSprite pose) => pose == PoseDoSprite.Parado ? 2f : 8f;

        // Parado e andar repetem em ciclo
        public static int Quadro(PoseDoSprite pose, float tempo)
        {
            int n = Quadros(pose);
            int q = (int)Math.Floor(Math.Max(0, tempo) * QuadrosPorSegundo(pose));
            return q % n;
        }

        // Golpe segue o progresso (0 a 1) e fica no último quadro
        public static int QuadroDoGolpe(float progresso)
        {
            int n = Quadros(PoseDoSprite.Golpe);
            return Math.Max(0, Math.Min(n - 1, (int)Math.Floor(progresso * n)));
        }

        // Direção do desenho para quem anda em (x, z) no mundo, vista pela câmera com esse giro (graus em torno de y)
        public static OlharDoSprite Direcao(float x, float z, float giroDaCamera)
        {
            double angulo = Math.Atan2(x, z) * 180 / Math.PI - giroDaCamera;
            angulo = ((angulo % 360) + 540) % 360 - 180;   // entre -180 e 180
            if (Math.Abs(angulo) <= 45) return new OlharDoSprite(DirecaoDoSprite.Costas, false);
            if (Math.Abs(angulo) >= 135) return new OlharDoSprite(DirecaoDoSprite.Frente, false);
            return new OlharDoSprite(DirecaoDoSprite.Lado, angulo < 0);
        }

        // Os desenhos de uma entidade na ordem do Indice
        public static DesenhoEmPixels[] TodosOsQuadros(Func<DirecaoDoSprite, PoseDoSprite, int, DesenhoEmPixels> desenhar)
        {
            var quadros = new DesenhoEmPixels[TotalDeQuadros];
            foreach (DirecaoDoSprite d in Enum.GetValues(typeof(DirecaoDoSprite)))
            foreach (PoseDoSprite p in Enum.GetValues(typeof(PoseDoSprite)))
                for (int q = 0; q < Quadros(p); q++)
                    quadros[Indice(d, p, q)] = desenhar(d, p, q);
            return quadros;
        }

        // Balanço da copa em pixels, em degraus (0, +a, 0, -a); a fase desencontra uma planta da outra
        public static int Vento(int passo, int fase, int amplitude)
        {
            int p = ((passo + fase) % PassosDoVento + PassosDoVento) % PassosDoVento;
            return p == 1 ? amplitude : p == 3 ? -amplitude : 0;
        }
    }

    // Estado da animação de quem tem sprite (herói, monstro, follower): para onde olha, se anda, golpe e dano.
    // O tempo entra por parâmetro; quem desenha só pede o Indice do quadro
    public sealed class AnimacaoDoSprite
    {
        public const float DuracaoDoDano = 0.25f;

        public bool Andando { get; set; }
        public float Desfase { get; set; }
        public DirecaoDoSprite Direcao { get; private set; } = DirecaoDoSprite.Frente;
        public bool Espelhar { get; private set; }

        float inicioDoGolpe = float.NegativeInfinity, duracaoDoGolpe = 1, fimDoDano = float.NegativeInfinity;
        float olharX, olharZ;   // para onde olha no mundo; zero = ainda não olhou para lugar nenhum

        // Vira para quem anda em (x, z); parado mantém a direção de antes
        public void Olhar(float x, float z, float giroDaCamera)
        {
            if (x * x + z * z < 1e-6f) return;
            olharX = x;
            olharZ = z;
            Girar(giroDaCamera);
        }

        // A câmera girou: o desenho muda, mas ele continua olhando para o mesmo lado do mundo
        public void Girar(float giroDaCamera)
        {
            if (olharX * olharX + olharZ * olharZ < 1e-6f) return;
            var o = RegrasDoSprite.Direcao(olharX, olharZ, giroDaCamera);
            Direcao = o.Direcao;
            Espelhar = o.Espelhar;
        }

        public void Golpear(float agora, float duracao)
        {
            inicioDoGolpe = agora;
            duracaoDoGolpe = Math.Max(0.05f, duracao);
        }

        public void Ferir(float agora) => fimDoDano = agora + DuracaoDoDano;

        public bool Golpeando(float agora) => agora >= inicioDoGolpe && agora < inicioDoGolpe + duracaoDoGolpe;

        public PoseDoSprite Pose(float agora) =>
            agora < fimDoDano ? PoseDoSprite.Dano
            : Golpeando(agora) ? PoseDoSprite.Golpe
            : Andando ? PoseDoSprite.Andar : PoseDoSprite.Parado;

        // Para quem é uma imagem só (sem quadros): avanço em metros para onde olha e escala da altura
        public (float Avanco, float Altura) Movimento(float agora)
        {
            switch (Pose(agora))
            {
                case PoseDoSprite.Dano: return (-0.2f, 0.94f);
                case PoseDoSprite.Golpe:
                    double p = (agora - inicioDoGolpe) / duracaoDoGolpe;
                    return ((float)Math.Sin(p * Math.PI) * 0.6f, 1f);
                default: return (0f, 1f + 0.015f * (float)Math.Sin((agora + Desfase) * Math.PI));
            }
        }

        public int Indice(float agora)
        {
            var pose = Pose(agora);
            int quadro = pose == PoseDoSprite.Golpe ? RegrasDoSprite.QuadroDoGolpe((agora - inicioDoGolpe) / duracaoDoGolpe)
                : pose == PoseDoSprite.Dano ? 0
                : RegrasDoSprite.Quadro(pose, agora + Desfase);
            return RegrasDoSprite.Indice(Direcao, pose, quadro);
        }
    }
}
