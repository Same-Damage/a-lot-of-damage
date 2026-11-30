using System;
using System.Collections.Generic;
using System.IO;
using ALotOfDamage.Core;
using UnityEngine;

namespace ALotOfDamage.Infrastructure
{
    // Progresso só em memória, até existir save local ou o servidor
    public class RepositorioDeProgressoEmMemoria : IRepositorioDeProgresso
    {
        readonly Progresso progresso = new Progresso();

        public Progresso Carregar() => progresso;

        public void Salvar(Progresso p) { }
    }

    // Preferências do aparelho num arquivo pequeno ao lado do save (a abertura já vista); nos testes, só na memória
    public class PreferenciasDoAparelho : IPreferenciasDoAparelho
    {
        [Serializable]
        class Dados { public bool IntroVista; }

        readonly string caminho;
        Dados dados;

        public PreferenciasDoAparelho(string caminho) => this.caminho = caminho;

        Dados Atual
        {
            get
            {
                if (dados != null) return dados;
                try { if (caminho != null && File.Exists(caminho)) dados = JsonUtility.FromJson<Dados>(File.ReadAllText(caminho)); }
                catch (Exception) { }
                return dados ?? (dados = new Dados());
            }
        }

        public bool IntroVista => Atual.IntroVista;

        public void MarcarIntroVista()
        {
            Atual.IntroVista = true;
            if (caminho == null) return;
            Directory.CreateDirectory(Path.GetDirectoryName(caminho));
            File.WriteAllText(caminho, JsonUtility.ToJson(Atual));
        }
    }

    // Conta guardada só na memória (testes automáticos não mexem no save de quem desenvolve)
    public class ArmazemDaContaEmMemoria : IArmazemDaConta
    {
        DadosDaConta conta;
        public DadosDaConta Ler() => conta;
        public void Gravar(DadosDaConta c) => conta = c;
    }

    // Conta salva em JSON num arquivo do dispositivo. Grava num temporário e troca, para não corromper o save.
    // Sem conta ainda, lê o save antigo (um progresso só), que vira o primeiro personagem
    public class ArmazemDaContaEmArquivo : IArmazemDaConta
    {
        readonly string caminho, caminhoDoSaveAntigo;

        public ArmazemDaContaEmArquivo(string caminho, string caminhoDoSaveAntigo = null)
        {
            this.caminho = caminho;
            this.caminhoDoSaveAntigo = caminhoDoSaveAntigo;
        }

        public DadosDaConta Ler()
        {
            try
            {
                if (File.Exists(caminho))
                {
                    var conta = SerializadorDeProgresso.LerConta(File.ReadAllText(caminho));
                    if (conta == null) Debug.LogWarning("Save ilegível, começando do zero.");
                    return conta;
                }
                if (!string.IsNullOrEmpty(caminhoDoSaveAntigo) && File.Exists(caminhoDoSaveAntigo))
                    return SerializadorDeProgresso.LerConta(File.ReadAllText(caminhoDoSaveAntigo));
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Save ilegível, começando do zero: {e.Message}");
            }
            return null;
        }

        public void Gravar(DadosDaConta conta)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(caminho));
            string temporario = caminho + ".tmp";
            File.WriteAllText(temporario, JsonUtility.ToJson(conta));
            if (File.Exists(caminho)) File.Delete(caminho);
            File.Move(temporario, caminho);
        }
    }

    // Catálogo lido dos ScriptableObjects de Data/Resources
    public class CatalogoDeBalanceamento : ICatalogo
    {
        public IReadOnlyList<DefinicaoDeUpgrade> Upgrades { get; }
        public IReadOnlyList<DefinicaoDeItem> Itens { get; }
        public IReadOnlyList<DefinicaoDeMonstro> Monstros { get; }
        public ParametrosDoBestiario Bestiario { get; }
        public IReadOnlyList<DefinicaoDeClasse> Classes { get; }
        public IReadOnlyList<DefinicaoDeFollower> Followers { get; }
        public ParametrosDoGacha Gacha { get; }
        public ParametrosDaCampanha Campanha { get; }
        public ParametrosDosItens ParametrosDosItens { get; }
        public IReadOnlyList<DefinicaoDeConquista> Conquistas { get; }
        public IReadOnlyList<DefinicaoDeReliquia> Reliquias { get; }
        public IReadOnlyList<DefinicaoDePredio> Predios { get; }
        public double LimiteDaTavernaEmHoras { get; }
        public IReadOnlyList<DefinicaoDeMissao> Missoes { get; }
        public int VagasDeExpedicao { get; }
        public IReadOnlyList<DefinicaoDeRecurso> Recursos { get; }
        public IReadOnlyList<DefinicaoDePocao> Pocoes { get; }
        public IReadOnlyList<LiberacaoDeSistema> Liberacoes { get; }
        public IReadOnlyList<DefinicaoDeCapitulo> Capitulos { get; }
        public IReadOnlyList<DefinicaoDeMissaoDiaria> MissoesDiarias { get; }
        public ParametrosDasReliquias ParametrosDasReliquias { get; }
        public ParametrosDasConquistas ParametrosDasConquistas { get; }
        public IReadOnlyList<DefinicaoDeRegiao> Regioes { get; }
        public ParametrosDaGuilda Guilda { get; }
        public ParametrosDaArena Arena { get; }

        public CatalogoDeBalanceamento()
        {
            var bestiario = BalanceamentoDoBestiario.Carregar();
            Upgrades = BalanceamentoDeUpgrades.Carregar().upgrades;
            var forja = BalanceamentoDaForja.Carregar();
            Itens = forja.itens;
            ParametrosDosItens = forja.parametros;
            Monstros = bestiario.monstros;
            Bestiario = bestiario.parametros;
            var personagens = BalanceamentoDePersonagens.Carregar();
            Classes = personagens.classes;
            Followers = personagens.followers;
            Gacha = personagens.gacha;
            var campanha = BalanceamentoDaCampanha.Carregar();
            Campanha = campanha.parametros;
            Regioes = campanha.regioes;
            Recursos = campanha.recursos;
            Pocoes = campanha.pocoes;
            var historia = BalanceamentoDaHistoria.Carregar();
            Liberacoes = historia.liberacoes;
            Capitulos = historia.capitulos;
            MissoesDiarias = historia.missoesDiarias;
            var conquistas = BalanceamentoDasConquistas.Carregar();
            Conquistas = conquistas.conquistas;
            ParametrosDasConquistas = conquistas.parametros;
            var reliquias = BalanceamentoDasReliquias.Carregar();
            Reliquias = reliquias.reliquias;
            ParametrosDasReliquias = reliquias.parametros;
            var online = BalanceamentoDaGuilda.Carregar();
            Guilda = online.parametros;
            Arena = online.arena;
            var taverna = BalanceamentoDaTaverna.Carregar();
            Predios = taverna.predios;
            LimiteDaTavernaEmHoras = taverna.limiteEmHoras;
            Missoes = taverna.missoes;
            VagasDeExpedicao = taverna.vagasDeExpedicao;
        }
    }

    public class RelogioDoSistema : IRelogio
    {
        public DateTime AgoraUtc => DateTime.UtcNow;
    }

    public class SorteioDaUnity : ISorteio
    {
        public double Proximo() => UnityEngine.Random.value;
    }
}
