# Mundo dos Campos Verdes (proposta em revisão)

Nada daqui está decidido no `roteiro.md` ainda. Depois de aprovado, o conteúdo entra nele e nas regras do `CLAUDE.md`.

## Ideia

Uma ilha grande, dividida em **10×10 blocos**, só de Campos Verdes. Ela começa selvagem, com um acampamento na praia sul, e os jogadores de um mesmo servidor a constroem juntos. Cada servidor tem até **60 jogadores** (número ajustável) e fica com um mapa diferente.

O **mapa é do servidor**. **Estágio, itens, ouro e followers continuam sendo do personagem.**

## A grade de 100 blocos

Colunas de A a J (oeste → leste), linhas de 1 a 10 (norte → sul).

| | A | B | C | D | E | F | G | H | I | J | Perigo |
|---|---|---|---|---|---|---|---|---|---|---|---|
| **1** | Ma | Ma | Ma | Ma | Cv | Cv | Cv | Ma | Ma | Ma | Negro |
| **2** | Ma | Co | Fl | Fl | Cv | Cv | Cv | Fl | Ru | Ma | Negro |
| **3** | Ma | Fl | Fl | **Fo** | Fl | Mi | Mi | Mi | Ca | Ma | Vermelho |
| **4** | Ma | Fl | Fl | Ca | Ca | Mi | Mi | Mi | Mi | Co | Vermelho |
| **5** | Ma | Fl | Ca | Ca | La | La | Mi | Ru | Mi | Ma | Amarelo |
| **6** | Ma | Br | Br | Ca | La | La | Fl | Ru | **Fo** | Ma | Amarelo |
| **7** | Ma | Br | Br | Ca | Ca | Ca | Ca | Ca | Ru | Ma | Amarelo |
| **8** | Ma | Br | Br | Fl | Fl | Fl | Fl | Pa | Pa | Ma | Verde |
| **9** | Ma | Co | Ca | Ca | Ac | Ac | Ca | Pa | Pa | Ma | Verde |
| **10** | Ma | Ma | Ma | Ma | Co | Co | Ma | Ma | Ma | Ma | Verde |

A distribuição segue o mapa cru (`mapa-cru-coordenadas.jpg`). São 70 blocos com cenário; os 30 de mar (`Ma`) são rotas de barco, sem cenário próprio.

| Código | Tipo | Obra que recebe | O que dá |
|---|---|---|---|
| Ma | Mar | — | Rota de barco |
| Ac | Acampamento inicial | Vila e porto | Missões, forja, descanso |
| Ca | Campo | Fazenda | Alimento e ervas |
| Fl | Floresta | Serraria | Madeira; tocas de lobos |
| Mi | Colina | Mina | Minério e cristal para o refino |
| Br | Brejo | Estufa de alquimia | Material de gosma |
| Pa | Pântano | Palafitas | Ingredientes raros |
| Co | Costa | Cais | Pesca e rota por barco |
| La | Lago | Santuário | Chefe com hora marcada |
| Ru | Ruína | Escavação | Fragmentos de relíquia |
| Fo | Fortaleza | Posto avançado | Abre a próxima faixa de perigo |
| Cv | Covil (3 blocos, um só chefe) | — | Chefe final da região |

## Faixas de perigo

| Faixa | Linhas | Blocos | Para quem | Como abre |
|---|---|---|---|---|
| Verde | 8–10 | 18 | Novatos | Aberta desde o início |
| Amarela | 5–7 | 24 | Pede um pouco de grind | Obras na faixa verde |
| Vermelha | 3–4 | 17 | Vários jogadores | Queda da fortaleza I6 |
| Negra | 1–2 | 11 | Veteranos | Queda da fortaleza D3 |

O covil abre quando a faixa negra é limpa. Fortalezas e covil têm vida compartilhada pelo servidor.

## Evolução de um bloco

| Nível | Estado | Libera |
|---|---|---|
| 0 | Selvagem | Coleta básica |
| 1 | Acampamento | Descanso e missões |
| 2 | Posto | Produção da obra |
| 3 | Vila | Receitas raras, mais trabalhadores |
| 4 | Cidadela | Bônus para o servidor inteiro |

