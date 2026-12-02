using System;
using System.Collections.Generic;

namespace ALotOfDamage.Core
{
    // Entidade com tudo que o jogador conquistou. Quem guarda e carrega é o IRepositorioDeProgresso.
    public class Progresso
    {
        public const string ClassePadrao = "guerreiro";
        public const string FollowerPadrao = "pip";

        public double Ouro { get; private set; }
        public int Vitorias { get; private set; }

        // Por enquanto só existe o Guerreiro e um follower; a escolha e o gacha vêm depois
        public string ClasseId { get; private set; } = ClassePadrao;
        public string FollowerAtivoId { get; private set; } = FollowerPadrao;
        // Modelo do herói no mapa e na batalha; só aparência, não muda a classe. Vazio = o padrão do jogo
        public string HeroiId { get; private set; } = "";

        // Giro da câmera do mapa (graus em torno de y), escolhido com Q / E; vale em todas as cenas
        public const float GiroPadraoDaCamera = 45f;
        public float GiroDaCamera { get; private set; } = GiroPadraoDaCamera;
        public float DistanciaDaCamera { get; private set; } = RegrasDaCamera.DistanciaPadrao;
        public void AproximarCamera(float distancia) => DistanciaDaCamera = RegrasDaCamera.Limitar(distancia);

        // Botão AFK da arena: as habilidades saem sozinhas
        public bool CombateAutomatico { get; private set; }
        public void UsarCombateAutomatico(bool ligado) => CombateAutomatico = ligado;

        // A classe é escolhida ao criar o personagem e não muda
        public void EscolherClasse(string id) { if (!string.IsNullOrEmpty(id)) ClasseId = id; }
        // Bloco do mundo dos Campos Verdes onde o personagem está; bloco de mar é ignorado
        public int ColunaDoBloco { get; private set; } = RegrasDoMundo.ColunaInicial;
        public int LinhaDoBloco { get; private set; } = RegrasDoMundo.LinhaInicial;
        public void EntrarNoBloco(int coluna, int linha)
        {
            if (!MapaDosCamposVerdes.Andavel(coluna, linha)) return;
            ColunaDoBloco = coluna;
            LinhaDoBloco = linha;
        }

        public void GirarCamera(float graus) => GiroDaCamera = ((graus % 360) + 360) % 360;

        public int Estagio { get; private set; } = 1;

        public long Almas { get; private set; }
        public int Ascensoes { get; private set; }

        // Moeda do gacha, ganha só jogando
        public long Cristais { get; private set; }

        // Contadores das conquistas (nunca zeram, nem na Ascensão)
        public int ChefesDerrotados { get; private set; }
        public int EstagioMaximo { get; private set; } = 1;
        public int ItensEpicosObtidos { get; private set; }
        public int MaiorRefino { get; private set; }
        public int ItensFabricados { get; private set; }
        public double OuroTotalGanho { get; private set; }

        // Followers que o jogador tem e as estrelas de cada um; o Pip vem de início
        readonly Dictionary<string, int> followers = new Dictionary<string, int> { [FollowerPadrao] = 1 };
        public int Estrelas(string followerId) => Ler(followers, followerId);
        public IReadOnlyDictionary<string, int> Followers => followers;
        public int InvocacoesSemEpico { get; private set; }
        public int InvocacoesSemLendario { get; private set; }

        // Novo follower (1 estrela) ou +1 estrela no repetido; false se já estava no máximo
        public bool ReceberFollower(string id, int maximoDeEstrelas)
        {
            int estrelas = Estrelas(id);
            if (estrelas >= maximoDeEstrelas) return false;
            followers[id] = estrelas + 1;
            return true;
        }

        public void RegistrarPity(int semEpico, int semLendario)
        {
            InvocacoesSemEpico = Math.Max(0, semEpico);
            InvocacoesSemLendario = Math.Max(0, semLendario);
        }

        public bool EscolherFollower(string id)
        {
            if (Estrelas(id) <= 0 || EmExpedicao(id)) return false;
            FollowerAtivoId = id;
            return true;
        }

        readonly Dictionary<string, int> conquistasColetadas = new Dictionary<string, int>();
        public int ConquistasColetadas(string id) => Ler(conquistasColetadas, id);
        public int TotalDeConquistasColetadas
        {
            get { int n = 0; foreach (var v in conquistasColetadas.Values) n += v; return n; }
        }

