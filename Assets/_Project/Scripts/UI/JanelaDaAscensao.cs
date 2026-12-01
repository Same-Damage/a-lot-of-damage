using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

namespace ALotOfDamage.UI
{
    // Um cartão só com as Almas; o detalhe mostra o multiplicador de agora e o de depois, e o botão pede confirmação
    public class JanelaDaAscensao : JanelaDeCartoes
    {
        const float TempoParaConfirmar = 4f;

        protected override string Titulo => "Ascensão";
        protected override Key Tecla => Key.K;
        protected override CategoriaDoMenu Categoria => CategoriaDoMenu.Poder;
        protected override int Ordem => 6;
        protected override IconeDoHud Icone => IconeDoHud.Ascensao;
        protected override SistemaDoJogo? Sistema => SistemaDoJogo.Ascensao;
        protected override TipoDePendencia? Pendencia => TipoDePendencia.Ascensao;

        ConsultarAscensao consultar;
        Ascender ascender;
        float confirmarAte = -1;

        [Inject]
        public void Construir(ConsultarAscensao consultar, Ascender ascender)
        {
            this.consultar = consultar;
            this.ascender = ascender;
        }

        protected override int Cartoes => 1;
        protected override Sprite IconeDoCartao(int i) => SpriteDoIcone(IconeDoHud.Ascensao);

        bool Confirmando => Time.unscaledTime <= confirmarAte;

        protected override void Agir(int i)
        {
            if (!Confirmando)
            {
                confirmarAte = Time.unscaledTime + TempoParaConfirmar;
                return;
            }
            confirmarAte = -1;
            var antes = consultar.Executar();
            if (ascender.Executar())
                faixa.Mostrar($"ASCENSÃO! +{FormatadorDeNumeros.Formatar(antes.AlmasGanhas)} Almas · dano ×{FormatadorDeNumeros.Formatar(antes.MultiplicadorDepois)}", 3f);
        }

        protected override void PreencherCartao(int i, Cartao c)
        {
            var a = consultar.Executar();
            c.Titulo("ALMAS", $"· {a.Ascensoes} ascensões");
            c.Valor($"{FormatadorDeNumeros.Formatar(a.Almas)} Almas: dano ×{FormatadorDeNumeros.Formatar(a.MultiplicadorAtual)}");
            c.BarraDoMarco(-1, "");
            if (a.Pode) c.Proximo($"Ascender agora: +{FormatadorDeNumeros.Formatar(a.AlmasGanhas)} Almas", true);
            else c.ProximoNeutro($"Libera no estágio {a.EstagioMinimo}");
            c.Acao(Confirmando ? "Confirmar?" : "Ascender", a.Pode);
        }

        protected override void PreencherDetalhe(int i, Detalhe d)
        {
            var a = consultar.Executar();
            d.Nome("ASCENSÃO", "Recomeça no estágio 1, com upgrades no nível 1 e sem ouro. Mantém itens, materiais, relíquias, followers, bestiário e taverna.");
            d.Atual("Efeito Atual", $"{FormatadorDeNumeros.Formatar(a.Almas)} Almas: dano ×{FormatadorDeNumeros.Formatar(a.MultiplicadorAtual)}");
            d.Proximo("Ao ascender", a.Pode
                ? $"+{FormatadorDeNumeros.Formatar(a.AlmasGanhas)} Almas: ×{FormatadorDeNumeros.Formatar(a.MultiplicadorDepois)}  <color={TemaVisual.HexPositivo}>► {RegrasDePoder.TextoDoGanho(a.MultiplicadorAtual, a.MultiplicadorDepois)}</color>"
                : $"Libera no estágio {a.EstagioMinimo}");
            d.Custo(null);
            d.Acao(Confirmando ? "CONFIRMAR?" : "ASCENDER", a.Pode);
        }
    }
}
