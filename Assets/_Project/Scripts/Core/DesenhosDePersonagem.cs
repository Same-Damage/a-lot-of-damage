using System;
using System.Collections.Generic;

namespace ALotOfDamage.Core
{
    // Picareta: só na mão durante a mineração dos veios, no lugar da arma da classe
    public enum TipoDeArma { Espada, Arco, Adaga, Cajado, Lanca, Picareta }

    public enum Penteado { Curto, Longo, Capuz, Chapeu }

    // Aparência provisória de cada herói em pixel art (até chegar a arte feita à mão). Id é o nome salvo em Progresso.HeroiId
    public sealed class AparenciaDeHeroi
    {
        public string Id;
        public TipoDeArma Arma;
        public Penteado Penteado;
        public bool Tunica;                      // roupa longa que cobre as pernas
        public string Pele = "#F0C8A0", Cabelo, Roupa, Segunda, Detalhe = "#E8C060";
    }

    public static class AparenciasDosHerois
    {
        public static readonly IReadOnlyList<AparenciaDeHeroi> Todas = new[]
        {
            new AparenciaDeHeroi { Id = "Cavaleiro", Arma = TipoDeArma.Espada, Penteado = Penteado.Curto, Cabelo = "#C0502A", Roupa = "#B8C0CC", Segunda = "#4A3A5A" },
            new AparenciaDeHeroi { Id = "Arqueira", Arma = TipoDeArma.Arco, Penteado = Penteado.Longo, Cabelo = "#E8C46A", Roupa = "#4F8A4C", Segunda = "#6B4A2E" },
            new AparenciaDeHeroi { Id = "Ladino", Arma = TipoDeArma.Adaga, Penteado = Penteado.Capuz, Cabelo = "#4A3A6A", Roupa = "#3A3550", Segunda = "#2A2A35", Pele = "#E0B890" },
            new AparenciaDeHeroi { Id = "Mago", Arma = TipoDeArma.Cajado, Penteado = Penteado.Chapeu, Tunica = true, Cabelo = "#3A5AB0", Roupa = "#4466CC", Segunda = "#2A3A7A" },
            new AparenciaDeHeroi { Id = "Lanceiro", Arma = TipoDeArma.Lanca, Penteado = Penteado.Curto, Cabelo = "#2A2020", Roupa = "#A83A30", Segunda = "#5A4030", Pele = "#D8A880" },
        };

        // NPCs da cidade (os das missões diárias): mesmo desenho dos heróis, sem virar herói jogável
        public static readonly IReadOnlyList<AparenciaDeHeroi> Npcs = new[]
        {
            new AparenciaDeHeroi { Id = "Capitã Marina", Arma = TipoDeArma.Espada, Penteado = Penteado.Longo, Cabelo = "#2A3A5A", Roupa = "#2E5E9A", Segunda = "#E8DCC0" },
            new AparenciaDeHeroi { Id = "Alquimista Vex", Arma = TipoDeArma.Cajado, Penteado = Penteado.Capuz, Tunica = true, Cabelo = "#6A3A8A", Roupa = "#5A8A4A", Segunda = "#3A2A4A" },
            new AparenciaDeHeroi { Id = "Ferreira Brunhilda", Arma = TipoDeArma.Espada, Penteado = Penteado.Longo, Cabelo = "#C8A040", Roupa = "#6A4A3A", Segunda = "#3A3A3A", Pele = "#E8B890" },
            new AparenciaDeHeroi { Id = "Engenheiro Tobias", Arma = TipoDeArma.Adaga, Penteado = Penteado.Curto, Cabelo = "#5A3A20", Roupa = "#C08A3A", Segunda = "#4A4A5A" },
        };

