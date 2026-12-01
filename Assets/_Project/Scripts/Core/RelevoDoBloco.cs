using System;
using System.Collections.Generic;

namespace ALotOfDamage.Core
{
    // Os valores são os gravados no terreno_campos.bytes, lido da pintura do mundo
    public enum Terreno { Grama, Trilha, Agua, Areia, Mata, Montanha, RochaEscura, Pantano, Lava }

    // Terreno de um bloco: o pedaço da pintura do mundo que cabe nele, em metros, com o centro na origem
    // e o norte em +Z. Como todos saem da mesma grade, rios, trilhas e montanhas continuam de um bloco no outro
    public class RelevoDoBloco
    {
        public const int CelulasPorBloco = 64;
        public const int LadoDaGrade = CelulasPorBloco * MapaDosCamposVerdes.Lado;
        public const float AlturaDaMontanha = 10;
        const float MargemDaChegada = 10;

        readonly byte[] grade;
        public readonly int Coluna, Linha;
        public readonly float Lado = 240;

        public RelevoDoBloco(byte[] grade, int coluna, int linha)
        {
            this.grade = grade;
            Coluna = coluna;
            Linha = linha;
        }

        // posição na grade (em células) de um ponto do bloco
        float GradeX(float x) => (Coluna + x / Lado + 0.5f) * CelulasPorBloco;
        float GradeY(float z) => (Linha + 0.5f - z / Lado) * CelulasPorBloco;

        Terreno Celula(int x, int y)
        {
            x = Math.Max(0, Math.Min(LadoDaGrade - 1, x));
            y = Math.Max(0, Math.Min(LadoDaGrade - 1, y));
            return (Terreno)grade[y * LadoDaGrade + x];
        }

        public Terreno Tipo(float x, float z) => Celula((int)Math.Floor(GradeX(x)), (int)Math.Floor(GradeY(z)));

        // só a montanha tem altura; entre os centros das células a subida é um paredão
        public float Altura(float x, float z)
        {
            float gx = GradeX(x) - 0.5f, gy = GradeY(z) - 0.5f;
            int i = (int)Math.Floor(gx), j = (int)Math.Floor(gy);
            float tx = gx - i, ty = gy - j;
            float H(int a, int b) => Celula(a, b) == Terreno.Montanha ? AlturaDaMontanha : 0;
            float cima = H(i, j) + (H(i + 1, j) - H(i, j)) * tx;
            float baixo = H(i, j + 1) + (H(i + 1, j + 1) - H(i, j + 1)) * tx;
            return cima + (baixo - cima) * ty;
        }

        // Onde se chega ao entrar pelo lado d: na mesma altura da borda por onde se saiu (em metros),
        // ou no chão livre mais perto dela
        public (float X, float Z) Chegada(Direcao d, float aoLongo = 0)
        {
            float meio = Lado / 2, dentro = meio - MargemDaChegada;
            bool vertical = d == Direcao.Leste || d == Direcao.Oeste;
            float sinal = d == Direcao.Leste || d == Direcao.Norte ? 1 : -1;
            for (float recuo = 0; recuo < Lado - MargemDaChegada; recuo += 8)
            for (float passo = 0; passo < Lado; passo += 2)
            foreach (int lado in new[] { 1, -1 })
            {
                float a = aoLongo + passo * lado, b = (dentro - recuo) * sinal;
                if (Math.Abs(a) > dentro) continue;
                float x = vertical ? b : a, z = vertical ? a : b;
                if (Livre(x, z)) return (x, z);
            }
            return (0, 0);
        }

        // Lugares de chão livre (grama, trilha ou areia, longe dos paredões e da beira) para monstros e coleta,
        // afastados entre si; a mesma semente dá sempre os mesmos lugares
        public List<(float X, float Z)> Lugares(int quantidade, int semente, float distancia = 10)
        {
            var sorteio = new Random(semente * 131 + Linha * MapaDosCamposVerdes.Lado + Coluna);
            var lugares = new List<(float X, float Z)>(quantidade);
            float dentro = Lado / 2 - 15;
            for (int tentativa = 0; tentativa < 4000 && lugares.Count < quantidade; tentativa++)
            {
                float x = ((float)sorteio.NextDouble() * 2 - 1) * dentro, z = ((float)sorteio.NextDouble() * 2 - 1) * dentro;
                var tipo = Tipo(x, z);
                if ((tipo != Terreno.Grama && tipo != Terreno.Trilha && tipo != Terreno.Areia) || !Livre(x, z)) continue;
                bool perto = false;
                foreach (var l in lugares)
                    if ((l.X - x) * (l.X - x) + (l.Z - z) * (l.Z - z) < distancia * distancia) { perto = true; break; }
                if (!perto) lugares.Add((x, z));
            }
            return lugares;
        }

        bool Livre(float x, float z) =>
            Altura(x, z) == 0 && Altura(x + 2, z) == 0 && Altura(x - 2, z) == 0 && Altura(x, z + 2) == 0 && Altura(x, z - 2) == 0;
    }
}
