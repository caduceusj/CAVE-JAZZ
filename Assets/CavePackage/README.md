# CAVE Calibration — pacote Unity (v1.0.0)

Projeção para CAVE de 5 superfícies (4 paredes + piso) com frustum off-axis, piso cortado no chão,
saída num atlas único para o media server (Spout), grade de calibração e looks de pós-processamento
ajustados para projeção. Nasceu no projeto CAVE-JAZZ; o histórico da investigação está em
`Docs/CAVE-JAZZ_diagnostico.md` daquele repositório.

| Arquivo | Para quê |
| --- | --- |
| `Prefabs/CAVE Rig.prefab` | Rig pronto: `CaveRig` + 5 câmeras (frontal, traseira, esquerda, direita, piso) + grade de calibração |
| `Prefabs/CAVE Global Volume.prefab` | Volume global com os presets e o seletor por teclado |
| `RenderTextures/CAVE_Output.renderTexture` | Atlas de saída 3270 × 4500 (sRGB) — é o que o Spout envia |
| `Scripts/CaveRig.cs` | Projeção off-axis, recorte do piso e composição pixel a pixel do atlas |
| `Scripts/CaveSurface.cs` | Geometria da sala, orientação de cada superfície no atlas, matriz de projeção |
| `Scripts/CaveCalibrationGrid.cs` | Grade de calibração sobre as superfícies e "além" das paredes |
| `Scripts/CaveVolumePresetSwitcher.cs` | Troca o perfil do Global Volume pelo teclado para comparar looks na sala |
| `Scripts/CaveDayNightLighting.cs` | Dia/noite "estilo Hollywood" (noite azulada, mas clara) |
| `VolumePresets/` | 6 perfis de pós-processamento para CAVE de projeção + 1 perfil "cru" |
| `Editor/CavePackageExporter.cs` | Menu **CAVE ▸ Exportar pacote…** para gerar uma nova versão deste pacote |

## Requisitos

