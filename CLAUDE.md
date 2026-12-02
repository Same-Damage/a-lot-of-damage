# A Lot of Damage

RPG clicker online para mobile (Android/iOS) e desktop, feito em Unity. Visual em pixel art, com personagens em sprite dentro de cenários 3D com pós-processamento HD-2D (como Octopath Traveler), câmera isométrica que se move pouco (como Lost Ark), campanha infinita com o mapa mudando conforme se avança (como AFK Journey) e encontros vistos no mapa que levam a uma arena de batalha (como Clair Obscur: Expedition 33). O centro do jogo é o combate clicker com números gigantes (como Cookie Clicker e Clicker Heroes). O documento de design completo está em `docs/roteiro.md` (fonte, editar este) e `docs/roteiro.pdf` (gerado dele).

## Repositório

```
Assets/
  _Project/       tudo que é nosso: scripts, cenas, prefabs, arte, dados
  (outros)        pastas do template e de pacotes; não coloque código nosso nelas
Packages/         manifest.json e packages-lock.json (dependências da Unity)
ProjectSettings/  configurações do projeto (commitadas)
docs/             roteiro e documentos de design
CLAUDE.md         este arquivo, único para o projeto inteiro
```

Repositório privado `Same-Damage/a-lot-of-damage`, branch principal `main`. Binários (imagens, áudio, modelos, fontes) vão pelo Git LFS, conforme o `.gitattributes`.

## Regras gerais

### TDD
- Escreva o teste antes da funcionalidade. O teste falha, o código o faz passar, depois refatore.
- Todo bug corrigido ganha um teste que reproduz o problema, para ele não voltar.
- Lógica (fórmulas de dano, custo, vida, marcos, AFK, gacha, combo, formatação de números, regras de encontro) fica no domínio (`Core`), em C# puro, sem `MonoBehaviour` e sem `UnityEngine` (ver Arquitetura hexagonal). O `MonoBehaviour` só lê input, chama a lógica e desenha o resultado.
- Tempo, aleatoriedade e input entram na lógica por parâmetro ou interface, para o teste controlar (nada de `Time.time` ou `Random` direto dentro da regra).
- Testes de lógica são **EditMode** (rápidos, sem cena). Fluxos que precisam de cena, física ou troca de cena são **PlayMode**.
- Os testes ficam em `ALotOfDamage.Testes.EditMode` e `ALotOfDamage.Testes.PlayMode`; assembly nova entra nas referências delas.

### Código
- Nunca duplique código. Se algo se repete, extraia para o módulo dono ou para `Core`.
- Pastas em inglês (`Core`, `Combat`, `World`, `UI`, `Tests`).
- O resto em português: nomes de arquivos, classes, métodos, variáveis, cenas, prefabs, textos da interface e nomes dos testes. Termos da Unity, do C# e de bibliotecas continuam como são (`MonoBehaviour`, `Awake`, `Update`, `ScriptableObject`).
- Namespace raiz `ALotOfDamage`, seguido da pasta (`ALotOfDamage.Combat`).
- Um módulo usa outro só pelas classes públicas dele; detalhes internos ficam `internal` ou `private`.
- Comentários só quando explicam algo que o código não mostra, em frases simples.
- Dados de balanceamento (classes, monstros, upgrades, followers) ficam em `ScriptableObject` em `Assets/_Project/Data`, não espalhados como números soltos no código.
- Segredos (chaves do servidor, tokens) nunca vão no código nem em assets commitados.

### Unity
- Todo arquivo dentro de `Assets/` tem um `.meta`: commite os dois juntos e nunca edite `.meta` à mão.
- Para mover ou renomear assets, use o editor da Unity (ou mova o `.meta` junto), senão as referências quebram.
- Não edite cenas (`.unity`) e prefabs à mão. Para montar cenas de teste, use ou amplie o `ConstrutorDeCenas` (menu **A Lot of Damage**).
- Renomear um script exige renomear a classe junto (a Unity exige o mesmo nome no arquivo e na classe) e mover o `.meta` (`git mv`), para as cenas não perderem o componente.
- Versão do editor: **6000.6.10f1**, com URP. Trocar de versão é decisão do projeto, não de um PR qualquer.
- Input pelo Input System novo (`UnityEngine.InputSystem`). Todo controle tem versão de teclado/mouse, gamepad e toque.
- Pense no celular: nada de alocação por frame no `Update`, poucos draw calls, texturas comprimidas, efeitos com preset de qualidade.

