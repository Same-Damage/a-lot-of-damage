using System.Collections.Generic;
using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

namespace ALotOfDamage.UI
{
    // Primeiro um cartão por vaga (quem está fora e quando volta, Coletar), depois um por missão (Mandar o follower
    // escolhido, com Trocar para passar ao próximo livre). O detalhe mostra o que a vaga ou a missão rende.
    public class JanelaDasExpedicoes : JanelaDeCartoes
    {
        protected override string Titulo => "Expedições";
        protected override Key Tecla => Key.X;   // Q e E giram a câmera
        protected override IconeDoHud Icone => IconeDoHud.Expedicoes;
        protected override SistemaDoJogo? Sistema => SistemaDoJogo.Expedicoes;
        protected override CategoriaDoMenu Categoria => CategoriaDoMenu.Companheiros;
        protected override int Ordem => 9;

        ListarExpedicoes listar;
        IniciarExpedicao iniciar;
        ColetarExpedicao coletar;
        ListarFollowers listarFollowers;

        readonly List<DefinicaoDeFollower> disponiveis = new List<DefinicaoDeFollower>();
        List<SituacaoDaExpedicao> expedicoes;
        int indiceDoFollower;

        [Inject]
        public void Construir(ListarExpedicoes listar, IniciarExpedicao iniciar, ColetarExpedicao coletar, ListarFollowers listarFollowers)
        {
            this.listar = listar;
            this.iniciar = iniciar;
            this.coletar = coletar;
            this.listarFollowers = listarFollowers;
        }

        int Vagas => catalogo.VagasDeExpedicao;
        protected override int Cartoes => Vagas + catalogo.Missoes.Count;
        protected override Sprite IconeDoCartao(int i) => SpriteDoIcone(i < Vagas ? IconeDoHud.Followers : IconeDoHud.Expedicoes);
        protected override string RotuloExtra(int i) => i < Vagas ? null : "Trocar";

        DefinicaoDeFollower FollowerEscolhido => disponiveis.Count == 0 ? null : disponiveis[indiceDoFollower % disponiveis.Count];
        bool TemVagaLivre => expedicoes.Count < Vagas;

        protected override void AgirExtra(int i) => indiceDoFollower++;

        protected override void Agir(int i)
        {
            if (i < Vagas)
            {
                var r = coletar.Executar(i);
                if (r == null) return;
                string texto = $"{r.Value.Follower} voltou: +{r.Value.Cristais} cristais  +{r.Value.Essencia} essência";
                foreach (var m in r.Value.Materiais) texto += $"  +{m.Valor} {catalogo.NomeDoMaterial(m.Id)}";
                if (r.Value.Itens > 0) texto += $"  +{r.Value.Itens} item(ns)";
                faixa.Mostrar(texto, 2.5f);
                return;
            }
            var f = FollowerEscolhido;
            if (f != null && iniciar.Executar(catalogo.Missoes[i - Vagas].Id, f.Id)) faixa.Mostrar($"{f.Nome} partiu em expedição!", 1.5f);
        }

        protected override void AtualizarConteudo()
        {
            expedicoes = listar.Executar();
            var p = Progresso;
            disponiveis.Clear();
            foreach (var s in listarFollowers.Executar())
                if (s.Estrelas > 0 && !s.Ativo && !p.EmExpedicao(s.Definicao.Id)) disponiveis.Add(s.Definicao);
            // os mais raros primeiro: trazem mais
            disponiveis.Sort((a, b) => b.Raridade.CompareTo(a.Raridade));
            base.AtualizarConteudo();
        }

        static string Tempo(double segundos)
        {
            int min = (int)System.Math.Ceiling(segundos / 60);
            return $"{min / 60} h {min % 60:00} min";
        }

        protected override void PreencherCartao(int i, Cartao c)
        {
            c.BarraDoMarco(-1, "");
            if (i < Vagas)
            {
                c.Titulo($"VAGA {i + 1}");
                if (i >= expedicoes.Count)
                {
                    c.Valor("Livre: escolha uma missão abaixo.");
                    c.ProximoNeutro("");
                    c.Acao(null, false);
                    return;
                }
                var e = expedicoes[i];
                c.Valor($"{e.Follower?.Nome} em {e.Missao?.Nome}");
                c.Proximo(e.Pronta ? "Voltou! Colete a recompensa." : $"Volta em {Tempo(e.SegundosRestantes)}", e.Pronta);
                c.Acao("Coletar", e.Pronta);
                return;
            }
            var m = catalogo.Missoes[i - Vagas];
            var f = FollowerEscolhido;
            bool pode = f != null && TemVagaLivre;
            c.Titulo(m.Nome.ToUpperInvariant(), $"· {m.Horas:0} h");
            c.Valor($"{m.Cristais} cristais, material de {m.Lutas} lutas e chance de item");
            if (f == null) c.ProximoNeutro("Nenhum follower livre (o ativo luta com você)");
            else c.Proximo($"Mandar: {f.Nome} ({RegrasDosItens.Nome(f.Raridade)})", pode);
            c.Acao("Mandar", pode);
            c.AcaoExtra("Trocar", disponiveis.Count > 1);
        }

        protected override void PreencherDetalhe(int i, Detalhe d)
        {
            d.Custo(null);
            if (i < Vagas)
            {
                bool ocupada = i < expedicoes.Count;
                d.Nome($"VAGA {i + 1}", "Followers que você tem, fora o ativo, saem em missão e voltam com cristais, material da região e itens.");
                if (!ocupada)
                {
                    d.Atual("Situação", "Livre");
                    d.Proximo("Próximo passo", "Escolha uma missão e mande um follower.");
                    d.Acao(null, false);
                    return;
                }
                var e = expedicoes[i];
                d.Atual("Em missão", $"{e.Follower?.Nome} em {e.Missao?.Nome}");
                d.Proximo("Retorno", e.Pronta ? $"<color={TemaVisual.HexPositivo}>Voltou!</color>" : $"Em {Tempo(e.SegundosRestantes)}");
                d.Acao("COLETAR", e.Pronta);
                return;
            }
            var m = catalogo.Missoes[i - Vagas];
            var f = FollowerEscolhido;
            d.Nome(m.Nome.ToUpperInvariant(), $"Dura {m.Horas:0} h. O que volta cresce com a raridade e as estrelas do follower.");
            d.Atual("Recompensa base", $"{m.Cristais} cristais · material de {m.Lutas} lutas · {m.ChanceDeItem * 100:0}% de item");
            d.Proximo("Follower", f == null ? "Nenhum livre" : $"{f.Nome} ({RegrasDosItens.Nome(f.Raridade)})");
            d.Acao(TemVagaLivre ? "MANDAR" : "SEM VAGA", f != null && TemVagaLivre);
        }
    }
}
