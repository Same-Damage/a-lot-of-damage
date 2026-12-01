using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VContainer;

namespace ALotOfDamage.UI
{
    // Ferramenta de teste: lista as regiões e leva a campanha ao primeiro estágio da escolhida, recarregando o mapa.
    // Só existe no editor e em build de desenvolvimento (tecla F1)
    public class JanelaDosMapas : JanelaDoJogo
    {
        protected override string Titulo => "Mapas (teste)";
        protected override Key Tecla => Key.F1;
        protected override IconeDoHud Icone => IconeDoHud.Expedicoes;
        protected override CategoriaDoMenu Categoria => CategoriaDoMenu.Mundo;
        protected override int Ordem => 99;
        protected override int Linhas => viajar.Regioes.Count;
        protected override float AlturaDaLinha => 70;

        ViajarParaRegiao viajar;
        Text[] nomes;

        [Inject]
        public void Construir(ViajarParaRegiao viajar) => this.viajar = viajar;

        protected override void Start()
        {
            if (!Application.isEditor && !Debug.isDebugBuild) { Destroy(this); return; }
            nomes = new Text[viajar.Regioes.Count];
            base.Start();
        }

        protected override void MontarLinha(int i, RectTransform linha)
        {
            int indice = i;
            nomes[i] = Texto(linha, 24, 18, EstiloDeTexto.Corpo.Com(TemaVisual.Ouro, true), 560);
            Botao(linha, "Ir", 30, 140, () => Ir(indice));
        }

        void Ir(int indice)
        {
            viajar.Executar(indice);
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        protected override void AtualizarLinha(int i)
        {
            string texto = $"{viajar.Regioes[i].Nome}   (estágio {viajar.PrimeiroEstagio(i)})";
            if (nomes[i].text != texto) nomes[i].text = texto;
        }
    }
}