### Economia de tokens
- Durante o trabalho, rode só os testes do assembly alterado (filtro `-testFilter`). A suíte inteira roda só no final.
- Não rode build de player a cada passo, só antes do PR.
- Não leia nem busque em `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `obj/`, `Build/`, arquivos `.unity`, `.prefab`, `.asset` grandes, nem em arte e áudio.
- Leia `docs/roteiro.md` só quando a mudança envolver design do jogo (regras, sistemas, balanceamento).

### Problemas encontrados de passagem
- Se aparecer algo instável ou suspeito que não tem a ver com a mudança em andamento (um teste que falha e depois passa, um aviso estranho, um bug de outra cena), não corrija nesse PR: anote em `pontos-instaveis-para-verificar-depois.md`, na raiz, com onde apareceu, o que se viu, a suspeita e o próximo passo.
- Se o problema tiver a ver com a mudança em andamento, ele é parte dela: corrija no mesmo PR e não anote.
- Quando um item de `pontos-instaveis-para-verificar-depois.md` for resolvido, apague o item do arquivo na mesma correção.

### Sessões
- Pedido sem relação com o trabalho da sessão atual: sugira abrir uma sessão nova para ele em vez de fazer na mesma.

### Git
- Commits convencionais, curtos e em português: `feat: adiciona ponto fraco no combate`, `fix: corrige retorno ao mapa após fuga`, `test: cobre formatação de números`.
- Nunca adicione co-autor nos commits nem assinatura nas descrições de PR.
- Um PR por funcionalidade ou pedido, sem misturar contextos. Abra o PR ao terminar.
- Ajustes pedidos em sequência (tamanho, cor, posição, valores de balanceamento...) ficam só no código local. Commit e PR só depois que quem pediu aprovar o resultado, num commit só, e não um commit por mensagem.
- Ao terminar um conjunto de mudanças relevante (uma funcionalidade, uma correção ou um passo completo do pedido), sugira criar um commit. Pequenos ajustes não pedem essa sugestão.
- A descrição do PR é escrita para quem vai revisar o código, não como resposta para quem pediu. Escreva como um engenheiro sênior explicando a mudança de forma simples: o problema, o que mudou e por quê, como foi testado e o que precisa para rodar. Nada de falar com o leitor ("você"), recados da conversa ou instruções pessoais.
- Nada que comprometa a segurança entra em commit, mensagem, título ou descrição de PR: segredos, tokens, chaves, senhas, e-mails e ids de contas reais, endereços internos ou o passo a passo de uma falha ainda não corrigida. Em exemplos, use valores fictícios (`'...'`, `alguem@exemplo.com`).
- Cada PR parte da `main` atualizada e aponta para a `main`, nunca para a branch de outro PR. Se depender de outro PR, espere ele entrar na `main` e atualize a sua branch.

## Inspirações

O que cada jogo de referência significa para o A Lot of Damage. Quando um pedido citar um desses jogos, é disto que ele está falando. Pegamos a mecânica ou o estilo, nunca personagens, arte, música ou nomes.

| Referência | O que pegamos | O que significa no jogo |
|---|---|---|
| **Octopath Traveler II** e **Final Fantasy Resonance** | **Cenário HD-2D** | Personagens 2D dentro de cenários 3D, com profundidade de campo (bordas desfocadas), bloom e iluminação dinâmica. Pegamos tudo: cenário 3D com textura em pixel art, objetos e personagens como sprites em pixel art e o pós-processamento. |
| **Lost Ark** | **Câmera isométrica** com **zona morta** | Vista de cima na diagonal, com inclinação fixa; o jogador gira a câmera em passos de 45° (Q/E, ombros do controle, botões na tela no toque). A câmera fica parada enquanto o personagem anda dentro de uma área invisível no centro da tela (dead zone / camera window) e só acompanha quando ele chega perto da borda. Em lutas, a câmera trava no enquadramento da arena. |
| **AFK Arena** e **AFK Journey** | **Campanha infinita**, **recompensa AFK**, **mapa que evolui** e **gacha de personagens** | Estágios que nunca acabam, com dificuldade crescente e chefes periódicos. O personagem "continua lutando" offline e o jogador coleta ouro, XP e materiais ao voltar. No AFK Journey o mundo é explorável e muda conforme a campanha avança (abre caminhos, troca monstros, reconstrói vilas). O gacha aqui é só de followers e só com moeda do jogo. |
| **Clair Obscur: Expedition 33** | **Encontro visível no mapa** que leva a uma **arena** | Os monstros andam pelo mapa à vista; o jogador ataca o monstro no mapa e a luta acontece numa arena separada, voltando ao mesmo ponto depois. Acertar primeiro dá vantagem (ataque preventivo); aqui só o jogador começa a luta (sem emboscada). |
| **Cookie Clicker** e **Clicker Heroes** | **Combate clicker**, **números gigantes** e **prestígio** | Cada click/toque causa dano e dá feedback satisfatório. Dano, ouro e custos crescem de forma exponencial até notações como aa, ab... Upgrades com marcos multiplicativos e automação gradual do click. Prestígio (aqui, Ascensão): recomeçar em troca de um multiplicador permanente. |
| **Tap Titans** | **Click no mobile** | O mesmo combate clicker pensado para toque na tela do celular. |
| **Legend Online** (神曲, 7Road / Oasis Games) | **Direção de arte dos personagens, da interface e do hub**, **feedback de combate** e **painel de pendências** | Cidade-hub flutuante em isométrico de mármore e ouro com cristais azuis (a "Cidade do Céu"), que inspira o nosso lobby/taverna. Personagens pintados em estilo anime, de proporção heroica, armaduras com detalhes dourados e auras coloridas por elemento/raridade. Interface com painéis escuros e moldura dourada, ficha com boneco e slots em volta e o número de **Poder** em destaque. No combate: números de dano grandes e estilizados, nome da habilidade em faixa e contador de combo. Lista lateral de coisas prontas ("desafios grátis 10/10", filas, coletas) como dopamina fora do combate. Não pegamos nada pago (VIP, recarga, pacotes) nem o excesso de ícones. Referências em `Downloads\inspiracoes ALOT\Legend Online` (uso interno, fora do repositório). |
| **Diablo** e **Path of Exile** | Família de **ARPG isométrico** | Referência geral de ângulo de câmera, leitura de tela e loot, junto com Lost Ark. |

## Regras do jogo

Decisões já tomadas. Mudar qualquer uma delas é decisão de design, não de implementação: pergunte antes.

### Pilares
- O click tem que dar prazer: todo toque tem feedback forte (número de dano, hit stop, tremor, som, partícula, combo).
- Ficar forte é visível: números crescendo, marcos claros, o personagem mudando.
- Sempre há algo para melhorar: várias fontes de poder competem pelo tempo e pelos recursos do jogador.
- Leve: roda bem em celular médio e em PC modesto.
- **Nada se compra com dinheiro real**, nem cosmético. O jogo não tem receita. Não crie loja paga, anúncio nem moeda premium comprável.

### Combate clicker
- Quatro camadas que se somam: auto-ataque, dano por click com combo, pontos fracos temporários e barra de ultimate.
- **Na arena (fora da guilda)**: três habilidades da classe com recarga e custo (`RegrasDasHabilidades`), ultimate, duas habilidades do follower ativo (Z e X, pela família, `RegrasDasHabilidades.DoFollower`) e botão Auto. Cada classe gasta um recurso (`RegrasDoRecurso`): **mana** (Mago, começa cheia e regenera devagar), **energia** (Ladino, Arqueira, Lanceiro, regenera rápido) e **fúria** (Guerreiro, começa vazia e enche batendo e apanhando). O herói tem vida (`VidaDoHeroi`): cada golpe do inimigo tira uma fração da vida máxima (mais do chefe); cair só volta ao mapa sem a recompensa, sem perder nada. **A vida perdida fica para a próxima batalha** (`Progresso.FracaoDaVida`, guardada ao sair da arena por `GuardarVidaDoHeroi`; entra com pelo menos 1) e só volta descansando no salão da taverna: 7 min do zero ao cheio, só com o jogo aberto e lá dentro, sair pausa (`RegrasDaVidaGuardada`, `DescansarNaTaverna`, `DescansoNaTaverna`).
- O peso do click cai ao longo do jogo: alto no começo (~70% do dano), médio no meio, baixo no fim da campanha e irrelevante no end game, onde decidem build, auto-batalha, AFK e guilda/PvP.
- O jogador nunca é punido por parar de clicar, só deixa de ganhar o bônus.
- Limite de clicks por segundo (hoje 15/s) contra autoclicker; no online, o servidor valida.

### Números gigantes
- Dano, vida, ouro e poder crescem de forma exponencial e sem teto.
- Exibição sempre pelo `FormatadorDeNumeros`: completo até 999.999, depois K, M, B, T, depois aa, ab... zz, aaa..., com opção de notação científica.
- Custo de upgrade em progressão geométrica; dano com marcos multiplicativos (×2 a cada 10 níveis, ×4 a cada 25, ×10 a cada 100).
- Fontes de poder **se multiplicam entre si**, não somam.
- `double` por enquanto; quando passar de ~1e300, migrar para BigDouble (BreakInfinity.cs).
- A interface mostra também o ganho relativo (+38%, ×4), não só o valor absoluto.

### Mundo e encontros
- O mapa muda conforme a campanha avança. Monstros são visíveis andando no mapa; não há encontro aleatório.
- **Só o jogador começa a batalha**: os monstros vagam pela área deles e não perseguem nem atacam no mapa (não há emboscada). Atacar o monstro pelas costas = **ataque preventivo** (ultimate cheia e golpe inicial); de frente = batalha normal (`RegrasDoEncontro.AoAtacar`, pela direção em que o monstro olha, `InimigoDoMapa.Olhar`).
- A batalha acontece numa arena separada; ao fim, o jogador volta ao mesmo ponto do mapa.
- Câmera isométrica de inclinação fixa com zona morta (dead zone), que gira em passos de 45° com Q e E (ombros do controle; botões na tela em aparelho com toque) (`CameraIsometrica.Girar`), e aproxima com a roda do mouse ou o direcional do controle (sem botões de zoom na tela), com zoom livre de colado no herói até a ilha inteira (`RegrasDaCamera`); giro e zoom ficam salvos no progresso (caso de uso `CameraDoJogador`, `Progresso.GiroDaCamera` e `DistanciaDaCamera`), valendo depois da batalha, na cidade e ao abrir o jogo; os sprites acompanham o giro e cada um continua olhando para o mesmo lado do mundo (`AnimacaoDoSprite.Girar`). Na arena, enquadramento travado. As Expedições abrem com X.
- **Mini mapa** no canto superior direito, no mapa e na cidade (`MiniMapa`, regras em `RegrasDoMiniMapa`): o chão visto de cima, norte para cima e centrado no jogador, com a coordenada (X, Z em metros) e um ponto para cada `MarcadorNoMapa` (jogador, monstros, chefe, coleta, NPCs, outros jogadores, coliseu). Redondo, com anel em pixel art, o N no topo e a coordenada numa placa ao lado. Maximiza com o botão ou Tab e aproxima com a roda do mouse sobre ele, e maximizado mostra a coordenada do ponto sob o mouse.

### Progressão
- **Conta e personagens**: na tela inicial a pessoa entra ou cria a conta (usuário e senha, obrigatórios; sem online configurado, só o editor e build de teste seguem offline) e escolhe ou cria até **6 personagens** (`TelaInicial`, `RegrasDaConta`, casos de uso `ListarPersonagens`, `CriarPersonagem`, `ExcluirPersonagem`, `EscolherPersonagem`, `ConsultarPersonagem`). Cada personagem tem **uma classe, escolhida ao criar e que não muda**, nome único na conta e visual escolhido (penteado, cores de pele, cabelo e roupa de listas prontas, túnica ou calça; a arma vem da classe). **Cristais, followers do gacha e o pity são da conta**; todo o resto (estágio, ouro, itens, sistemas) é do personagem. A conta inteira (`DadosDaConta`) é o save: arquivo `conta.json` (`ArmazemDaContaEmArquivo`, que transforma o `progresso.json` antigo no 1º personagem) e a nuvem; o jogo vê só o progresso do personagem ativo (`ContaEmUso`, que é o `IRepositorioDeProgresso` e o `IRepositorioDaConta`). O servidor confere o personagem ativo, comparando com o mesmo personagem na versão anterior da conta.
- Classes: Guerreiro (passiva Fúria, cresce com o combo), **Mago** (Arcano: +15% de chance crítica; Chuva de Meteoros), **Arqueira** (Olho de Águia: ponto fraco ×1,5; Chuva de Flechas), **Ladino** (Golpe Duplo: 20% de chance de o click acertar duas vezes; Dança das Lâminas) e **Lanceiro** (passiva Perfuração: o golpe que fecha cada bloco de 10 do combo causa ×3; ultimate Estocada Celeste), em `BalanceamentoDePersonagens`. A passiva entra no golpe por `RegrasDePersonagem.MultiplicadorDaClasse`, `GolpeDuplo` e `ChanceCritica`.
- **Um follower de suporte** por vez, que segue o jogador e luta junto. Pode ser pessoa, animal ou criatura mística/lendária. **Não existem pets.**
- Gacha só de followers, só com cristais ganhos jogando (conquistas, chefes, Ascensão, AFK), com pity e taxas públicas (`RegrasDoGacha`, `ParametrosDoGacha` e os 40 followers em `BalanceamentoDePersonagens`). Duplicata vira estrela (até 5, +20% cada); no máximo, devolve cristais. Cada follower tem um efeito (`EfeitoDoFollower`) que só vale enquanto ele é o ativo.
- Fontes de poder fora do combate: forja, bestiário, taverna própria, expedições, coleta no mapa, alquimia, relíquias, afinidade do follower, conquistas e Ascensão (prestígio). Um sistema novo é liberado por capítulo, na ordem do roteiro.
- Ascensão libera no estágio 50 e reinicia estágio, upgrades e ouro em troca de Almas = (estágio − 45)² ÷ 5, cada uma +10% em todo o dano, para sempre (`RegrasDaAscensao`, números em `ParametrosDaCampanha`); mantém equipamentos, materiais, relíquias, followers, bestiário, taverna e conquistas.
- **Itens**: 8 slots (Arma, Elmo, Peitoral, Luvas, Botas, Cinto, Anel, Colar) e 5 raridades (Comum a Lendário). Caem de monstros (com chance) e sempre de chefes (raridade mínima), e a forja também fabrica item do slot escolhido. O refino (+N) fica no próprio item; item novo começa em +0. Item guardado pode ser vendido (ouro) ou desmontado (material). Inventário com limite de casas; cheio, o drop é vendido na hora. Só item equipado dá bônus. Regras em `RegrasDosItens`, números em `BalanceamentoDaForja` (tipos de item e `ParametrosDosItens`).
- **Relíquias**: 12 relíquias únicas (`BalanceamentoDasReliquias`), montadas com fragmentos de chefe e melhoradas até o nível 10 (`RegrasDasReliquias`); as do mesmo alvo de dano se multiplicam, e as de ouro, AFK, crítico, drop e ponto fraco somam com o follower. Ficam na Ascensão.
- **Taverna própria**: 4 prédios (`BalanceamentoDaTaverna`) melhorados com ouro (`RegrasDaTaverna`); o Balcão gera ouro por segundo que acompanha o ouro do estágio e fica guardado até 12 h (inclusive offline), e os outros dão +dano, +AFK e +ouro. Melhorar entrega antes o que estava guardado. Fica na Ascensão.
- **Expedições**: 3 vagas e missões com horas (`DefinicaoDeMissao`, no `BalanceamentoDaTaverna`); só followers que o jogador tem, fora o ativo e os que já estão fora (`RegrasDasExpedicoes`). Voltam com cristais, material da região e itens, multiplicados pela raridade e pelas estrelas.
- **Coleta no mapa**: pontos de coleta (`DefinicaoDeRecurso`, no `BalanceamentoDaCampanha`) golpeados pelo ataque do mapa quando não há monstro perto (`PontoDeColeta`, mini-clicker); esgotado, dá o material (`RegrasDaColeta`, caso de uso `ColetarRecurso`) e rebrota. São os ingredientes da alquimia.
- **Mineração nos veios** (estilo MIR4): pontos de coleta com `FormaDoRecurso.Veio`. O primeiro golpe começa a mineração e o herói pica sozinho enquanto fica perto (a picareta entra no lugar da arma, desenhada na mão como ela: `TipoDeArma.Picareta`, `PersonagemEmSprite.Minerar`; barra em `DesenhosDaMineracao`). Cada ciclo rende 1 fração e 10 frações dão 1 unidade (`RegrasDaMineracao`, caso de uso `MinerarVeio`, `Progresso.Fracoes`). Clicar adianta o ciclo e parar não pune. O veio tem reserva e rebrota. Só minera com o jogo aberto. O veio de ferro dá minério de ferro, que melhora a picareta na forja (`MelhorarPicareta`, `Progresso.NivelDaPicareta`, 15% mais rápida por nível) e cobre o material que falta no refino. O veio de cristal, raro (um por mapa), dá cristais do gacha por unidade.
- **Alquimia**: poções (`DefinicaoDePocao`, no `BalanceamentoDaCampanha`) feitas com ingredientes da coleta, material de monstros e ouro proporcional ao estágio; bebidas na hora, valem por minutos (a do AFK, até a próxima coleta) (`RegrasDaAlquimia`). O `CalcularAtributos` só aplica poções quando recebe o `IRelogio` (o VContainer injeta; nos testes é opcional).
- **Conquistas**: metas de todo o jogo com degraus (`BalanceamentoDasConquistas`); cada degrau atingido é coletado na janela e dá cristais (moeda do gacha) e +1% em todo o dano, somando (`RegrasDasConquistas`). Os contadores ficam no `Progresso` e não zeram na Ascensão.
- **História e liberação**: mundo de ilhas de terra num mar (barcos e naves aéreas), Coroa Celeste partida, Rei Caído. Capítulo 1 "O Porto de Partida" (estágios 1–30, chefe final Almirante Espectral ×3); Capítulo 2 "As Ilhas do Céu" (31–60, na nave aérea Andorinha com o Engenheiro Tobias, regiões Ilhas do Céu e Arquipélago das Tempestades com 15 estágios cada (`DefinicaoDeRegiao.Estagios`), monstros novos Harpia e Nuvem Viva (formas `Ave` e `Elemental`), chefe final Serpente das Tempestades ×3). O inventário já vem aberto desde o estágio 1. Cada sistema libera num estágio (`LiberacaoDeSistema`, caso de uso `ConsultarLiberacao`), apresentado por uma cena (`ProximaCena`, `MarcarCenaVista`, `CaixaDeDialogo`); dados em `BalanceamentoDaHistoria`. Janela nova declara o `Sistema` dela na `JanelaDoJogo`.
- Recompensa AFK com limite de 12 h acumuladas: o herói luta sozinho no estágio atual (só auto-ataque e follower) e rende 25% dessas lutas em ouro, material da região e itens (`RegrasDoAfk`, números em `ParametrosDaCampanha`). O tempo fora conta da última presença (`Progresso.UltimaPresencaUtc`, marcada pela `JanelaDaRecompensaAfk` a cada 30 s e ao pausar ou fechar); a hora entra pela porta `IRelogio`. Sem energia/stamina: o limite é só tempo e recurso.

### Online
- Backend: **Unity Gaming Services** (faixa gratuita), no lugar do Nakama planejado antes. Etapa 1 pronta no código: conta (convidado, com usuário e senha opcionais), save na nuvem e ranking; como configurar e publicar em `docs/online.md`. O servidor é o módulo C# do Cloud Code em `Assets/_Project/Server~` (a Unity ignora a pasta), que compila os mesmos arquivos do `Core`. O jogo usa sempre o save local; `SincronizarProgresso` + `RegrasDaNuvem` comparam com a nuvem e, se os dois lados mudaram, o jogador escolhe. Sem projeto vinculado ou nos testes, entra o `OnlineDesligado`.
- **Guilda**: até 20 membros, entrada por código, líder expulsa e troca o código. Um chefe por semana (vira na segunda, UTC) com fases; cada membro tem 3 lutas por dia de 60 s na arena (`LutaDaGuilda`). Só contam cliques, combo, pontos fracos e ultimates (dano relativo, sem Poder), com teto no servidor (`RegrasDaGuilda`, números em `BalanceamentoDaGuilda`). Cada fase derrubada dá cristais e fragmentos a quem lutou na semana; o servidor guarda o total entregue e o `Progresso` soma só a diferença. No servidor (`ServicoDaGuilda`), cada membro grava a própria parte do dano.
- **Arena (PvP assíncrono)**: 3 adversários perto na classificação, 5 lutas por dia; o servidor simula uma luta de verdade com os saves dos dois (`SimuladorDeDuelo`, determinístico pela semente): os dois no Auto, com ataque, as 3 habilidades da classe com recarga e recurso, ultimate, follower e passivas, por até 90 s; tempo esgotado, o defensor vence. O registro dos lances volta ao cliente, que reproduz a luta na janela da arena (`ReproducaoDoDuelo`, sprites de `RetratosDoDuelo`), com acelerar e pular. O Poder só aparece e ajuda a achar adversários (`RegrasDaArena`, `ServicoDaArena`). Só quem ataca ganha pontos e perder não tira nada. Temporada de um mês; a recompensa é pela liga em que terminou. Números em `BalanceamentoDaGuilda.arena`.
- **Cidade**: cena própria (`ModeloDaCidade`, montada pelo `ConstrutorDeCenas`), liberada desde o estágio 1, com salas de até 20 pessoas (Multiplayer Sessions + Netcode, Distributed Authority) na assembly `ALotOfDamage.Rede` (`Scripts/Network`). `JogadorNaCidade` só carrega dados; a `CidadeOnline` desenha os outros. O que vem da rede passa por `RegrasDaCidade`. Não apague o `Online/JogadorNaCidade.prefab`: o id dele na rede mudaria.
- **Conversa**: texto por Vivox na cidade e na guilda (`ConversaDoJogador`, `RegrasDoChat`), com limite, filtro, bloqueio neste aparelho e denúncia (guardada no Cloud Save, item `denuncias-<mês>`). Texto e nome de outra pessoa nunca usam rich text. Antes de abrir ao público: regras de uso, moderação e política de privacidade.
- Ao mudar balanceamento, exporte o catálogo do servidor (menu **A Lot of Damage**) e publique o módulo. Tecla do jogo se lê por `KitDeInterface.Teclado`, que fica nulo enquanto se digita.
- **NPCs e missões diárias na cidade**: 4 NPCs na praça (`AparenciasDosHerois.Npcs`, `NpcDaCidade`); perto deles, F abre a `JanelaDasMissoes` (tecla M). Cada um pede algo por dia (vencer monstros, colher, fabricar, derrotar chefes), contado desde a meia-noite UTC (`RegrasDasMissoesDiarias`, casos de uso `ListarMissoesDiarias` e `ColetarMissaoDiaria`; dados em `BalanceamentoDaHistoria.missoesDiarias`), e paga ouro e cristais uma vez por dia.
- **PvP ao vivo (duelo na cidade)**: perto de outro jogador, V desafia; quando os dois se desafiam, os dois são levados ao **coliseu** (na própria cena da cidade, ao norte da praça, `ModeloDaCidade.Coliseu`, `RegrasDaCidade.LugarNoColiseu`), cada um de um lado e parado, e voltam para onde estavam no fim; contagem de 3 s e 30 s de cliques (combo conta, 15 cliques/s no máximo) (`RegrasDoDuelo`, `DueloNaCidade`). Cada um escreve os próprios dados em `JogadorNaCidade` e calcula o resultado com os do outro; placar acima do possível conta zero. Vitórias ficam em `Progresso.DuelosVencidos` (`RegistrarDuelo`). Sem recompensa por enquanto, para não premiar trapaça sem servidor validando.
- **Taverna da praça**: a porta fica no prédio ao norte da praça (`PortaDaTaverna`, `IPortaoDaCidade.EntrarNaTaverna`/`SairDaTaverna`); o salão é a cena `Taverna` (`ModeloDaTaverna`, montada pelo `ConstrutorDeCenas`), com sala online própria (a `CidadeOnline` com `taverna`, `RegrasDaTavernaDaCidade`), NPCs animados com falas (`NpcDaTaverna`, `AparenciasDosHerois.NpcsDaTaverna`, `FalasDaTaverna`) e 4 mesas de xadrez. Não confundir com a "Taverna própria" (prédios, `RegrasDaTaverna`).
- **Balões de fala**: toda mensagem do chat vira um balão em pixel art sobre quem falou (`BalaoDeFala`, `DesenhosDoBalao`, `RegrasDoBalaoDeFala`), na cidade e na taverna.
- **Xadrez**: regras completas em `PartidaDeXadrez` (roque, en passant, promoção, mate, afogamento, 50 lances, repetição, material insuficiente, notação algébrica) e `RelogioDeXadrez` (10 min); a mesa (`MesaDeXadrez`, `RegrasDaMesaDeXadrez`) e a aposta (`RegrasDaApostaDoXadrez`) rodam no servidor (`ServicoDoXadrez`, função `Xadrez`), que confere cada lance e paga. O cliente fala por `XadrezDoJogador` (porta `IServicoDoXadrez`), e `JogadorNaCidade.AvisarMesa` só avisa pela rede da sala que a mesa mudou. Modal em `JanelaDoXadrez`, peças e tabuleiro em `DesenhosDoXadrez`; mesas do salão em `MesasDaTaverna`. Prints: menu **A Lot of Damage → Capturar a taverna** (`CapturaDaTaverna`).
- **Essência de follower**: moeda da conta (`Progresso.Essencia`, `DadosDaConta.Essencia`), de repetidos no máximo e de expedições (`ParametrosDoGacha.EssenciaPorEstrelaExtra`, `EssenciaPorHoraDeExpedicao`); o saldo das apostas fica no servidor e o `Progresso` aplica só a diferença (`AcertarXadrez`, `SaldoDoXadrez`).
- Próximas etapas: co-op ao vivo.
- O servidor é a fonte da verdade: dano, gacha, AFK, ranking e recompensas são calculados ou validados nele. O cliente envia ações (ex.: "cliquei no alvo X"), não resultados.
- Por isso a lógica de regras fica em C# puro desde já: o mesmo código pode rodar no cliente e no servidor.

## Projeto Unity

### Stack
- Unity 6000.6.10f1 + URP + C#
- Input System, VContainer (injeção de dependência), uGUI (interface montada por código pelo `KitDeInterface` e controles de toque).
- Unity Test Framework (NUnit), EditMode e PlayMode

### Comandos

Unity pela linha de comando (feche o editor antes, ele não deixa duas instâncias no mesmo projeto):

```powershell
$unity = "C:\Program Files\Unity\Hub\Editor\6000.6.10f1\Editor\Unity.exe"
$proj  = "C:\Users\vitor\Downloads\Profile\ALotOfDamage"

