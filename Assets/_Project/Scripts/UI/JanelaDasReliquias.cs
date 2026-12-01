using System.Collections.Generic;
using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

namespace ALotOfDamage.UI
{
    // Um cartão por relíquia (montar ou melhorar com fragmentos de chefe); o detalhe mostra o bônus atual e o próximo
    public class JanelaDasReliquias : JanelaDeCartoes
    {
        protected override string Titulo => "Relíquias";
        protected override Key Tecla => Key.R;
        protected override IconeDoHud Icone => IconeDoHud.Reliquias;
        protected override SistemaDoJogo? Sistema => SistemaDoJogo.Reliquias;
        protected override CategoriaDoMenu Categoria => CategoriaDoMenu.Poder;
        protected override int Ordem => 7;

        ListarReliquias listar;
        MelhorarReliquia melhorar;
        List<SituacaoDaReliquia> situacoes;

        [Inject]
        public void Construir(ListarReliquias listar, MelhorarReliquia melhorar)
        {
            this.listar = listar;
            this.melhorar = melhorar;
        }

        protected override int Cartoes => catalogo.Reliquias.Count;
        protected override Sprite IconeDoCartao(int i) => SpriteDoIcone(IconeDoHud.Reliquias);

        protected override void Agir(int i)
        {
            var r = catalogo.Reliquias[i];
            if (melhorar.Executar(r.Id)) faixa.Mostrar($"{r.Nome} nível {Progresso.NivelDaReliquia(r.Id)}!", 1.5f);
        }

        protected override void AtualizarConteudo()
        {
            situacoes = listar.Executar();
            base.AtualizarConteudo();
        }

        static string Bonus(double b) => $"+{b * 100:0.#}%";

        protected override void PreencherCartao(int i, Cartao c)
        {
            var s = situacoes[i];
            long fragmentos = Progresso.Fragmentos;
            c.Titulo(s.Definicao.Nome.ToUpperInvariant(), s.Nivel > 0 ? $"· nível {s.Nivel}" : "· não montada");
            c.Valor(s.Definicao.Descricao);
            c.BarraDoMarco(-1, "");
            if (s.Custo < 0) { c.ProximoNeutro("Nível máximo"); c.Acao(null, false); return; }
            bool pode = s.Custo <= fragmentos;
            c.Proximo($"Próximo: {Bonus(s.BonusNoProximo)} · Custo: {s.Custo} fragmentos", pode);
            c.Acao(s.Nivel == 0 ? "Montar" : "Melhorar", pode);
        }

        protected override void PreencherDetalhe(int i, Detalhe d)
        {
            var s = situacoes[i];
            long fragmentos = Progresso.Fragmentos;
            d.Nome(s.Definicao.Nome.ToUpperInvariant(), s.Definicao.Descricao);
            d.Atual("Efeito Atual", s.Nivel > 0 ? $"Nível {s.Nivel}: {Bonus(s.Bonus)}" : "Ainda não montada");
            if (s.Custo < 0)
            {
                d.Proximo("Efeito Próximo", "Nível máximo");
                d.Custo(null);
                d.Acao(null, false);
                return;
            }
            d.Proximo("Efeito Próximo", $"Nível {s.Nivel + 1}: {Bonus(s.BonusNoProximo)}  <color={TemaVisual.HexPositivo}>► {Bonus(s.BonusNoProximo - s.Bonus)}</color>");
            d.Custo($"{s.Custo} fragmentos (tem {fragmentos})", IconeDoHud.Reliquias);
            d.Acao(s.Nivel == 0 ? "MONTAR" : "MELHORAR", s.Custo <= fragmentos);
        }
    }
}