Para subir de nível o servidor precisa **limpar** (vencer monstros do bloco), **doar** (material e ouro) e **construir**.

Nem todo bloco evolui: só os que recebem obra. Os demais ficam como terreno de luta, coleta ou passagem (quais são quais ainda será marcado na grade).

## Folhas de arte para recorte

Padrão: imagem quadrada, grade de 4×4 células iguais, magenta `#FF00FF` como separador ou fundo (vira transparente), sem texto. Células lidas da esquerda para a direita, de cima para baixo.

| Folha | Linha 1 | Linha 2 | Linha 3 | Linha 4 |
|---|---|---|---|---|
| `terrenos` | grama clara, grama escura, grama florida, mato alto | terra, areia, rocha, minério | água rasa, água funda, pântano, lodo | floresta, trigo, terra arada, calçamento |
| `natureza` | carvalho, pinheiro, árvore morta, toco | arbusto, mato, flores, tronco caído | pedra, veio de ferro, cristal, coluna em ruína | ponte quebrada, ponte de madeira, ponte de pedra, placa |
| `construcoes` (colunas = níveis 1 a 4) | mina | serraria | fazenda | povoado |

As imagens geradas não são pixel art exata: antes de usar, o recorte precisa reduzir para 12 pixels por metro, limitar as cores e remover o magenta. Os terrenos precisam ser conferidos quanto à emenda.

As 48 peças recortadas estão em `Assets/_Project/Art/Sprites/CamposVerdes` e ainda não são usadas pelo jogo. A repetir com emenda: `mato_alto`, `terra` e `agua_rasa` mostram o quadriculado.

## Trabalhadores e rotas

- O jogador contrata trabalhadores e os designa a uma obra; eles produzem com o jogador offline.
- Estradas e pontes ligam blocos vizinhos. A produção de um bloco só rende inteira se houver rota até o acampamento.
- Rotas dão viagem rápida. Postos de guarda as protegem.

## Eventos

- **Invasão:** monstros atacam um bloco evoluído; sem defesa, ele perde um nível.
- **Praga nos campos:** ondas de monstros em blocos de fazenda.
- **Alfa errante:** chefe que muda de bloco.
- **Chefe do lago:** com hora marcada.

## Dados de cada bloco

| Campo | Onde fica |
|---|---|
| Posição, tipo, perigo, relevo, pontos de saída das estradas | No jogo, igual para todos |
| Nível, obra em andamento, doações, trabalhadores, rotas prontas | No servidor |

O visual não é uma imagem por bloco: cada tipo tem peças por nível, montadas sobre o relevo. As imagens geradas por IA são só referência.

## Proteções

- O servidor valida e limita por dia o que cada jogador contribui.
- As metas acompanham o número de jogadores ativos.
- Servidor parado por semanas pode ser fundido com outro.

## Etapas de entrega

1. Os 100 blocos andáveis, locais, com tipo e perigo.
2. Servidores, doações e níveis de bloco, começando pelas minas.
3. Estradas e trabalhadores.
4. Invasões, fortalezas e covil.

## Em aberto

1. **Estágios:** proposta de 500 (5 por bloco do caminho principal). Com blocos escolhidos livremente, é preciso definir se cada bloco tem nível fixo em vez de estágio.
2. **Campanha atual:** o que acontece com as outras regiões e os dois capítulos da história.
3. **Ascensão:** reinicia só o personagem, ou também o acesso às faixas?
4. **Temporada:** o mapa reinicia depois de alguns meses?
5. **Offline:** o que funciona sem conexão.
6. **Custo:** conferir se a faixa gratuita do Unity Gaming Services suporta a escrita compartilhada.
7. **Valores:** custos das obras, produção, limites diários.

## Situação do código

A branch `feat/mundo-em-blocos` tem um primeiro protótipo de 5×5 em espiral, local, anterior a este documento. A travessia pela borda se aproveita; a grade, a ordem de liberação e a ligação com os estágios mudam. O teste PlayMode travou nessa branch e ainda precisa ser investigado.
