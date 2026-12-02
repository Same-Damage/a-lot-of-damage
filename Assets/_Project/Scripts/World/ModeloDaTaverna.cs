using ALotOfDamage.Core;
using ALotOfDamage.Visual;
using UnityEngine;

namespace ALotOfDamage.World
{
    // Salão da taverna da praça, low-poly numa malha só: assoalho, paredes de pedra (a da frente baixa, para a câmera ver),
    // vigas, balcão com prateleiras e barris, lareira, palco do bardo, mesas comuns, mesas de xadrez com tabuleiro,
    // lustres de velas e uma escada para o mezanino. Cada parte tem textura em pixel art (Texturas)
    public static class ModeloDaTaverna
    {
        public static readonly string[] Cores =
        {
            Hex(PaletaDoJogo.Madeira), Hex(PaletaDoJogo.PedraEscura), Hex(PaletaDoJogo.Couro), Hex(PaletaDoJogo.Cobre), Hex(PaletaDoJogo.Pedra),
            Hex(PaletaDoJogo.Vinho), Hex(PaletaDoJogo.Noite), Hex(PaletaDoJogo.Mostarda), Hex(PaletaDoJogo.Areia), Hex(PaletaDoJogo.Breu),
            Hex(PaletaDoJogo.Pergaminho), Hex(PaletaDoJogo.Chumbo), Hex(PaletaDoJogo.Pinho),
        };
        const int Assoalho = 0, Parede = 1, Viga = 2, Fogo = 3, Pedra = 4, Tapete = 5, Estandarte = 6, Ouro = 7, Vela = 8, Breu = 9,
            CasaClara = 10, Ferro = 11, Garrafa = 12;

        public static readonly TipoDeTextura[] Texturas =
        {
            TipoDeTextura.Tabua, TipoDeTextura.Tijolo, TipoDeTextura.Tabua, TipoDeTextura.Liso, TipoDeTextura.Lajota,
            TipoDeTextura.Liso, TipoDeTextura.Liso, TipoDeTextura.Liso, TipoDeTextura.Liso, TipoDeTextura.Liso,
            TipoDeTextura.Liso, TipoDeTextura.Liso, TipoDeTextura.Liso,
        };

        static string Hex(int rgb) => PaletaDoJogo.Hex(rgb);

        public const float AlturaDaParede = 5.5f;

        // Lugares das atrações (onde os NPCs ficam): x, z
        public static readonly Vector3 Balcao = new Vector3(8, 0, 10.2f);
        public static readonly Vector3 Lareira = new Vector3(-RegrasDaTavernaDaCidade.MeiaLargura + 1, 0, 7);
        public static readonly Vector3 Palco = new Vector3(13, 0, -5);
        public static readonly Vector3[] MesasComuns = { new Vector3(3, 0, -6), new Vector3(3, 0, 1), new Vector3(-3, 0, 8), new Vector3(8, 0, 4) };

        public static Mesh Criar()
        {
            float l = RegrasDaTavernaDaCidade.MeiaLargura, f = RegrasDaTavernaDaCidade.MeioFundo;
            var m = new Malhas(Cores.Length);

            // chão escuro em volta (a câmera vê além da parede baixa da frente), assoalho, tapetes e paredes
            m.Bloco(Breu, new Vector3(0, -1.2f, 0), new Vector3(160, 0.5f, 160));
            m.Bloco(Assoalho, new Vector3(0, -0.3f, 0), new Vector3(l * 2 + 1, 0.3f, f * 2 + 1));
            m.Bloco(Tapete, new Vector3(3, 0, -2), new Vector3(9, 0.03f, 7));
            m.Bloco(Ouro, new Vector3(3, 0, -2), new Vector3(9.4f, 0.02f, 7.4f));
            m.Bloco(Tapete, new Vector3(-9, 0, -1.5f), new Vector3(10, 0.03f, 13));
            m.Bloco(Parede, new Vector3(0, 0, f), new Vector3(l * 2 + 1, AlturaDaParede, 1));
            m.Bloco(Parede, new Vector3(-l, 0, 0), new Vector3(1, AlturaDaParede, f * 2 + 1));
            m.Bloco(Parede, new Vector3(l, 0, 0), new Vector3(1, AlturaDaParede, f * 2 + 1));
            // frente baixa com o vão da porta
            m.Bloco(Parede, new Vector3(-(l + 2) / 2 - 0.5f, 0, -f), new Vector3(l - 2, 1, 1));
            m.Bloco(Parede, new Vector3((l + 2) / 2 + 0.5f, 0, -f), new Vector3(l - 2, 1, 1));
            m.Bloco(Viga, new Vector3(-2.2f, 0, -f), new Vector3(0.5f, 3.2f, 0.6f));
            m.Bloco(Viga, new Vector3(2.2f, 0, -f), new Vector3(0.5f, 3.2f, 0.6f));
            m.Bloco(Viga, new Vector3(0, 3.2f, -f), new Vector3(4.9f, 0.5f, 0.6f));

            // pilares e vigas do teto (sem teto: a câmera vê de cima)
            for (int i = -2; i <= 2; i++)
            {
                float x = i * 7.5f;
                m.Bloco(Viga, new Vector3(x, 0, f - 0.7f), new Vector3(0.6f, AlturaDaParede, 0.4f));
                m.Bloco(Viga, new Vector3(x, AlturaDaParede - 0.4f, 0), new Vector3(0.5f, 0.4f, f * 2));
            }
            for (int i = -1; i <= 1; i += 2)
                m.Bloco(Viga, new Vector3(i * (l - 0.7f), 0, 0), new Vector3(0.4f, AlturaDaParede, 0.6f));

            Bancada(m);
            LareiraDePedra(m);
            PalcoDoBardo(m);
            foreach (var p in MesasComuns) MesaRedonda(m, p);
            for (int i = 0; i < RegrasDaTavernaDaCidade.Mesas.Length; i++)
            {
                var c = RegrasDaTavernaDaCidade.Mesas[i];
                MesaDeXadrez(m, new Vector3(c.x, 0, c.z));
            }
            Escada(m);
            Estandartes(m);
            for (int i = -1; i <= 1; i++) Lustre(m, new Vector3(i * 8, 0, 1));

            m.Transformacao = Matrix4x4.identity;
            var malha = m.Criar("Taverna");
            Malhas.ProjetarUv(malha, 1 / ModeloDaCidade.MetrosPorLadrilho);
            return malha;
        }