        public void ReceberCristais(long quantidade) { if (quantidade > 0) Cristais += quantidade; }
        public bool GastarCristais(long quantidade)
        {
            if (quantidade < 0 || quantidade > Cristais) return false;
            Cristais -= quantidade;
            return true;
        }
        // Essência de follower (da conta): vem de repetidos no máximo e de expedições; é a aposta do xadrez
        public long Essencia { get; private set; }
        public void ReceberEssencia(long quantidade) { if (quantidade > 0) Essencia += quantidade; }

        // Saldo das apostas do xadrez que o servidor guarda; só a diferença para o já aplicado entra
        public long SaldoDoXadrez { get; private set; }
        public long AcertarXadrez(long saldoTotal)
        {
            long diferenca = saldoTotal - SaldoDoXadrez;
            SaldoDoXadrez = saldoTotal;
            Essencia = Math.Max(0, Essencia + diferenca);
            return diferenca;
        }

        // Tudo que a guilda já entregou a este progresso; só a diferença para o total do servidor é somada
        public long CristaisDaGuilda { get; private set; }
        public long FragmentosDaGuilda { get; private set; }

        public RecompensaDaGuilda ReceberDaGuilda(long cristaisTotais, long fragmentosTotais)
        {
            var r = new RecompensaDaGuilda { Cristais = Math.Max(0, cristaisTotais - CristaisDaGuilda), Fragmentos = Math.Max(0, fragmentosTotais - FragmentosDaGuilda) };
            CristaisDaGuilda += r.Cristais;
            FragmentosDaGuilda += r.Fragmentos;
            ReceberCristais(r.Cristais);
            ReceberFragmentos(r.Fragmentos);
            return r;
        }

        public long CristaisDaArena { get; private set; }

        public long ReceberDaArena(long cristaisTotais)
        {
            long ganho = Math.Max(0, cristaisTotais - CristaisDaArena);
            CristaisDaArena += ganho;
            ReceberCristais(ganho);
            return ganho;
        }

        public void ContarChefe() => ChefesDerrotados++;

        // Cenas de história já vistas
        readonly HashSet<string> cenasVistas = new HashSet<string>();
        public bool CenaVista(string id) => id != null && cenasVistas.Contains(id);
        public void MarcarCenaVista(string id) { if (!string.IsNullOrEmpty(id)) cenasVistas.Add(id); }

        // Poções bebidas: quando cada efeito acaba (ticks UTC; long.MaxValue = até ser usada)
        readonly Dictionary<string, long> pocoes = new Dictionary<string, long>();
        public long FimDaPocao(string id) => pocoes.TryGetValue(id ?? "", out var f) ? f : 0;
        public void BeberPocao(string id, long fim) => pocoes[id] = fim;
        public void EncerrarPocao(string id) => pocoes.Remove(id);
        public int RecursosColetados { get; private set; }
        public void ContarColeta() => RecursosColetados++;

        // Mineração nos veios: frações guardadas por material (10 = 1 unidade) e o nível da picareta
        // Vida do herói entre batalhas, em fração da máxima (a máxima muda com os atributos)
        public double FracaoDaVida { get; private set; } = 1;
        public void GuardarVida(double fracao) => FracaoDaVida = RegrasDaVidaGuardada.Limitar(fracao);

        public int NivelDaPicareta { get; private set; } = 1;
        public void MelhorarPicareta() => NivelDaPicareta++;
        readonly Dictionary<string, int> fracoes = new Dictionary<string, int>();
        public int Fracoes(string materialId) => Ler(fracoes, materialId);

        // Soma as frações e devolve quantas unidades inteiras viraram material
        public int ReceberFracoes(string materialId, int quantidade)
        {
            if (string.IsNullOrEmpty(materialId) || quantidade <= 0) return 0;
            int total = Fracoes(materialId) + quantidade;
            int unidades = total / RegrasDaMineracao.FracoesPorUnidade;
            fracoes[materialId] = total % RegrasDaMineracao.FracoesPorUnidade;
            if (unidades > 0) AdicionarMaterial(materialId, unidades);
            return unidades;
        }

        // Relíquias: fragmentos de chefe e o nível de cada relíquia (0 = não montada); ficam na Ascensão
        public long Fragmentos { get; private set; }

        // Expedições em andamento (o follower fica fora: não pode ser o ativo nem ir em outra)
        readonly List<ExpedicaoEmAndamento> expedicoes = new List<ExpedicaoEmAndamento>();
        public IReadOnlyList<ExpedicaoEmAndamento> Expedicoes => expedicoes;
        public bool EmExpedicao(string followerId) => expedicoes.Exists(e => e.FollowerId == followerId);

