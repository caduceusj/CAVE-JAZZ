# Histórico do pacote CAVE Calibration

## 1.0.0 — 2026-11-30

Primeira versão como pacote reutilizável, extraída do projeto CAVE-JAZZ.

* `CaveRig`: frustum off-axis por superfície a partir das medidas da sala, olho compartilhado
  (`eyePosition` ou `trackedEye`), piso cortado no chão (`ClipAtSurface`), composição pixel a pixel
  do atlas 3270 × 4500 e gizmos de calibração. Agora também liga as câmeras enquanto roda e devolve
  o estado original ao parar.
* `CaveCalibrationGrid`: grade sobre as superfícies e caixa de profundidade.
* `CaveVolumePresetSwitcher`: troca de looks por teclado, imagem crua, ajuste fino de exposição; o
  perfil atribuído no Volume é respeitado.
* `CaveDayNightLighting`: presets de dia e de noite "estilo Hollywood".
* 6 presets de Global Volume para projeção + perfil cru (o 5 · Cor cheia já com o ajuste feito na
  sala: ACES, contraste 35, saturação 30).
* Prefabs `CAVE Rig` (sem componentes do HDRP nem referências ao compositor antigo) e
  `CAVE Global Volume`; render texture `CAVE_Output`.
* Menu **CAVE ▸ Exportar pacote…** para gerar novas versões.