# testes EditMode (use -testFilter para rodar só uma parte)
& $unity -batchmode -projectPath $proj -runTests -testPlatform EditMode -testResults "$env:TEMP\editmode.xml" -logFile -

# testes PlayMode
& $unity -batchmode -projectPath $proj -runTests -testPlatform PlayMode -testResults "$env:TEMP\playmode.xml" -logFile -

# recria as cenas de protótipo, o asset de balanceamento (se faltar) e a planilha docs/balanceamento.csv
& $unity -batchmode -quit -projectPath $proj -executeMethod ALotOfDamage.Ferramentas.ExportadorDeBalanceamento.CriarTudo -logFile -
```

**CI (a fazer):** criar um GitHub Actions com o GameCI (`game-ci/unity-test-runner`) que rode EditMode e PlayMode em todo PR e bloqueie o merge se falhar, com a licença da Unity nos secrets do repositório. Assim ninguém precisa rodar a suíte na máquina a cada mudança. Até lá, os testes continuam sendo rodados localmente com os comandos acima.

O `docs/roteiro.pdf` é gerado do `docs/roteiro.md` pelo `docs/md_para_pdf.py` (ReportLab: `pip install reportlab`). Ao mudar o roteiro, gere de novo e commite junto:

```powershell
python docs/md_para_pdf.py docs/roteiro.md docs/roteiro.pdf
```

A planilha `docs/balanceamento.csv` é gerada pelas mesmas fórmulas do jogo (`RegrasDeUpgrade`). Ao mudar fórmula ou valor de balanceamento, gere de novo e commite junto.

Com o editor aberto, use **Window → General → Test Runner**.

**Abertura e tela inicial**: o jogo abre na cena `Intro` (a ilha, a Coroa Celeste se partindo, os monstros, o Rei Caído e o herói, com texto; `IntroDoJogo`, `RegrasDaIntro`), só na primeira vez neste aparelho (`AberturaDoJogo`, `IPreferenciasDoAparelho`) ou quando pedida na tela inicial, e segue para a cena `Inicio` (`TelaInicial`). Ordem do build: Intro, Inicio, Mapa, Batalha, Cidade, Taverna.

Para testar regiões, o mapa tem a janela **Mapas (teste)** (F1, só no editor e em build de desenvolvimento: `JanelaDosMapas`, caso de uso `ViajarParaRegiao`), que leva a campanha ao primeiro estágio da região escolhida e recarrega o mapa.

### Estrutura

```
Assets/_Project/
  Scripts/
    Core/            domínio puro, sem UnityEngine (assembly ALotOfDamage.Core)
      Ports/         interfaces que o domínio precisa (repositório, catálogo, sorteio)
      UseCases/      casos de uso: uma classe por ação do jogador
    Infrastructure/  adaptadores da Unity e composição VContainer (assembly ALotOfDamage.Infraestrutura)
    Combat/          combate clicker (MonoBehaviours)
    World/           mapa: movimento, câmera, monstros, ataque no mapa
    UI/              controles de toque e interface
    Network/         cidade online (assembly ALotOfDamage.Rede)
    Visual/          sprites em pixel art animados (assembly ALotOfDamage.Visual)
    Editor/          ferramentas do editor (ConstrutorDeCenas), assembly ALotOfDamage.Ferramentas
  Tests/
    EditMode/        domínio e casos de uso, com fakes das portas
    PlayMode/        fluxos que precisam de cena (composição, mapa ↔ batalha)
  Scenes/            Intro (cena inicial), Inicio, Mapa, Batalha e Cidade
  Data/              ScriptableObjects de balanceamento
  Art/               Sprites, Environment, VFX
  Audio/