        public bool IniciarExpedicao(string missaoId, string followerId, DateTime agoraUtc, int vagas)
        {
            if (expedicoes.Count >= vagas || Estrelas(followerId) <= 0 || followerId == FollowerAtivoId || EmExpedicao(followerId)) return false;
            expedicoes.Add(new ExpedicaoEmAndamento { MissaoId = missaoId, FollowerId = followerId, InicioUtc = agoraUtc.Ticks });
            return true;
        }

        public ExpedicaoEmAndamento EncerrarExpedicao(int indice)
        {
            if (indice < 0 || indice >= expedicoes.Count) return null;
            var e = expedicoes[indice];
            expedicoes.RemoveAt(indice);
            return e;
        }

        // Taverna própria: nível de cada prédio e quando o ouro guardado foi coletado (ticks UTC; 0 = nunca)
        readonly Dictionary<string, int> predios = new Dictionary<string, int>();
        public int NivelDoPredio(string id) => Ler(predios, id);
        public long UltimaColetaDaTavernaUtc { get; private set; }
        public void MarcarColetaDaTaverna(DateTime agoraUtc) => UltimaColetaDaTavernaUtc = agoraUtc.Ticks;

        public bool MelhorarPredio(string id, double custo)
        {
            if (custo > Ouro) return false;
            Ouro -= custo;
            predios[id] = NivelDoPredio(id) + 1;
            return true;
        }
        readonly Dictionary<string, int> reliquias = new Dictionary<string, int>();
        public int NivelDaReliquia(string id) => Ler(reliquias, id);
        public void ReceberFragmentos(long n) { if (n > 0) Fragmentos += n; }

        // Sobe um nível pagando o custo; false se não tem fragmentos
        public bool MelhorarReliquia(string id, int custo)
        {
            if (custo < 0 || custo > Fragmentos) return false;
            Fragmentos -= custo;
            reliquias[id] = NivelDaReliquia(id) + 1;
            return true;
        }
        public void ContarFabricacao() => ItensFabricados++;
        public void MarcarConquistaColetada(string id, int degraus) => conquistasColetadas[id] = Math.Max(ConquistasColetadas(id), degraus);

        // Última vez que o jogo estava aberto (ticks UTC); 0 = nunca. É daí que conta o tempo fora (AFK)
        public long UltimaPresencaUtc { get; private set; }

        public void MarcarPresenca(DateTime agoraUtc) => UltimaPresencaUtc = agoraUtc.Ticks;

        // Recomeça estágio, upgrades e ouro; mantém itens, materiais, bestiário e o resto
        // Ferramenta de teste (menu de mapas): pula para um estágio, sem vitórias nele
        public void IrParaEstagio(int estagio)
        {
            Estagio = Math.Max(1, estagio);
            EstagioMaximo = Math.Max(EstagioMaximo, Estagio);
            VitoriasNoEstagio = 0;
        }

        public void Ascender(long almasGanhas)
        {
            Almas += Math.Max(0, almasGanhas);
            Ascensoes++;
            Estagio = 1;
            VitoriasNoEstagio = 0;
            Ouro = 0;
            niveis.Clear();
        }
        public int VitoriasNoEstagio { get; private set; }

        readonly Dictionary<string, int> niveis = new Dictionary<string, int>();
        readonly List<ItemDoJogador> inventario = new List<ItemDoJogador>();
        readonly Dictionary<SlotDeItem, ItemDoJogador> equipados = new Dictionary<SlotDeItem, ItemDoJogador>();
        int proximoIdDeItem = 1;
        readonly Dictionary<string, int> materiais = new Dictionary<string, int>();
        readonly Dictionary<string, int> derrotas = new Dictionary<string, int>();

        static int Ler(Dictionary<string, int> d, string id, int padrao = 0) =>
            id != null && d.TryGetValue(id, out var n) ? n : padrao;

        public int Nivel(string idDoUpgrade) => Ler(niveis, idDoUpgrade, 1);
        // Itens guardados (sem os equipados)
        public IReadOnlyList<ItemDoJogador> Inventario => inventario;
        public IEnumerable<ItemDoJogador> Equipados => equipados.Values;
        public ItemDoJogador Equipado(SlotDeItem slot) => equipados.TryGetValue(slot, out var i) ? i : null;
        public int Material(string id) => Ler(materiais, id);
        public int Derrotas(string tipo) => Ler(derrotas, tipo);
        public IEnumerable<int> TodasAsDerrotas => derrotas.Values;

        public double Valor(DefinicaoDeUpgrade d) => RegrasDeUpgrade.Valor(d, Nivel(d.Id));

