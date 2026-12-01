using System;
using System.IO;
using System.Text.Json;
using ALotOfDamage.Core;

namespace ALotOfDamage.Nuvem
{
    // Parte do servidor sem a API da Unity: JSON, catálogo, Poder e a decisão de salvar (RegrasDaNuvem)
    public class Recepcao
    {
        // o limite do Cloud Save é 5 MiB; um progresso normal tem poucos KB
        public const int TamanhoMaximo = 512 * 1024;

        static readonly JsonSerializerOptions Opcoes = new JsonSerializerOptions { IncludeFields = true };
        static readonly Lazy<CatalogoEmDados> Catalogo = new Lazy<CatalogoEmDados>(LerCatalogo);

        public static ParametrosDaArena Arena => Catalogo.Value.arena;
        public static ParametrosDaGuilda Guilda => Catalogo.Value.guilda;

        public static T Ler<T>(string json) where T : class
        {
            if (string.IsNullOrEmpty(json)) return null;
            try { return JsonSerializer.Deserialize<T>(json, Opcoes); }
            catch (JsonException) { return null; }
        }

        public static string Escrever<T>(T valor) => JsonSerializer.Serialize(valor, Opcoes);

        static CatalogoEmDados LerCatalogo()
        {
            using (var s = typeof(Recepcao).Assembly.GetManifestResourceStream("catalogo.json"))
            using (var r = new StreamReader(s))
                return JsonSerializer.Deserialize<CatalogoEmDados>(r.ReadToEnd(), Opcoes);
        }

        public static RespostaDoEnvio Receber(SaveNaNuvem atual, PedidoDeEnvio pedido, DateTime agoraUtc)
        {
            atual = atual ?? new SaveNaNuvem();
            if (pedido == null || pedido.Progresso == null || pedido.Progresso.Length > TamanhoMaximo)
                return new RespostaDoEnvio { Resultado = ResultadoDoEnvio.Recusado, Motivo = "pedido inválido", Nuvem = atual };
            if (pedido.Dispositivo != null && pedido.Dispositivo.Length > 60) pedido.Dispositivo = pedido.Dispositivo.Substring(0, 60);

            DadosDaConta conta = null;
            DadosDoProgresso novo = null;
            double poder = 0;
            // os dados vêm do cliente: se nem o jogo consegue ler, não são uma conta
            try
            {
                conta = LerConta(pedido.Progresso);
                if (RegrasDaNuvem.ProblemaDosDados(conta) == null)
                {
                    novo = RegrasDaConta.ProgressoParaValidar(conta);
                    if (novo != null) poder = CalcularPoder.De(novo, Catalogo.Value);
                }
            }
            catch (Exception e) when (e is NullReferenceException || e is ArgumentException || e is System.Text.Json.JsonException) { novo = null; conta = null; }
            if (double.IsNaN(poder) || double.IsInfinity(poder)) poder = 0;
            // o antes é o mesmo personagem na conta que já estava na nuvem
            var anterior = conta == null ? null : RegrasDaConta.ProgressoDe(LerConta(atual.Progresso), conta.AtivoId);
            return RegrasDaNuvem.Receber(new ParametrosDaNuvem(), Catalogo.Value.campanha, atual, anterior, pedido, novo, poder, agoraUtc);
        }

        // Conta, ou um save do formato antigo (um progresso só), que vira o primeiro personagem
        public static DadosDaConta LerConta(string json)
        {
            if (string.IsNullOrEmpty(json)) return null;
            var conta = Ler<DadosDaConta>(json);
            if (conta != null && conta.Personagens != null && conta.Personagens.Count > 0) return conta;
            var antigo = Ler<DadosDoProgresso>(json);
            return antigo == null ? null : RegrasDaConta.DeSaveAntigo(antigo);
        }

        public static DadosDoProgresso ProgressoAtivo(string json) => RegrasDaConta.ProgressoParaValidar(LerConta(json));

        // O personagem ativo do save, pronto para o duelo da arena; null se o save não tem personagem
        public static CombatenteDoDuelo Combatente(SaveNaNuvem save, string nome)
        {
            var dados = save == null ? null : ProgressoAtivo(save.Progresso);
            return dados == null ? null : new CombatenteDoDuelo
            {
                Nome = nome, Aparencia = AparenciaAtiva(save.Progresso), Atributos = CalcularPoder.Atributos(dados, Catalogo.Value),
            };
        }

        public static string AparenciaAtiva(string json)
        {
            var c = LerConta(json);
            var f = c == null ? null : RegrasDaConta.Ativo(c);
            return f == null ? "" : RegrasDaConta.ParaTexto(f.ClasseId, f.Aparencia);
        }
    }
}
