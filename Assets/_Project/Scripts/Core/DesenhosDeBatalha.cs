namespace ALotOfDamage.Core
{
    // Versões detalhadas para a arena, no dobro da resolução e mostradas na metade da escala. A luta é vista de lado,
    // então há um desenho só, olhando para a direita
    public static partial class DesenhosDeBatalha
    {
        public static DesenhoEmPixels Monstro(FormaDoMonstro forma, PoseDoSprite pose, int q)
        {
            switch (forma)
            {
                case FormaDoMonstro.Gosma: return Gosma(pose, q);
                case FormaDoMonstro.Quadrupede: return Lobo(pose, q, false);
                case FormaDoMonstro.Ave: return Falcao(pose, q);
                case FormaDoMonstro.Elemental: return Espirito(pose, q);
                case FormaDoMonstro.Golem: return Golem(pose, q);
                default: return MonstroNovo(forma, pose, q);
            }
        }

        public static DesenhoEmPixels Follower(FamiliaDoFollower familia, PoseDoSprite pose, int q)
        {
            switch (familia)
            {
                case FamiliaDoFollower.Humanoide: return Aprendiz(pose, q);
                case FamiliaDoFollower.Besta: return Lobo(pose, q, false);
                case FamiliaDoFollower.Mitico: return Lobo(pose, q, true);
                case FamiliaDoFollower.Constructo: return Golem(pose, q);
                case FamiliaDoFollower.Ave: return Falcao(pose, q);
                case FamiliaDoFollower.Dragao: return Dragao(pose, q);
                default: return Espirito(pose, q);
            }
        }

        // evolucao: 0 a 3, a arma muda de desenho com o refino (RegrasDeAparencia.EvolucaoDaArma)
        public static DesenhoEmPixels Heroi(AparenciaDeHeroi a, bool comArma, PoseDoSprite pose, int q, int evolucao = 0)
        {
            var s = new DesenhoEmPixels(DesenhosDePersonagem.Largura * 2, DesenhosDePersonagem.Altura * 2);
            bool golpe = pose == PoseDoSprite.Golpe, dano = pose == PoseDoSprite.Dano;
            int b = pose == PoseDoSprite.Andar ? q % 2 : pose == PoseDoSprite.Parado && q == 1 ? -1 : 0;
            int x = dano ? -3 : golpe ? (q == 0 ? -2 : q == 1 ? 3 : 1) : 0;
            int vento = pose == PoseDoSprite.Andar || golpe ? q : q * 2;

            // capa esvoaçando atrás, com forro e barra dourada
            s.Poligono(Tons.SegundaSombra, 28 + x, 40 + b, 10 + x - vento, 6, 17 + x, 9, 20 + x - vento, 3, 30 + x, 10);
            s.Linha(27 + x, 39 + b, 11 + x - vento, 7, Tons.Dourado);

            // botas e, sem túnica, as pernas
            int passo = pose == PoseDoSprite.Andar ? (q == 0 ? 3 : q == 2 ? -3 : 0) : golpe && q == 1 ? 3 : 0;
            if (!a.Tunica)
            {
                s.Linha(28 + x, 22, 25 - passo, 6, Tons.SegundaSombra, 5);
                s.Linha(33 + x, 22, 36 + passo, 6, Tons.Segunda, 5);
            }
            s.Poligono(Tons.SegundaSombra, 22 - passo, 0, 30 - passo, 0, 29 - passo, 5, 23 - passo, 5);
            s.Poligono(Tons.Segunda, 34 + passo, 0, 43 + passo, 0, 40 + passo, 4, 35 + passo, 6);
            s.Linha(35 + passo, 5, 40 + passo, 4, Tons.Dourado);

            // manto: sombra nas costas, luz na frente, faixa central e barra
            int barra = a.Tunica ? 3 : 18;
            s.Poligono(Tons.Base, 25 + x, 44 + b, 39 + x, 44 + b, 38 + x, 28 + b, 43 + x + passo / 2, barra, 20 + x - passo / 2, barra, 26 + x, 28 + b);
            s.Poligono(Tons.BaseSombra, 25 + x, 44 + b, 30 + x, 40 + b, 29 + x, barra + 1, 20 + x - passo / 2, barra, 26 + x, 28 + b);
            s.Linha(37 + x, 42 + b, 39 + x + passo / 2, barra + 3, Tons.BaseLuz, 2);
            s.Poligono(Tons.Segunda, 33 + x, 27 + b, 37 + x, 27 + b, 38 + x, barra + 6, 35 + x, barra + 2, 32 + x, barra + 6);
            s.Linha(33 + x, 25 + b, 32 + x, barra + 6, Tons.Dourado);
            s.Linha(37 + x, 25 + b, 38 + x, barra + 6, Tons.Dourado);
            s.Linha(21 + x - passo / 2, barra + 2, 42 + x + passo / 2, barra + 2, Tons.Dourado, 2);

            // cinto com fivela e poção
            s.Retangulo(26 + x, 28 + b, 38 + x, 30 + b, Tons.SegundaSombra);
            s.Retangulo(34 + x, 27 + b, 37 + x, 31 + b, Tons.Dourado);
            s.Retangulo(35 + x, 28 + b, 36 + x, 30 + b, Tons.Brilho);
            s.Elipse(28 + x, 25 + b, 2, 2.5f, Tons.Brilho);
            s.Pintar(28 + x, 28 + b, Tons.Dourado);

            // o que distingue a classe no corpo
            if (a.Arma == TipoDeArma.Arco)
            {
                // aljava com flechas nas costas
                s.Poligono(Tons.SegundaSombra, 19 + x, 30 + b, 14 + x, 46 + b, 20 + x, 48 + b, 25 + x, 32 + b);
                for (int i = 0; i < 3; i++) s.Linha(15 + x + i * 2, 47 + b, 12 + x + i * 3, 55 + b - i, Tons.Branco);
                s.Linha(26 + x, 42 + b, 36 + x, 30 + b, Tons.SegundaSombra, 2);
            }
            bool placas = a.Arma == TipoDeArma.Espada || a.Arma == TipoDeArma.Lanca;
            if (placas)
            {
                // peitoral com friso e saiote de placas
                s.Poligono(Tons.BaseLuz, 31 + x, 42 + b, 39 + x, 42 + b, 38 + x, 33 + b, 33 + x, 31 + b);
                s.Linha(31 + x, 36 + b, 38 + x, 36 + b, Tons.Dourado);
                for (int i = 0; i < 3; i++) s.Poligono(Tons.Segunda, 23 + x + i * 6, 27 + b, 29 + x + i * 6, 27 + b, 26 + x + i * 6, 19 + b);
            }

            // cabeça
            int cx = 33 + x, cy = 52 + b - (dano ? 2 : 0);
            if (a.Penteado == Penteado.Capuz) s.Elipse(cx - 2, cy + 1, 12, 12, Tons.Cabelo);
            if (a.Penteado == Penteado.Longo) s.Poligono(Tons.CabeloSombra, cx - 9, cy + 6, cx - 12 - vento / 2, cy - 18, cx - 2, cy - 10, cx, cy);
            s.Elipse(cx, cy, 8, 8.5f, Tons.Pele);
            s.Poligono(Tons.PeleSombra, cx - 6, cy - 5, cx + 4, cy - 8, cx - 1, cy - 4);
            s.Poligono(Tons.Cabelo, cx - 9, cy - 5, cx - 8, cy + 7, cx + 4, cy + 9, cx + 8, cy + 3, cx + 2, cy + 4, cx - 2, cy + 1, cx - 4, cy - 7);
            s.Linha(cx - 7, cy - 3, cx - 5, cy + 4, Tons.CabeloSombra);
            if (dano) s.Linha(cx + 2, cy - 1, cx + 6, cy - 1, Tons.Contorno);
            else
            {
                s.Retangulo(cx + 3, cy - 2, cx + 5, cy + 1, Tons.Olho);
                s.Pintar(cx + 4, cy + 1, golpe ? Tons.Brilho : Tons.Branco);
                s.Linha(cx + 2, cy + 3, cx + 6, cy + (golpe ? 2 : 3), Tons.Contorno);
            }
            s.Linha(cx + 4, cy - 5, cx + 6, cy - 5, Tons.PeleSombra);

            // gola alta e ombreira dourada
            s.Poligono(Tons.Segunda, 25 + x, 45 + b, 29 + x, 49 + b, 35 + x, 43 + b, 40 + x, 46 + b, 39 + x, 41 + b, 26 + x, 41 + b);
            s.Linha(26 + x, 42 + b, 38 + x, 42 + b, Tons.Dourado);

            if (placas)
            {
                // ombreira com espinho
                s.Elipse(28 + x, 42 + b, 7, 5, Tons.Segunda);
                s.Linha(22 + x, 40 + b, 34 + x, 40 + b, Tons.Dourado, 2);
                s.Poligono(Tons.Dourado, 24 + x, 45 + b, 21 + x, 52 + b, 29 + x, 46 + b);
            }
            if (a.Arma == TipoDeArma.Adaga)
            {
                // cachecol com a ponta ao vento
                s.Poligono(Tons.Segunda, 28 + x, 45 + b, 14 + x - vento, 47 + b + vento, 11 + x - vento, 41 + b + vento, 29 + x, 40 + b);
                s.Retangulo(27 + x, 42 + b, 38 + x, 45 + b, Tons.Segunda);
            }

            if (a.Penteado == Penteado.Chapeu)
            {
                int ponta = cx - 12 - vento / 2;
                s.Poligono(Tons.Cabelo, cx - 10, cy + 7, cx + 9, cy + 8, cx + 1, cy + 20, cx - 4, 77 + b, ponta, 74 + b, cx - 7, cy + 19);
                s.Poligono(Tons.CabeloSombra, cx - 10, cy + 7, cx - 3, cy + 8, cx - 4, 76 + b, ponta, 74 + b, cx - 7, cy + 19);
                s.Elipse(cx, cy + 7, 15, 2.5f, Tons.Cabelo);
                s.Linha(cx - 10, cy + 9, cx + 8, cy + 10, Tons.Dourado, 2);
                s.Elipse(cx + 3, cy + 10, 2, 2, Tons.Brilho);
            }

            // braço da frente com manga larga, e a arma
            int mx = 45 + x, my = 30 + b;
            if (golpe && q == 0) { mx = 40 + x; my = 45; }
            if (golpe && q == 1) { mx = 48 + x; my = 37; }
            if (golpe && q == 2) { mx = 47 + x; my = 31; }
            // lâminas e lança golpeiam com a mão mais recuada, para a ponta caber no desenho
            if (golpe && q > 0 && (placas || a.Arma == TipoDeArma.Adaga)) mx -= 8;
            int topoX = mx + 4, topoY = my + 28;
            if (golpe && q == 0) { topoX = 30; topoY = 72; }
            if (golpe && q == 1) { topoX = 57; topoY = 52; }
            if (golpe && q == 2) { topoX = 56; topoY = 50; }
            if (comArma) ArmaNaMao(s, a.Arma, mx + 1, my, topoX, topoY, golpe ? q : -1, evolucao);
            s.Poligono(Tons.Base, 33 + x, 43 + b, 38 + x, 42 + b, mx, my + 4, mx - 2, my - 5, 33 + x, 36 + b);
            s.Linha(mx - 1, my + 4, mx - 3, my - 5, Tons.Dourado, 2);
            s.Elipse(mx + 1, my, 2.5f, 2.5f, Tons.Pele);

            s.Contornar();

            // faíscas soltas em volta do cristal (depois do contorno, para parecerem luz)
            if (comArma && a.Arma == TipoDeArma.Cajado)
            {
                int n = golpe && q == 1 ? 8 : 3;
                for (int i = 0; i < n; i++)
                {
                    int fx = topoX + ((i * 7 + q * 3) % 13) - 6, fy = topoY + ((i * 5 + q * 4) % 17) - 3;
                    if (s.Em(fx, fy) == Tons.Vazio) s.Pintar(fx, fy, i % 2 == 0 ? Tons.Brilho : Tons.Branco);
                }
            }
            // arma no máximo: faíscas soltas em volta do metal, que mudam a cada quadro
            if (comArma && evolucao >= 3)
            {
                int k = 0;
                for (int y = 1; y < s.Altura - 1; y++)
                for (int xx = 1; xx < s.Largura - 1; xx++)
                {
                    if ((s.Em(xx, y) != Tons.ArmaLuz && s.Em(xx, y) != Tons.Arma) || (xx * 7 + y * 13 + q * 5 + (int)pose * 3) % 9 != 0) continue;
                    int dx = (k % 3) - 1, dy = (k % 2 == 0 ? 3 : -3);
                    int fx = xx + dx * 3, fy = y + dy;
                    if (s.Em(fx, fy) == Tons.Vazio) s.Pintar(fx, fy, k % 2 == 0 ? Tons.Brilho : Tons.Branco);
                    k++;
                }
            }
            return s;
        }

        // golpe é o quadro do golpe, ou -1 fora dele; topo é a ponta do cajado
        static void ArmaNaMao(DesenhoEmPixels s, TipoDeArma tipo, int mx, int my, int topoX, int topoY, int golpe, int evolucao = 0)
        {
            switch (tipo)
            {
                case TipoDeArma.Cajado:
                    s.Linha(mx - 1 - (topoX - mx + 1) / 2, System.Math.Max(1, my - (topoY - my)), topoX, topoY, Tons.Arma, 2);
                    // garras que seguram o cristal
                    s.Linha(topoX, topoY, topoX - 4, topoY + 5, Tons.Dourado, 2);
                    s.Linha(topoX, topoY, topoX + 4, topoY + 5, Tons.Dourado, 2);
                    s.Poligono(Tons.Brilho, topoX, topoY + 2, topoX - 3, topoY + 6, topoX, topoY + 11, topoX + 3, topoY + 6);
                    if (evolucao >= 1)
                    {
                        // cristal maior, com asas douradas
                        s.Poligono(Tons.Brilho, topoX, topoY + 1, topoX - 5, topoY + 7, topoX, topoY + 14, topoX + 5, topoY + 7);
                        s.Linha(topoX - 5, topoY + 4, topoX - 9, topoY + 9, Tons.Dourado, 2);
                        s.Linha(topoX + 5, topoY + 4, topoX + 9, topoY + 9, Tons.Dourado, 2);
                    }
                    if (evolucao >= 2)
                    {
                        // anéis de ouro no cabo
                        double dx = topoX - (mx - 1 - (topoX - mx + 1) / 2.0), dy = topoY - System.Math.Max(1, my - (topoY - my));
                        for (int k = 1; k <= 3; k++)
                        {
                            int ax = (int)(topoX - dx * k / 5), ay = (int)(topoY - dy * k / 5);
                            s.Retangulo(ax - 1, ay - 1, ax + 1, ay, Tons.Dourado);
                        }
                    }
                    s.Linha(topoX - 1, topoY + 5, topoX, topoY + 8, Tons.Branco);
                    break;
                case TipoDeArma.Lanca:
                    // em pé quando parado; deitada na estocada
                    bool deitada = golpe == 1 || golpe == 2;
                    int px = deitada ? 55 : golpe == 0 ? 50 : mx + 5;
                    int py = deitada ? my : golpe == 0 ? my + 16 : my + 36;
                    s.Linha(mx - (px - mx), System.Math.Max(1, my - (py - my) / 2), px, py, Tons.Arma, 2);
                    int ponta = evolucao >= 2 ? 13 : 9;
                    if (deitada)
                    {
                        if (evolucao >= 2) s.Poligono(Tons.Arma, px - 2, py + 7, px + 4, py, px - 2, py - 7);
                        s.Poligono(Tons.ArmaLuz, px, py + 4, px + ponta - 1, py, px, py - 4);
                        s.Linha(px, py - 4, px, py + 4, Tons.Dourado, 2);
                        if (evolucao >= 1) s.Pintar(px, py, Tons.Brilho);
                    }
                    else
                    {
                        if (evolucao >= 2) s.Poligono(Tons.Arma, px - 7, py - 2, px, py + 4, px + 7, py - 2);
                        s.Poligono(Tons.ArmaLuz, px - 3, py, px, py + ponta, px + 3, py);
                        s.Linha(px - 4, py, px + 4, py, Tons.Dourado, 2);
                        if (evolucao >= 1) s.Pintar(px, py, Tons.Brilho);
                    }
                    break;
                case TipoDeArma.Arco:
                    for (int t = -18; t <= 18; t++) s.Retangulo(mx + 6 - t * t / 36, my + t, mx + 7 - t * t / 36, my + t, Tons.Arma);
                    int corda = golpe == 0 ? mx - 12 : mx - 3;
                    s.Linha(mx - 3, my - 18, corda, my, Tons.Branco);
                    s.Linha(corda, my, mx - 3, my + 18, Tons.Branco);
                    s.Pintar(mx - 2, my + 18, Tons.Dourado);
                    s.Pintar(mx - 2, my - 18, Tons.Dourado);
                    if (evolucao >= 1)
                    {
                        // pontas do arco em curva dourada e joia no punho
                        s.Linha(mx - 2, my + 18, mx + 1, my + 22, Tons.Dourado, 2);
                        s.Linha(mx - 2, my - 18, mx + 1, my - 22, Tons.Dourado, 2);
                        s.Retangulo(mx + 6, my - 1, mx + 8, my + 1, Tons.Brilho);
                    }
                    if (evolucao >= 2)
                        for (int t = -14; t <= 14; t += 4) s.Pintar(mx + 8 - t * t / 36, my + t, Tons.Dourado);
                    if (golpe >= 0)
                    {
                        int ate = golpe == 0 ? mx + 9 : 60;
                        s.Linha(corda, my, ate, my, Tons.ArmaLuz);
                        s.Poligono(Tons.Brilho, ate, my + 2, ate, my - 2, ate + 3, my);
                    }
                    break;
                default:
                    int alcance = tipo == TipoDeArma.Espada ? 26 : 13;
                    (int ex, int ey) = golpe == 0 ? (-60, 80) : golpe == 1 ? (100, 10) : golpe == 2 ? (80, -60) : (35, 94);
                    Lamina(s, mx, my, ex, ey, alcance + (evolucao >= 2 ? 5 : 0), evolucao);
                    // o ladino leva uma segunda adaga, invertida, na outra mão
                    if (tipo == TipoDeArma.Adaga) Lamina(s, mx - 24, my - 2, -50, -85, 12 + (evolucao >= 2 ? 3 : 0), evolucao);
                    break;
            }
        }

        // Lâmina que sai da mão na direção (ex, ey), em centésimos
        static void Lamina(DesenhoEmPixels s, int mx, int my, int ex, int ey, int alcance, int evolucao = 0)
        {
            double n = System.Math.Sqrt(ex * ex + ey * ey), cx = ex / n, cy = ey / n;
            int X(double t, double l) => (int)System.Math.Round(mx + cx * t - cy * l);
            int Y(double t, double l) => System.Math.Max(0, (int)System.Math.Round(my + cy * t + cx * l));
            s.Linha(X(-5, 0), Y(-5, 0), X(2, 0), Y(2, 0), Tons.SegundaSombra, 2);
            s.Poligono(Tons.Arma, X(4, 2.5), Y(4, 2.5), X(alcance - 4, 2), Y(alcance - 4, 2), X(alcance, 0), Y(alcance, 0), X(4, -2.5), Y(4, -2.5));
            s.Linha(X(5, 0), Y(5, 0), X(alcance - 2, 0), Y(alcance - 2, 0), Tons.ArmaLuz);
            s.Linha(X(3, -5), Y(3, -5), X(3, 5), Y(3, 5), Tons.Dourado, 2);
            if (evolucao >= 1)
            {
                // guarda em asa e joia no centro
                s.Linha(X(1, -7), Y(1, -7), X(4, -5), Y(4, -5), Tons.Dourado, 2);
                s.Linha(X(1, 7), Y(1, 7), X(4, 5), Y(4, 5), Tons.Dourado, 2);
                s.Pintar(X(3, 0), Y(3, 0), Tons.Brilho);
            }
            if (evolucao >= 2)
                for (double t = 8; t < alcance - 4; t += 4) s.Pintar(X(t, 1), Y(t, 1), Tons.Dourado);   // runas gravadas
            if (evolucao >= 3) s.Linha(X(alcance - 7, 0), Y(alcance - 7, 0), X(alcance, 0), Y(alcance, 0), Tons.Branco);
        }

        static DesenhoEmPixels Lobo(PoseDoSprite pose, int q, bool chifre)
        {
            var s = new DesenhoEmPixels(64, 48);
            bool golpe = pose == PoseDoSprite.Golpe, dano = pose == PoseDoSprite.Dano;
            int b = pose == PoseDoSprite.Andar ? q % 2 : pose == PoseDoSprite.Parado && q == 1 ? -1 : golpe && q == 0 ? -3 : 0;
            int x = dano ? -3 : golpe ? (q == 1 ? 4 : q == 2 ? 2 : -2) : 0;
            int passo = pose == PoseDoSprite.Andar ? (q == 0 ? 4 : q == 2 ? -4 : 0) : golpe && q == 1 ? 4 : 0;
            int rabo = pose == PoseDoSprite.Andar ? q : q * 2;

            Pata(s, 18 + x, 20 + b, -passo, Tons.BaseSombra);
            Pata(s, 40 + x, 20 + b, passo, Tons.BaseSombra);

            // cauda peluda
            s.Poligono(Tons.Base, 17 + x, 25 + b, 9 + x, 31 + b + rabo, 1, 36 + b + rabo, 5, 28 + b + rabo, 2, 26 + b + rabo, 8, 23 + b, 18 + x, 18 + b);
            s.Linha(2, 35 + b + rabo, 9 + x, 29 + b + rabo, Tons.BaseLuz);

            // corpo: peito largo, garupa menor, barriga clara
            s.Elipse(22 + x, 22 + b, 10, 8, Tons.Base);
            s.Elipse(36 + x, 24 + b, 12, 11, Tons.Base);
            s.Poligono(Tons.Base, 20 + x, 30 + b, 38 + x, 35 + b, 38 + x, 18 + b, 22 + x, 15 + b);
            s.Poligono(Tons.BaseSombra, 16 + x, 17 + b, 30 + x, 17 + b, 44 + x, 16 + b, 36 + x, 12 + b, 22 + x, 14 + b);

            Pata(s, 23 + x, 20 + b, passo, Tons.Base);
            Pata(s, 44 + x, 21 + b, -passo, Tons.Base);

            // juba eriçada no dorso
            for (int i = 0; i < 6; i++)
            {
                int jx = 22 + i * 4 + x, jy = 29 + i + b;
                s.Poligono(Tons.Segunda, jx, jy, jx - 3, jy + 7 + (golpe ? 2 : 0), jx + 5, jy + 1);
            }
            s.Poligono(Tons.BaseLuz, 40 + x, 27 + b, 47 + x, 24 + b, 43 + x, 22 + b, 46 + x, 18 + b, 39 + x, 19 + b);

            // cabeça baixa e focinho
            int hx = 44 + x, hy = 32 + b - (golpe && q == 1 ? 3 : 0) - (dano ? 2 : 0);
            int boca = golpe && q == 1 ? 5 : golpe || dano ? 3 : 1;
            s.Poligono(Tons.Segunda, hx - 6, hy + 4, hx - 8, hy + 13, hx - 1, hy + 7);
            s.Elipse(hx, hy, 8, 7, Tons.Base);
            s.Poligono(Tons.Base, hx + 3, hy + 3, hx + 14, hy, hx + 14, hy - 3, hx + 3, hy - 3);
            s.Poligono(Tons.Base, hx - 3, hy + 5, hx - 2, hy + 14, hx + 3, hy + 6);
            s.Linha(hx - 1, hy + 7, hx - 1, hy + 11, Tons.SegundaSombra);
            s.Retangulo(hx + 13, hy - 1, hx + 15, hy + 1, Tons.Contorno);

            // mandíbula, boca e presas
            s.Poligono(Tons.SegundaSombra, hx + 2, hy - 3, hx + 13, hy - 3, hx + 11, hy - 3 - boca, hx + 2, hy - 4);
            s.Poligono(Tons.BaseLuz, hx - 3, hy - 4, hx + 11, hy - 4 - boca, hx + 8, hy - 7 - boca, hx - 1, hy - 8);
            s.Linha(hx + 11, hy - 4, hx + 11, hy - 5, Tons.Branco);
            s.Linha(hx + 7, hy - 4, hx + 7, hy - 4, Tons.Branco);
            if (boca > 1) s.Linha(hx + 9, hy - 3 - boca, hx + 9, hy - 2 - boca, Tons.Branco);

            if (dano) s.Linha(hx + 1, hy + 2, hx + 5, hy + 2, Tons.Contorno);
            else
            {
                s.Retangulo(hx + 2, hy + 1, hx + 4, hy + 2, Tons.Olho);
                s.Pintar(hx + 4, hy + 1, Tons.Contorno);
                s.Linha(hx, hy + 4, hx + 6, hy + 2, Tons.Contorno);
            }
            if (chifre)
            {
                s.Poligono(Tons.Brilho, hx + 2, hy + 6, hx + 11, hy + 14, hx + 6, hy + 5);
                s.Linha(hx + 4, hy + 7, hx + 10, hy + 13, Tons.Branco);
            }
            s.Contornar();
            return s;
        }

        // Perna com coxa, canela e pata com garras
        static void Pata(DesenhoEmPixels s, int x, int topo, int passo, byte tom)
        {
            int joelho = x + passo / 2 - 2;
            s.Linha(x - 2, topo, joelho, 10, tom, 6);
            s.Linha(joelho + 1, 10, x + passo, 3, tom, 3);
            s.Poligono(tom, x + passo - 1, 4, x + passo + 4, 3, x + passo + 6, 0, x + passo - 1, 0);
            s.Pintar(x + passo + 4, 0, Tons.Branco);
            s.Pintar(x + passo + 6, 0, Tons.Branco);
        }

        static DesenhoEmPixels Falcao(PoseDoSprite pose, int q)
        {
            var s = new DesenhoEmPixels(52, 44);
            bool golpe = pose == PoseDoSprite.Golpe, dano = pose == PoseDoSprite.Dano;
            // asas: em cima, no meio, embaixo, no meio
            int batida = pose == PoseDoSprite.Andar ? q : pose == PoseDoSprite.Parado ? q * 2 : golpe ? 2 - q : 1;
            int asa = batida == 0 ? 12 : batida == 2 ? -9 : 3;
            int x = golpe && q == 1 ? 4 : dano ? -2 : 0;
            int y = 19 - (batida == 0 ? 1 : 0);

            // asa de trás
            s.Poligono(Tons.SegundaSombra, 24 + x, y + 3, 17 + x, y + 8 + asa, 24 + x, y + 7 + asa, 31 + x, y + 5);

            // cauda em leque
            s.Poligono(Tons.Segunda, 18 + x, y + 2, 2, y + 3, 7, y - 1, 3, y - 5, 18 + x, y - 4);
            s.Linha(4, y + 2, 15 + x, y, Tons.Dourado);
            s.Linha(5, y - 4, 15 + x, y - 2, Tons.SegundaSombra);

            // corpo e peito claro
            s.Elipse(25 + x, y, 10, 7, Tons.Base);
            s.Elipse(29 + x, y - 2, 6, 5, Tons.BaseLuz);
            for (int i = 0; i < 4; i++) s.Pintar(27 + x + i * 2, y - 3 - i % 2, Tons.BaseSombra);

            // garras (para a frente no golpe)
            int garra = golpe && q == 1 ? 6 : 0;
            for (int i = 0; i < 2; i++)
            {
                int px = 22 + x + i * 6;
                s.Linha(px, y - 6, px + garra, y - 11 + garra / 2, Tons.Dourado, 2);
                s.Linha(px + garra, y - 12 + garra / 2, px + 3 + garra, y - 12 + garra / 2, Tons.Dourado);
                s.Pintar(px + 4 + garra, y - 13 + garra / 2, Tons.Contorno);
            }

            // cabeça com crista e bico curvo
            int hx = 35 + x, hy = y + 6 - (golpe && q == 1 ? 2 : 0);
            s.Poligono(Tons.Base, hx - 8, hy - 5, hx - 2, hy + 3, hx + 3, hy - 4, hx - 3, hy - 8);
            s.Elipse(hx, hy, 5.5f, 5, Tons.Base);
            s.Poligono(Tons.Segunda, hx - 3, hy + 4, hx - 9, hy + 7, hx - 4, hy + 1);
            s.Elipse(hx + 1, hy - 3, 3, 2, Tons.Branco);
            s.Poligono(Tons.Dourado, hx + 4, hy + 2, hx + 10, hy, hx + 10, hy - 4, hx + 8, hy - 1, hx + 4, hy - 2);
            if (golpe && q == 1) s.Linha(hx + 4, hy - 3, hx + 8, hy - 5, Tons.Dourado);
            if (dano) s.Linha(hx, hy + 1, hx + 3, hy + 1, Tons.Contorno);
            else
            {
                s.Retangulo(hx + 1, hy, hx + 2, hy + 1, Tons.Olho);
                s.Linha(hx - 1, hy + 3, hx + 4, hy + 2, Tons.Contorno);
            }

            // asa da frente, com penas separadas nas pontas
            int py2 = y + 4 + asa;
            s.Poligono(Tons.Segunda, 29 + x, y + 3, 20 + x, py2 + 5, 6 + x, py2 + 4, 12 + x, py2 + 1, 8 + x, py2 - 2, 15 + x, py2 - 3, 13 + x, py2 - 6, 21 + x, y - 2);
            s.Poligono(Tons.Base, 29 + x, y + 3, 22 + x, y + 4 + asa * 2 / 3, 18 + x, y + 3 + asa / 2, 22 + x, y);
            s.Linha(20 + x, py2 + 4, 8 + x, py2 + 4, Tons.Dourado);
            s.Linha(19 + x, py2, 10 + x, py2 - 2, Tons.SegundaSombra);
            s.Linha(28 + x, y + 3, 20 + x, y + 3 + asa * 2 / 3, Tons.BaseLuz);

            // joia da raridade no peito
            s.Elipse(31 + x, y, 1.5f, 1.5f, Tons.Brilho);
            s.Contornar();
            return s;
        }
    }
}