```

Pastas novas seguem esse padrão; não crie código fora de `Assets/_Project`.

### Arquitetura hexagonal

O cliente segue a arquitetura hexagonal (portas e adaptadores). O domínio fica no centro e não conhece a Unity; a Unity, os assets e (no futuro) o servidor são adaptadores em volta dele. É isso que permite rodar as mesmas regras no servidor.

| Camada | Onde | O que tem |
|---|---|---|
| Domínio | `Core/` | Regras puras (`RegrasDeUpgrade`, `RegrasDaForja`, `RegrasDosItens`, `RegrasDoBestiario`, `RegrasDoClick`, `RegrasDoEncontro`, `RegrasDePoder`, `RegrasDePersonagem`, `RegrasDaCampanha`, `RegrasDeFeedback`, `RegrasDoSprite`, `DesenhosDePersonagem`, `RegrasDoCenario`, `FormatadorDeNumeros`...), definições (`DefinicaoDeUpgrade`...) e a entidade `Progresso` |
| Portas | `Core/Ports/` | `IRepositorioDeProgresso`, `ICatalogo`, `ISorteio`, `IRelogio` |
| Casos de uso | `Core/UseCases/` | `ComprarUpgrade`, `RefinarItem`, `FabricarItem`, `EquiparItem`, `DesequiparItem`, `VenderItem`, `DesmontarItem`, `RegistrarVitoria` (com drop de item), `CalcularAtributos`, `CalcularPoder`, `CalcularInimigo`, `ConsultarCampanha`, `ListarPendencias`: carregam o progresso, aplicam a regra e salvam |
| Adaptadores de saída | `Infrastructure/` | `RepositorioDeProgressoEmArquivo` (save em JSON), `RepositorioDeProgressoEmMemoria`, `CatalogoDeBalanceamento` (lê os ScriptableObjects), `SorteioDaUnity`, `FluxoDeEncontro` (troca de cena) |
| Adaptadores de entrada | `Combat/`, `World/`, `UI/` | `MonoBehaviour`s: leem input, chamam casos de uso, desenham |
| Composição | `Infrastructure/EscopoDoJogo`, `EscopoDaCena` | VContainer monta tudo |

Regras:
- O sentido das dependências é sempre para dentro. `Core` não referencia nenhuma assembly e tem `noEngineReferences: true`: o compilador recusa `UnityEngine` ali.
- `Rede` → `Core`, `UI`, `Visual` e `World`. `Infraestrutura` → `Core`. `Visual` (sprites animados) → só `Core`. `Combat` e `World` → `Core`, `Infraestrutura`, `UI` e `Visual`. `UI` → só `Core`. `Core` nunca conhece quem está fora.
- Toda dependência externa (salvar, assets, aleatoriedade, tempo, rede) entra no domínio por uma porta, para o teste trocar por um fake.
- Uma ação nova do jogador vira um caso de uso em `Core/UseCases`, testado em EditMode com fakes das portas. O `MonoBehaviour` só chama o caso de uso; nada de regra de negócio nele.
- Estado do jogo mora na entidade `Progresso`, acessada pelo `IRepositorioDeProgresso`. Nada de classe estática com estado global nem de singletons (`.Instance`) para serviços.
- Injeção com **VContainer**:
  - `EscopoDoJogo` é a raiz. Ele é criado antes da primeira cena, fica vivo entre as cenas e registra portas, adaptadores e casos de uso como singletons.
  - Cada cena tem um `EscopoDaCena` (o `ConstrutorDeCenas` coloca), que injeta os `MonoBehaviour`s do jogo da cena.
  - `MonoBehaviour` recebe dependências por um método `[Inject] public void Construir(...)` e só as usa a partir do `Start`, nunca no `Awake`.
  - Serviço novo é registrado no `EscopoDoJogo`.
- Valores de balanceamento ficam em assets de `Data/Resources` com o nome da classe (`BalanceamentoDeUpgrades`, `BalanceamentoDaForja`, `BalanceamentoDoBestiario`, `BalanceamentoDePersonagens`, `BalanceamentoDaCampanha`, `BalanceamentoDasConquistas`, `BalanceamentoDasReliquias`, `BalanceamentoDaTaverna`, `BalanceamentoDaGuilda`), herdando de `Balanceamento<T>`. O jogo os lê só pelo `ICatalogo`.
- O online entra por portas próprias (`IContaOnline`, `INuvemDeProgresso`, `IRanking`), com adaptadores em `Infrastructure/Online`; as regras que o servidor confere estão no `Core`.
- Nível de upgrade começa em 1; item da forja começa em +0.
- Save: o `EscopoDoJogo` usa `RepositorioDeProgressoEmArquivo` (`progresso.json` em `Application.persistentDataPath`; no editor, `progresso-editor.json`). Rodando com `-runTests`, usa o repositório em memória para os testes não mexerem no save. Campo novo no `Progresso` entra também em `DadosDoProgresso`, com valor seguro no `Importar` para saves antigos.
- Campo novo numa definição de balanceamento (`DefinicaoDeMonstro`...) não pega o valor do `Padrao()` em assets que já existem: ajuste o asset ou apague-o para o `ConstrutorDeCenas` recriar.

### Interface
- **Estilo dos elementos novos (obrigatório)**: todo elemento de interface novo sem peça no atlas (barra, moldura, orbe, botão, ícone, selo) é **desenhado em pixel art no `Core`**, como os personagens: uma composição em `DesenhoEmPixels` com `Tons`, contorno escuro (`Contornar`), luz vindo de cima à esquerda (lado claro, lado em sombra), volume em faixas de tom com pontilhado nas divisas e detalhes de objeto de RPG (garras, coroa, rebites, frisos gravados, joias, couro, madeira, pergaminho). Na Unity, `SpriteDeDesenho.Criar` aplica a paleta, filtro Point e 3 unidades de canvas por pixel (`SpriteDeDesenho.Escala`), o mesmo grão para tudo. Exemplos a seguir: `DesenhosDaInterface` (barra de batalha com orbes) e `DesenhosDeIcones` (ícones de menu e de habilidade, 24×24, com a paleta de `IconesDoHud`).
- **O que não fazer**: formas geométricas lisas (círculo, retângulo arredondado, gradiente) com borda dourada e chamar de moldura; pixelar uma forma lisa sem redesenhar; ícone feito por distância/SDF. Antes de desenhar, olhe as referências (Legend Online, Wartune Ultra) e pense no objeto (do que é feito, onde bate a luz, que ornamento tem), sem copiar a arte deles. Gere uma prévia em PNG e olhe antes de entregar.
- **Toda mudança de design é mostrada no chat**: ao mudar qualquer parte visual (interface, ícone, sprite, cenário), mande a imagem (prévia em PNG ou print do jogo) para quem pediu, direto na conversa, sem esperar pedido. Assim ninguém precisa abrir o projeto para ver o resultado.
- **Paleta do jogo (obrigatória, vale para TODO elemento de UI)**: toda cor da interface (texto, painel, moldura, botão, barra, ícone, selo, brilho, fundo, peça do atlas) e de toda arte nova sai das 26 cores da paleta **TY - Celestial Sapien 26** (de Toby_Yasha), em `PaletaDoJogo` (`Core`):

  | Tom | Hex | Tom | Hex | Tom | Hex |
  |---|---|---|---|---|---|
  | Pergaminho | `#e6dac5` | Couro | `#5a4439` | PinhoEscuro | `#2c403c` |
  | Areia | `#e4c183` | Ardosia | `#4f4d60` | Pedra | `#919284` |
  | Mostarda | `#b1993a` | Ameixa | `#443236` | PedraEscura | `#666861` |
  | Cobre | `#ca7c3b` | Carvao | `#302b25` | Chumbo | `#444d4e` |
  | Madeira | `#80592e` | Musgo | `#96c359` | Grafite | `#353535` |
  | Ferrugem | `#9c4429` | Oliva | `#606a40` | Breu | `#202020` |
  | Vinho | `#682c32` | Pinho | `#416553` | Ceu | `#7899bf` |
  | Lavanda | `#9f81c5` | Malva | `#7a6260` | Mar | `#407685` |
  | Noite | `#2f4063` | Sombra | `#32293c` | | |

  Antes de usar uma cor, ela tem que estar nessa tabela. Cor fora dela só com motivo (tinta branca que não muda o sprite, transparência, escurecer/clarear por tom de botão). Arte gerada por IA ou recebida de fora entra com o prompt pedindo essa paleta e é trazida para a cor mais próxima (`PaletaDoJogo.MaisProxima`). Cada uso tem nome no `TemaVisual` (ouro = Areia/Mostarda/Madeira, fundos = Noite/Sombra/Breu, texto = Pergaminho, apagado = Pedra, positivo = Musgo, negativo = Ferrugem, destaque = Ceu, magia = Lavanda; raridades: Comum Pedra, Incomum Musgo, Raro Ceu, Épico Lavanda, Lendário Cobre).
