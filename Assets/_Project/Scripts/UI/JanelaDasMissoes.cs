using System.Collections.Generic;
using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using VContainer;

namespace ALotOfDamage.UI
{
    // Missões do dia dos NPCs da cidade: o pedido de cada um, o andamento de hoje e o botão de coletar.
    // Abre pela tecla M ou falando com um NPC
    public class JanelaDasMissoes : JanelaDoJogo
    {
        protected override string Titulo => "Missões do dia";
        protected override Key Tecla => Key.M;
        protected override IconeDoHud Icone => IconeDoHud.Missoes;
        protected override CategoriaDoMenu Categoria => CategoriaDoMenu.Mundo;
        protected override int Ordem => 15;
        protected override int Linhas => catalogo.MissoesDiarias.Count;
        protected override float AlturaDaLinha => 104;

        ListarMissoesDiarias listar;
        ColetarMissaoDiaria coletar;
        Text[] nomes, textos;
        Button[] botoes;
        Text[] rotulos;
        List<SituacaoDaMissaoDiaria> situacoes;

        [Inject]
        public void Construir(ListarMissoesDiarias listar, ColetarMissaoDiaria coletar)
        {
            this.listar = listar;
            this.coletar = coletar;
        }

        protected override void Start()
        {
            int n = catalogo.MissoesDiarias.Count;
            nomes = new Text[n]; textos = new Text[n]; botoes = new Button[n]; rotulos = new Text[n];
            base.Start();
        }

        protected override void MontarLinha(int i, RectTransform linha)
        {
            string id = catalogo.MissoesDiarias[i].Id;
            nomes[i] = Texto(linha, 24, 6, 23, KitDeInterface.Dourado, 640, true);
            textos[i] = Texto(linha, 24, 40, 19, KitDeInterface.TextoClaro, 640);
            textos[i].verticalOverflow = VerticalWrapMode.Overflow;
            botoes[i] = Botao(linha, "Coletar", 30, 200, () => Coletar(id));
            rotulos[i] = botoes[i].GetComponentInChildren<Text>();
        }

        void Coletar(string id)
        {
            if (coletar.Executar(id)) faixa.Mostrar("Missão concluída!", 1.2f);
        }

        protected override void AtualizarConteudo()
        {
            situacoes = listar.Executar();
            base.AtualizarConteudo();
        }

        protected override void AtualizarLinha(int i)
        {
            var s = situacoes[i];
            var d = s.Definicao;
            nomes[i].text = d.Npc;
            nomes[i].color = s.Coletada ? KitDeInterface.DouradoEscuro : s.Pronta ? KitDeInterface.Verde : KitDeInterface.Dourado;
            textos[i].text = $"\"{d.Fala}\"\nHoje: {s.Feito}/{d.Meta}   Recompensa: {FormatadorDeNumeros.Formatar(s.Ouro)} ouro e {d.Cristais} cristais";
            botoes[i].interactable = s.Pronta && !s.Coletada;
            rotulos[i].text = s.Coletada ? "Coletada" : "Coletar";
        }
    }
}
