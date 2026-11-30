using System;
using System.Collections.Generic;

namespace ALotOfDamage.Core
{
    [Serializable]
    public class ParametrosDaCampanha
    {
        public double VidaBase = 100;
        public double CrescimentoPorEstagio = 1.32;
        public double OuroPorVida = 0.35;
        public int VitoriasParaAvancar = 15;
        public int ChefeACada = 5;
        public double MultiplicadorDeVidaDoChefe = 10;
        public int EstagiosPorRegiao = 10;

        // Recompensa AFK: o herói luta sozinho (só auto-ataque e follower) no estágio atual enquanto o jogador está fora
        public double FracaoDoAfk = 0.25;           // parte das lutas que vira recompensa
        public double LimiteDoAfkEmHoras = 12;
        public double SegundosEntreLutasNoAfk = 5;
        public double MinimoDoAfkEmSegundos = 60;   // menos que isso não abre a janela de recompensa

        // Ascensão: recomeçar em troca de Almas, que multiplicam todo o dano para sempre
        public int EstagioMinimoDaAscensao = 50;
        public int EstagioBaseDasAlmas = 45;        // Almas = (estágio − base)² ÷ divisor
        public double DivisorDasAlmas = 5;
        public double BonusPorAlma = 0.1;           // cada Alma soma 10% de dano
    }

    [Serializable]
    public class DefinicaoDeRegiao
    {
        public string Nome;
        public List<string> Monstros = new List<string>();   // ids de DefinicaoDeMonstro que aparecem no mapa
        public VisualDaRegiao Visual = new VisualDaRegiao();   // cores, luz e objetos do mapa nesta região
        public int Estagios;                                     // quantos estágios dura; 0 = EstagiosPorRegiao
    }

    public struct ProgressoDaCampanha
    {
        public int Estagio;
        public int VitoriasNoEstagio;
        public bool Avancou;
    }

    // Campanha infinita: estágios com vida crescente, chefe periódico e regiões que mudam o mapa
    public static class RegrasDaCampanha
    {
        public static double VidaDoInimigo(ParametrosDaCampanha p, int estagio, double multiplicadorDoTipo, bool chefe) =>
            p.VidaBase * Math.Pow(p.CrescimentoPorEstagio, estagio - 1) * multiplicadorDoTipo
            * (chefe ? p.MultiplicadorDeVidaDoChefe : 1);

        public static double Ouro(ParametrosDaCampanha p, double vida) => vida * p.OuroPorVida;

        public static bool EhEstagioDeChefe(ParametrosDaCampanha p, int estagio) =>
            p.ChefeACada > 0 && estagio % p.ChefeACada == 0;

        public static DefinicaoDeRegiao Regiao(ParametrosDaCampanha p, IReadOnlyList<DefinicaoDeRegiao> regioes, int estagio)
        {
            if (regioes == null || regioes.Count == 0) return null;
            int Duracao(DefinicaoDeRegiao r) => r.Estagios > 0 ? r.Estagios : Math.Max(1, p.EstagiosPorRegiao);
            int volta = 0;
            foreach (var r in regioes) volta += Duracao(r);
            // depois da última, as regiões recomeçam
            int posicao = (Math.Max(1, estagio) - 1) % volta;
            foreach (var r in regioes)
            {
                if (posicao < Duracao(r)) return r;
                posicao -= Duracao(r);
            }
            return regioes[regioes.Count - 1];
        }

        // Primeiro estágio da região de índice i (na primeira volta pelas regiões)
        public static int PrimeiroEstagio(ParametrosDaCampanha p, IReadOnlyList<DefinicaoDeRegiao> regioes, int indice)
        {
            int estagio = 1;
            for (int i = 0; i < indice && i < regioes.Count; i++)
                estagio += regioes[i].Estagios > 0 ? regioes[i].Estagios : Math.Max(1, p.EstagiosPorRegiao);
            return estagio;
        }

        // Qual monstro ocupa cada ponto do mapa: os pontos se revezam entre os monstros da região;
        // o chefe é sempre o último (o mais forte) da lista
        public static string MonstroDoPonto(DefinicaoDeRegiao regiao, int indiceDoPonto, bool chefe)
        {
            if (regiao == null || regiao.Monstros.Count == 0) return null;
            return chefe ? regiao.Monstros[regiao.Monstros.Count - 1] : regiao.Monstros[indiceDoPonto % regiao.Monstros.Count];
        }

        // Estágio normal: N vitórias avançam. Estágio de chefe: só o chefe avança; as outras lutas só dão recompensa.
        public static ProgressoDaCampanha AposVitoria(ParametrosDaCampanha p, int estagio, int vitoriasNoEstagio, bool chefe)
        {
            bool deChefe = EhEstagioDeChefe(p, estagio);
            if (deChefe ? chefe : vitoriasNoEstagio + 1 >= p.VitoriasParaAvancar)
                return new ProgressoDaCampanha { Estagio = estagio + 1, VitoriasNoEstagio = 0, Avancou = true };

            return new ProgressoDaCampanha
            {
                Estagio = estagio,
                VitoriasNoEstagio = Math.Min(vitoriasNoEstagio + 1, p.VitoriasParaAvancar),
            };
        }
    }
}