- **Direção da interface**: RPG de fantasia em azul-marinho e dourado, em pixel art: painéis azul-noite com moldura de ouro e joias azuis, abas em placa (ativa dourada), estandarte no título da seção, faixa dourada com setas no item escolhido, moedas em pílulas com ícone, botão principal dourado e os outros azuis, brilho colorido por raridade, slot vazio com a peça apagada, círculo de runas sob o herói e paisagem escurecida atrás do menu. Elemento novo segue esse visual e essa paleta.
- **Cores da interface pelo uso**: janela nenhuma cria `new Color` nem escreve hex. Use as cores nomeadas do `TemaVisual` (Ouro, OuroEscuro, Texto, TextoApagado, Positivo, Negativo, Destaque, Magia, fundos, linhas, cores de combate e `Raridade(r)`), todas tiradas da paleta; transparência com `ComAlfa`. No rich text, `TemaVisual.HexPositivo`/`HexOuro`/`HexApagado` ou `TemaVisual.Colorir`. Cor nova entra no `TemaVisual` com nome de uso.
- **Estilos de texto**: todo texto usa um `EstiloDeTexto` (tamanho, cor, peso, sombra e contorno): Titulo (34), Subtitulo (28), Corpo (22), Legenda (18) e Numero (24), mais os especiais com nome (Dano, DanoDoDuelo, Destaque, TituloDeTela, TituloDaAbertura, Selo, RotuloDoMapa). Variação só por `Com(cor, negrito)`; nada de tamanho de fonte em número solto.
- **Microinterações**: todo elemento clicável responde ao jogador. Botões do `KitDeInterface.Botao` e do `BotaoDeIcone` ganham `MicrointeracaoDoBotao` (cresce sob o cursor ou seleção do controle, afunda ao apertar, pulinho e clique curto ao soltar; regras em `RegrasDaMicrointeracao`). Clicável novo feito à mão chama `MicrointeracaoDoBotao.Em(botao)`. A animação usa tempo sem escala e se desliga parada (nada de Update à toa).
- Toda a interface do jogo é uGUI montada por código com o `KitDeInterface` (painel escuro com moldura dourada, texto com sombra, botão, barra), na direção de arte do Legend Online. Nada de `OnGUI`.
- **Peças do menu (atlas de interface)**: molduras, abas, estandarte, faixa de seleção, casas de item, botões, teclas, ícones do menu e dos slots, brilhos de raridade, círculo de runas, brasão e fundo vêm de um atlas em pixel art azul e dourado (gerado por IA), recortado em PNGs em `Art/UI/Resources/Interface` com o nome de cada peça (lista e prompt em `docs/arte-da-interface.md`). O `TemaVisual.Arte(nome, fatia)` carrega a peça (9-slice pela fatia); sem a peça, entra o desenho do `Core` (`DesenhosDasJanelas.MolduraDeJanela`, `MolduraDaCasa`). Botão principal (a ação mais importante da tela) é o dourado, os outros o azul (`KitDeInterface.Botao(..., principal)`). Conteúdo dentro de moldura fica a pelo menos 4 px da borda.
- **Fontes**: Cinzel nos títulos (`EstiloDeTexto.DeTitulo`: Titulo, Subtitulo, Aba, Destaque e títulos de tela) e EB Garamond no texto, licença OFL, em `Art/UI/Resources/Fontes`, lidas pelo `KitDeInterface`. Cinzel nunca leva negrito falso (cola as letras). Texto com área quebra a linha dentro dela; rótulo de botão e de aba encolhe para caber.
- HUD limpo: só o essencial fica à vista, em placas translúcidas (`KitDeInterface.Placa`) e botões redondos (`BotaoDeIcone`, ícones em `IconesDoHud`); a moldura pintada fica para as janelas. Coisa nova entra como ícone do `MenuDoMapa` (3 principais à vista, o resto atrás de Menu), com selo de pendência, e não como painel fixo. Tecla de atalho aparece só no título da janela, e os controles de toque só em aparelho com toque.
- Janelas de sistema (Upgrades, Forja, Taverna, Expedições, Alquimia, Ascensão, Conquistas, Relíquias, Bestiário) herdam de `JanelaDeCartoes`: lista rolável de cartões à esquerda (ícone na moldura de bronze, título, valor, barra até o marco, próximo passo e botões) e o detalhe do escolhido à direita (ícone no losango de ouro, efeito atual, próximo, custo e o botão grande); a janela só preenche os textos. O Inventário é a tela de equipamento (slots, cartão do item, herói no pedestal e resumo de atributos). As peças são desenhos de `DesenhosDasJanelas`.
- Janelas do mapa herdam de `JanelaDoJogo` (ícone no `MenuDoMapa`, tecla de atalho, uma aberta por vez, Esc fecha); a `Faixa` de destaque é uma por canvas; números de dano usam o pool de `NumerosFlutuantes`.
- Texto só é reescrito quando o valor muda, e nada é criado ou destruído por frame (pense no celular).
- Feedback de golpe (hit stop, tremor, partículas, som) segue a intensidade de `RegrasDeFeedback`; os sons são gerados por código até chegar o áudio de verdade. Áudio de verdade já entrou nos monstros: uivo e rosnado de entrada (`SonsDosMonstros`, arquivos em `Audio/Resources/Monstros`), que começam junto com a transição de batalha (`SomDeEntradaDoMonstro`). A trilha da arena é `Audio/Resources/Musicas/batalha_tambores.mp3` (`TrilhaDaBatalha`), que começa junto com a transição e fica mais baixa durante o uivo.