        // Balcão comprido diante da parede do fundo, prateleiras com garrafas e barris empilhados ao lado
        static void Bancada(Malhas m)
        {
            var b = Balcao + new Vector3(0, 0, -1.4f);
            m.Bloco(Viga, b, new Vector3(11, 1.1f, 1.1f));
            m.Bloco(Assoalho, b + new Vector3(0, 1.1f, 0), new Vector3(11.4f, 0.15f, 1.4f));
            m.Bloco(Ouro, b + new Vector3(0, 0.5f, -0.56f), new Vector3(11, 0.08f, 0.04f));
            for (int k = 0; k < 2; k++)
            {
                float y = 1.6f + k * 1.2f;
                m.Bloco(Viga, new Vector3(Balcao.x, y, 13.3f), new Vector3(10, 0.12f, 0.8f));
                for (int g = 0; g < 9; g++)
                    m.Cilindro(g % 3 == 0 ? Ouro : g % 3 == 1 ? Garrafa : Tapete, new Vector3(Balcao.x - 4.2f + g * 1.05f, y + 0.12f, 13.3f), 0.14f, 0.08f, 0.55f, 6);
            }
            // canecas no balcão
            for (int g = 0; g < 4; g++) m.Cilindro(Vela, b + new Vector3(-3.5f + g * 2.2f, 1.25f, 0), 0.16f, 0.16f, 0.3f, 6);
            foreach (var p in new[] { new Vector3(16, 0, 12), new Vector3(17.4f, 0, 12), new Vector3(16.7f, 1.1f, 12), new Vector3(16, 0, 10.6f) })
            {
                m.Cilindro(Assoalho, p, 0.6f, 0.6f, 1.1f, 10);
                m.Cilindro(Ferro, p + new Vector3(0, 0.2f, 0), 0.62f, 0.62f, 0.08f, 10);
                m.Cilindro(Ferro, p + new Vector3(0, 0.82f, 0), 0.62f, 0.62f, 0.08f, 10);
            }
        }

        static void LareiraDePedra(Malhas m)
        {
            var p = Lareira;
            m.Bloco(Pedra, p + new Vector3(0.3f, 0, 0), new Vector3(1.6f, 3.6f, 4.4f));
            m.Bloco(Breu, p + new Vector3(0.9f, 0, 0), new Vector3(0.5f, 1.8f, 2.4f));
            m.Bloco(Pedra, p + new Vector3(0.6f, 3.6f, 0), new Vector3(1, 1.9f, 2.6f));
            m.Bloco(Viga, p + new Vector3(1.2f, 2.1f, 0), new Vector3(0.6f, 0.3f, 4.8f));
            for (int i = 0; i < 3; i++)
                m.Cilindro(i == 1 ? Vela : Fogo, p + new Vector3(1.1f, 0.1f, -0.5f + i * 0.5f), 0.32f, 0, 0.9f + (i == 1 ? 0.4f : 0), 5, i * 20);
            m.Cilindro(Viga, p + new Vector3(1.1f, 0, 0), 0.9f, 0.9f, 0.12f, 8);
        }

        // Palco redondo com cortina vinho atrás, para o bardo e a dançarina
        static void PalcoDoBardo(Malhas m)
        {
            m.Cilindro(Viga, Palco, 3.4f, 3.2f, 0.5f, 14);
            m.Cilindro(Ouro, Palco + new Vector3(0, 0.5f, 0), 3.2f, 3.2f, 0.04f, 14);
            m.Bloco(Tapete, Palco + new Vector3(3.6f, 0, 0), new Vector3(0.3f, 4.6f, 7));
            m.Bloco(Ouro, Palco + new Vector3(3.5f, 4.4f, 0), new Vector3(0.4f, 0.4f, 7.2f));
        }