        public void TrocarHeroi(string id) => HeroiId = id ?? "";

        // Missões diárias dos NPCs da cidade: o dia (UTC) em que começaram, o contador de cada tipo naquele momento
        // e as já coletadas hoje
        public int DiaDasMissoes { get; private set; } = -1;
        int[] basesDasMissoes = new int[0];
        readonly HashSet<string> missoesColetadas = new HashSet<string>();
        public int BaseDaMissao(int tipo) => tipo >= 0 && tipo < basesDasMissoes.Length ? basesDasMissoes[tipo] : 0;
        public bool MissaoDiariaColetada(string id) => id != null && missoesColetadas.Contains(id);
        public void MarcarMissaoDiaria(string id) { if (!string.IsNullOrEmpty(id)) missoesColetadas.Add(id); }
        public void ComecarDiaDasMissoes(int dia, int[] bases)
        {
            DiaDasMissoes = dia;
            basesDasMissoes = (int[])bases.Clone();
            missoesColetadas.Clear();
        }

        // Nível do herói e árvore de habilidades (não zeram na Ascensão)
        public long Experiencia { get; private set; }
        public int NivelDoHeroi => RegrasDoNivel.Nivel(Experiencia);
        readonly HashSet<string> habilidadesLiberadas = new HashSet<string>();
        readonly string[] casasDeHabilidade = new string[RegrasDaArvore.Casas];

        // Devolve quantos níveis subiu
        public int GanharExperiencia(long quantidade)
        {
            if (quantidade <= 0) return 0;
            int antes = NivelDoHeroi;
            Experiencia += quantidade;
            return NivelDoHeroi - antes;
        }

        public bool HabilidadeLiberada(string id) => id != null && habilidadesLiberadas.Contains(id);
        public void LiberarHabilidade(string id) { if (!string.IsNullOrEmpty(id)) habilidadesLiberadas.Add(id); }
        public string HabilidadeNaCasa(int casa) => casa >= 0 && casa < casasDeHabilidade.Length ? casasDeHabilidade[casa] : null;
        public void ColocarHabilidadeNaCasa(int casa, string id) { if (casa >= 0 && casa < casasDeHabilidade.Length) casasDeHabilidade[casa] = id; }

        // Duelos ao vivo na cidade
        public int DuelosDisputados { get; private set; }
        public int DuelosVencidos { get; private set; }
        public void ContarDuelo(ResultadoDoDuelo r)
        {
            DuelosDisputados++;
            if (r == ResultadoDoDuelo.Vitoria) DuelosVencidos++;
        }

        public void ReceberOuro(double quantidade)
        {
            if (quantidade <= 0) return;
            Ouro += quantidade;
            OuroTotalGanho += quantidade;
        }

        public void AdicionarMaterial(string id, int quantidade)
        {
            if (string.IsNullOrEmpty(id) || quantidade <= 0) return;
            materiais[id] = Material(id) + quantidade;
        }

        public ResultadoDaCompra Comprar(DefinicaoDeUpgrade d, int quantidade)
        {
            var r = RegrasDeUpgrade.Comprar(d, Nivel(d.Id), Ouro, quantidade);
            if (!r.Comprou) return r;
            niveis[d.Id] = r.NovoNivel;
            Ouro = r.OuroRestante;
            return r;
        }

        // Tira ouro e material juntos, só se tiver os dois
        public bool Gastar(double ouro, string materialId, int material)
        {
            if (ouro > Ouro || material > Material(materialId)) return false;
            Ouro -= ouro;
            if (material > 0) materiais[materialId] = Material(materialId) - material;
            return true;
        }

        // Item novo no inventário (+0); null se o inventário estiver cheio
        public ItemDoJogador ReceberItem(string tipoId, SlotDeItem slot, Raridade raridade, int estagio, int limite)
        {
            if (inventario.Count >= limite) return null;
            var item = new ItemDoJogador { Id = proximoIdDeItem++, TipoId = tipoId, Slot = slot, Raridade = raridade, Estagio = Math.Max(1, estagio) };
            if (raridade >= Raridade.Epico) ItensEpicosObtidos++;
            inventario.Add(item);
            return item;
        }

        public ItemDoJogador BuscarItem(int id)
        {
            foreach (var i in inventario) if (i.Id == id) return i;
            foreach (var i in equipados.Values) if (i.Id == id) return i;
            return null;
        }