        // Gente do salão da taverna da praça: taverneiro, bardo, dançarina, garçonete e os fregueses de sempre
        public static readonly IReadOnlyList<AparenciaDeHeroi> NpcsDaTaverna = new[]
        {
            new AparenciaDeHeroi { Id = "Taverneiro Bartolo", Arma = TipoDeArma.Adaga, Penteado = Penteado.Curto, Cabelo = H(PaletaDoJogo.Couro), Roupa = H(PaletaDoJogo.Pergaminho), Segunda = H(PaletaDoJogo.Madeira), Pele = H(PaletaDoJogo.Areia) },
            new AparenciaDeHeroi { Id = "Bardo Lírio", Arma = TipoDeArma.Cajado, Penteado = Penteado.Chapeu, Cabelo = H(PaletaDoJogo.Cobre), Roupa = H(PaletaDoJogo.Lavanda), Segunda = H(PaletaDoJogo.Vinho) },
            new AparenciaDeHeroi { Id = "Dançarina Safira", Arma = TipoDeArma.Adaga, Penteado = Penteado.Longo, Tunica = true, Cabelo = H(PaletaDoJogo.Noite), Roupa = H(PaletaDoJogo.Ferrugem), Segunda = H(PaletaDoJogo.Mostarda) },
            new AparenciaDeHeroi { Id = "Garçonete Pipa", Arma = TipoDeArma.Adaga, Penteado = Penteado.Longo, Cabelo = H(PaletaDoJogo.Areia), Roupa = H(PaletaDoJogo.Pinho), Segunda = H(PaletaDoJogo.Pergaminho) },
            new AparenciaDeHeroi { Id = "Velho Gusmão", Arma = TipoDeArma.Adaga, Penteado = Penteado.Capuz, Cabelo = H(PaletaDoJogo.Pedra), Roupa = H(PaletaDoJogo.Oliva), Segunda = H(PaletaDoJogo.Couro), Pele = H(PaletaDoJogo.Cobre) },
            new AparenciaDeHeroi { Id = "Marujo Tonho", Arma = TipoDeArma.Adaga, Penteado = Penteado.Curto, Cabelo = H(PaletaDoJogo.Breu), Roupa = H(PaletaDoJogo.Mar), Segunda = H(PaletaDoJogo.Pergaminho) },
        };

        static string H(int rgb) => PaletaDoJogo.Hex(rgb);

        // O vilão da história (aparece na abertura): armadura escura, capuz e lança
        public static readonly AparenciaDeHeroi ReiCaido = new AparenciaDeHeroi
        {
            Id = "Rei Caído", Arma = TipoDeArma.Lanca, Penteado = Penteado.Capuz, Tunica = true,
            Cabelo = "#2A1A2A", Roupa = "#3A2A3A", Segunda = "#1A1A22", Pele = "#B8A8B0", Detalhe = "#C83A3A",
        };

        // Id desconhecido cai no primeiro herói
        public static AparenciaDeHeroi Por(string id)
        {
            foreach (var a in Todas) if (a.Id == id) return a;
            foreach (var a in Npcs) if (a.Id == id) return a;
            foreach (var a in NpcsDaTaverna) if (a.Id == id) return a;
            return Todas[0];
        }
    }

    // Herói em pixel art (32 x 40): pernas, tronco, braço da arma, cabeça e arma, com luz da esquerda e contorno.
    // Frente e costas usam a mesma pose espelhada; de lado, olhando para a direita
    public static class DesenhosDePersonagem
    {
        public const int Largura = 32, Altura = 40;

        public static DesenhoEmPixels Criar(AparenciaDeHeroi a, bool comArma, DirecaoDoSprite direcao, PoseDoSprite pose, int quadro)
        {
            var s = new DesenhoEmPixels(Largura, Altura);
            int bob = pose == PoseDoSprite.Andar ? (quadro % 2 == 1 ? 1 : 0) : pose == PoseDoSprite.Parado && quadro == 1 ? -1 : 0;
            bool dano = pose == PoseDoSprite.Dano;
            int dx = dano ? -1 : pose == PoseDoSprite.Golpe && quadro == 1 && direcao == DirecaoDoSprite.Lado ? 1 : 0;

            if (direcao == DirecaoDoSprite.Lado) PernasDeLado(s, a, pose, quadro);
            else PernasDeFrente(s, a, pose, quadro);

            Tronco(s, a, direcao, bob, dx);
            BracoLivre(s, direcao, pose, quadro, bob, dx);
            Cabeca(s, a, direcao, 16 + dx, 26 + bob - (dano ? 1 : 0), dano);

            var (hx, hy, angulo) = Mao(direcao, pose, quadro);
            hy += bob;
            hx += dx;
            int ombroX = direcao == DirecaoDoSprite.Lado ? 17 : direcao == DirecaoDoSprite.Frente ? 21 : 10;
            s.Linha(ombroX + dx, 18 + bob, hx, hy, Tons.Base, 2);
            if (comArma) Arma(s, a.Arma, hx, hy, angulo, pose == PoseDoSprite.Golpe && quadro == 1);
            s.Retangulo(hx, hy - 1, hx + 1, hy, Tons.Pele);

            s.Contornar();
            return s;
        }

