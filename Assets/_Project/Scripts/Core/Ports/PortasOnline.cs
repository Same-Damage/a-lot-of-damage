using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ALotOfDamage.Core
{
    // Falha de rede ou do serviço; o jogo segue offline
    public class FalhaOnline : Exception
    {
        public FalhaOnline(string mensagem, Exception causa = null) : base(mensagem, causa) { }
    }

    // Conta do jogador. Os métodos lançam FalhaOnline, com uma mensagem que pode ser mostrada
    public interface IContaOnline
    {
        bool Disponivel { get; }        // há projeto configurado nesta build
        bool Conectada { get; }
        string JogadorId { get; }
        string Apelido { get; }
        bool Vinculada { get; }         // tem usuário e senha, então pode entrar em outro aparelho
        Task Entrar();                  // como convidado, ou na conta usada da última vez
        Task Vincular(string usuario, string senha);
        Task EntrarComConta(string usuario, string senha);
        Task TrocarApelido(string apelido);
        Task Apagar();
    }

    public interface INuvemDeProgresso
    {
        Task<SaveNaNuvem> Carregar();
        Task<RespostaDoEnvio> Enviar(PedidoDeEnvio pedido);
        Task Apagar();
    }

    public enum TipoDeRanking { Estagio, Poder, Arena }

    public class LinhaDoRanking
    {
        public int Posicao;
        public string JogadorId;
        public string Nome;
        public double Pontos;
    }

    public class PaginaDoRanking
    {
        public List<LinhaDoRanking> Primeiros = new List<LinhaDoRanking>();
        public LinhaDoRanking Minha;    // null se o jogador ainda não pontuou
    }

    public interface IRanking
    {
        Task<PaginaDoRanking> Buscar(TipoDeRanking tipo, int quantos);
    }

    // Mesas de xadrez da taverna: o servidor confere os lances e paga as apostas
    public interface IServicoDoXadrez
    {
        Task<VistaDoXadrez> Pedir(PedidoDoXadrez pedido);
    }

    public interface IServicoDeGuilda
    {
        Task<VistaDaGuilda> Pedir(PedidoDeGuilda pedido);
    }

    public interface IServicoDaArena
    {
        Task<VistaDaArena> Pedir(PedidoDaArena pedido);
    }

    // O que os outros veem de um jogador na cidade
    public class PresencaNaCidade
    {
        // Aparencia: classe e visual do personagem (RegrasDaConta.ParaTexto)
        public string JogadorId = "", Nome = "", Guilda = "", Aparencia = "", FollowerId = "";
    }

    // Troca de cena para a cidade e de volta ao mapa
    public interface IPortaoDaCidade
    {
        void IrParaCidade();
        void VoltarAoMapa();
        void EntrarNaTaverna();
        void SairDaTaverna();
        // true uma vez depois de sair da taverna: a cidade põe o herói na porta dela
        bool ConsumirSaidaDaTaverna();
    }

    // Leva o jogador do mapa para a luta contra o chefe da guilda
    public interface IEntradaNaArena
    {
        void LutarPelaGuilda(DesafioDaGuilda desafio);
    }

    // O que este aparelho sabe da nuvem, guardado junto do save local
    [Serializable]
    public class EstadoDaSincronia
    {
        public string JogadorId = "";
        public int Revisao;
        public string Impressao = "";
    }

    public interface IGuardaDaSincronia
    {
        string Dispositivo { get; }
        EstadoDaSincronia Ler();
        void Gravar(EstadoDaSincronia estado);
        void GuardarBackup(string progresso);   // o lado que perdeu um conflito
    }

    // A conta inteira em texto (o que vai para a nuvem); lê também o formato antigo, de um progresso só
    public interface ISerializadorDeProgresso
    {
        string Escrever(DadosDaConta dados);
        DadosDaConta Ler(string texto);         // null se o texto não for uma conta nem um progresso
    }
}