* Unity 6 (6000.x) com **URP 17**, color space **Linear** (padrão do URP).
* **Input System** para os atalhos do seletor de looks (com o Input antigo também funciona).
* Para mandar a imagem ao media server: [KlakSpout](https://github.com/keijiro/KlakSpout)
  (Windows) ou qualquer sender que envie uma `RenderTexture`. O pacote não depende dele.

## Instalar num projeto

1. **Assets ▸ Import Package ▸ Custom Package…** e escolha `CaveCalibration_v1.0.0.unitypackage`.
   Importe tudo: fica em `Assets/CavePackage/`.
2. Arraste **`CAVE Rig`** para a cena. O transform dele é o **centro do piso da sala física** dentro
   do mundo virtual: Y na altura do chão do cenário, eixo azul (+Z) apontando para a parede frontal.
3. Arraste **`CAVE Global Volume`** para a cena. Se a cena já tem um Global Volume, apague-o ou
   desative-o (ou adicione o `CaveVolumePresetSwitcher` nele e arraste os presets para a lista).
4. **Spout:** instale o KlakSpout, crie um objeto com `Spout Sender`, *Capture Method* = **Texture**,
   *Source Texture* = **`CAVE_Output`**.
5. **Áudio:** ligue o `AudioListener` da `CamFrontal` (fica nos olhos do público, de frente para a
   parede frontal) e desligue o da Main Camera.
6. Preencha as **medidas da sala** (próxima seção) e dê **Play**.

Fora do Play Mode as 5 câmeras ficam **desligadas** de propósito: o `CaveRig` liga, posiciona e dá
o alvo de renderização a cada uma enquanto roda, e devolve tudo como estava quando para. Para ver o
resultado sem dar Play, marque `previewInEditMode`.

## Configurar a sala (`CaveRig`)

1. **Meça a sala real**, em metros: `roomWidth` (esquerda ↔ direita), `roomDepth` (traseira ↔
   frontal) e `roomHeight` (do piso até a borda de cima da imagem nas paredes). Os valores do
   prefab (4,50 × 8,40 × 3,00) são estimativas para a Sala Imersiva a partir do mapa UV. Se só der
   para medir a altura: menu de contexto do componente ▸ *Medidas/Estimar largura e profundidade
   pela altura + mapa UV*.
2. **`eyePosition`**: olhos do público em metros, relativo ao centro do piso. Padrão `(0; 1,6; 0)`
   para adultos em pé; ≈1,2 m para público sentado ou crianças. É o ajuste que mais afeta as quinas.
3. **`worldUnitsPerMeter`**: 1 = escala real (1 unidade = 1 m).
4. **Layout do atlas**: o padrão segue o mapa UV da Sala Imersiva (3270 × 4500): traseira 1406×933,
   piso 1406×2626, frontal 1406×941, esquerda 934×2626, direita 930×2626, em cruz. Cada superfície
   tem `atlasPosition`/`atlasSize` editáveis; o menu de contexto tem os layouts prontos. Se mudar o
   tamanho total, mude também a `CAVE_Output`.
5. **Piso**: `floor.nearMode = ClipAtSurface` corta tudo que estiver entre o público e o chão
   (`clipOffset` = 5 cm acima do piso). As paredes usam `Standard`.
6. **`trackedEye`** (opcional): um transform rastreado na cabeça de um visitante substitui o
   `eyePosition`, e para essa pessoa as quinas ficam perfeitas.

O rig controla **posição, rotação, projeção, near/far, render target e se a câmera está ligada**.
Culling mask, pós-processamento, HDR, antialiasing e renderer continuam configuráveis em cada câmera.

**Deixe o volume da sala vazio no mundo virtual.** O que estiver dentro da sala física (entre o
público e as paredes) não tem como aparecer certo numa CAVE sem óculos 3D: aparece "pintado" na
parede e o piso corta. A caixa branca do gizmo mostra esse volume.

## Calibrar na sala (`CaveCalibrationGrid`)

1. Ligue o componente `CaveCalibrationGrid` no `CAVE Rig`.
2. **Grade de superfície** (`surfaceGrid`): linhas de 50 cm desenhadas *sobre* as paredes e o piso,
   independentes de onde a pessoa está. As bordas brancas têm que cair nas quinas reais e as linhas
   têm que continuar retas de uma superfície para outra. Se não caírem, confira as medidas da sala
   e o mapeamento das regiões no media server — não o `eyePosition`.
3. **Grade de profundidade** (`depthGrid`): uma caixa 2 m além das paredes. Vista do `eyePosition`,
   as linhas cruzam as quinas retas; agachando ou andando, elas dobram. Serve para escolher a altura
   dos olhos e a área do público.

**Por que algo "dobra" nas quinas:** sem rastreamento, a imagem é correta só para um ponto de vista.
Na simulação (sala 4,5 × 8,4 × 3 m), uma linha que atravessa a quina parece dobrar **~2,9° a cada
10 cm** de diferença entre a altura dos olhos de quem vê e o `eyePosition`; andar 1 m para o lado
gera só ~2°. No conteúdo: faça objetos atravessarem as quinas perto da linha dos olhos ou longe das
paredes, e evite cruzar quinas rente ao chão ou bem no alto, perto do público.

## Looks de pós-processamento (`CaveVolumePresetSwitcher`)

| Tecla (Play Mode) | Ação |
| --- | --- |
| `1` … `6` | escolhe o preset |
| `0` | imagem crua, sem pós-processamento (liga/desliga) |
| `PgDn` / `]` · `PgUp` / `[` | próximo / anterior |
| `+` / `−` | ajuste fino de exposição em passos de 0,25 EV (não altera os assets) |
| `Backspace` | zera o ajuste de exposição |
| `H` | mostra/oculta o rótulo (aparece só no monitor do operador, nunca nas paredes) |

| # | Preset | Tonemap | Exposição | Contraste | Saturação | Destaque |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | ACES Claro | ACES | +1,0 EV | +8 | +18 | sombras levantadas, bloom suave |
| 2 | Neutro Claro | Neutral | +0,6 | +15 | +15 | cores mais fiéis |
| 3 | Vívido p/ projeção | Neutral | +0,75 | +28 | +32 | meios-tons mais claros |
| 4 | Noite Hollywood | ACES | +0,75 | +10 | +8 | azulado, sombras azuis e luzes quentes |
| 5 | **Cor cheia (toon)** — padrão | ACES | +0,4 | +35 | +30 | escolhido pela equipe na sala; forte e saturado |
| 6 | Quente | Neutral | +0,75 | +12 | +15 | compensa projetor azulado |

Para fixar um look, fora do Play Mode: arraste o preset para o perfil do Volume **ou** mude o
`index` do seletor — os dois ficam sincronizados. Escolhas feitas durante o Play Mode voltam ao
sair; editar os valores de um preset no Inspector altera o arquivo na hora (mesmo em Play).

O que é específico de CAVE nesses presets:

* **Nada de efeito de lente** (vinheta, profundidade de campo, motion blur, aberração cromática,
  distorção, grão, lens flare): são calculados por câmera e quebram a continuidade entre paredes.
  A vinheta é zerada explicitamente em todos.
* **Bloom fraco e com limiar alto**: cada parede é uma câmera, então o halo é cortado na quina.
* **Mais exposição e sombras levantadas**: a luz que rebate entre as superfícies cobre os pretos
  com um véu; o contraste real da sala fica em torno de 13–19:1.
* **Presets autocontidos**: se o URP Asset do projeto tiver um *Volume Profile* padrão, o que um
  preset não sobrescreve vem dele. Por isso todos sobrescrevem tonemapping, ajustes de cor, bloom e
  vinheta.

## Dia e noite (`CaveDayNightLighting`)

A noite de cinema não é escura: é **azulada**, com uma luz principal forte ("lua") e preenchimento
suficiente para ver rostos. O componente interpola um preset de dia e um de noite (luz direcional
sol/lua, ambiente em gradiente, neblina e o peso de dois Volumes globais). Regras práticas:
cinza médio entre ~100 e 140/255 tanto de dia quanto de noite; noite = cor mais fria, **não**
menos exposição; nunca ambiente preto; evite grandes áreas pretas (a sala as deixa cinza).

## Recomendações de projeto

* Câmeras da CAVE com **HDR**, **pós-processamento** e **SMAA** (já vêm assim no prefab).
* Desligue efeitos de tela calculados por câmera no renderer (por exemplo **SSAO**): criam costura
  de brilho nas quinas.
* Luzes **Realtime**, ou *Baked* só com lightmaps realmente gerados (luz Baked sem lightmap não
  ilumina nada em runtime).
* Texturas de rostos e de superfícies grandes com *Max Size* de 4096 quando a fonte for 4K.

## Atualizar o pacote

No projeto de origem, menu **CAVE ▸ Exportar pacote CAVE Calibration (.unitypackage)**: gera
`Exports/CaveCalibration_v<versão>.unitypackage` (a versão fica em `CavePackageExporter.Version`).
Reimportar num projeto atualiza os mesmos arquivos (os GUIDs são os mesmos). Se vocês ajustaram um
preset ou a `CAVE_Output` naquele projeto, desmarque esses arquivos na janela de importação para não
sobrescrevê-los.

## Notas técnicas

* Cada câmera renderiza numa textura do **tamanho exato** da sua região do atlas (mesmo formato da
  `CAVE_Output`) e o rig copia com `Graphics.CopyTexture` no fim do frame, sem filtro: sem
  reamostragem e sem pós-processamento duplicado.
* A orientação de cada superfície no atlas vem da rotação da câmera: frontal (cima = teto),
  traseira (cima = piso), esquerda/direita (cima = frontal), piso (cima = frontal).
* Matemática validada numericamente (interseção física raio/parede com erro < 1e-9 px e
  continuidade nas quinas); scripts compilados contra as DLLs do Unity e já abertos no Unity 6.3.
