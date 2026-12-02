using System;
using System.Collections.Generic;

namespace ALotOfDamage.Core
{
    // O que a pessoa escolheu no visual do personagem; as cores são índices das listas de RegrasDaConta
    [Serializable]
    public class AparenciaEscolhida
    {
        public Penteado Penteado = Penteado.Curto;
        public int Pele, Cabelo, Roupa;
        public bool Tunica;
    }

    [Serializable]
    public class FichaDoPersonagem
    {
        public string Id;
        public string Nome;
        public string ClasseId;
        public AparenciaEscolhida Aparencia = new AparenciaEscolhida();
        public DadosDoProgresso Progresso = new DadosDoProgresso();
    }

    // A conta inteira: o que é de todos os personagens (cristais e followers do gacha) e os até 6 personagens.
    // É isto que vai para o arquivo e para a nuvem
    [Serializable]
    public class DadosDaConta
    {
        public long Cristais;
        public long Essencia;
        public long SaldoDoXadrez;
        public List<ParDeValor> Followers = new List<ParDeValor>();
        public int InvocacoesSemEpico, InvocacoesSemLendario;
        public List<FichaDoPersonagem> Personagens = new List<FichaDoPersonagem>();
        public string AtivoId = "";
        public int ProximoId = 1;
    }

    public static class RegrasDaConta
    {
        // O que o servidor da Unity aceita no usuário e na senha, para avisar antes de enviar
        public static string ProblemaDoUsuario(string u)
        {
            if (u == null || u.Length < 3 || u.Length > 20) return "O usuário precisa ter de 3 a 20 caracteres.";
            foreach (char c in u)
                if (!(c < 128 && char.IsLetterOrDigit(c)) && c != '.' && c != '-' && c != '_' && c != '@') return "Use só letras sem acento, números e . - _ @ no usuário.";
            return null;
        }

        public static string ProblemaDaSenha(string s)
        {
            if (s == null || s.Length < 8 || s.Length > 30) return "A senha precisa ter de 8 a 30 caracteres.";
            bool maiuscula = false, minuscula = false, numero = false, simbolo = false;
            foreach (char c in s)
            {
                if (char.IsUpper(c)) maiuscula = true;
                else if (char.IsLower(c)) minuscula = true;
                else if (char.IsDigit(c)) numero = true;
                else simbolo = true;
            }
            return maiuscula && minuscula && numero && simbolo ? null : "A senha precisa de maiúscula, minúscula, número e símbolo.";
        }

        public static string ProblemaDoApelido(string a)
        {
            if (a == null || a.Length < 3 || a.Length > 20) return "O apelido precisa ter de 3 a 20 caracteres.";
            foreach (char c in a) if (char.IsWhiteSpace(c) || char.IsControl(c)) return "O apelido não pode ter espaços.";
            return null;
        }

        public const int MaximoDePersonagens = 6;
        public const int TamanhoMaximoDoNome = 16;

        public static readonly string[] ClassesJogaveis = { "guerreiro", "lanceiro", "mago", "arqueira", "ladino" };

        public static readonly string[] CoresDePele = { "#F0C8A0", "#E0B890", "#D8A880", "#B88660", "#8A5A3A" };
        public static readonly string[] CoresDeCabelo = { "#2A2020", "#5A3A20", "#C0502A", "#E8C46A", "#E8E4DA", "#3A5AB0", "#4A3A6A", "#3E8A4A" };
        public static readonly string[] CoresDeRoupa = { "#B8C0CC", "#A83A30", "#4F8A4C", "#4466CC", "#3A3550", "#C08A3A", "#8A4A8A", "#2E5E9A" };

        static TipoDeArma ArmaDaClasse(string classe)
        {
            switch (classe)
            {
                case "lanceiro": return TipoDeArma.Lanca;
                case "mago": return TipoDeArma.Cajado;
                case "arqueira": return TipoDeArma.Arco;
                case "ladino": return TipoDeArma.Adaga;
                default: return TipoDeArma.Espada;
            }
        }

