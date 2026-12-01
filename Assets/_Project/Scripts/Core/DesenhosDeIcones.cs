namespace ALotOfDamage.Core
{
    // Ícones de menu e de habilidade em pixel art, 24×24, no mesmo grão da barra de batalha e dos personagens.
    // Tons: Base* = aço, Segunda* = madeira e couro, Pele* = pergaminho e pele, Cabelo* = verde, Dourado/Brilho = ouro,
    // Arma/ArmaLuz = vermelho, Olho = azul. Cada desenho ganha contorno escuro por fora.
    public static partial class DesenhosDeIcones
    {
        public const int Lado = 24;

        public static DesenhoEmPixels Do(string nome)
        {
            var s = new DesenhoEmPixels(Lado, Lado);
            switch (nome)
            {
                case "Inventario": Mochila(s); break;
                case "Upgrades": Seta(s, Tons.Dourado, Tons.Brilho, Tons.Segunda); break;
                case "Forja": Martelo(s); break;
                case "Followers": Pata(s); break;
                case "Conquistas": Taca(s); break;
                case "Bestiario": Livro(s); break;
                case "Ascensao": Chama(s, Tons.Olho, Tons.Branco); break;
                case "Reliquias": Amuleto(s); break;
                case "Taverna": Caneca(s); break;
                case "Expedicoes": Bussola(s); break;
                case "Alquimia": Frasco(s); break;
                case "Ranking": Podio(s); break;
                case "Conta": Busto(s); break;
                case "Guilda": Estandarte(s); break;
                case "Arena": EspadasCruzadas(s); break;
                case "Cidade": Castelo(s); break;
                case "Conversa": Balao(s); break;
                case "Menu": Tracos(s); break;
                case "Heroi": Elmo(s); break;
                case "Ouro": Moeda(s); break;
                case "Espada": Espada(s, 4, 4, 19); break;
                case "Ultimate": Raio(s); break;
                case "Fugir": Fuga(s); break;
                case "Missoes": Pergaminho(s); break;
                case "Arvore": Arvore(s); break;
                case "Grade": Grade(s); break;
                case "Posicao": Posicao(s); break;
                case "HabilidadeGolpe": Espada(s, 3, 3, 15); Corte(s); break;
                case "HabilidadeReforco": Chama(s, Tons.Arma, Tons.Brilho); Seta(s, Tons.Dourado, Tons.Brilho, Tons.Segunda, 6); break;
                case "HabilidadeCritico": Alvo(s); break;
                case "HabilidadeGolpeDuplo": Garras(s); break;
                case "HabilidadeVeneno": Gota(s); break;
                case "StatusEnvenenado": Caveira(s); break;
                case "StatusSangrando": GotaDeSangue(s); break;
                case "StatusQueimando": Chama(s, Tons.Arma, Tons.Dourado); Brasas(s); break;
                case "StatusAtordoado": Estrelas(s); break;
                case "StatusCongelado": Floco(s); break;
                default: Moeda(s); break;
            }
            s.Contornar();
            return s;
        }

        public static string DaHabilidade(TipoDeHabilidade tipo) => "Habilidade" + (tipo == TipoDeHabilidade.ReforcoDeDano ? "Reforco" : tipo.ToString());

        // Bandeja de bronze com 4 casas fundas e um item em cada (espada, rubi, moeda, anel): ver todos os itens
        static void Grade(DesenhoEmPixels s)
        {
            s.Retangulo(1, 1, 22, 22, Tons.Segunda);
            s.Linha(1, 22, 22, 22, Tons.Brilho);
            s.Linha(1, 1, 1, 21, Tons.Dourado);
            s.Linha(2, 1, 22, 1, Tons.SegundaSombra);
            s.Linha(22, 2, 22, 21, Tons.SegundaSombra);
            foreach (int x in new[] { 3, 13 })
            foreach (int y in new[] { 3, 13 })
            {
                s.Retangulo(x, y, x + 7, y + 7, Tons.Contorno);
                s.Retangulo(x + 1, y + 1, x + 6, y + 6, Tons.Pele);
                s.Linha(x + 1, y + 6, x + 6, y + 6, Tons.PeleSombra);
                s.Linha(x + 1, y + 1, x + 1, y + 5, Tons.PeleSombra);
                s.Pintar(x + 7, y, Tons.Brilho);   // quina da casa pega luz
            }
            // espada (em cima à esquerda)
            s.Linha(5, 14, 9, 18, Tons.Brilho);
            s.Linha(6, 14, 9, 17, Tons.BaseLuz);
            s.Linha(5, 17, 7, 15, Tons.Dourado);
            // rubi (em cima à direita)
            s.Poligono(Tons.Arma, 16, 14, 19, 17, 16, 20, 15, 17);
            s.Pintar(16, 18, Tons.ArmaLuz);
            s.Pintar(16, 19, Tons.Branco);
            // moeda (embaixo à esquerda)
            s.Elipse(6.5f, 6.5f, 2.5f, 2.5f, Tons.Dourado);
            s.Pintar(6, 7, Tons.Brilho);
            s.Pintar(7, 5, Tons.Segunda);
            // anel (embaixo à direita)
            s.Elipse(16.5f, 6, 2.5f, 2.5f, Tons.Dourado);
            s.Elipse(16.5f, 6, 1.2f, 1.2f, Tons.Pele);
            s.Pintar(16, 9, Tons.Arma);
        }

        static void Mochila(DesenhoEmPixels s)
        {
            s.Elipse(12, 19, 4, 3, Tons.SegundaSombra);
            s.Elipse(12, 19, 2, 1.5f, Tons.Vazio);
            s.Retangulo(5, 2, 18, 16, Tons.Segunda);
            s.Retangulo(5, 2, 6, 16, Tons.SegundaSombra);
            s.Retangulo(5, 11, 18, 16, Tons.SegundaSombra);
            s.Linha(5, 16, 18, 16, Tons.Dourado);
            s.Retangulo(8, 3, 15, 7, Tons.SegundaSombra);
            s.Linha(8, 7, 15, 7, Tons.Pele);
            s.Retangulo(11, 9, 12, 12, Tons.Dourado);
            s.Pintar(11, 12, Tons.Brilho);
        }

        static void Seta(DesenhoEmPixels s, byte corpo, byte luz, byte sombra, int encolhe = 0)
        {
            int e = encolhe;
            s.Poligono(corpo, 12, 21 - e, 20 - e, 13 - e / 2, 15 - e / 3, 13 - e / 2, 15 - e / 3, 3, 9 + e / 3, 3, 9 + e / 3, 13 - e / 2, 4 + e, 13 - e / 2);
            s.Linha(12, 21 - e, 4 + e, 13 - e / 2, luz);
            s.Linha(9 + e / 3, 12 - e / 2, 9 + e / 3, 3, luz);
            s.Linha(15 - e / 3, 12 - e / 2, 15 - e / 3, 3, sombra);
        }

        // Ponta de flecha do mini mapa apontando para cima: metade esquerda na luz, direita na sombra,
        // com o vinco no meio e a base dourada
        static void Posicao(DesenhoEmPixels s)
        {
            s.Poligono(Tons.Branco, 12, 22, 12, 8, 4, 3);
            s.Poligono(Tons.BaseLuz, 12, 22, 20, 3, 12, 8);
            s.Linha(12, 21, 12, 9, Tons.Base);
            s.Linha(11, 20, 5, 4, Tons.Brilho);
            s.Linha(13, 20, 19, 4, Tons.Base);
            s.Linha(4, 3, 12, 8, Tons.Dourado);
            s.Linha(12, 8, 20, 3, Tons.Dourado);
            s.Pintar(12, 22, Tons.Brilho);
        }

        static void Martelo(DesenhoEmPixels s)
        {
            s.Linha(4, 3, 14, 13, Tons.Segunda, 2);
            s.Linha(4, 2, 14, 12, Tons.SegundaSombra);
            s.Poligono(Tons.Base, 10, 16, 15, 21, 21, 15, 16, 10);
            s.Linha(10, 16, 15, 21, Tons.BaseLuz);
            s.Linha(16, 10, 21, 15, Tons.BaseSombra);
            s.Pintar(12, 17, Tons.Branco);
        }

        static void Pata(DesenhoEmPixels s)
        {
            s.Elipse(12, 7, 5, 4, Tons.Pele);
            s.Elipse(12, 6, 4, 2, Tons.PeleSombra);
            s.Elipse(5, 12, 2, 2.5f, Tons.Pele);
            s.Elipse(9, 16, 2, 2.5f, Tons.Pele);
            s.Elipse(15, 16, 2, 2.5f, Tons.Pele);
            s.Elipse(19, 12, 2, 2.5f, Tons.Pele);
            s.Pintar(8, 17, Tons.Branco);
            s.Pintar(10, 9, Tons.Branco);
        }

        static void Taca(DesenhoEmPixels s)
        {
            s.Elipse(5, 16, 3, 3, Tons.Dourado);
            s.Elipse(5, 16, 1.5f, 1.5f, Tons.Vazio);
            s.Elipse(19, 16, 3, 3, Tons.Segunda);
            s.Elipse(19, 16, 1.5f, 1.5f, Tons.Vazio);
            s.Poligono(Tons.Dourado, 6, 21, 18, 21, 16, 12, 8, 12);
            s.Elipse(12, 12, 4, 3, Tons.Dourado);
            s.Poligono(Tons.Segunda, 14, 21, 18, 21, 16, 12, 14, 11);
            s.Linha(8, 20, 9, 13, Tons.Brilho);
            s.Retangulo(11, 5, 13, 9, Tons.Segunda);
            s.Retangulo(7, 2, 17, 4, Tons.Dourado);
            s.Linha(7, 4, 17, 4, Tons.Brilho);
            s.Pintar(12, 17, Tons.Arma);
        }

        static void Livro(DesenhoEmPixels s)
        {
            s.Retangulo(6, 2, 19, 20, Tons.Pele);
            s.Retangulo(4, 3, 17, 21, Tons.Arma);
            s.Retangulo(4, 3, 6, 21, Tons.SegundaSombra);
            s.Linha(7, 21, 17, 21, Tons.ArmaLuz);
            s.Poligono(Tons.Dourado, 12, 16, 15, 12, 12, 8, 9, 12);
            s.Pintar(12, 12, Tons.Arma);
            s.Pintar(11, 14, Tons.Brilho);
            s.Linha(18, 3, 18, 20, Tons.PeleSombra);
        }

        static void Chama(DesenhoEmPixels s, byte cor, byte luz)
        {
            s.Poligono(cor, 12, 22, 17, 15, 19, 9, 16, 3, 8, 3, 5, 9, 7, 15, 9, 13);
            s.Poligono(luz, 12, 15, 15, 10, 14, 5, 10, 5, 9, 10);
            s.Pintar(12, 7, Tons.Branco);
        }

        static void Amuleto(DesenhoEmPixels s)
        {
            s.Elipse(12, 18, 6, 4, Tons.Dourado);
            s.Elipse(12, 18, 4.5f, 2.5f, Tons.Vazio);
            s.Poligono(Tons.Dourado, 12, 16, 19, 9, 12, 2, 5, 9);
            s.Poligono(Tons.Olho, 12, 13, 16, 9, 12, 5, 8, 9);
            s.Linha(5, 9, 12, 16, Tons.Brilho);
            s.Pintar(11, 10, Tons.Branco);
        }

        static void Caneca(DesenhoEmPixels s)
        {
            s.Elipse(17, 11, 4, 4, Tons.Segunda);
            s.Elipse(17, 11, 2, 2, Tons.Vazio);
            s.Retangulo(4, 2, 16, 17, Tons.Segunda);
            s.Retangulo(4, 2, 6, 17, Tons.SegundaSombra);
            s.Linha(4, 5, 16, 5, Tons.Base);
            s.Linha(4, 14, 16, 14, Tons.Base);
            s.Elipse(6, 18, 2.5f, 2, Tons.Branco);
            s.Elipse(10, 19, 2.5f, 2.5f, Tons.Branco);
            s.Elipse(14, 18, 2.5f, 2, Tons.Branco);
            s.Linha(13, 3, 13, 13, Tons.Dourado);
        }

        static void Bussola(DesenhoEmPixels s)
        {
            s.Elipse(12, 12, 9, 9, Tons.Dourado);
            s.Elipse(12, 12, 7, 7, Tons.Pele);
            s.Poligono(Tons.Arma, 12, 19, 14, 12, 10, 12);
            s.Poligono(Tons.Base, 12, 5, 14, 12, 10, 12);
            s.Pintar(12, 12, Tons.Dourado);
            s.Linha(5, 16, 9, 20, Tons.Brilho);
        }

        static void Frasco(DesenhoEmPixels s)
        {
            s.Retangulo(10, 14, 14, 19, Tons.BaseLuz);
            s.Retangulo(9, 19, 15, 21, Tons.Segunda);
            s.Elipse(12, 8, 7, 7, Tons.BaseLuz);
            s.Elipse(12, 7, 6, 5.5f, Tons.Cabelo);
            s.Elipse(13, 5, 4, 3, Tons.CabeloSombra);
            s.Pintar(8, 10, Tons.Branco);
            s.Pintar(9, 11, Tons.Branco);
            s.Pintar(14, 9, Tons.Branco);
        }

        static void Podio(DesenhoEmPixels s)
        {
            s.Retangulo(3, 2, 8, 11, Tons.BaseLuz);
            s.Retangulo(16, 2, 21, 8, Tons.Segunda);
            s.Retangulo(9, 2, 15, 15, Tons.Dourado);
            s.Linha(9, 15, 15, 15, Tons.Brilho);
            s.Poligono(Tons.Dourado, 8, 17, 9, 21, 11, 18, 12, 22, 13, 18, 15, 21, 16, 17);
            s.Pintar(12, 19, Tons.Arma);
            s.Linha(12, 6, 12, 11, Tons.Segunda);
        }

        static void Busto(DesenhoEmPixels s)
        {
            s.Elipse(12, 4, 8, 6, Tons.Olho);
            s.Retangulo(4, 1, 20, 2, Tons.Olho);
            s.Elipse(12, 15, 5, 5, Tons.Pele);
            s.Elipse(12, 18, 5, 3, Tons.Segunda);
            s.Pintar(10, 15, Tons.Contorno);
            s.Pintar(14, 15, Tons.Contorno);
            s.Linha(8, 7, 16, 7, Tons.Dourado);
        }

        static void Estandarte(DesenhoEmPixels s)
        {
            s.Linha(5, 2, 5, 22, Tons.Segunda, 2);
            s.Poligono(Tons.Arma, 7, 21, 20, 21, 20, 8, 14, 11, 7, 8);
            s.Linha(7, 21, 20, 21, Tons.ArmaLuz);
            s.Poligono(Tons.Dourado, 13, 18, 16, 15, 13, 12, 10, 15);
            s.Pintar(5, 22, Tons.Dourado);
            s.Pintar(6, 22, Tons.Brilho);
        }

        static void EspadasCruzadas(DesenhoEmPixels s)
        {
            Espada(s, 3, 3, 19);
            for (int i = 0; i <= 15; i++) { s.Pintar(20 - i, 4 + i, Tons.BaseLuz); s.Pintar(19 - i, 4 + i, Tons.Base); }
            s.Pintar(5, 20, Tons.Branco);
            s.Linha(17, 3, 21, 7, Tons.Dourado, 2);
            s.Linha(20, 2, 22, 1, Tons.Segunda, 2);
        }

        // Espada na diagonal: lâmina com fio claro, guarda dourada e cabo de couro
        static void Espada(DesenhoEmPixels s, int x, int y, int comprimento)
        {
            int px = x + comprimento, py = y + comprimento;
            for (int i = 4; i <= comprimento; i++) { s.Pintar(x + i, y + i, Tons.BaseLuz); s.Pintar(x + i + 1, y + i, Tons.Base); }
            s.Pintar(px, py, Tons.Branco);
            s.Linha(x + 1, y + 5, x + 5, y + 1, Tons.Dourado, 2);
            s.Linha(x, y, x + 2, y + 2, Tons.Segunda, 2);
            s.Pintar(x + 3, y + 5, Tons.Brilho);
        }

        // Rastro do golpe em meia-lua
        static void Corte(DesenhoEmPixels s)
        {
            for (int i = 0; i < 9; i++)
            {
                s.Pintar(13 + i, 21 - i * i / 8, Tons.Branco);
                s.Pintar(12 + i, 20 - i * i / 8, Tons.BaseLuz);
            }
        }

        static void Castelo(DesenhoEmPixels s)
        {
            s.Retangulo(4, 2, 20, 12, Tons.BaseLuz);
            s.Retangulo(3, 2, 8, 17, Tons.BaseLuz);
            s.Retangulo(16, 2, 21, 17, Tons.BaseLuz);
            foreach (int x in new[] { 3, 6, 16, 19 }) s.Retangulo(x, 18, x + 1, 19, Tons.BaseLuz);
            s.Retangulo(3, 2, 4, 17, Tons.Base);
            s.Retangulo(16, 2, 17, 17, Tons.Base);
            s.Retangulo(10, 2, 14, 8, Tons.Segunda);
            s.Elipse(12, 8, 2, 2, Tons.Segunda);
            s.Linha(12, 13, 12, 21, Tons.Segunda);
            s.Poligono(Tons.Arma, 13, 21, 17, 19, 13, 17);
            s.Pintar(6, 13, Tons.Contorno);
            s.Pintar(18, 13, Tons.Contorno);
        }

        static void Balao(DesenhoEmPixels s)
        {
            s.Poligono(Tons.Pele, 7, 9, 4, 3, 12, 8);
            s.Elipse(12, 13, 9, 7, Tons.Pele);
            s.Elipse(13, 11, 7, 4, Tons.PeleSombra);
            s.Elipse(12, 14, 7, 4, Tons.Pele);
            foreach (int x in new[] { 8, 12, 16 }) { s.Retangulo(x, 12, x + 1, 13, Tons.Segunda); }
            s.Pintar(6, 17, Tons.Branco);
        }

        static void Tracos(DesenhoEmPixels s)
        {
            foreach (int y in new[] { 4, 10, 16 })
            {
                s.Retangulo(4, y, 20, y + 3, Tons.Dourado);
                s.Linha(4, y + 3, 20, y + 3, Tons.Brilho);
                s.Linha(4, y, 20, y, Tons.Segunda);
            }
        }

        static void Elmo(DesenhoEmPixels s)
        {
            s.Poligono(Tons.Arma, 12, 18, 14, 23, 19, 22, 17, 17);
            s.Elipse(12, 12, 7, 8, Tons.BaseLuz);
            s.Retangulo(5, 3, 19, 12, Tons.BaseLuz);
            s.Retangulo(5, 3, 8, 12, Tons.Base);
            s.Retangulo(8, 9, 19, 10, Tons.Contorno);
            s.Retangulo(11, 3, 12, 8, Tons.Contorno);
            s.Linha(12, 11, 12, 19, Tons.Dourado);
            s.Pintar(9, 16, Tons.Branco);
        }

        static void Moeda(DesenhoEmPixels s)
        {
            s.Elipse(12, 12, 9, 9, Tons.Dourado);
            s.Elipse(13, 11, 8, 8, Tons.Segunda);
            s.Elipse(12, 12, 7, 7, Tons.Dourado);
            s.Elipse(12, 12, 5, 5, Tons.Segunda);
            s.Elipse(12, 12, 4, 4, Tons.Dourado);
            s.Retangulo(11, 8, 12, 16, Tons.Brilho);
            s.Linha(6, 16, 8, 18, Tons.Branco);
        }

        static void Raio(DesenhoEmPixels s)
        {
            s.Poligono(Tons.Dourado, 15, 22, 5, 11, 11, 11, 8, 1, 19, 14, 13, 14, 17, 22);
            s.Linha(15, 22, 5, 11, Tons.Brilho);
            s.Linha(11, 10, 8, 2, Tons.Brilho);
            s.Pintar(12, 13, Tons.Branco);
        }

        static void Fuga(DesenhoEmPixels s)
        {
            s.Retangulo(13, 2, 21, 21, Tons.Segunda);
            s.Retangulo(15, 4, 19, 19, Tons.SegundaSombra);
            s.Poligono(Tons.BaseLuz, 2, 12, 9, 19, 9, 15, 15, 15, 15, 9, 9, 9, 9, 5);
            s.Linha(2, 12, 9, 19, Tons.Branco);
        }

        static void Pergaminho(DesenhoEmPixels s)
        {
            s.Retangulo(6, 4, 18, 19, Tons.Pele);
            s.Retangulo(15, 4, 18, 19, Tons.PeleSombra);
            s.Elipse(12, 20, 7, 1.5f, Tons.Segunda);
            s.Elipse(12, 3, 7, 1.5f, Tons.Segunda);
            foreach (int y in new[] { 15, 12, 9 }) s.Linha(8, y, 15, y, Tons.SegundaSombra);
            s.Elipse(15, 7, 2.5f, 2.5f, Tons.Arma);
            s.Pintar(14, 8, Tons.ArmaLuz);
        }

        static void Alvo(DesenhoEmPixels s)
        {
            s.Elipse(12, 12, 9, 9, Tons.Arma);
            s.Elipse(12, 12, 7, 7, Tons.Pele);
            s.Elipse(12, 12, 5, 5, Tons.Arma);
            s.Elipse(12, 12, 3, 3, Tons.Pele);
            s.Elipse(12, 12, 1, 1, Tons.Dourado);
            s.Linha(12, 1, 12, 23, Tons.Contorno);
            s.Linha(1, 12, 23, 12, Tons.Contorno);
            s.Pintar(12, 12, Tons.Brilho);
        }

        static void Garras(DesenhoEmPixels s)
        {
            for (int k = 0; k < 2; k++)
            {
                int o = k * 7;
                for (int i = 0; i < 14; i++)
                {
                    s.Pintar(3 + o + i, 20 - i - i * i / 30, Tons.BaseLuz);
                    s.Pintar(4 + o + i, 20 - i - i * i / 30, Tons.Branco);
                    s.Pintar(3 + o + i, 19 - i - i * i / 30, Tons.Base);
                }
            }
        }

        static void Gota(DesenhoEmPixels s)
        {
            s.Poligono(Tons.Cabelo, 12, 22, 18, 11, 17, 5, 12, 2, 7, 5, 6, 11);
            s.Elipse(12, 8, 5.5f, 5.5f, Tons.Cabelo);
            s.Elipse(13, 6, 4, 3, Tons.CabeloSombra);
            s.Pintar(9, 11, Tons.Branco);
            s.Pintar(9, 12, Tons.Branco);
            s.Elipse(18, 19, 1.5f, 1.5f, Tons.Cabelo);
            s.Pintar(20, 15, Tons.Cabelo);
        }
    
        // Status: caveira verde (veneno), gota de sangue, chama com brasas, estrelas girando e floco de gelo
        static void Caveira(DesenhoEmPixels s)
        {
            s.Elipse(12, 13, 8, 7.5f, Tons.Cabelo);
            s.Retangulo(8, 3, 16, 8, Tons.Cabelo);
            Recolorir(s, Tons.Cabelo, Tons.CabeloSombra, (x, y) => x >= 15 || y <= 5);
            s.Elipse(8.5f, 12, 2.5f, 2.5f, Tons.Contorno);
            s.Elipse(15.5f, 12, 2.5f, 2.5f, Tons.Contorno);
            s.Pintar(8, 13, Tons.Brilho);
            s.Pintar(15, 13, Tons.Brilho);
            s.Poligono(Tons.Contorno, 12, 9, 13, 7, 11, 7);
            for (int x = 9; x <= 15; x += 2) s.Linha(x, 3, x, 5, Tons.Contorno);
            s.Pintar(7, 18, Tons.Branco);
            s.Pintar(8, 19, Tons.Branco);
        }

        // Árvore de habilidades: tronco, copa e três joias ligadas por fios de ouro (os ramos)
        static void Arvore(DesenhoEmPixels s)
        {
            s.Retangulo(10, 1, 13, 9, Tons.Segunda);
            s.Retangulo(12, 1, 13, 9, Tons.SegundaSombra);
            s.Linha(6, 0, 10, 2, Tons.Segunda);
            s.Linha(17, 0, 13, 2, Tons.SegundaSombra);
            s.Elipse(12, 15, 9, 7, Tons.CabeloSombra);
            s.Elipse(11, 16, 8, 6, Tons.Cabelo);
            s.Linha(12, 9, 6, 15, Tons.Dourado);
            s.Linha(12, 9, 12, 20, Tons.Dourado);
            s.Linha(12, 9, 18, 15, Tons.Dourado);
            foreach (var (x, y, t) in new[] { (6, 15, Tons.Olho), (12, 20, Tons.Arma), (18, 15, Tons.Dourado) })
            {
                s.Elipse(x, y, 2, 2, Tons.Contorno);
                s.Elipse(x, y, 1.4f, 1.4f, t);
                s.Pintar(x - 1, y + 1, Tons.Branco);
            }
        }

        static void GotaDeSangue(DesenhoEmPixels s)
        {
            s.Poligono(Tons.Arma, 12, 22, 18, 11, 17, 5, 12, 2, 7, 5, 6, 11);
            s.Elipse(12, 8, 5.5f, 5.5f, Tons.Arma);
            s.Elipse(14, 6, 3.5f, 3, Tons.SegundaSombra);
            s.Linha(9, 13, 11, 17, Tons.ArmaLuz);
            s.Pintar(9, 10, Tons.Branco);
            s.Pintar(9, 11, Tons.Branco);
            s.Elipse(19, 4, 1.5f, 1.5f, Tons.Arma);
        }

        static void Brasas(DesenhoEmPixels s)
        {
            s.Pintar(4, 18, Tons.Dourado);
            s.Pintar(20, 20, Tons.Brilho);
            s.Pintar(19, 13, Tons.Dourado);
            s.Pintar(3, 11, Tons.Arma);
        }

        static void Estrela(DesenhoEmPixels s, int x, int y, int r)
        {
            s.Poligono(Tons.Dourado, x, y + r, x + r / 3 + 1, y + 1, x + r, y, x + r / 3 + 1, y - 1, x, y - r, x - r / 3 - 1, y - 1, x - r, y, x - r / 3 - 1, y + 1);
            s.Pintar(x - 1, y + 1, Tons.Brilho);
            s.Pintar(x, y, Tons.Branco);
        }

        static void Estrelas(DesenhoEmPixels s)
        {
            s.Elipse(12, 10, 10, 4, Tons.Segunda);
            s.Elipse(12, 10, 8.5f, 2.6f, Tons.Vazio);
            Estrela(s, 6, 15, 5);
            Estrela(s, 18, 12, 4);
            Estrela(s, 12, 5, 3);
        }

        static void Floco(DesenhoEmPixels s)
        {
            for (int a = 0; a < 3; a++)
            {
                double ang = a * System.Math.PI / 3;
                int dx = (int)System.Math.Round(System.Math.Cos(ang) * 10), dy = (int)System.Math.Round(System.Math.Sin(ang) * 10);
                s.Linha(12 - dx, 12 - dy, 12 + dx, 12 + dy, Tons.Olho, 2);
            }
            s.Linha(2, 12, 22, 12, Tons.BaseLuz);
            foreach (var (x, y) in new[] { (4, 12), (20, 12), (7, 20), (17, 4), (7, 4), (17, 20) })
            {
                s.Pintar(x, y, Tons.Branco);
            }
            s.Elipse(12, 12, 3, 3, Tons.Olho);
            s.Elipse(12, 12, 1.5f, 1.5f, Tons.Branco);
            s.Linha(15, 17, 18, 14, Tons.BaseLuz);
            s.Linha(6, 10, 9, 7, Tons.BaseLuz);
        }
    }
}