        // Tira um item guardado (para vender ou desmontar); item equipado não sai por aqui
        public ItemDoJogador RemoverDoInventario(int id)
        {
            int i = inventario.FindIndex(x => x.Id == id);
            if (i < 0) return null;
            var item = inventario[i];
            inventario.RemoveAt(i);
            return item;
        }

        // Equipa um item guardado no slot dele; o que estava no slot volta para o inventário
        public bool Equipar(int id)
        {
            var item = RemoverDoInventario(id);
            if (item == null) return false;
            if (equipados.TryGetValue(item.Slot, out var antigo)) inventario.Add(antigo);
            equipados[item.Slot] = item;
            return true;
        }

        // Raridade maior primeiro, depois a ordem dos slots, o refino maior e a ordem em que chegou
        public void OrganizarInventario() => inventario.Sort((a, b) =>
        {
            int c = b.Raridade.CompareTo(a.Raridade);
            if (c == 0) c = a.Slot.CompareTo(b.Slot);
            if (c == 0) c = b.Nivel.CompareTo(a.Nivel);
            return c != 0 ? c : a.Id.CompareTo(b.Id);
        });

        public bool Desequipar(SlotDeItem slot, int limite)
        {
            if (!equipados.TryGetValue(slot, out var item) || inventario.Count >= limite) return false;
            equipados.Remove(slot);
            inventario.Add(item);
            return true;
        }

        // Refino na forja: sobe o +N do próprio item, esteja guardado ou equipado
        public ResultadoDaForja Refinar(int id, DefinicaoDeItem tipo, double sorteio)
        {
            var item = BuscarItem(id);
            if (item == null || tipo == null) return new ResultadoDaForja { OuroRestante = Ouro };
            // o minério de ferro da mineração cobre o que faltar do material do item
            string ferro = RegrasDaMineracao.MinerioDaPicaretaId;
            int proprio = Material(tipo.MaterialId), minerio = tipo.MaterialId == ferro ? 0 : Material(ferro);
            var r = RegrasDaForja.Forjar(tipo, item.Nivel, Ouro, proprio + minerio, sorteio);
            if (!r.Forjou) return r;
            item.Nivel = r.NovoNivel;
            MaiorRefino = Math.Max(MaiorRefino, item.Nivel);
            Ouro = r.OuroRestante;
            int gasto = proprio + minerio - r.MaterialRestante;
            materiais[tipo.MaterialId] = proprio - Math.Min(proprio, gasto);
            if (gasto > proprio) materiais[ferro] = minerio - (gasto - proprio);
            r.MaterialRestante = Material(tipo.MaterialId);
            return r;
        }

        // Conta a vitória no bestiário e entrega o material do monstro. Devolve true se atingiu um marco.
        public bool RegistrarVitoria(DefinicaoDeMonstro m, ParametrosDoBestiario p)
        {
            Vitorias++;
            if (m == null) return false;
            int antes = Derrotas(m.Id);
            derrotas[m.Id] = antes + 1;
            AdicionarMaterial(m.MaterialId, m.MaterialPorVitoria);
            return RegrasDoBestiario.AtingiuMarco(p, antes, antes + 1);
        }

        public ProgressoDaCampanha AvancarCampanha(ParametrosDaCampanha p, bool chefe)
        {
            var r = RegrasDaCampanha.AposVitoria(p, Estagio, VitoriasNoEstagio, chefe);
            Estagio = r.Estagio;
            EstagioMaximo = Math.Max(EstagioMaximo, Estagio);
            VitoriasNoEstagio = r.VitoriasNoEstagio;
            return r;
        }