### Arte
- O mapa é uma ilha de terra no mar (área plana, morros, praia de areia descendo até a água e o plano do mar no `NivelDoMar`, com a cor `CorDoMar` da região), montada pelo `CenarioDaRegiao` a partir do `VisualDaRegiao` de cada região (no `BalanceamentoDaCampanha`): cores, luz, névoa, quantidade de cada objeto e partículas. Onde cada objeto nasce e o relevo da borda vêm de `RegrasDoCenario` (determinístico pela semente da região). Os objetos sobre ela são sprites (ver abaixo).
- **Direção de arte: tudo em pixel art** (decisão de novembro de 2026), a 12 pixels por metro (`SpriteAnimado.PixelsPorMetro`), sem filtro (Point). Os desenhos são feitos por regra no `Core`, em tons (`Tons`: contorno, base, sombra, luz, pele, cabelo, arma, olho, brilho...), numa grade `DesenhoEmPixels` com contorno escuro por fora; a cor de cada tom entra na Unity (`Paletas`) e tudo de uma entidade vai para um atlas próprio (`MontadorDeAtlas`). São provisórios até chegar arte feita à mão, que entra trocando os desenhos. Do Legend Online ficam a proporção heroica, as armaduras com detalhes dourados e as auras; nunca copiar personagens ou arte dele.
- **Cenário**: árvores, pinheiros, arbustos, grama, pedras, cristais e ruínas são sprites (`DesenhosDoCenario`) num atlas com as cores da região e numa malha só (`SpritesDoCenario`), de frente e inclinados com a câmera (`CameraIsometrica.Orientacao`). O **vento** balança as plantas em degraus de um pixel (`RegrasDoSprite.Vento`, `DesenhosDoCenario.Balanco`): a malha única dos sprites é reescrita a cada passo do vento ou giro da câmera (`SpritesDoCenario.Posicionar`), sem alocar. Pontos de coleta também são sprites (`DesenhosDoCenario.Recurso`). Chão, areia e água têm textura em pixel art.
- **Heróis, monstros e followers** são sprites animados em **4 direções** (frente, costas e lado; o outro lado é espelhado) e 4 poses: parado (2 quadros), andar (4), golpe (3) e dano (1) (`RegrasDoSprite`, estado em `AnimacaoDoSprite`). Desenhos: `DesenhosDePersonagem` (aparências em `AparenciasDosHerois`: Cavaleiro, Arqueira, Ladino, Mago e Lanceiro, com o Id salvo em `Progresso.HeroiId`), `DesenhosDeMonstro` (gosma, quadrúpede, golem pela `Forma`) e `DesenhosDeFollower` (um por `FamiliaDoFollower`, com as cores da definição e a joia na cor da raridade; `Voa` diz quem fica no alto). Na Unity: `SpriteAnimado` (quad de frente para a câmera, troca só o UV), `PersonagemEmSprite` (é a `PersonagemVisual` de mapa, batalha e cidade), `MonstroEmSprite` e `FollowerEmSprite`. O herói da cena (`HeroisDaCena`) tem o visual do personagem ativo da conta (`HeroiDoJogador`, `PersonagemEmSprite.UsarAparencia`); na cidade, o visual dos outros vem pela rede em texto (`RegrasDaConta.ParaTexto`).
- **Sprites de batalha**: na arena, heróis, monstros e followers usam os desenhos de `DesenhosDeBatalha`, no dobro da resolução (cerca de 24 pixels por metro) e só de lado; mapa e cidade seguem com os desenhos comuns. Arte pronta em pixel art (gerada por IA) em `Art/Sprites/Resources/Batalha` substitui o desenho na arena: é uma imagem só, olhando para a direita, animada por `AnimacaoDoSprite.Movimento` (hoje o Mago, `heroi_Mago`, sem a cor da arma). Arte em folha de quadros (`FolhaDeAnimacao`, `FolhasDeAnimacao`, `SpriteAnimado.MontarFolha`) anima parado, andar, golpe, dano, morte e uivo de entrada: hoje os quadrúpedes, `monstro_Quadrupede_folha`, sem a cor do monstro.
- **Arma do herói**: some sem item no slot Arma e, com item, ganha a cor da raridade (`RegrasDosItens.CorDaRaridade`), mais clara com o refino (`ConsultarVisualDoHeroi`, aplicado pela `BrilhoDasArmas` com `PersonagemEmSprite.MostrarArma`).
- **Ataques visíveis**: no mapa o monstro ataca ao alcançar o herói; na batalha o herói golpeia a cada click e na ultimate, o follower a cada ataque dele, e o inimigo ataca de tempos em tempos, tirando vida do herói (na luta da guilda, só animação).
- Sprites projetam sombra mas não recebem (a sombra de contato oval, `SombraDeContato`, marca o chão). Câmera do mapa baixa e quase sem perspectiva (inclinação 32°, campo de visão 24°).
- **Cenário 3D**: ilha e cidade são malhas low-poly geradas por código, com o pós-processamento HD-2D (depth of field, bloom, vinheta) e preset baixo para celular. Os prédios e o chão da cidade têm textura em pixel art por parte (`TexturasEmPixels`: tijolo, telha, lajota, tábua, água, grama; `ModeloDaCidade.Texturas`, aplicadas pelo `CenarioDaCidade`) e as árvores da cidade são sprites. A **arena da batalha** é uma ilha pequena da região atual (`CenarioDaRegiao` com `densidadeDeObjetos`), com o mesmo cenário do mapa.
- Arquivos-fonte pesados (`.psd`, `.blend`) preferencialmente fora do repositório; dentro dele, só o que a Unity usa.
