namespace ALotOfDamage.Core
{
    // Onde a conta inteira fica guardada (arquivo no aparelho, memória nos testes)
    public interface IArmazemDaConta
    {
        DadosDaConta Ler();                 // null se não há conta guardada
        void Gravar(DadosDaConta conta);
    }

    // A conta do jogo (personagens, cristais, followers), para quem lida com personagens e com a nuvem
    public interface IRepositorioDaConta : IRepositorioDeProgresso
    {
        DadosDaConta Conta { get; }
        void SalvarConta();
        void TrocarConta(DadosDaConta conta);
    }

    // A conta em uso: o jogo vê só o progresso do personagem ativo (IRepositorioDeProgresso), com os cristais e os
    // followers da conta; salvar grava a conta inteira
    public class ContaEmUso : IRepositorioDeProgresso, IRepositorioDaConta
    {
        readonly IArmazemDaConta armazem;
        DadosDaConta conta;
        Progresso progresso;
        string progressoDe;

        public ContaEmUso(IArmazemDaConta armazem) => this.armazem = armazem;

        public DadosDaConta Conta => conta ?? (conta = armazem.Ler() ?? new DadosDaConta());

        public Progresso Carregar()
        {
            var c = Conta;
            // sem personagem (cena aberta direto no editor, testes): um herói padrão para o jogo rodar
            if (RegrasDaConta.Ativo(c) == null)
            {
                if (c.Personagens.Count > 0) c.AtivoId = c.Personagens[0].Id;
                else RegrasDaConta.Criar(c, "Herói", Progresso.ClassePadrao, new AparenciaEscolhida { Cabelo = 2 });
            }
            if (progresso == null || progressoDe != c.AtivoId) Abrir(c);
            return progresso;
        }

        // Lê o personagem ativo e já guarda de volta na forma em que ele é salvo: ler e salvar sem mudar nada
        // não pode parecer mudança para a sincronia com a nuvem
        void Abrir(DadosDaConta c)
        {
            progresso = RegrasDaConta.ProgressoDoAtivo(c);
            progressoDe = c.AtivoId;
            if (progresso != null) RegrasDaConta.Guardar(c, progresso);
        }

        public void Salvar(Progresso p)
        {
            // o progresso salvo é sempre o do personagem ativo (ao trocar de personagem, a cena é recarregada)
            RegrasDaConta.Guardar(Conta, p);
            progresso = p;
            progressoDe = Conta.AtivoId;
            armazem.Gravar(Conta);
        }

        // Depois de criar, excluir ou escolher personagem
        public void SalvarConta()
        {
            if (progresso != null && progressoDe != Conta.AtivoId) progresso = null;
            armazem.Gravar(Conta);
        }

        public void TrocarConta(DadosDaConta nova)
        {
            conta = nova ?? new DadosDaConta();
            progresso = null;
            if (RegrasDaConta.Ativo(conta) != null) Abrir(conta);
            armazem.Gravar(conta);
        }
    }
}