        static void PernasDeFrente(DesenhoEmPixels s, AparenciaDeHeroi a, PoseDoSprite pose, int q)
        {
            int abre = pose == PoseDoSprite.Golpe ? 1 : 0;
            int ergueE = pose == PoseDoSprite.Andar && q == 0 ? 1 : 0, ergueD = pose == PoseDoSprite.Andar && q == 2 ? 1 : 0;
            if (a.Tunica)
            {
                int balanco = pose == PoseDoSprite.Andar ? (q == 0 ? -1 : q == 2 ? 1 : 0) : 0;
                s.Retangulo(13 - abre, ergueE, 14 - abre, 1 + ergueE, Tons.SegundaSombra);
                s.Retangulo(17 + abre, ergueD, 18 + abre, 1 + ergueD, Tons.SegundaSombra);
                for (int y = 1; y <= 10; y++)
                {
                    int meia = 5 + (10 - y) / 3;
                    s.Retangulo(16 - meia + balanco, y, 15 + meia + balanco, y, Tons.Base);
                }
                s.Trocar(19, 1, 31, 10, Tons.Base, Tons.BaseSombra);
                return;
            }
            s.Retangulo(12 - abre, ergueE, 14 - abre, 9, Tons.Segunda);
            s.Retangulo(17 + abre, ergueD, 19 + abre, 9, Tons.SegundaSombra);
            s.Retangulo(12 - abre, ergueE, 14 - abre, ergueE + 1, Tons.SegundaSombra);
            s.Retangulo(17 + abre, ergueD, 19 + abre, ergueD + 1, Tons.Contorno);
        }

        static void PernasDeLado(DesenhoEmPixels s, AparenciaDeHeroi a, PoseDoSprite pose, int q)
        {
            // pé de trás e pé da frente
            int tras, frente;
            switch (pose)
            {
                case PoseDoSprite.Andar: tras = q == 0 ? 13 : q == 2 ? 19 : 15; frente = q == 0 ? 19 : q == 2 ? 13 : 17; break;
                case PoseDoSprite.Golpe: tras = q == 1 ? 12 : 13; frente = q == 1 ? 21 : 19; break;
                default: tras = 15; frente = 17; break;
            }
            Perna(s, tras, Tons.SegundaSombra);
            Perna(s, frente, Tons.Segunda);
            if (a.Tunica)
            {
                for (int y = 1; y <= 10; y++)
                {
                    int meia = 3 + (10 - y) / 3;
                    s.Retangulo(16 - meia, y, 16 + meia, y, Tons.Base);
                }
                s.Trocar(18, 1, 31, 10, Tons.Base, Tons.BaseSombra);
            }
        }

        static void Perna(DesenhoEmPixels s, int pe, byte tom)
        {
            s.Linha(15, 9, pe - 1, 2, tom, 3);
            s.Retangulo(pe - 1, 0, pe + 1, 1, Tons.SegundaSombra);
        }

        static void Tronco(DesenhoEmPixels s, AparenciaDeHeroi a, DirecaoDoSprite d, int bob, int dx)
        {
            bool lado = d == DirecaoDoSprite.Lado;
            int x0 = (lado ? 13 : 11) + dx, x1 = (lado ? 19 : 20) + dx;
            s.Retangulo(x0, 10 + bob, x1, 19 + bob, Tons.Base);
            s.Retangulo(x1 - 1, 10 + bob, x1, 19 + bob, Tons.BaseSombra);
            s.Retangulo(x0, 18 + bob, x0 + 1, 19 + bob, Tons.BaseLuz);
            // cinto, com fivela de frente
            s.Retangulo(x0, 10 + bob, x1, 10 + bob, Tons.Segunda);
            if (d == DirecaoDoSprite.Frente)
            {
                s.Retangulo(15 + dx, 10 + bob, 16 + dx, 11 + bob, Tons.Dourado);
                s.Pintar(13 + dx, 18 + bob, Tons.Dourado);
                s.Pintar(18 + dx, 18 + bob, Tons.Dourado);
            }
        }

        static void BracoLivre(DesenhoEmPixels s, DirecaoDoSprite d, PoseDoSprite pose, int q, int bob, int dx)
        {
            if (d == DirecaoDoSprite.Lado) return;   // atrás do corpo
            int balanco = pose == PoseDoSprite.Andar ? (q == 0 ? -1 : q == 2 ? 1 : 0) : 0;
            int x = (d == DirecaoDoSprite.Frente ? 9 : 21) + dx;
            s.Retangulo(x, 12 + bob + balanco, x + 1, 18 + bob, Tons.Base);
            s.Retangulo(x, 11 + bob + balanco, x + 1, 12 + bob + balanco, Tons.Pele);
        }

