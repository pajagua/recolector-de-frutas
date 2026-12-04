# Piezas para imprimir

Un STL por pieza impresa, con el mismo nombre que su `.SLDPRT` y en la misma carpeta que tiene en `cad/solidworks/` (v7.25: una carpeta por subsistema; lo que depende del tubo va en `Tubo_30x30/` o `Tubo_31.75/`). La herramienta va primero (`00_Herramienta` = `09_Herramienta` del CAD). La variante B (telescópica) está aparte, en `10_Variante_B_Telescopico/`, y lo que ya no se usa, en `_basurero/` (en la raíz del repo).

- Material: PETG, ≥ 4 perímetros, salvo que la nota diga otra cosa. Impresora: Ender 3 V2 (220 × 220 × 250 mm).
- Los STL salen en mm, en las coordenadas de la pieza: orientarlos en el laminador.
- Lista de piezas, estado y cantidades: [bom/BOM.md](../../bom/BOM.md#piezas-impresas).

## 00_Herramienta (CB-600)

| Archivo | Cant. | Notas |
|---|---|---|
| `CB-601_Horquilla_U.stl` | 1 | tiene dos cuerpos (la horquilla y una pestaña chica), igual que el STL original. v7.7: agujeros de las pestañas del servo de muñeca en 9 × 49 (medido), pasantes de 3,4 con tuerca M3 atrapada en la cara interior del brazo: M3 × 12 Allen desde afuera |
| `CB-602_Porta_Servo.stl` | 1 | con la ranura para el cable del MG996R de la torsión (v7.3). El tornillo de abajo del lado del cable agarra solo 5,5 mm |
| `CB-603_Caja_Torsion.stl` | 1 | con la ventana para el cable del servo de torsión (v7.4). v7.7: suplemento de 2 mm con asiento para el horn de plástico (Ø21, resalte de 8,5 × 1) y 4 pilotos de Ø2: el horn se atornilla desde afuera |
| `CB-604_Tapa_Caja.stl` | 1 | |
| `CB-605_Polea_Servo_GT2.stl` | 1 | v7.7: asiento de 4 mm para el horn de plástico (Ø21, resalte de 8,5 × 1) y 4 pilotos de Ø2. El horn se atornilla desde abajo antes de calzarlo en el servo |
| `CB-606_Eje_Hueco_Polea.stl` | 1 | alojamiento doble D para la ventosa, fondo de 3 mm para el racor y ranura para el seguro DIN 471-30 (v7.4: punta 2 mm más larga). Polea abajo, 100 % de relleno, sin soportes |
| `CB-607_Separador.stl` | 1 | |
| `CB-620_Llave_Montaje_Racor.stl` | 1 | herramienta de montaje, no va en el robot. Hexágono de 12.4 para el racor de 12. De pie, el mango arriba |
| `CB-621_Separador_Eje_Hueco.stl` | 1 | entre el cubo del eje y el rodamiento de la tapa; 100 % de relleno |
| `CB-622_Arandela_Seguro_Eje.stl` | 1 | entre el rodamiento del piso y el seguro DIN 471-30; 100 % de relleno |

**Horn (v7.7).** Las piezas siguen el horn de plástico redondo del MG996R, medido: disco de Ø21 × 2,5, alto total 6, resalte de Ø8,5 × 1 en la cara plana, 12 agujeros en Ø14,5. La cara plana (la del resalte) va contra la pieza. Se usan 4 agujeros, uno de cada tres: girar el horn hasta que coincidan con los pilotos. Tornillos del kit del servo (M2–M2,5); si quedan cortos, M2,5 × 8. El horn metálico Ø20 del CAD (CB-614) ya no se usa.

El anillo de retención de la `.scad` (BOM P20) no hace falta: en el CAD el eje lo frenan el separador CB-621 y el seguro con la arandela CB-622.

## 01_Base_J0 (base: tablero, lazy susan, motor de J1, electrónica, cámaras y finales de carrera)

| Archivo | Cant. | Notas |
|---|---|---|
| `CB-112_Pata_Base.stl` | 4 | |
| `CB-121_Placa_Fija_J1_1M2A.stl` | 1 | |
| `CB-132_Soporte_Motor_J1_Tensor.stl` | 1 | **carro del motor de J1** (v7.24): caja cerrada que corre en 4 colisas, con tensor. PETG, 5 perímetros, 40 %. Con la base en la cama: la tapa es un puente de 50 mm (activá el puente del laminador) o con soportes adentro, que se sacan por el agujero de 40 |
| `CB-133_Tope_Tensor_J1.stl` | 1 | **tope del tensor de la correa de J1** (v7.24): parado sobre la base, la ranura de la tuerca M5 arriba. 100 % (o 5 perímetros y 50 %) |
| `CB-143_Caja_Electronica.stl` | – | **caja de electrónica** (v7.24; por ahora se imprime el bastidor CB-145): Mega + RAMPS, Sabertooth 2x25, PCA9685 y UBEC 6 V. 212 × 106 × 65 mm: entra en la Ender 3 V2. Con el piso en la cama, **sin soportes** (no hacen falta). 4 perímetros, 20 %. Con la configuración de OrcaSlicer del grupo tarda ≈ 16 h; con capa de 0,28, paredes a 70/45 mm/s, relleno a 80, relleno sólido a 60 y superficie superior a 40, ≈ 11 h. Ojo: las ranuras del precinto del UBEC quedaron debajo del UBEC (ver el README de `cad/solidworks`, §9) |
| `CB-144_Tapa_Caja_Electronica.stl` | – | **tapa de la caja** (v7.24; va solo con la caja): con la cara de arriba en la cama (la pestaña de centrado queda arriba). 4 perímetros |
| `CB-145_Bastidor_Electronica.stl` | 1 | **es lo que se imprime por ahora, en lugar de la caja CB-143 + tapa CB-144** (v7.26): solo los separadores (mismos lugares y alturas que la caja), la base del UBEC y un marco de barras de 8 × 3 con los mismos 4 agujeros M4 al tablero; sin tapa. Plano sobre la cama y **sin soportes**: con soportes, Orca llena el canal del precinto del UBEC. ≈ 3 h con la configuración del grupo |
| `CB-153_Cabezal_Mastil.stl` | 1 | por ahora no: las cámaras van en el soporte provisorio CB-166 |
| `CB-154_Adaptador_Soporte_Estereo.stl` | 1 | adaptador del soporte estéreo al pivote (del mástil o del soporte provisorio CB-166). v7.27: recortado, sin los topes de las puntas; la placa queda de 37 × 27, el ancho de la placa del medio de CB-156, alrededor de los 4 M3 con tuerca. **Boca abajo** (la cara de arriba de la placa en la cama), sin soportes; 6 perímetros y 40 % (100 % para el mástil) |
| `CB-156_Soporte_Estereo_C270_Base.stl` | 1 | base del soporte StereoVision_03 (remodelada) con los 4 agujeros para el adaptador |
| `CB-157_Soporte_Estereo_C270_Tapa.stl` | 2 | tapa del soporte StereoVision_03 (STL original del usuario) |
| `CB-166_Soporte_Camaras_Provisorio.stl` | 1 | **soporte provisorio de las cámaras** (v7.27), sin mástil y lo más bajo posible: base de 38 × 80 en el centro del frente del tablero (4 tirafondos de 3,5 × 16) con las orejas del pivote M5 del cabezal CB-153 a 20 mm del tablero, para el adaptador CB-154. Las cámaras se inclinan en el pivote de horizontal a unos 45° hacia arriba (lentes a 7,8 cm del tablero horizontales y a 8,9 cm a 15°). Sobre la base, sin soportes. ≈ 1 h 40 min con la configuración del grupo |
| `CB-161_Soporte_Final_Carrera_J1.stl` | 1 | poste del final de carrera de J1 (v7.11); parado sobre la base |
| `CB-162_Soporte_Final_Carrera_J0.stl` | 1 | placa del final de carrera de J0, provisoria (v7.11); plana |
| `CB-165C_Codo_Mastil.stl` | 1 | codo del mástil de las cámaras (40 %, 4 paredes) |

Placa lista para OrcaSlicer con el bastidor, el soporte provisorio, el adaptador CB-154, la base CB-156 y las 2 tapas CB-157: [`Placa_Bastidor_y_Camaras_Provisorias.3mf`](01_Base_J0/Placa_Bastidor_y_Camaras_Provisorias.3mf) (v7.27). Tiene la configuración del grupo con capa de 0,28 y las velocidades más altas (6 h 24 min, 81 g); con las velocidades de siempre son 7 h 42 min. Sin soportes: el adaptador va boca abajo, con 6 perímetros y 40 %.

## 02_Cintura_J1 (CB-200)

| Archivo | Cant. | Notas |
|---|---|---|
| `CB-201_Plato_Giratorio_Polea_J1_1M1B.stl` | 1 | |
| `CB-210_Torre_Cintura_2M1D_mod.stl` | 1 | **no entra en la Ender 3 V2** (318 × 178 × 162 mm, con la leva del final de carrera de J1 en la base desde la v7.11): hay que partirla o imprimirla en una impresora más grande. La leva queda sobre la cama. v7.13: asiento Ø18,3 del buje del 5840 y leva de J1 más corta (de 243,6° a 272,9° respecto del brazo, rampas de 4 × 4); el switch de J1 se monta girado 180° respecto de la v7.11 |
| `CB-232_Soporte_Iman_J2.stl` | 1 | |

## 03_Hombro_E2_J2 (hombro E2)

Lo común a los dos tubos está acá; lo que depende del tubo, en `Tubo_30x30/` o `Tubo_31.75/`, y las piezas de prueba en `Pruebas/`.

| Archivo | Cant. | Notas |
|---|---|---|
| `CB-303_Tapa_E2_Soporte_AS5600.stl` | 1 | los dos tubos y la variante B. v7.15: con la oreja del final de carrera de J2 (2 × M2 × 12 autorroscantes); imprimir con la brida sobre la cama |
| `CB-306_Placa_Soporte_NEMA17_Prismatico.stl` | 1 | los dos tubos y la variante B |
| `CB-307_Soporte_Final_Carrera_J3.stl` | 1 | **solo cremallera** (los dos tubos): soporte del final de carrera de J3 en el fondo del canal de E2; apoyado sobre la cara del brazo del switch |
| `CB-308C_Placa_Union_E2.stl` | 4 | placa de unión de las piezas de E2 (44 × 63,5 × 4 mm): plana sobre la cama, con los avellanados arriba; 100 % |
| `CB-311C_Buje_Eje_5840_E2.stl` | 1 | **buje del eje del motor del hombro** (v7.23), para los dos tubos: entra a presión en el eje D8 del 5840 y E2 se aprieta encima con 1 × M4 × 14 desde el canal, a una tuerca M4 que va adentro del buje. PETG 100 %, **parado con la tapa (la cara del agujero chico) sobre la cama**, sin soportes. Imprimilo primero y probalo en el eje: tiene que entrar a presión (si queda flojo, epoxi; si no entra, pasá una broca de 8 por la parte redonda). Piloto Ø2,5 opcional para un prisionero M3 sobre el plano del eje (roscarlo M3; solo se alcanza con el motor fuera de la torre) |
| `CB-432C_Pinon_m1_18d.stl` | 1 | 100 %, PETG o nailon; o comprar un piñón m1 de 18 dientes de aluminio con agujero de 5 mm |

### 03_Hombro_E2_J2/Tubo_30x30 (E2 para el tubo de 30 × 30 × 2)

| Archivo | Cant. | Notas |
|---|---|---|
| `CB-301C1_E2_Cremallera_Pieza_Trasera.stl` | 1 | **E2 del diseño con cremallera en 3 piezas atornilladas** (v7.18): cola trasera, x −457 … −303 (154 × 64 × 55 mm). Imprimir parada sobre la cara del corte (el canal queda vertical, sin soportes). 4 perímetros, 25 % |
| `CB-301C2_E2_Cremallera_Pieza_Media.stl` | 1 | cola del medio, x −303 … −150 (153 × 64 × 55 mm). Parada sobre una de las caras de corte, igual que la trasera |
| `CB-301C3_E2_Cremallera_Pieza_Cubo.stl` | 1 | cubo del hombro, x −150 … 13 (163 × 93 × 88 mm): lleva el eje J2, el asiento del NEMA y la tapa del AS5600. ≥ 6 perímetros y 50 % (es la que carga). Parada sobre la cara del corte, con soportes en el cubo. **v7.23: unión nueva con el 5840** (asiento doble D del buje CB-311C y un M4 × 14 desde el canal, en lugar del cuello en D con CB-305) |
| `CB-301C_Eslabon_E2_Cremallera.stl` | – | E2 entero (470 mm), solo para una impresora más grande; con la Ender 3 V2 imprimir las 3 piezas de arriba. Uniones (v7.19): una placa CB-308C a cada lado de cada corte (4 placas) con 4 × M3 × 12 avellanados cada una (16 en total), perpendiculares a la cara; la tuerca M3 entra por una ranura que se abre arriba o abajo de E2 y queda frente al agujero. Todo se mete y se aprieta desde afuera, sin pegamento |

### 03_Hombro_E2_J2/Tubo_31.75 (E2 para el tubo de 31,75 × 31,75 × 1,5)

Las mismas piezas que el de 30 × 30, para el perfil de 31,75 × 1,5 (1¼"), v7.23. La cara de arriba del tubo queda a la misma altura: la cremallera y el piñón ya impresos sirven igual.

| Archivo | Cant. | Notas |
|---|---|---|
| `CB-301T1_E2_Tubo31.75_Pieza_Trasera.stl` | 1 | como CB-301C1 (154 × 64 × 55 mm), con el canal de 32,75 × 32,75. Parada sobre la cara del corte, sin soportes. 4 perímetros, 25 % |
| `CB-301T2_E2_Tubo31.75_Pieza_Media.stl` | 1 | como CB-301C2 (153 × 64 × 55 mm). Parada sobre la cara del corte |
| `CB-301T3_E2_Tubo31.75_Pieza_Cubo.stl` | 1 | como CB-301C3 (163 × 93 × 88 mm), con la unión nueva del 5840 (buje CB-311C + M4). ≥ 6 perímetros y 50 %. Parada sobre la cara del corte, con soportes en el cubo |
| `CB-301T_Eslabon_E2_Tubo31.75.stl` | – | E2 entero (470 mm), solo para una impresora más grande |

### 03_Hombro_E2_J2/Pruebas (piezas de prueba, no van en el robot)

Siguen con el cuello en D viejo y llevan el buje `CB-305` (su STL está en `10_Variante_B_Telescopico/03_Hombro_E2_J2/`).

| Archivo | Cant. | Notas |
|---|---|---|
| `CB-301C3P_Prueba_Mecanismo_Cremallera.stl` | 1 | **pieza de prueba** (v7.20): el cubo aligerado para probar el montaje del NEMA, el piñón, la cremallera y el tubo, y moverlo con el 5840 del hombro. Mismas medidas que CB-301C3 en el canal, la ranura de la cremallera, el asiento del NEMA (4 insertos M3), el hueco del piñón y el **cubo de J2** (disco r 29: buje del 5840, cara contra la torre, asiento y tornillos de la tapa del AS5600). Sin los lóbulos de afuera, con ventanas y una ventana para ver engranar el piñón. 47 % del volumen del cubo (299 cm³). No soporta la carga de trabajo. Parada sobre la cara plana del corte (x = −150), soportes en árbol **solo desde la cama** (escalón del asiento del NEMA y disco de J2), 3 perímetros, 15 % gyroid, capa 0,28 |
| `CB-309C_Banco_Prueba_Pinon_Cremallera.stl` | 1 | **banco de prueba del piñón y la cremallera con el NEMA** (v7.21): solo el tramo del cubo con el asiento del NEMA (74 × 44 × 70 mm, 110 cm³, el 17 % del cubo). Lleva la placa CB-306 (4 insertos M3, como en el brazo), el piñón y **una cremallera CB-431C suelta**: el canal del tubo está lleno hasta donde estaría la cara de arriba del tubo, así la cremallera apoya ahí, corre por su ranura de siempre y el piñón engrana a la misma distancia que en el brazo. Sin tubo. Solo, se prueba en la mesa; con el adaptador CB-310C (abajo) se monta en el hombro (v7.22: lleva 4 agujeros de 4,2 abajo para **insertos M3** y un rebaje para la espiga de la tapa CB-303). **Parada sobre la cara plana de atrás** (la más grande; las superficies curvas quedan arriba), sin soportes: solo puentes (≤ 21 mm) arriba de los huecos de adentro. 3 perímetros, 15 % gyroid, capa 0,28 |
| `CB-310C_Adaptador_Hombro_Banco_Prueba.stl` | 1 | **adaptador del hombro para el banco** (v7.22): el banco + el adaptador son el cubo de prueba en 2 impresiones, para probar el hombro con el piñón y la cremallera. Es el cubo de J2 de E2 (disco de 58 mm): buje D del 5840 (CB-305) del lado de la torre y cara, ventana y 3 agujeros de la tapa CB-303 (AS5600 y final de carrera de J2) del lado de afuera; arriba queda el lugar del banco (0,2 mm de juego por lado). Se une al banco con **4 × M3 × 20 desde abajo** a los insertos del piso del banco (la cabeza entra en un agujero de 6,5; llave Allen de 2,5 larga). 58 × 58 × 86 mm, 104 cm³. **Con la cara de la tapa (la plana, con el agujero grande) en la cama**, sin soportes (debajo de la espiga la ventana termina en cono de 45°). 4 perímetros (lleva el par del 5840), 20 % gyroid, capa 0,28 |

## 04_Prismatico_E3_J3 (prismático E3)

| Archivo | Cant. | Notas |
|---|---|---|
| `CB-431C_Cremallera_m1_58d.stl` | 2 | 100 %, de costado (la aleta de los dientes vertical). Los dos tramos van seguidos arriba del tubo |

### 04_Prismatico_E3_J3/Tubo_30x30

| Archivo | Cant. | Notas |
|---|---|---|
| `CB-401P1_Tubo_E3_Impreso_Trasero.stl` + `CB-401P2_Tubo_E3_Impreso_Delantero.stl` | 1 + 1 | **tubo de E3 impreso, provisorio en lugar del de aluminio** (v7.17; volvió del basurero en la v7.28): 30 × 30 por fuera, paredes de 4 mm, 250 + 210 mm unidos con una espiga de 20 mm y 2 × M3 × 30 avellanados + tuerca, sin pegamento. Va con el E2 de 30 × 30. Acostado con la cara de la cremallera abajo (la de los agujeros chicos de Ø2,5), el trasero en diagonal, sin soportes. Capa de 0,32, 4 paredes y 100 %: 5 h 06 min + 4 h 14 min con las placas listas `Placa_Tubo_E3_Impreso_Trasero.3mf` y `Placa_Tubo_E3_Impreso_Delantero.3mf` (con la configuración de siempre, 16 h 26 min). La cremallera se atornilla con 6 × M3 × 12 autorroscantes avellanados (v7.29: los 6 pilotos, medidos en el CAD, coinciden con los agujeros de las dos cremalleras CB-431C). Flecha de ≈ 1,5 mm en la punta con 0,5 kg y J3 extendido (calculada en PETG): no dejarlo extendido con carga mucho tiempo |
| `CB-402_Brida_E3_Herramienta.stl` | 1 | 100 % en el tapón |
| `CB-403_Tapon_Trasero_Pinza_Correa.stl` | 1 | tapón trasero del tubo; aprieta el final de carrera de J3. La pinza de correa que tiene arriba es de la variante A y no se usa (no molesta: va dentro de la ranura vieja de la correa de la cola) |

### 04_Prismatico_E3_J3/Tubo_31.75

| Archivo | Cant. | Notas |
|---|---|---|
| `CB-401TP1_Tubo_E3_Impreso_31.75_Trasero.stl` + `CB-401TP2_Tubo_E3_Impreso_31.75_Delantero.stl` | 1 + 1 | **tubo de E3 impreso para el de 31,75, provisorio en lugar del de aluminio** (v7.29): el de 30 con 31,75 × 31,75 por fuera, en el mismo lugar que el CB-401T (la cara de la cremallera queda igual), paredes de 4 mm y encastres de 28,75 × 22 en las puntas para el tapón de la brida CB-402T y el del tapón CB-403T. 250 + 210 mm unidos con la misma espiga de 20 mm y 2 × M3 × 30 avellanados + tuerca, sin pegamento: la cabeza y la tuerca van 0,875 mm más hundidas que en el de 30, así nada sobresale. Va con el E2 de 31,75. Acostado con la cara de la cremallera abajo (la de los agujeros chicos de Ø2,5), en diagonal, sin soportes. Capa de 0,32, 4 paredes y 100 %: 5 h 13 min + 4 h 32 min (125 + 107 g) con las placas listas `Placa_Tubo_E3_Impreso_31.75_Trasero.3mf` y `Placa_Tubo_E3_Impreso_31.75_Delantero.3mf`. La cremallera se atornilla igual, con 6 × M3 × 12 autorroscantes avellanados (pilotos medidos en el CAD: coinciden con CB-431C). ≈ 20 % más rígido que el de 30: flecha de ≈ 1,2 mm en las mismas condiciones |
| `CB-402T_Brida_E3_Tubo31.75.stl` | 1 | brida de la herramienta: la misma placa que CB-402, con tapón de 28,5 para el tubo. 100 % en el tapón |
| `CB-403T_Tapon_Trasero_Tubo31.75.stl` | 1 | tapón trasero (sin la pinza de la correa); aprieta el final de carrera de J3. 100 % |

### Qué imprimir según el tubo

Ya impresos: la cremallera y el piñón (`CB-431C`, `CB-432C`), la herramienta y la cintura.

| | Tubo 30 × 30 × 2 | Tubo 31,75 × 31,75 × 1,5 |
|---|---|---|
| E2 en 3 piezas | `03_Hombro_E2_J2/Tubo_30x30/CB-301C1`, `C2`, `C3` | `03_Hombro_E2_J2/Tubo_31.75/CB-301T1`, `T2`, `T3` |
| Brida y tapón trasero | `04_Prismatico_E3_J3/Tubo_30x30/CB-402`, `CB-403` | `04_Prismatico_E3_J3/Tubo_31.75/CB-402T`, `CB-403T` |
| Tubo impreso (provisorio, en lugar del de aluminio) | `04_Prismatico_E3_J3/Tubo_30x30/CB-401P1` y `CB-401P2` | `04_Prismatico_E3_J3/Tubo_31.75/CB-401TP1` y `CB-401TP2` |
| Para los dos | `03_Hombro_E2_J2/`: `CB-311C` (buje del 5840), `CB-308C` × 4 (placas de unión), `CB-306` (placa del NEMA), `CB-307` (escuadra de J3) y `CB-303` (tapa del AS5600) | |

### Antes de imprimir: qué revisar (v7.23)

1. **Medí el tubo con calibre antes de imprimir E2.** El canal deja 0,5 mm por lado (31 para el de 30; 32,75 para el de 31,75). Si el tubo mide más de 0,2 mm por encima de lo nominal, hay que agrandar el canal.
2. **Cremallera al tubo: remaches pop de cabeza avellanada Ø3,2, o M3 avellanados con tuerca adentro del tubo.** Arriba del pie de la cremallera quedan 0,5 mm hasta E2 en el tramo delantero: un remache de cabeza redonda (≈ 1 mm) choca.
3. **Insertos M3**: los agujeros son de Ø4,2 (insertos de Ø4,6 por fuera). Si los tuyos son de Ø5, agrandalos a 4,5 con broca.
4. **Unión del hombro**: imprimí primero el buje `CB-311C` y probalo en el eje del 5840 (ver arriba). E2 se fija al buje con 1 × M4 × 14 que entra por la ventana del AS5600: ponelo antes de la tapa CB-303 y antes de meter el tubo.
5. **Restos de versiones anteriores** que quedan porque no molestan: la ranura de 22 × 15,5 de la correa de la variante A arriba del canal de la cola (por ahí corre el pie de la cremallera detrás del piñón), el agujero vertical del eje de la polea loca en la cola (ahora lo usa el M5 × 70 de la escuadra CB-307) y la pinza de la correa del tapón CB-403 (el de 31,75 ya no la tiene). El cuello en D del cubo con CB-305, que no frenaba a E2 hacia afuera, ya se cambió (v7.23).
6. Las piezas de prueba (`03_Hombro_E2_J2/Pruebas`) siguen con el cuello en D viejo: sirven para probar, no para el robot.

## 10_Variante_B_Telescopico (variante B, telescópica: alternativa, no se está armando)

Piezas del prismático telescópico 2:1, ordenadas por subsistema. Lista completa (también lo que hay que comprar): [docs/telescopica_lista_componentes.md](../../docs/telescopica_lista_componentes.md). La placa del motor CB-306 es la de `03_Hombro_E2_J2`.

| Carpeta | Archivo | Cant. | Notas |
|---|---|---|---|
| `01_Base_J0` | `CB-151_Pie_Mastil_Camaras.stl` | 1 | |
| `03_Hombro_E2_J2` | `CB-301B_Eslabon_E2_v7B_Telescopico.stl` | 1 | 305 mm (con el alojamiento del final de carrera de J3 en la pared trasera, v7.12): no entra en la Ender 3 V2, partir en 2 tramos. Cubo ≥ 6 perímetros y 50 %, manga 4 perímetros y 25 % |
| `03_Hombro_E2_J2` | `CB-305_Buje_D8_Hombro.stl` | 1 | buje D8 del eje del 5840. En el diseño con cremallera lo reemplaza el buje CB-311C (v7.23); las piezas de `03_Hombro_E2_J2/Pruebas` todavía lo usan |
| `04_Prismatico_E3_J3` | `CB-412B_Tapon_Trasero_Intermedio_Polea.stl` | 1 | 100 % |
| `04_Prismatico_E3_J3` | `CB-413B_Soporte_Polea_Delantera.stl` | 1 | 100 % |
| `04_Prismatico_E3_J3` | `CB-414B_Buje_Delantero_Intermedio.stl` | 1 | 100 % |
| `04_Prismatico_E3_J3` | `CB-415B_Pinza_Correa_Etapa1.stl` | 1 | 100 % |
| `04_Prismatico_E3_J3` | `CB-422B_Buje_Trasero_Interior_Pinza_2a1.stl` | 1 | 100 % |
| `04_Prismatico_E3_J3` | `CB-432B_Brida_E3_Herramienta_20x20.stl` | 1 | 100 % en el tapón |

## Lo que ya no se usa

Está en [`_basurero/cad/imprimir/`](../../_basurero/LEEME.md), con la misma ruta que tenía (v7.25): el soporte viejo del motor de J1 (CB-131), la bandeja de electrónica (CB-141) y el soporte del PCA9685 (CB-142).

No hay STL de las piezas compradas (`05_Comerciales`), del tablero de madera (CB-111), ni de los tubos de aluminio (CB-152, CB-163C, CB-401, CB-401T, CB-411B, CB-421B).

Para volver a exportar: `cad/solidworks/08_Scripts_API_SolidWorks/ExportStl.cs` (escribe cada STL en la misma carpeta que tiene la pieza en `cad/solidworks`; las de `09_Herramienta` van a `00_Herramienta`).
