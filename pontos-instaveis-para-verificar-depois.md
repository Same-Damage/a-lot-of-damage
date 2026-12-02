# Pontos instáveis para verificar depois

## Catálogo do servidor desatualizado
- **Onde:** `CatalogoDoServidorTestes.Catalogo_do_servidor_esta_atualizado` (EditMode), visto em 01/12/2026 na branch `feat/blocos-no-mapa`.
- **O que se viu:** o catálogo exportado tem `CrescimentoDoCusto` 1.12 e o balanceamento atual 1.07.
- **Suspeita:** um PR anterior mudou o balanceamento sem exportar o catálogo.
- **Próximo passo:** menu **A Lot of Damage > Exportar catálogo do servidor**, conferir a mudança e publicar o módulo.

## Ícones do HUD no TemaVisual
- **Onde:** `TemaVisualTestes.Disco_do_hud_e_redondo_com_aro_dourado` e `Todo_icone_do_hud_tem_desenho` (EditMode).
- **O que se viu:** o disco sai quase transparente (alfa 0,05 onde se espera mais de 0,25) e um ícone dá "texture data is either not readable" em `GetPixels32`, com textura sem nome.
- **Suspeita:** um ícone novo sem desenho ou sprite criado sem leitura habilitada.
- **Próximo passo:** rodar só `TemaVisualTestes` e ver qual ícone do `IconesDoHud` vem vazio.

## Terreno dos blocos: canto do mundo
- **Onde:** `TerrenoDosBlocosTestes.O_lago_do_meio_e_agua_e_o_canto_do_mundo_e_mar` (EditMode), do PR do mundo em blocos.
- **O que se viu:** o bloco A1 no ponto (0, 0) vem como `Montanha`, não como `Agua`.
- **Suspeita:** o `terreno_campos.bytes` foi regerado depois do teste, ou o teste usa um ponto que não é mar.
- **Próximo passo:** conferir o A1 na pintura do mundo e corrigir o dado ou o teste.

## Cena Mapa commitada sem o pintor dos retratos
- **Onde:** `Assets/_Project/Scenes/Mapa.unity` na `main`, vista ao capturar a interface (PR de estilos e paleta).
- **O que se viu:** o objeto das janelas não tem o componente `RetratosDoDuelo`, que o `ConstrutorDeCenas` já coloca; sem ele a reprodução da arena e os retratos dos followers ficam sem imagem.
- **Suspeita:** a cena foi salva antes do PR da arena simulada e não foi regerada.
- **Próximo passo:** recriar as cenas pelo `ConstrutorDeCenas` e commitar a `Mapa.unity`.

## Teste dos ícones do HUD lê textura sem leitura liberada
- **Onde:** `TemaVisualTestes.Todo_icone_do_hud_tem_desenho` (EditMode), visto ao rodar a suíte no PR de estilos e paleta.
- **O que se viu:** `Texture2D.GetPixels32: texture data is either not readable`. O `SpriteDeDesenho.Criar` já fechava a textura para leitura (`Apply(false, true)`) antes deste PR.
- **Suspeita:** o teste nunca conseguiu ler a textura dos ícones desenhados; falha desde que os ícones passaram a sair do `SpriteDeDesenho`.
- **Próximo passo:** medir o desenho do `Core` (`DesenhosDeIcones.Do`) no teste em vez da textura, ou deixar a textura legível só no editor.

## Teste do terreno dos blocos esperando água no lago do meio (2026-12-01)
- **Onde:** `TerrenoDosBlocosTestes.O_lago_do_meio_e_agua_e_o_canto_do_mundo_e_mar` (EditMode), suíte completa na branch da taverna e do xadrez.
- **O que se viu:** esperava `Agua`, veio `Montanha`.
- **Suspeita:** regra do terreno dos blocos mudou sem o teste acompanhar; o PR da taverna não mexe no mundo em blocos.
- **Próximo passo:** rodar o teste na `main` limpa e ver qual lado está certo.
