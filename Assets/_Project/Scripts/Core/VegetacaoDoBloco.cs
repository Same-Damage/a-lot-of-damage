using System;
using System.Collections.Generic;

namespace ALotOfDamage.Core
{
    public struct ItemDoBloco
    {
        public string Peca;       // nome do sprite
        public float X, Z, Escala;
        public float Raio;        // 0 = dá para passar por cima
    }

    // Árvores, pedras, cristais e mato de um bloco, plantados conforme o terreno da pintura
    public static class VegetacaoDoBloco
    {
        const float Passo = 5.5f;

        public static List<ItemDoBloco> Do(RelevoDoBloco relevo)
        {
            // a semente é a posição, então o bloco nasce sempre igual
            var sorteio = new Random(relevo.Linha * MapaDosCamposVerdes.Lado + relevo.Coluna);
            var itens = new List<ItemDoBloco>();
            float meio = relevo.Lado / 2;
            float Acaso() => (float)sorteio.NextDouble();

            void Por(float x, float z, float raio, params string[] pecas) =>
                itens.Add(new ItemDoBloco { Peca = pecas[sorteio.Next(pecas.Length)], X = x, Z = z, Escala = 0.8f + Acaso() * 0.4f, Raio = raio });

            for (float cz = -meio + Passo / 2; cz < meio - 1; cz += Passo)
            for (float cx = -meio + Passo / 2; cx < meio - 1; cx += Passo)
            {
                float x = cx + (Acaso() - 0.5f) * 3, z = cz + (Acaso() - 0.5f) * 3, chance = Acaso();
                switch (relevo.Tipo(x, z))
                {
                    case Terreno.Mata: Por(x, z, 0.7f, "carvalho", "pinheiro"); break;
                    case Terreno.Grama:
                        if (chance < 0.1f) Por(x, z, 0, "mato", "mato", "arbusto", "flores");
                        break;
                    case Terreno.Pantano:
                        if (chance < 0.2f) Por(x, z, 0.6f, "arvore_morta", "tronco_caido", "toco");
                        break;
                    case Terreno.RochaEscura:
                        if (chance < 0.12f) Por(x, z, 0.9f, "pedra", "arvore_morta");
                        break;
                    case Terreno.Montanha:
                        if (chance < 0.12f) Por(x, z, 0, "pedra");
                        break;
                }
            }

            // o que a pintura mostra num lugar certo (medidas sobre ela, 1024 de lado)
            void Grupo(string peca, int quantidade, params (int U, int V)[] lugares)
            {
                foreach (var (u, v) in lugares)
                {
                    var (x, z, dentro) = ConstrucoesDoBloco.NoBloco(relevo, u, v);
                    if (!dentro) continue;
                    for (int i = 0; i < quantidade; i++)
                        Por(x + (Acaso() - 0.5f) * 14, z + (Acaso() - 0.5f) * 14, 0.9f, peca);
                }
            }
            Grupo("cristal", 6, (635, 330), (668, 408), (846, 355), (820, 310), (600, 345));
            Grupo("pedra", 10, (645, 245), (697, 245), (580, 290), (778, 440), (770, 550), (905, 358), (830, 175));
            Grupo("pedra", 4, (230, 185), (257, 178), (147, 366), (225, 332), (215, 392), (388, 768), (437, 797), (567, 748));

            // nada em cima da trilha ou da água
            itens.RemoveAll(i => Math.Abs(i.X) > meio - 1 || Math.Abs(i.Z) > meio - 1
                || relevo.Tipo(i.X, i.Z) == Terreno.Trilha || relevo.Tipo(i.X, i.Z) == Terreno.Agua);
            return itens;
        }
    }
}
