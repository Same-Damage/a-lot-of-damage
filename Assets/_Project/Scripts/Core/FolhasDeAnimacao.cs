using System;
using System.Collections.Generic;

namespace ALotOfDamage.Core
{
    public enum AnimacaoDaFolha { Parado, Andar, Preparo, Golpe, Dano, Morte, Uivo }

    // Folha de quadros de uma arte pronta de batalha (Resources/Batalha/<nome>.png): uma grade de casas do mesmo tamanho,
    // da esquerda para a direita e de cima para baixo, com o pé de cada quadro na base da casa, olhando para a direita
    public sealed class FolhaDeAnimacao
    {
        public string Arquivo { get; }
        public int Colunas { get; }
        public int Linhas { get; }
        // altura da casa no mundo, em metros
        public float Altura { get; }

        readonly Dictionary<AnimacaoDaFolha, (int[] Quadros, float PorSegundo, bool Repete)> animacoes;

        public FolhaDeAnimacao(string arquivo, int colunas, int linhas, float altura,
            Dictionary<AnimacaoDaFolha, (int[] Quadros, float PorSegundo, bool Repete)> animacoes)
        {
            Arquivo = arquivo; Colunas = colunas; Linhas = linhas; Altura = altura; this.animacoes = animacoes;
        }

        public int[] Quadros(AnimacaoDaFolha a) => animacoes.TryGetValue(a, out var x) ? x.Quadros : animacoes[AnimacaoDaFolha.Parado].Quadros;
        public float QuadrosPorSegundo(AnimacaoDaFolha a) => animacoes.TryGetValue(a, out var x) ? x.PorSegundo : 8;
        public bool Repete(AnimacaoDaFolha a) => animacoes.TryGetValue(a, out var x) && x.Repete;
        public bool Tem(AnimacaoDaFolha a) => animacoes.ContainsKey(a);

        // Quadro da animação depois de "tempo" segundos dela; as que não repetem param no último
        public int Quadro(AnimacaoDaFolha a, float tempo)
        {
            var q = Quadros(a);
            int i = (int)Math.Floor(Math.Max(0, tempo) * QuadrosPorSegundo(a));
            return q[Repete(a) ? i % q.Length : Math.Min(i, q.Length - 1)];
        }

        // Quadro pelo andamento (0 a 1) de uma ação com duração dada pelo jogo, como o golpe
        public int QuadroPorProgresso(AnimacaoDaFolha a, float progresso)
        {
            var q = Quadros(a);
            return q[Math.Min(q.Length - 1, (int)(Math.Max(0, progresso) * q.Length))];
        }
    }

    public static class FolhasDeAnimacao
    {
        // Lobo: 27 quadros em 6×5 casas, recortados da folha original na ordem parado, andar, golpe, dano, morte e uivo
        static readonly FolhaDeAnimacao lobo = new FolhaDeAnimacao("monstro_Quadrupede_folha", 6, 5, 3.05f,
            new Dictionary<AnimacaoDaFolha, (int[], float, bool)>
            {
                [AnimacaoDaFolha.Parado] = (new[] { 0, 1, 2, 3, 4, 3, 2, 1 }, 10, true),
                [AnimacaoDaFolha.Andar] = (new[] { 5, 6, 7, 8, 9, 10, 11 }, 14, true),
                // agacha e rosna antes do bote, para o jogador ver o ataque chegando
                [AnimacaoDaFolha.Preparo] = (new[] { 12, 13 }, 6, false),
                [AnimacaoDaFolha.Golpe] = (new[] { 12, 13, 14, 15, 16, 17, 18 }, 14, false),
                [AnimacaoDaFolha.Dano] = (new[] { 19, 20, 21 }, 12, false),
                [AnimacaoDaFolha.Morte] = (new[] { 22, 23, 24, 25 }, 10, false),
                [AnimacaoDaFolha.Uivo] = (new[] { 26, 26, 26 }, 7, false),
            });

        public static FolhaDeAnimacao Do(FormaDoMonstro forma) => forma == FormaDoMonstro.Quadrupede ? lobo : null;
    }
}