        // Cópia simples de tudo, para salvar em arquivo ou mandar ao servidor
        public DadosDoProgresso Exportar() => new DadosDoProgresso
        {
            Ouro = Ouro, Vitorias = Vitorias, ClasseId = ClasseId, FollowerAtivoId = FollowerAtivoId, HeroiId = HeroiId, GiroDaCamera = GiroDaCamera, DistanciaDaCamera = DistanciaDaCamera,
            ColunaDoBloco = ColunaDoBloco, LinhaDoBloco = LinhaDoBloco,
            CombateAutomatico = CombateAutomatico,
            Estagio = Estagio, VitoriasNoEstagio = VitoriasNoEstagio,
            Niveis = Pares(niveis), Materiais = Pares(materiais), Derrotas = Pares(derrotas),
            Inventario = new List<ItemDoJogador>(inventario), Equipados = new List<ItemDoJogador>(equipados.Values),
            ProximoIdDeItem = proximoIdDeItem,
            UltimaPresencaUtc = UltimaPresencaUtc,
            Almas = Almas, Ascensoes = Ascensoes, Cristais = Cristais, Essencia = Essencia, SaldoDoXadrez = SaldoDoXadrez,
            ChefesDerrotados = ChefesDerrotados, EstagioMaximo = EstagioMaximo, ItensEpicosObtidos = ItensEpicosObtidos,
            MaiorRefino = MaiorRefino, ItensFabricados = ItensFabricados, OuroTotalGanho = OuroTotalGanho,
            ConquistasColetadas = Pares(conquistasColetadas),
            CristaisDaArena = CristaisDaArena, CristaisDaGuilda = CristaisDaGuilda, FragmentosDaGuilda = FragmentosDaGuilda,
            Fragmentos = Fragmentos, Reliquias = Pares(reliquias),
            Predios = Pares(predios), UltimaColetaDaTavernaUtc = UltimaColetaDaTavernaUtc,
            Expedicoes = new List<ExpedicaoEmAndamento>(expedicoes),
            RecursosColetados = RecursosColetados,
            NivelDaPicareta = NivelDaPicareta, FracoesDeMineracao = Pares(fracoes), FracaoDaVida = FracaoDaVida,
            DiaDasMissoes = DiaDasMissoes, BasesDasMissoes = new List<int>(basesDasMissoes), MissoesColetadas = new List<string>(missoesColetadas),
            DuelosDisputados = DuelosDisputados, DuelosVencidos = DuelosVencidos,
            Experiencia = Experiencia, HabilidadesLiberadas = new List<string>(habilidadesLiberadas), CasasDeHabilidade = new List<string>(casasDeHabilidade),
            Pocoes = ParesLongos(pocoes),
            CenasVistas = new List<string>(cenasVistas),
            Followers = Pares(followers), InvocacoesSemEpico = InvocacoesSemEpico, InvocacoesSemLendario = InvocacoesSemLendario,
        };

        public static Progresso Importar(DadosDoProgresso d)
        {
            var p = new Progresso();
            if (d == null) return p;
            p.Ouro = Math.Max(0, d.Ouro);
            p.Vitorias = Math.Max(0, d.Vitorias);
            if (!string.IsNullOrEmpty(d.ClasseId)) p.ClasseId = d.ClasseId;
            if (!string.IsNullOrEmpty(d.FollowerAtivoId)) p.FollowerAtivoId = d.FollowerAtivoId;
            p.HeroiId = d.HeroiId ?? "";
            p.AproximarCamera(d.DistanciaDaCamera);
            p.CombateAutomatico = d.CombateAutomatico;
            p.GirarCamera(float.IsNaN(d.GiroDaCamera) || float.IsInfinity(d.GiroDaCamera) ? GiroPadraoDaCamera : d.GiroDaCamera);
            p.EntrarNoBloco(d.ColunaDoBloco, d.LinhaDoBloco);
            p.Estagio = Math.Max(1, d.Estagio);
            p.VitoriasNoEstagio = Math.Max(0, d.VitoriasNoEstagio);
            Preencher(p.niveis, d.Niveis);
            Preencher(p.materiais, d.Materiais);
            Preencher(p.derrotas, d.Derrotas);
            ImportarItens(p, d);
            p.UltimaPresencaUtc = Math.Max(0, d.UltimaPresencaUtc);
            p.Almas = Math.Max(0, d.Almas);
            p.Ascensoes = Math.Max(0, d.Ascensoes);
            p.Cristais = Math.Max(0, d.Cristais);
            p.Essencia = Math.Max(0, d.Essencia);
            p.SaldoDoXadrez = d.SaldoDoXadrez;
            p.ChefesDerrotados = Math.Max(0, d.ChefesDerrotados);
            p.EstagioMaximo = Math.Max(p.Estagio, d.EstagioMaximo);
            p.ItensEpicosObtidos = Math.Max(0, d.ItensEpicosObtidos);
            p.MaiorRefino = Math.Max(0, d.MaiorRefino);
            p.ItensFabricados = Math.Max(0, d.ItensFabricados);
            // save de antes das conquistas: o ouro guardado é o mínimo que já foi ganho
            p.OuroTotalGanho = Math.Max(p.Ouro, d.OuroTotalGanho);
            Preencher(p.conquistasColetadas, d.ConquistasColetadas);
            Preencher(p.followers, d.Followers);
            p.Fragmentos = Math.Max(0, d.Fragmentos);
            p.CristaisDaArena = Math.Max(0, d.CristaisDaArena);
            p.CristaisDaGuilda = Math.Max(0, d.CristaisDaGuilda);
            p.FragmentosDaGuilda = Math.Max(0, d.FragmentosDaGuilda);
            Preencher(p.reliquias, d.Reliquias);
            Preencher(p.predios, d.Predios);
            p.RecursosColetados = Math.Max(0, d.RecursosColetados);
            p.NivelDaPicareta = Math.Max(1, Math.Min(RegrasDaMineracao.NivelMaximoDaPicareta, d.NivelDaPicareta));
            Preencher(p.fracoes, d.FracoesDeMineracao);
            p.FracaoDaVida = d.FracaoDaVida >= 0 && d.FracaoDaVida <= 1 ? d.FracaoDaVida : 1;
            p.DiaDasMissoes = d.DiaDasMissoes;
            p.basesDasMissoes = d.BasesDasMissoes != null ? d.BasesDasMissoes.ToArray() : new int[0];
            if (d.MissoesColetadas != null) foreach (var id in d.MissoesColetadas) p.MarcarMissaoDiaria(id);
            p.DuelosDisputados = Math.Max(0, d.DuelosDisputados);
            p.DuelosVencidos = Math.Max(0, Math.Min(d.DuelosVencidos, p.DuelosDisputados));
            p.Experiencia = Math.Max(0, d.Experiencia);
            if (d.HabilidadesLiberadas != null) foreach (var h in d.HabilidadesLiberadas) p.LiberarHabilidade(h);
            if (d.CasasDeHabilidade != null)
                for (int i = 0; i < d.CasasDeHabilidade.Count && i < p.casasDeHabilidade.Length; i++) p.casasDeHabilidade[i] = d.CasasDeHabilidade[i];
            if (d.CenasVistas != null) foreach (var c in d.CenasVistas) p.MarcarCenaVista(c);
            if (d.Pocoes != null) foreach (var x in d.Pocoes) if (!string.IsNullOrEmpty(x.Id)) p.pocoes[x.Id] = x.Valor;
            if (d.Expedicoes != null) foreach (var e in d.Expedicoes) if (e != null && !string.IsNullOrEmpty(e.FollowerId)) p.expedicoes.Add(e);
            p.UltimaColetaDaTavernaUtc = Math.Max(0, d.UltimaColetaDaTavernaUtc);
            if (p.Estrelas(FollowerPadrao) <= 0) p.followers[FollowerPadrao] = 1;
            p.RegistrarPity(d.InvocacoesSemEpico, d.InvocacoesSemLendario);
            return p;
        }