        // Mão da arma (x, y) e ângulo da arma em graus (0 = direita, 90 = cima)
        static (int, int, int) Mao(DirecaoDoSprite d, PoseDoSprite pose, int q)
        {
            (int x, int y, int a) m;
            if (d == DirecaoDoSprite.Lado)
                m = pose switch
                {
                    PoseDoSprite.Golpe => q == 0 ? (14, 22, 135) : q == 1 ? (24, 17, 0) : (23, 11, -45),
                    PoseDoSprite.Dano => (14, 14, 150),
                    PoseDoSprite.Andar => (19 + (q == 0 ? 1 : q == 2 ? -1 : 0), 11, 60),
                    _ => (19, 11 - q, 60),
                };
            else
            {
                m = pose switch
                {
                    PoseDoSprite.Golpe => q == 0 ? (23, 22, 100) : q == 1 ? (19, 15, -30) : (17, 10, -70),
                    PoseDoSprite.Dano => (23, 13, 120),
                    PoseDoSprite.Andar => (22, 11 + (q == 0 ? 1 : q == 2 ? -1 : 0), 75),
                    _ => (22, 11 - q, 75),
                };
                if (d == DirecaoDoSprite.Costas) m = (Largura - 1 - m.x, m.y, 180 - m.a);
            }
            return m;
        }

        static void Arma(DesenhoEmPixels s, TipoDeArma tipo, int hx, int hy, int graus, bool disparo)
        {
            double r = graus * Math.PI / 180;
            double cx = Math.Cos(r), cy = Math.Sin(r);
            (int, int) P(double t, double lateral = 0) => ((int)Math.Round(hx + cx * t - cy * lateral), (int)Math.Round(hy + cy * t + cx * lateral));
            void L(double t0, double t1, byte tom, double lateral = 0)
            {
                var (x0, y0) = P(t0, lateral);
                var (x1, y1) = P(t1, lateral);
                s.Linha(x0, y0, x1, y1, tom);
            }

            switch (tipo)
            {
                case TipoDeArma.Espada:
                case TipoDeArma.Adaga:
                    int lamina = tipo == TipoDeArma.Espada ? 11 : 5;
                    L(-2, 0, Tons.SegundaSombra);
                    L(1, lamina, Tons.Arma);
                    L(2, lamina - 1, Tons.ArmaLuz, 1);
                    L(1, 1, Tons.Dourado, -2);
                    L(1, 1, Tons.Dourado, 2);
                    L(1, 1, Tons.Dourado, -1);
                    L(1, 1, Tons.Dourado, 1);
                    break;
                case TipoDeArma.Lanca:
                    L(-6, 12, Tons.Arma);
                    L(12, 15, Tons.ArmaLuz);
                    L(12, 12, Tons.ArmaLuz, 1);
                    L(12, 12, Tons.ArmaLuz, -1);
                    break;
                case TipoDeArma.Picareta:
                    // cabo comprido e cabeça curva de ferro na ponta, com luz no lado de cima
                    L(-3, 7, Tons.SegundaSombra);
                    for (int t = -5; t <= 5; t++)
                    {
                        var (x, y) = P(7 - t * t / 10.0, t);
                        s.Pintar(x, y, Tons.Arma);
                        if (Math.Abs(t) < 4) { var (lx, ly) = P(8 - t * t / 10.0, t); s.Pintar(lx, ly, Tons.ArmaLuz); }
                    }
                    var (cx0, cy0) = P(5);
                    s.Pintar(cx0, cy0, Tons.Dourado);
                    if (disparo) { var (fx, fy) = P(7, -6); s.Pintar(fx, fy, Tons.Brilho); s.Pintar(fx + 1, fy - 1, Tons.Brilho); s.Pintar(fx - 1, fy - 1, Tons.Brilho); }
                    break;
                case TipoDeArma.Cajado:
                    L(-4, 12, Tons.Arma);
                    var (ox, oy) = P(14);
                    s.Elipse(ox, oy, 2, 2, Tons.Brilho);
                    s.Pintar(ox - 1, oy + 1, Tons.Branco);
                    break;
                case TipoDeArma.Arco:
                    // arco curvo para a frente da mira, corda reta atrás
                    for (int t = -7; t <= 7; t++)
                    {
                        var (x, y) = P(3 - t * t / 16.0, t);
                        s.Pintar(x, y, Tons.Arma);
                    }
                    var (ax, ay) = P(3 - 49 / 16.0, -7);
                    var (bx, by) = P(3 - 49 / 16.0, 7);
                    s.Linha(ax, ay, bx, by, Tons.Branco);
                    if (disparo) L(-2, 10, Tons.ArmaLuz);
                    break;
            }
        }