        static string SegundaDaClasse(string classe)
        {
            switch (classe)
            {
                case "lanceiro": return "#5A4030";
                case "mago": return "#2A3A7A";
                case "arqueira": return "#6B4A2E";
                case "ladino": return "#2A2A35";
                default: return "#4A3A5A";
            }
        }

        static string Cor(string[] lista, int i) => lista[i >= 0 && i < lista.Length ? i : 0];

        // Devolve o motivo da recusa, ou null se criou
        public static string Criar(DadosDaConta conta, string nome, string classeId, AparenciaEscolhida aparencia)
        {
            nome = (nome ?? "").Trim();
            if (conta.Personagens.Count >= MaximoDePersonagens) return $"A conta já tem {MaximoDePersonagens} personagens.";
            if (nome.Length == 0) return "Escolha um nome.";
            if (nome.Length > TamanhoMaximoDoNome) return $"O nome pode ter até {TamanhoMaximoDoNome} letras.";
            foreach (var f in conta.Personagens)
                if (string.Equals(f.Nome, nome, StringComparison.OrdinalIgnoreCase)) return "Já existe um personagem com esse nome.";
            if (Array.IndexOf(ClassesJogaveis, classeId) < 0) return "Classe desconhecida.";

            var p = new Progresso();
            p.EscolherClasse(classeId);
            var ficha = new FichaDoPersonagem
            {
                Id = "p" + conta.ProximoId++, Nome = nome, ClasseId = classeId,
                Aparencia = aparencia ?? new AparenciaEscolhida(), Progresso = p.Exportar(),
            };
            conta.Personagens.Add(ficha);
            if (string.IsNullOrEmpty(conta.AtivoId)) conta.AtivoId = ficha.Id;
            return null;
        }

        public static bool Excluir(DadosDaConta conta, string id)
        {
            int i = conta.Personagens.FindIndex(f => f.Id == id);
            if (i < 0) return false;
            conta.Personagens.RemoveAt(i);
            if (conta.AtivoId == id) conta.AtivoId = conta.Personagens.Count > 0 ? conta.Personagens[0].Id : "";
            return true;
        }

        public static bool Escolher(DadosDaConta conta, string id)
        {
            if (Ativo(conta, id) == null) return false;
            conta.AtivoId = id;
            return true;
        }

        public static FichaDoPersonagem Ativo(DadosDaConta conta) => Ativo(conta, conta.AtivoId);

        static FichaDoPersonagem Ativo(DadosDaConta conta, string id)
        {
            foreach (var f in conta.Personagens) if (f.Id == id) return f;
            return null;
        }

        // Progresso do personagem ativo, com os cristais e os followers da conta
        public static Progresso ProgressoDoAtivo(DadosDaConta conta)
        {
            var ficha = Ativo(conta);
            if (ficha == null) return null;
            var d = ficha.Progresso ?? new DadosDoProgresso();
            d.Cristais = conta.Cristais;
            d.Essencia = conta.Essencia;
            d.SaldoDoXadrez = conta.SaldoDoXadrez;
            d.Followers = new List<ParDeValor>(conta.Followers);
            d.InvocacoesSemEpico = conta.InvocacoesSemEpico;
            d.InvocacoesSemLendario = conta.InvocacoesSemLendario;
            d.ClasseId = ficha.ClasseId;
            return Progresso.Importar(d);
        }

        // Guarda o progresso no personagem ativo e o que é da conta na conta
        public static void Guardar(DadosDaConta conta, Progresso p)
        {
            var ficha = Ativo(conta);
            if (ficha == null) return;
            var d = p.Exportar();
            conta.Cristais = d.Cristais;
            conta.Essencia = d.Essencia;
            conta.SaldoDoXadrez = d.SaldoDoXadrez;
            conta.Followers = new List<ParDeValor>(d.Followers);
            conta.InvocacoesSemEpico = d.InvocacoesSemEpico;
            conta.InvocacoesSemLendario = d.InvocacoesSemLendario;
            ficha.Progresso = d;
        }

        // O que o servidor confere: o progresso do personagem ativo (com o que é da conta)
        public static DadosDoProgresso ProgressoParaValidar(DadosDaConta c) => c == null ? null : ProgressoDoAtivo(c)?.Exportar();

