using System.Collections.Generic;
using System.Text;
using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

namespace ALotOfDamage.UI
{
    // Um cartão por poção (preparar com ingredientes da coleta e ouro); o detalhe mostra a receita e quanto tempo vale
    public class JanelaDaAlquimia : JanelaDeCartoes
    {
        protected override string Titulo => "Alquimia";
        protected override Key Tecla => Key.L;
        protected override IconeDoHud Icone => IconeDoHud.Alquimia;
        protected override SistemaDoJogo? Sistema => SistemaDoJogo.Alquimia;
        protected override CategoriaDoMenu Categoria => CategoriaDoMenu.Poder;
        protected override int Ordem => 10;

        ListarPocoes listar;
        PrepararPocao preparar;
        List<SituacaoDaPocao> situacoes;
        readonly StringBuilder receita = new StringBuilder();

        [Inject]
        public void Construir(ListarPocoes listar, PrepararPocao preparar)
        {
            this.listar = listar;
            this.preparar = preparar;
        }

        protected override int Cartoes => catalogo.Pocoes.Count;
        protected override Sprite IconeDoCartao(int i) => SpriteDoIcone(IconeDoHud.Alquimia);

        protected override void Agir(int i)
        {
            if (preparar.Executar(catalogo.Pocoes[i].Id)) faixa.Mostrar("Poção preparada!", 1.2f);
        }

        protected override void AtualizarConteudo()
        {
            situacoes = listar.Executar();
            base.AtualizarConteudo();
        }

        static string Estado(SituacaoDaPocao s) =>
            !s.Ativa ? "Inativa" : double.IsInfinity(s.MinutosRestantes) ? "Ativa até a próxima coleta AFK" : $"Ativa: {System.Math.Ceiling(s.MinutosRestantes)} min";

        bool Pode(SituacaoDaPocao s) => s.TemIngredientes && s.CustoEmOuro <= Progresso.Ouro;

        string Receita(DefinicaoDePocao d)
        {
            var p = Progresso;
            receita.Clear();
            foreach (var ing in d.Ingredientes)
                receita.Append(ing.Valor).Append(' ').Append(catalogo.NomeDoMaterial(ing.Id)).Append(" (tem ").Append(p.Material(ing.Id)).Append(")  ");
            return receita.ToString();
        }

        protected override void PreencherCartao(int i, Cartao c)
        {
            var s = situacoes[i];
            c.Titulo(s.Definicao.Nome.ToUpperInvariant(), s.Ativa ? "· ativa" : null);
            c.Valor(s.Definicao.Descricao);
            c.BarraDoMarco(-1, "");
            c.Proximo($"{Receita(s.Definicao)}· {FormatadorDeNumeros.Formatar(s.CustoEmOuro)} ouro", Pode(s));
            c.Acao("Preparar", Pode(s));
        }

        protected override void PreencherDetalhe(int i, Detalhe d)
        {
            var s = situacoes[i];
            d.Nome(s.Definicao.Nome.ToUpperInvariant(), s.Definicao.Descricao);
            d.Atual("Situação", s.Ativa ? $"<color={TemaVisual.HexPositivo}>{Estado(s)}</color>" : Estado(s));
            d.Proximo("Ingredientes", Receita(s.Definicao));
            d.Custo($"{FormatadorDeNumeros.Formatar(s.CustoEmOuro)} Ouro");
            d.Acao("PREPARAR", Pode(s));
        }
    }
}