        static void Cabeca(DesenhoEmPixels s, AparenciaDeHeroi a, DirecaoDoSprite d, int cx, int cy, bool dano)
        {
            bool capuz = a.Penteado == Penteado.Capuz;
            if (capuz) s.Elipse(cx, cy + 1, 7, 7, Tons.Cabelo);

            if (d == DirecaoDoSprite.Costas)
            {
                s.Elipse(cx, cy, 5.5f, 5.5f, Tons.Cabelo);
                if (a.Penteado == Penteado.Longo) s.Retangulo(cx - 5, cy - 10, cx + 5, cy, Tons.Cabelo);
            }
            else if (d == DirecaoDoSprite.Frente)
            {
                if (a.Penteado == Penteado.Longo)
                {
                    s.Retangulo(cx - 6, cy - 10, cx - 5, cy, Tons.Cabelo);
                    s.Retangulo(cx + 5, cy - 10, cx + 6, cy, Tons.Cabelo);
                }
                if (capuz) s.Elipse(cx, cy - 1, 4, 4.5f, Tons.Pele);
                else
                {
                    s.Elipse(cx, cy, 5.5f, 5.5f, Tons.Pele);
                    for (int y = cy - 3; y <= cy + 6; y++)
                    for (int x = cx - 6; x <= cx + 6; x++)
                    {
                        if (s.Em(x, y) != Tons.Pele) continue;
                        bool topo = y >= cy + 2, lados = (x <= cx - 5 || x >= cx + 5) && y >= cy - 2, franja = y == cy + 1 && x <= cx - 1;
                        if (topo || lados || franja) s.Pintar(x, y, Tons.Cabelo);
                    }
                }
                byte olho = dano ? Tons.Contorno : Tons.Olho;
                s.Retangulo(cx - 2, cy - 1, cx - 2, dano ? cy - 1 : cy, olho);
                s.Retangulo(cx + 2, cy - 1, cx + 2, dano ? cy - 1 : cy, olho);
                s.Trocar(cx + 4, cy - 6, cx + 7, cy + 6, Tons.Pele, Tons.PeleSombra);
            }
            else
            {
                if (a.Penteado == Penteado.Longo) s.Retangulo(cx - 5, cy - 10, cx - 3, cy, Tons.Cabelo);
                if (capuz) s.Elipse(cx + 2, cy - 1, 3, 4.5f, Tons.Pele);
                else
                {
                    s.Elipse(cx, cy, 5.5f, 5.5f, Tons.Pele);
                    for (int y = cy - 6; y <= cy + 6; y++)
                    for (int x = cx - 6; x <= cx + 6; x++)
                        if (s.Em(x, y) == Tons.Pele && (y >= cy + 3 || x <= cx - 1 && y >= cy - 3)) s.Pintar(x, y, Tons.Cabelo);
                }
                s.Retangulo(cx + 3, cy - 1, cx + 3, dano ? cy - 1 : cy, dano ? Tons.Contorno : Tons.Olho);
            }

            if (a.Penteado == Penteado.Chapeu)
            {
                int inclina = d == DirecaoDoSprite.Lado ? -1 : 1;
                s.Retangulo(cx - 8, cy + 4, cx + 8, cy + 5, Tons.Cabelo);
                for (int y = cy + 6; y < Altura; y++)
                {
                    int meia = Math.Max(0, (Altura - 1 - y) / 2);
                    int desvio = inclina * (y - cy - 6) / 4;
                    s.Retangulo(cx - meia + desvio, y, cx + meia + desvio, y, Tons.Cabelo);
                }
                s.Retangulo(cx - 4, cy + 6, cx + 4, cy + 6, Tons.Dourado);
            }
            s.Trocar(cx + 3, cy - 8, cx + 9, Altura - 1, Tons.Cabelo, Tons.CabeloSombra);
        }
    }
}