        // Tipos da forja antiga (um nível por tipo) e o slot em que viram item
        static readonly Dictionary<string, SlotDeItem> SlotsDaForjaAntiga = new Dictionary<string, SlotDeItem>
        {
            ["espada"] = SlotDeItem.Arma, ["manopla"] = SlotDeItem.Luvas, ["anel"] = SlotDeItem.Anel,
        };

        static void ImportarItens(Progresso p, DadosDoProgresso d)
        {
            int maiorId = 0;
            if (d.Inventario != null)
                foreach (var i in d.Inventario) if (i != null) { p.inventario.Add(i); maiorId = Math.Max(maiorId, i.Id); }
            if (d.Equipados != null)
                foreach (var i in d.Equipados) if (i != null) { p.equipados[i.Slot] = i; maiorId = Math.Max(maiorId, i.Id); }
            p.proximoIdDeItem = Math.Max(d.ProximoIdDeItem, maiorId + 1);

            // save de antes dos itens: cada nível da forja vira um item comum equipado com o mesmo +N
            if (d.NiveisDosItens == null || maiorId > 0) return;
            foreach (var par in d.NiveisDosItens)
            {
                if (par.Valor <= 0 || !SlotsDaForjaAntiga.TryGetValue(par.Id ?? "", out var slot)) continue;
                var item = p.ReceberItem(par.Id, slot, Raridade.Comum, 1, int.MaxValue);
                item.Nivel = par.Valor;
                p.Equipar(item.Id);
            }
        }

        static List<ParDeValorLongo> ParesLongos(Dictionary<string, long> d)
        {
            var lista = new List<ParDeValorLongo>(d.Count);
            foreach (var kv in d) lista.Add(new ParDeValorLongo { Id = kv.Key, Valor = kv.Value });
            return lista;
        }

        static List<ParDeValor> Pares(Dictionary<string, int> d)
        {
            var lista = new List<ParDeValor>(d.Count);
            foreach (var kv in d) lista.Add(new ParDeValor { Id = kv.Key, Valor = kv.Value });
            return lista;
        }

