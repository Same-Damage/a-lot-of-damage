using System.Collections.Generic;
using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

namespace ALotOfDamage.UI
{
    // Um cartão por conquista, com a barra até o próximo degrau; coletar dá cristais e +1% de dano por degrau
    public class JanelaDasConquistas : JanelaDeCartoes
    {
        protected override string Titulo => "Conquistas";
        protected override Key Tecla => Key.C;
        protected override CategoriaDoMenu Categoria => CategoriaDoMenu.Poder;
        protected override int Ordem => 4;
        protected override IconeDoHud Icone => IconeDoHud.Conquistas;
        protected override SistemaDoJogo? Sistema => SistemaDoJogo.Conquistas;
        protected override TipoDePendencia? Pendencia => TipoDePendencia.Conquista;

        ListarConquistas listar;
        ColetarConquista coletar;
        List<SituacaoDaConquista> situacoes;

        [Inject]
        public void Construir(ListarConquistas listar, ColetarConquista coletar)
        {
            this.listar = listar;
            this.coletar = coletar;
        }

        protected override int Cartoes => catalogo.Conquistas.Count;
        protected override Sprite IconeDoCartao(int i) => SpriteDoIcone(IconeDoHud.Conquistas);

        protected override void Agir(int i)
        {
            int cristais = coletar.Executar(catalogo.Conquistas[i].Id);
            if (cristais > 0) faixa.Mostrar($"CONQUISTA! +{cristais} cristais · +1% de dano por degrau", 2f);
        }

        protected override void AtualizarConteudo()
        {
            situacoes = listar.Executar();
            base.AtualizarConteudo();
        }

        static string TextoDoProgresso(SituacaoDaConquista s) =>
            s.Completa ? "Completa!" : $"{FormatadorDeNumeros.Formatar(s.Valor)}/{FormatadorDeNumeros.Formatar(s.ProximaMeta)}";

        protected override void PreencherCartao(int i, Cartao c)
        {
            var s = situacoes[i];
            c.Titulo(s.Nome.ToUpperInvariant(), $"· {s.Coletadas}/{s.TotalDeDegraus}");
            c.Valor(s.Completa ? "Todos os degraus atingidos." : s.Texto);
            c.BarraDoMarco(s.Completa ? 1 : (float)System.Math.Min(1, s.Valor / s.ProximaMeta), TextoDoProgresso(s));
            if (s.Prontas > 0) c.Proximo($"Pronta: +{s.CristaisProntos} cristais", true);
            else c.ProximoNeutro(s.Completa ? "Completa" : "Continue jogando para o próximo degrau");
            c.Acao(s.Completa && s.Prontas == 0 ? null : "Coletar", s.Prontas > 0);
        }

        protected override void PreencherDetalhe(int i, Detalhe d)
        {
            var s = situacoes[i];
            d.Nome(s.Nome.ToUpperInvariant(), s.Texto);
            d.Atual("Degraus", $"{s.Coletadas} de {s.TotalDeDegraus} coletados: +{s.Coletadas}% em todo o dano");
            d.Proximo("Próximo degrau", s.Completa ? "Completa" : TextoDoProgresso(s));
            d.Custo(null);
            d.Acao(s.Prontas > 0 ? $"COLETAR +{s.CristaisProntos}" : "COLETAR", s.Prontas > 0);
        }
    }
}
