using ALotOfDamage.Core;
using ALotOfDamage.UI;
using UnityEngine;
using VContainer;

namespace ALotOfDamage.World
{
    // Porta da taverna: na cidade, F entra no salão; no salão, F volta para a praça, na frente da porta
    public class PortaDaTaverna : MonoBehaviour
    {
        public bool saida;                 // true no salão
        public MovimentoDoJogador movimento;

        IPortaoDaCidade portao;
        Transform jogador;
        AvisoDeInteracao aviso;
        bool usada;

        [Inject]
        public void Construir(IPortaoDaCidade portao) => this.portao = portao;

        void Start()
        {
            jogador = movimento ? movimento.transform : GameObject.FindWithTag("Player")?.transform;
            aviso = new AvisoDeInteracao(KitDeInterface.Canvas(), Usar);
            if (!saida && portao != null && portao.ConsumirSaidaDaTaverna() && movimento)
                movimento.Teletransportar(new Vector3(RegrasDaTavernaDaCidade.SaidaNaCidadeX, movimento.transform.position.y, RegrasDaTavernaDaCidade.SaidaNaCidadeZ));
        }

        void Update()
        {
            if (!jogador || usada) return;
            var p = jogador.position;
            bool perto = !JanelaDoJogo.InterfaceOcupada && (saida ? RegrasDaTavernaDaCidade.PertoDaSaida(p.x, p.z) : RegrasDaTavernaDaCidade.PertoDaPortaNaCidade(p.x, p.z));
            aviso.Mostrar(perto ? (saida ? "F: sair para a praça" : "F: entrar na taverna") : null);
            if (aviso.Apertou()) Usar();
        }

        void Usar()
        {
            if (usada || portao == null) return;
            usada = true;
            aviso.Mostrar(null);
            if (saida) portao.SairDaTaverna(); else portao.EntrarNaTaverna();
        }

        void OnDestroy() => aviso?.Destruir();
    }
}
