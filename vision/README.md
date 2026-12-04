# Visión – cámaras estéreo (PC)

```
cd vision
python -m venv .venv
.venv\Scripts\activate
pip install -r requirements.txt
python scripts/01_probar_camaras.py        # ver las dos cámaras
python scripts/02_capturar_calibracion.py  # fotos del damero para la stereo calibration
```

Índices de cámara, resolución y tamaño del damero: `config/camaras.yaml`.

| Ruta | Qué va |
|---|---|
| `src/citribot_vision/` | código reutilizable (cámaras, calibración, detección, triangulación) |
| `scripts/` | scripts numerados por etapa |
| `data/calibracion/` | resultados de la calibración (matrices) |
| `data/calibracion_imagenes/`, `data/capturas/` | fotos (Git las ignora, solo se guarda la carpeta) |

## Montaje de las cámaras

Las dos **Logitech C270** van en un mástil fijo a la base (CAD de la cremallera: `cad/solidworks/01_Base_J0/CB-150C_Modulo_Camaras_Atras.SLDASM`, con el mástil detrás del tablero; el de la variante B: `cad/solidworks/10_Variante_B_Telescopico/01_Base_J0/CB-150_Modulo_Camaras.SLDASM`; detalle en
[cad/solidworks/README.md §6.11](../cad/solidworks/README.md#611-cámaras-estéreo-cb-150--v71)). **Por ahora (v7.27)** las cámaras van en un soporte provisorio sin mástil, en el centro del frente del tablero (`cad/solidworks/01_Base_J0/CB-150P_Modulo_Camaras_Provisorio.SLDASM`): lentes en (166,1; ±35,5; 88,7) mm del marco del árbol (la izquierda en +y), paralelas y mirando hacia el árbol con 15° hacia arriba (eje (0,966; 0; 0,259)). El ángulo se ajusta en el pivote M5, de horizontal (lentes en (182,8; ±35,5; 78,0)) a unos 45° hacia arriba; a 30°, (147,3; ±35,5; 94,6). Valores nominales en `config/camaras.yaml` (`montaje`): son los de la variante B (CB-150); con la cremallera las cámaras están en otro lugar y los valores reales salen de la calibración cámara → robot.

- Soporte **StereoVision_03** (STL en `cad/imprimir/01_Base_J0/`: base CB-156 + 2 tapas CB-157): cada C270 se cuelga con su pinza; **71 mm entre lentes**, paralelas, a ≈ 661 mm sobre el tablero y a 565 mm del centro de la esfera de trabajo. A esa distancia, en 720p la esfera queda ≈ 1° más alta que el campo vertical (se pierden ≈ 9 mm arriba y abajo): usar 640 × 480, que ve más en vertical, o verificarlo con el damero.
- Para calibrar el par estéreo alcanza con el soporte solo (no hace falta el mástil): la calibración estéreo depende únicamente de cómo quedan las cámaras entre sí. Después no hay que moverlas dentro del soporte.
- **Pose de observación del brazo**: J3 retraído y J2 = −45°. En otras poses la herramienta tapa parte de la esfera.
- Sacar las fotos con el robot quieto: las dos webcams no están sincronizadas.
- Fijar exposición y balance de blancos, y usar MJPEG o puertos USB distintos para no saturar el ancho de banda.
- Medir el campo de visión real con el damero (en 720p la C270 puede recortar el sensor; en 640 × 480 suele ver más en vertical).
- Calibración cámara → robot: damero en la brida de E3, en varias poses conocidas del brazo.
- **Pruebas sin el brazo**: la pieza CB-158 (adaptador con bola Ø11,8 para la rótula del trípode) se borró del repo en la v7.15; está en el historial de git. Usa los mismos 4 × M3x12 que el adaptador del mástil, así que después se cambia sin tocar las cámaras ni la calibración estéreo.
