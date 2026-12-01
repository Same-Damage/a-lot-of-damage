using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

namespace ALotOfDamage.UI
{
    // Um cartão por upgrade (barra até o marco, botão de quantidade x1/x10/Máx e Upgrade) e o detalhe com Melhorar
    public class JanelaDeUpgrades : JanelaDeCartoes
    {
        protected override string Titulo => "Upgrades";
        protected override Key Tecla => Key.U;
        protected override CategoriaDoMenu Categoria => CategoriaDoMenu.Equipamento;
        protected override int Ordem => 1;
        protected override IconeDoHud Icone => IconeDoHud.Upgrades;
        protected override TipoDePendencia? Pendencia => TipoDePendencia.Upgrade;

        ComprarUpgrade comprarUpgrade;
        int[] quantidades;

        [Inject]
        public void Construir(ComprarUpgrade comprarUpgrade) => this.comprarUpgrade = comprarUpgrade;

        protected override int Cartoes => catalogo.Upgrades.Count;

        protected override Sprite IconeDoCartao(int i)
        {
            string id = catalogo.Upgrades[i].Id;
            return SpriteDoIcone(id == IdsDosUpgrades.Forca ? IconeDoHud.Espada
                : id == IdsDosUpgrades.Automatico ? IconeDoHud.Ultimate
                : id == IdsDosUpgrades.Precisao ? IconeDoHud.Conquistas
                : IconeDoHud.Upgrades);
        }

        int Quantidade(int i)
        {
            if (quantidades == null || quantidades.Length != Cartoes) { quantidades = new int[Cartoes]; for (int k = 0; k < Cartoes; k++) quantidades[k] = 1; }
            return quantidades[i];
        }

        protected override string RotuloExtra(int i) => "x1";

        protected override void AgirExtra(int i)
        {
            Quantidade(i);
            quantidades[i] = RegrasDeUpgrade.ProximaQuantidade(quantidades[i]);
        }

        protected override void Agir(int i)
        {
            var d = catalogo.Upgrades[i];
            double antes = Progresso.Valor(d);
            var r = comprarUpgrade.Executar(d.Id, Quantidade(i));
            if (!r.Comprou) return;
            double depois = Progresso.Valor(d);
            faixa.Mostrar(r.AtingiuMarco
                ? $"MARCO! {d.Nome} ×{FormatadorDeNumeros.Formatar(depois / antes)}"
                : $"{d.Nome} {RegrasDePoder.TextoDoGanho(antes, depois)}", r.AtingiuMarco ? 2.5f : 1.2f);
        }

        static string TextoDoValor(DefinicaoDeUpgrade d, double valor) =>
            d.Tipo == TipoDeUpgrade.Linear ? $"{valor * 100:0}%" : FormatadorDeNumeros.Formatar(valor);

        protected override void PreencherCartao(int i, Cartao c)
        {
            var d = catalogo.Upgrades[i];
            var p = Progresso;
            int nivel = p.Nivel(d.Id);
            c.Titulo(d.Nome.ToUpperInvariant(), $"· nível {nivel}");
            c.Valor($"{d.Descricao}: {TextoDoValor(d, RegrasDeUpgrade.Valor(d, nivel))}");
            if (d.Tipo == TipoDeUpgrade.Linear) c.BarraDoMarco(-1, "");
            else
            {
                int marco = RegrasDeUpgrade.ProximoMarco(nivel), anterior = RegrasDeUpgrade.MarcoAnterior(nivel);
                c.BarraDoMarco((float)(nivel - anterior) / (marco - anterior), $"marco no nível {marco}");
            }
            if (RegrasDeUpgrade.NoMaximo(d, nivel)) { c.ProximoNeutro("Nível máximo"); c.Acao(null, false); return; }

            int niveis = RegrasDeUpgrade.NiveisDaCompra(d, nivel, p.Ouro, Quantidade(i));
            double custo = RegrasDeUpgrade.CustoDeVarios(d, nivel, niveis);
            bool pode = custo <= p.Ouro;
            c.Proximo($"Próximo: {RegrasDePoder.TextoDoGanho(RegrasDeUpgrade.Valor(d, nivel), RegrasDeUpgrade.Valor(d, nivel + niveis))} · Custo: {FormatadorDeNumeros.Formatar(custo)}", pode);
            c.Acao("Upgrade", pode);
            c.AcaoExtra(RegrasDeUpgrade.TextoDaQuantidade(Quantidade(i)), true);
        }

        protected override void PreencherDetalhe(int i, Detalhe d)
        {
            var u = catalogo.Upgrades[i];
            var p = Progresso;
            int nivel = p.Nivel(u.Id);
            double atual = RegrasDeUpgrade.Valor(u, nivel);
            d.Nome(u.Nome.ToUpperInvariant(), $"{u.Descricao}.");
            d.Atual("Efeito Atual", $"{u.Descricao}: {TextoDoValor(u, atual)}");
            if (RegrasDeUpgrade.NoMaximo(u, nivel))
            {
                d.Proximo("Efeito Próximo", "Nível máximo");
                d.Custo(null);
                d.Acao(null, false);
                return;
            }
            int niveis = RegrasDeUpgrade.NiveisDaCompra(u, nivel, p.Ouro, Quantidade(i));
            double proximo = RegrasDeUpgrade.Valor(u, nivel + niveis);
            double custo = RegrasDeUpgrade.CustoDeVarios(u, nivel, niveis);
            d.Proximo("Efeito Próximo", $"{u.Descricao}: {TextoDoValor(u, proximo)}  <color={TemaVisual.HexPositivo}>► {RegrasDePoder.TextoDoGanho(atual, proximo)}</color>");
            d.Custo($"{FormatadorDeNumeros.Formatar(custo)} Ouro");
            d.Acao("MELHORAR", custo <= p.Ouro);
        }
    }
}
