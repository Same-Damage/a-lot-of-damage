using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

namespace ALotOfDamage.UI
{
    // Taverna própria: o primeiro cartão é o ouro guardado do Balcão (coletar); os outros, um prédio cada (melhorar)
    public class JanelaDaTaverna : JanelaDeCartoes
    {
        protected override string Titulo => "Taverna";
        protected override Key Tecla => Key.T;
        protected override IconeDoHud Icone => IconeDoHud.Taverna;
        protected override SistemaDoJogo? Sistema => SistemaDoJogo.Taverna;
        protected override CategoriaDoMenu Categoria => CategoriaDoMenu.Companheiros;
        protected override int Ordem => 8;

        ConsultarTaverna consultar;
        ColetarTaverna coletar;
        MelhorarPredio melhorar;
        SituacaoDaTaverna situacao;

        [Inject]
        public void Construir(ConsultarTaverna consultar, ColetarTaverna coletar, MelhorarPredio melhorar)
        {
            this.consultar = consultar;
            this.coletar = coletar;
            this.melhorar = melhorar;
        }

        protected override int Cartoes => catalogo.Predios.Count + 1;
        protected override Sprite IconeDoCartao(int i) => SpriteDoIcone(i == 0 ? IconeDoHud.Ouro : IconeDoHud.Taverna);

        protected override void Agir(int i)
        {
            if (i == 0)
            {
                double ouro = coletar.Executar();
                if (ouro > 0) faixa.Mostrar($"+{FormatadorDeNumeros.Formatar(ouro)} ouro da taverna", 1.5f);
                return;
            }
            if (melhorar.Executar(catalogo.Predios[i - 1].Id)) faixa.Mostrar("Taverna melhorada!", 1.2f);
        }

        protected override void AtualizarConteudo()
        {
            situacao = consultar.Executar();
            base.AtualizarConteudo();
        }

        protected override void PreencherCartao(int i, Cartao c)
        {
            c.BarraDoMarco(-1, "");
            if (i == 0)
            {
                c.Titulo("OURO GUARDADO");
                c.Valor($"{FormatadorDeNumeros.Formatar(situacao.OuroPorSegundo)} ouro/s, mesmo com o jogo fechado");
                c.Proximo($"Guardado: {FormatadorDeNumeros.Formatar(situacao.Guardado)} ouro (até {situacao.LimiteEmHoras:0} h)", situacao.Guardado > 0);
                c.Acao("Coletar", situacao.Guardado > 0);
                return;
            }
            var s = situacao.Predios[i - 1];
            bool pode = s.Custo <= Progresso.Ouro;
            c.Titulo(s.Definicao.Nome.ToUpperInvariant(), $"· nível {s.Nivel}");
            c.Valor(s.Definicao.Descricao);
            c.Proximo($"Custo: {FormatadorDeNumeros.Formatar(s.Custo)} ouro", pode);
            c.Acao("Melhorar", pode);
        }

        // o Balcão rende uma fração do ouro de uma vitória por segundo; os outros dão +% direto
        static string Bonus(DefinicaoDePredio d, double bonus) =>
            d.Efeito == EfeitoDoPredio.OuroPorSegundo ? $"{bonus * 100:0.#}% do ouro de uma vitória por segundo" : $"+{bonus * 100:0.#}%";

        protected override void PreencherDetalhe(int i, Detalhe d)
        {
            if (i == 0)
            {
                d.Nome("BALCÃO", "O Balcão rende ouro por segundo, acompanhando o ouro do estágio, e guarda até o limite de horas.");
                d.Atual("Rendimento", $"{FormatadorDeNumeros.Formatar(situacao.OuroPorSegundo)} ouro por segundo");
                d.Proximo("Guardado", $"{FormatadorDeNumeros.Formatar(situacao.Guardado)} ouro (guarda até {situacao.LimiteEmHoras:0} h)");
                d.Custo(null);
                d.Acao("COLETAR", situacao.Guardado > 0);
                return;
            }
            var s = situacao.Predios[i - 1];
            double proximo = RegrasDaTaverna.Bonus(s.Definicao, s.Nivel + 1);
            d.Nome(s.Definicao.Nome.ToUpperInvariant(), s.Definicao.Descricao);
            d.Atual("Efeito Atual", $"Nível {s.Nivel}: {Bonus(s.Definicao, s.Bonus)}");
            d.Proximo("Efeito Próximo", $"Nível {s.Nivel + 1}: {Bonus(s.Definicao, proximo)}  <color={TemaVisual.HexPositivo}>► +{(proximo - s.Bonus) * 100:0.#}%</color>");
            d.Custo($"{FormatadorDeNumeros.Formatar(s.Custo)} Ouro");
            d.Acao("MELHORAR", s.Custo <= Progresso.Ouro);
        }
    }
}