        static void MesaRedonda(Malhas m, Vector3 p)
        {
            m.Cilindro(Viga, p, 0.25f, 0.18f, 0.8f, 6);
            m.Cilindro(Assoalho, p + new Vector3(0, 0.8f, 0), 1.1f, 1.1f, 0.14f, 10);
            m.Cilindro(Vela, p + new Vector3(0.2f, 0.94f, 0.1f), 0.12f, 0.12f, 0.26f, 5);
            for (int i = 0; i < 4; i++)
            {
                var q = Quaternion.Euler(0, i * 90 + 45, 0) * new Vector3(0, 0, 1.6f);
                Banquinho(m, p + q);
            }
        }

        static void Banquinho(Malhas m, Vector3 p)
        {
            m.Cilindro(Viga, p, 0.12f, 0.12f, 0.45f, 5);
            m.Cilindro(Assoalho, p + new Vector3(0, 0.45f, 0), 0.38f, 0.38f, 0.1f, 8);
        }

        // Mesa quadrada com o tabuleiro de 8 × 8 em cima e um banco de cada lado (o dos assentos das regras)
        static void MesaDeXadrez(Malhas m, Vector3 p)
        {
            m.Bloco(Viga, p, new Vector3(0.5f, 0.8f, 0.5f));
            m.Bloco(Assoalho, p + new Vector3(0, 0.8f, 0), new Vector3(1.8f, 0.12f, 1.8f));
            float casa = 0.18f, inicio = -casa * 3.5f;
            for (int x = 0; x < 8; x++)
            for (int z = 0; z < 8; z++)
                m.Bloco((x + z) % 2 == 0 ? Viga : CasaClara, p + new Vector3(inicio + x * casa, 0.92f, inicio + z * casa), new Vector3(casa, 0.02f, casa));
            m.Bloco(Ouro, p + new Vector3(0, 0.92f, 0), new Vector3(casa * 8 + 0.08f, 0.01f, casa * 8 + 0.08f));
            foreach (float lado in new[] { -1f, 1f })
                Banquinho(m, p + new Vector3(lado * RegrasDaTavernaDaCidade.AfastamentoDoAssento, 0, 0));
        }

        static void Escada(Malhas m)
        {
            float l = RegrasDaTavernaDaCidade.MeiaLargura, f = RegrasDaTavernaDaCidade.MeioFundo;
            for (int i = 0; i < 8; i++)
                m.Bloco(Assoalho, new Vector3(-l + 5 + i * 0.7f, 0, f - 1.2f), new Vector3(0.7f, 0.45f * (i + 1), 1.6f));
            m.Bloco(Viga, new Vector3(-l + 4.5f, 3.6f, f - 1.2f), new Vector3(4, 0.25f, 1.8f));
            m.Bloco(Viga, new Vector3(-l + 8.2f, 0, f - 2.1f), new Vector3(0.2f, 4.2f, 0.2f));
        }

        static void Estandartes(Malhas m)
        {
            float l = RegrasDaTavernaDaCidade.MeiaLargura, f = RegrasDaTavernaDaCidade.MeioFundo;
            for (int i = -1; i <= 1; i += 2)
            {
                var p = new Vector3(i * 11, 2, f - 0.55f);
                m.Bloco(i < 0 ? Estandarte : Tapete, p, new Vector3(1.8f, 2.8f, 0.08f));
                m.Bloco(Ouro, p + new Vector3(0, 2.8f, 0), new Vector3(2.1f, 0.15f, 0.14f));
                m.Bloco(Ouro, p + new Vector3(0, 1.2f, -0.05f), new Vector3(0.6f, 0.6f, 0.04f));
            }
            m.Bloco(Estandarte, new Vector3(l - 0.55f, 2, -4), new Vector3(0.08f, 2.6f, 1.6f));
        }

        static void Lustre(Malhas m, Vector3 p)
        {
            float y = AlturaDaParede - 0.4f;
            m.Cilindro(Ferro, p + new Vector3(0, y - 1.4f, 0), 0.04f, 0.04f, 1.4f, 4);
            m.Cilindro(Ferro, p + new Vector3(0, y - 1.5f, 0), 1.1f, 1.1f, 0.1f, 10);
            for (int i = 0; i < 6; i++)
            {
                var q = Quaternion.Euler(0, i * 60, 0) * new Vector3(0, 0, 1.05f);
                m.Cilindro(Vela, p + q + new Vector3(0, y - 1.4f, 0), 0.07f, 0.07f, 0.28f, 4);
                m.Cilindro(Fogo, p + q + new Vector3(0, y - 1.12f, 0), 0.06f, 0, 0.16f, 4);
            }
        }
    }
}
