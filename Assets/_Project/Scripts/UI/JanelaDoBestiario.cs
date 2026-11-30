using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ALotOfDamage.UI
{
    // Primeiro cartão: o bônus geral; depois um por monstro, com a barra até o próximo marco de derrotas
    public class JanelaDoBestiario : JanelaDeCartoes
    {
        protected override string Titulo => "Bestiário";
        protected override Key Tecla => Key.B;
        protected override CategoriaDoMenu Categoria => CategoriaDoMenu.Poder;
        protected override int Ordem => 5;
        protected override IconeDoHud Icone => IconeDoHud.Bestiario;
        protected override SistemaDoJogo? Sistema => SistemaDoJogo.Bestiario;
        protected override TipoDePendencia? Pendencia => TipoDePendencia.Bestiario;

        protected override int Cartoes => catalogo.Monstros.Count + 1;
        protected override Sprite IconeDoCartao(int i) => SpriteDoIcone(i == 0 ? IconeDoHud.Bestiario : IconeDoHud.Espada);
        protected override void Agir(int i) { }

        string Geral() => $"×{RegrasDoBestiario.MultiplicadorGeral(catalogo.Bestiario, Progresso.TodasAsDerrotas):0.##}";

        protected override void PreencherCartao(int i, Cartao c)
        {
            c.Acao(null, false);
            if (i == 0)
            {
                c.Titulo("BÔNUS GERAL");
                c.Valor($"Todo o dano: {Geral()}");
                c.BarraDoMarco(-1, "");
                c.ProximoNeutro($"{Progresso.TodasAsDerrotas} monstros derrotados");
                return;
            }
            var p = catalogo.Bestiario;
            var m = catalogo.Monstros[i - 1];
            int derrotas = Progresso.Derrotas(m.Id);
            long proximo = RegrasDoBestiario.ProximoMarco(p, derrotas);
            long anterior = derrotas < p.PrimeiroMarco ? 0 : proximo / p.FatorEntreMarcos;
            c.Titulo(m.Nome.ToUpperInvariant(), $"· {derrotas} derrotados");
            c.Valor($"Contra ele: ×{RegrasDoBestiario.MultiplicadorContraTipo(p, derrotas):0.##}");
            c.BarraDoMarco((float)(derrotas - anterior) / (proximo - anterior), $"marco em {proximo}");
            c.ProximoNeutro($"Drop: {m.NomeDoMaterial}");
        }

        protected override void PreencherDetalhe(int i, Detalhe d)
        {
            d.Custo(null);
            d.Acao(null, false);
            if (i == 0)
            {
                d.Nome("BESTIÁRIO", "Cada monstro derrotado conta. Marcos de derrotas aumentam o dano contra aquele tipo e o dano geral.");
                d.Atual("Bônus geral", $"Todo o dano: {Geral()}");
                d.Proximo("Derrotas", $"{Progresso.TodasAsDerrotas} no total");
                return;
            }
            var p = catalogo.Bestiario;
            var m = catalogo.Monstros[i - 1];
            int derrotas = Progresso.Derrotas(m.Id);
            long proximo = RegrasDoBestiario.ProximoMarco(p, derrotas);
            d.Nome(m.Nome.ToUpperInvariant(), $"Deixa cair {m.NomeDoMaterial}.");
            d.Atual("Efeito Atual", $"{derrotas} derrotados: ×{RegrasDoBestiario.MultiplicadorContraTipo(p, derrotas):0.##} contra ele");
            d.Proximo("Próximo marco", $"{proximo} derrotas: ×{RegrasDoBestiario.MultiplicadorContraTipo(p, (int)proximo):0.##}");
        }
    }
}