        // Personagem de mesmo id em outra versão da conta (para comparar o antes e o depois do mesmo personagem)
        public static DadosDoProgresso ProgressoDe(DadosDaConta c, string id)
        {
            if (c == null) return null;
            var ficha = c.Personagens.Find(f => f.Id == id);
            if (ficha == null) return null;
            string ativo = c.AtivoId;
            c.AtivoId = id;
            var d = ProgressoParaValidar(c);
            c.AtivoId = ativo;
            return d;
        }

        // Visual do sprite: a arma vem da classe; penteado, cores e túnica, da escolha
        public static AparenciaDeHeroi Aparencia(FichaDoPersonagem f) => Aparencia(f.Nome, f.ClasseId, f.Aparencia);

        public static AparenciaDeHeroi Aparencia(string nome, string classe, AparenciaEscolhida e)
        {
            e = e ?? new AparenciaEscolhida();
            return new AparenciaDeHeroi
            {
                Id = nome, Arma = ArmaDaClasse(classe), Penteado = e.Penteado, Tunica = e.Tunica,
                Pele = Cor(CoresDePele, e.Pele), Cabelo = Cor(CoresDeCabelo, e.Cabelo), Roupa = Cor(CoresDeRoupa, e.Roupa),
                Segunda = SegundaDaClasse(classe),
            };
        }

        // Classe e visual em texto curto, para ir pela rede da cidade
        public static string ParaTexto(string classe, AparenciaEscolhida e) =>
            $"{classe}|{(int)e.Penteado}|{e.Pele}|{e.Cabelo}|{e.Roupa}|{(e.Tunica ? 1 : 0)}";

        public static (string classe, AparenciaEscolhida aparencia) DeTexto(string texto)
        {
            var partes = (texto ?? "").Split('|');
            var e = new AparenciaEscolhida();
            if (partes.Length != 6 || Array.IndexOf(ClassesJogaveis, partes[0]) < 0) return (Progresso.ClassePadrao, e);
            int Num(int i) => int.TryParse(partes[i], out int v) ? v : 0;
            e.Penteado = Enum.IsDefined(typeof(Penteado), Num(1)) ? (Penteado)Num(1) : Penteado.Curto;
            e.Pele = Num(2);
            e.Cabelo = Num(3);
            e.Roupa = Num(4);
            e.Tunica = Num(5) == 1;
            return (partes[0], e);
        }

        // Save de antes das contas: vira o primeiro personagem (Guerreiro), com o visual do herói que estava escolhido
        public static DadosDaConta DeSaveAntigo(DadosDoProgresso d)
        {
            var e = new AparenciaEscolhida();
            switch (d.HeroiId)
            {
                case "Arqueira": e.Penteado = Penteado.Longo; e.Cabelo = 3; e.Roupa = 2; break;
                case "Ladino": e.Penteado = Penteado.Capuz; e.Cabelo = 6; e.Roupa = 4; break;
                case "Mago": e.Penteado = Penteado.Chapeu; e.Tunica = true; e.Cabelo = 5; e.Roupa = 3; break;
                case "Lanceiro": e.Cabelo = 0; e.Roupa = 1; break;
                default: e.Cabelo = 2; e.Roupa = 0; break;
            }
            var conta = new DadosDaConta
            {
                Cristais = d.Cristais, Essencia = d.Essencia, SaldoDoXadrez = d.SaldoDoXadrez, Followers = new List<ParDeValor>(d.Followers ?? new List<ParDeValor>()),
                InvocacoesSemEpico = d.InvocacoesSemEpico, InvocacoesSemLendario = d.InvocacoesSemLendario,
            };
            d.ClasseId = Progresso.ClassePadrao;
            conta.Personagens.Add(new FichaDoPersonagem { Id = "p1", Nome = "Herói", ClasseId = Progresso.ClassePadrao, Aparencia = e, Progresso = d });
            conta.AtivoId = "p1";
            conta.ProximoId = 2;
            return conta;
        }
    }
}
