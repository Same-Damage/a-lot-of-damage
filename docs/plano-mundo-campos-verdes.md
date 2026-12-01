# Plano: mundo dos Campos Verdes, 10×10

O design (blocos, perigos, obras) está em `mundo-campos-verdes.md`. Aqui está só a ordem de execução.

## Objetivo

Um mundo numa grade de 10×10, com 70 blocos andáveis dentro do jogo. Cada bloco é uma cena própria, bonita, que segue o mapa grande. 20 deles evoluem do nível 0 (selvagem) ao 4 (cidadela).

## Quantidade de arte

| O que | Imagens |
|---|---|
| Mapa grande (referência, já gerado) | 1 |
| Nível 0 dos 70 blocos | 70 |
| Níveis 1 a 4 dos 20 blocos com obra | 80 |
| **Total a gerar** | **151** |

## Os 20 blocos que evoluem

| Obra | Blocos |
|---|---|
| Vila e porto | E9 |
| Fazenda | D9, C9, G9, D4, C5 |
| Serraria | D8, F8, C4, B3 |
| Mina | I5, G4, G3, H3 |
| Estufa de alquimia | C7, B6 |
| Palafitas | H8, I9 |
| Cais | E10, B9 |

## Padrão de cada bloco

- Imagem quadrada de 2048×2048, vista de cima (cerca de 24 pixels por metro num bloco de 85 m).
- Rios e estradas saem sempre no meio do lado, para encaixar no vizinho.
- Os níveis de um bloco partem da imagem anterior: mesmo terreno, mesmo enquadramento.
- Nome do arquivo: `G3_0.png` a `G3_4.png`.
- Chão pintado na imagem; o que é alto (árvore, casa, muralha) fica em peças em pé; água e paredes têm colisor.

## Etapas

Cada etapa termina com algo para você ver e só segue com o seu "ok".

| # | Etapa | Entrega | Você aprova |
|---|---|---|---|
| 0 | Arrumar a casa | PlayMode investigado, cena de teste e peças que não servirem removidas, commit do que ficar | O commit |
| 1 | Bloco piloto (G3, mina) | 5 imagens, bloco jogável, botão para trocar de nível | O visual |
| 2 | Mundo andável | Grade 10×10, travessia e mapa-múndi (H), blocos ainda sem arte final | A navegação |
| 3 | Faixa verde (linhas 8–10) | 18 blocos com arte | O encaixe entre vizinhos |
| 4 | Faixa amarela (5–7) | 24 blocos com arte | Idem |
| 5 | Faixas vermelha e negra (1–4) | 28 blocos | Idem |
| 6 | Evoluções | 80 imagens, em lotes por tipo de obra | Cada tipo |
| 7 | Servidor | Doações, níveis, trabalhadores e estradas (plano próprio) | Antes de começar |

## Riscos

- **Encaixe:** a IA não garante bordas iguais. O piloto e a etapa 3 mostram se precisa de retoque.
- **Como a pintura fica de perto:** só o piloto responde. Se não ficar bom, o padrão muda antes das demais imagens.
- **Peso:** 151 imagens podem passar de 500 MB no Git LFS e pesar no celular. O jogo carrega só o bloco atual; compressão e cota precisam ser conferidas na etapa 1.
- **Limite do Gemini:** a geração pode ter limite diário e levar vários dias.

## Decisões assumidas (mude se quiser)

- Dificuldade fixa por bloco, conforme a faixa de perigo.
- Estágio, Ascensão e história ficam como estão até a etapa 2, quando precisam ser decididos.
- Até a etapa 7, tudo é local e os blocos ficam no nível 0 (com botão de teste para ver os outros).