        static void Preencher(Dictionary<string, int> d, List<ParDeValor> pares)
        {
            if (pares == null) return;
            foreach (var par in pares) if (!string.IsNullOrEmpty(par.Id)) d[par.Id] = par.Valor;
        }

        public static DefinicaoDeItem Tipo(IEnumerable<DefinicaoDeItem> tipos, string id)
        {
            foreach (var t in tipos) if (t.Id == id) return t;
            return null;
        }

        // Itens equipados × bestiário contra o tipo × bestiário geral: as fontes se multiplicam
        public double MultiplicadorDeDano(AlvoDoItem alvo, string tipo, IEnumerable<DefinicaoDeItem> tipos, ParametrosDosItens itens, ParametrosDoBestiario p)
        {
            double m = 1;
            foreach (var item in equipados.Values)
            {
                var t = Tipo(tipos, item.TipoId);
                if (t != null && t.Alvo == alvo) m *= RegrasDosItens.Multiplicador(itens, t, item);
            }
            m *= RegrasDoBestiario.MultiplicadorContraTipo(p, Derrotas(tipo));
            return m * RegrasDoBestiario.MultiplicadorGeral(p, derrotas.Values);
        }
    }
}

namespace ALotOfDamage.Core
{
    [Serializable]
    public class ParDeValorLongo
    {
        public string Id;
        public long Valor;
    }

    [Serializable]
    public class ParDeValor
    {
        public string Id;
        public int Valor;
    }

    // Formato salvo do progresso (campos públicos para o serializador de JSON)
    [Serializable]
    public class DadosDoProgresso
    {
        public double Ouro;
        public int Vitorias;
        public string ClasseId;
        public string FollowerAtivoId;
        public string HeroiId;
        public float GiroDaCamera = Progresso.GiroPadraoDaCamera;
        public float DistanciaDaCamera = RegrasDaCamera.DistanciaPadrao;
        public int ColunaDoBloco = RegrasDoMundo.ColunaInicial;
        public int LinhaDoBloco = RegrasDoMundo.LinhaInicial;
        public bool CombateAutomatico;
        public int Estagio = 1;
        public int VitoriasNoEstagio;
        public List<ParDeValor> Niveis = new List<ParDeValor>();
        // forja antiga (um nível por tipo), lida só para converter saves de antes dos itens
        public List<ParDeValor> NiveisDosItens = new List<ParDeValor>();
        public List<ItemDoJogador> Inventario = new List<ItemDoJogador>();
        public List<ItemDoJogador> Equipados = new List<ItemDoJogador>();
        public int ProximoIdDeItem = 1;
        public long UltimaPresencaUtc;
        public long Almas;
        public int Ascensoes;
        public long Cristais;
        public long Essencia;
        public long SaldoDoXadrez;
        public int ChefesDerrotados;
        public int EstagioMaximo = 1;
        public int ItensEpicosObtidos;
        public int MaiorRefino;
        public int ItensFabricados;
        public double OuroTotalGanho;
        public List<ParDeValor> ConquistasColetadas = new List<ParDeValor>();
        public List<ParDeValor> Followers = new List<ParDeValor>();
        public long Fragmentos;
        public long CristaisDaGuilda;
        public long FragmentosDaGuilda;
        public long CristaisDaArena;
        public List<ParDeValor> Reliquias = new List<ParDeValor>();
        public List<ParDeValor> Predios = new List<ParDeValor>();
        public long UltimaColetaDaTavernaUtc;
        public List<ExpedicaoEmAndamento> Expedicoes = new List<ExpedicaoEmAndamento>();
        public int RecursosColetados;
        public int NivelDaPicareta = 1;
        public double FracaoDaVida = 1;
        public List<ParDeValor> FracoesDeMineracao = new List<ParDeValor>();
        public int DiaDasMissoes = -1;
        public List<int> BasesDasMissoes = new List<int>();
        public List<string> MissoesColetadas = new List<string>();
        public int DuelosDisputados;
        public int DuelosVencidos;
        public long Experiencia;
        public List<string> HabilidadesLiberadas = new List<string>();
        public List<string> CasasDeHabilidade = new List<string>();
        public List<ParDeValorLongo> Pocoes = new List<ParDeValorLongo>();
        public List<string> CenasVistas = new List<string>();
        public int InvocacoesSemEpico;
        public int InvocacoesSemLendario;
        public List<ParDeValor> Materiais = new List<ParDeValor>();
        public List<ParDeValor> Derrotas = new List<ParDeValor>();
    }
}
