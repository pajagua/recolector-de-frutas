# BOM completa – CitriBot

> Generado por `bom/generar_bom.py` desde `bom/BOM_CitriBot.csv`. **No editar a mano**: editá el CSV y volvé a correr el script.

## Resumen

| Origen | Ítems |
|---|---|
| Préstamo laboratorio | 6 |
| Compra grupal | 13 |
| Propio | 6 |
| Impresión 3D | 39 |
| Por comprar | 67 |
| Por definir | 7 |

| Estado | Ítems |
|---|---|
| En mano | 3 |
| Prestado | 5 |
| Pedido | 10 |
| Falta | 108 |
| Por confirmar | 12 |

**Gastado (compra grupal, sin envío): USD 135.69**

## Préstamos del laboratorio (a devolver)

Todo lo de esta tabla es del laboratorio y se devuelve al terminar el TPF.

| ID | Componente | Especificación | Cant. | Uso | Estado | Devuelto |
|---|---|---|---|---|---|---|
| E01 | Arduino MEGA 2560 | ATmega2560, 5 V | 1 | Controlador principal | Prestado | ☐ |
| E02 | RAMPS 1.4 | Shield para MEGA, 5 zócalos de driver | 1 | Drivers paso a paso, finales de carrera y salidas MOSFET | Prestado | ☐ |
| E03 | Driver A4988 | Paso a paso, 2 A pico, 8–35 V | 1 | J3 prismático (NEMA 17 + correa GT2, telescópico 2:1), en zócalo de la RAMPS | Prestado | ☐ |
| E04 | Sabertooth dual 25A | 2 canales DC, 6–30 V | 1 | J1 cintura (37D) y J2 hombro (5840) | Prestado | ☐ |
| E05 | Driver TB6600 | Paso a paso 4 A (5 A pico), 9–40 V | 1 | J0 riel (NEMA 17) | Prestado | ☐ |
| E06 | ProtoScrew Shield | Borneras para Arduino | 1 | Cableado | Por confirmar | ☐ |

## Compras del grupo

| ID | Componente | Cant. | Proveedor | USD | Estado | Notas |
|---|---|---|---|---|---|---|
| M02 | Motorreductor sinfín 5840-36ZY | 1 | AliExpress | 36.50 | Pedido | Un vendedor da ≈ 70 kg·cm sin decir si es nominal o de bloqueo (bloqueo 6,5 A). Con el prismático telescópico (v7B) el hombro pide ≈ 44 kg·cm de pico (docs/v7_prismatico.md §1): probar colgando 1 kg a 40 cm del eje. Agujeros medidos en el motor comprado (v7.13): M4 a 28,5 mm del eje, separados 27; probar con la pieza CB-211 antes de imprimir CB-210 |
| M05 | Servo MG996R | 2 | AliExpress | 11.53 | Pedido | Precio del pedido 'Servos'. Se usan los horns redondos de plástico que vienen con el servo (Ø21, 12 agujeros) y sus tornillos: 4 por horn (CB-603 y CB-605) |
| S01 | Módulo AS5600 | 1 | Amazon | 7.99 | Por confirmar | En el pedido figura 'Encoder' (Amazon, USD 7.99): confirmar que es el AS5600 |
| S02 | Imán de neodimio diametral | 1 |  |  | Por confirmar | Suele venir con el módulo AS5600 |
| S03 | Sensor de presión MPS20N0040D | 1 | AliExpress | 4.15 | Pedido |  |
| V01 | Cámara web USB Logitech C270 | 2 | Amazon | 16.89 | Pedido | Precio del pedido 'Cámaras': confirmar si es por unidad o por las dos. CAD: CB-515. Se cuelgan con su propia pinza de monitor en la pared del soporte |
| N01 | Ventosa JXD SAB40 (fuelle) | 1 | AliExpress | 13.70 | Pedido | Pedido 'Ventosa 1'. Su parte de arriba (Ø19, planos a 17) entra en la punta de CB-606; el racor N03 la aprieta desde adentro. CAD: CB-618 (medida, Ø40 × 22) |
| N02 | Ventosa JXD SAF-40 (plana) | 1 | AliExpress | 14.02 | Pedido | Pedido 'Ventosa 2'. Si su parte de arriba no es igual a la de la N01, no entra en el alojamiento de CB-606 |
| N03 | Racor recto push-in | 1 | AliExpress | 7.25 | Pedido | Pedido 'Unión neumática'. CAD: CB-619. Hexágono medido: 12 entre caras; falta medir anillo (≈ Ø14 × 1,8), cuello (≈ 3) y rosca (≈ 4,5) |
| T03 | Correa GT2 cerrada | 1 |  |  | Por confirmar | Puede venir en el 'Kit correa y polea' (T04) |
| T04 | Kit correa GT2 y poleas | 1 | AliExpress | 9.39 | Pedido | Anotar el contenido real del kit: puede cubrir la correa y las poleas de J3 (T07, T08, T09, T10) |
| T05 | Husillo T8 + tuerca de brida | 1 | AliExpress | 8.84 | Pedido | Ya pedido ('Rosca p/ Varilla'). Era el husillo de la v6 (CB-511 y CB-512, retirados del CAD) |
| R03 | Rodamiento 6806-ZZ | 2 | AliExpress | 5.43 | Pedido | Pedido 'Rodamientos': confirmar que son estos |

**Total: USD 135.69**

## Falta comprar o definir

| ID | Componente | Especificación | Cant. | Un. | Origen | Notas |
|---|---|---|---|---|---|---|
| E07 | Módulo MOSFET 12 V | Canal lógico 5 V, ≥ 3 A | 2 | u | Por comprar | Alternativa: salidas D8/D9/D10 de la RAMPS |
| M03 | Motor paso a paso NEMA 17 | 40 mm, ≈ 4,5 kg·cm, 1,7 A, eje Ø5 (tipo 17HS4401); mejor 48 mm, 0,55 N·m (17HS19), mismo montaje | 1 | u | Por definir | El 17HS2408 del riel (M04) es más corto y tiene menos torque: no sirve para J3. Con el 17HS4401, limitar a ≈ 150 rpm (≈ 200 mm/s en la brida). CAD: CB-505 sobre la placa CB-306 |
| N04 | Manguera PU | 6 × 4 mm | 2 | m | Por comprar | Largo según el recorrido final |
| N05 | Bomba de vacío 12 V | Mini bomba de diafragma | 1 | u | Por definir | No figura en ninguna lista. Dimensionar con entregas/entrega_06/analisis_torque_ventosa.md |
| N06 | Electroválvula 12 V | 2/2 o 3/2, normalmente cerrada | 1 | u | Por definir |  |
| T01 | Polea T5 | 10 dientes, ancho 17 mm, agujero 6 mm, con prisionero | 1 | u | Por comprar |  |
| T02 | Correa T5 cerrada | 16 mm de ancho, 600 mm (120 dientes) | 1 | u | Por comprar | Verificar largo con el montaje real |
| T07 | Polea GT2 | 20 dientes, agujero 5 mm, correa de 6 mm, 2 prisioneros | 1 | u | Por comprar | CAD: HW_Polea_GT2_20T_D5. Puede venir en el kit T04 |
| T08 | Polea loca GT2 dentada | 20 dientes, agujero 5 mm, con rodamientos | 1 | u | Por comprar | CAD: HW_Polea_Loca_GT2_20T_D5. Puede venir en el kit T04 |
| T09 | Correa GT2 abierta | 6 mm de ancho, 1,5 m | 1 | u | Por comprar | CAD: CB-441B y CB-442B. Puede salir del kit T04 |
| T10 | Polea loca GT2 dentada | 16 dientes, agujero 3 mm, con rodamientos | 2 | u | Por comprar | CAD: HW_Polea_Loca_GT2_16T_D3. Puede venir en el kit T04 |
| R01 | Rodamiento 625ZZ | 5 × 16 × 5 mm | 8 | u | Por comprar |  |
| R02 | Rodamiento 608ZZ | 8 × 22 × 7 mm | 3 | u | Por comprar |  |
| R04 | Buje autolubricado (bronce sinterizado) | 5 × 8 × 10 mm | 8 | u | Por comprar |  |
| R05 | Buje autolubricado (bronce sinterizado) | 8 × 12 × 20 mm | 2 | u | Por comprar |  |
| L01 | Estructura del riel | 1,2 m (perfil de aluminio o 2 varillas lisas) | 1 | u | Por definir | Riel todavía sin diseñar |
| L02 | Carro del riel | Patines o rodamientos lineales | 1 | u | Por definir |  |
| L03 | Correa GT2 abierta + poleas | ≈ 2,6 m, polea 20 dientes + polea tensora | 1 | u | Por definir | Revisar si el kit T04 la cubre |
| A01 | Fuente 12 V DC | Corriente a dimensionar (≥ 10 A estimado) | 1 | u | Por definir | Sumar corriente de bloqueo de 37D + 5840 + paso a paso + bomba |
| A02 | Regulador UBEC 6 V | ≥ 5 A | 1 | u | Por comprar | No alimentar los servos desde el 5 V del MEGA. Va a la bornera V+ del PCA9685 (E08). v7.24: dentro de la caja CB-143, entre 2 topes con un precinto (CAD: CB-519) |
| A03 | Parada de emergencia + fusible | Pulsador hongo NC, portafusible | 1 | u | Por comprar |  |
| A04 | Cables, borneras y conectores | Dupont, JST, termocontraíble | 1 | lote | Por comprar |  |
| H01 | Tornillo M3 × 6 Allen | DIN 912 | 14 | u | Por comprar |  |
| H02 | Tornillo M3 × 8 |  | 10 | u | Por comprar |  |
| H03 | Tornillo M3 × 10 |  | 17 | u | Por comprar |  |
| H04 | Tornillo M3 × 12 |  | 12 | u | Por comprar |  |
| H05 | Tornillo M4 × 30 |  | 6 | u | Por comprar |  |
| H06 | Tornillo M4 × 40 |  | 4 | u | Por comprar |  |
| H07 | Tornillo M4 × 45 |  | 6 | u | Por comprar |  |
| H08 | Tornillo M5 × 20 |  | 8 | u | Por comprar |  |
| H09 | Tornillo M5 × 30 |  | 9 | u | Por comprar |  |
| H10 | Tornillo M5 × 25 |  | 4 | u | Por comprar | No modelado: brida de 10 mm + placa de la horquilla de 8 mm + tuerca |
| H11 | Tornillo M4 × 10 Allen | DIN 912 | 2 | u | Por comprar |  |
| H12 | Tornillo M8 × 25 |  | 1 | u | Por comprar | No modelado |
| H13 | Tornillo M8 × 65 hexagonal |  | 1 | u | Por comprar |  |
| H14 | Tuerca M4 autoblocante |  | 14 | u | Por comprar |  |
| H15 | Tuerca M4 |  | 2 | u | Por comprar |  |
| H16 | Tuerca M5 autoblocante |  | 23 | u | Por comprar |  |
| H17 | Tuerca M8 autoblocante |  | 1 | u | Por comprar |  |
| H18 | Tuerca M8 |  | 1 | u | Por comprar |  |
| H19 | Arandela M4 | DIN 125 (Ø9) | 10 | u | Por comprar |  |
| H20 | Arandela M5 |  | 12 | u | Por comprar |  |
| H22 | Separador M5 × 10 |  | 8 | u | Por comprar |  |
| H23 | Separador M8 × 20 | Tubo de aluminio 10 × 8 (pared 1), cortado a 20 mm | 2 | u | Por comprar | El agujero central del plato 1M1B es Ø11: un separador de Ø12 no entra (v7.11). Uno va dentro del plato y el otro entre los dos 608ZZ; apoyan en el anillo interior |
| H24 | Pasador de acero Ø3 | Ø3 × 30 / Ø3 × 25 / Ø3 × 20 mm | 3 | u | Por comprar | Al ras: el intermedio desliza en el canal con 0,5 mm de juego y el interior en el buje delantero con 0,2 mm (una cabeza de tornillo roza). Además pegar con epoxi |
| H25 | Pasador de acero Ø5 × 20 mm + clip E de 5 mm |  | 1 | u | Por comprar |  |
| H26 | Inserto térmico M3 | Para PETG, Ø ext. ≈ 4,6 mm, largo 5–6 mm | 4 | u | Por comprar | Colocar con soldador a ≈ 220 °C |
| H27 | Tuerca M3 |  | 8 | u | Por comprar |  |
| H28 | Prisionero M4 × 6 | Allen, punta plana | 2 | u | Por comprar | Roscar el plástico o usar inserto M4 |
| H29 | Tirafondo 4 × 12 | Cabeza fresada | 4 | u | Por comprar | No pasantes: debajo está la pata de la base |
| H30 | Tornillo autorroscante Ø3,5 × 10 | Cabeza plana | 4 | u | Por comprar |  |
| H32 | Seguro (anillo elástico) para eje de 30 mm | DIN 471, 30 × 1,5 | 1 | u | Por comprar | Se pone con pinza de seguros (exterior). CAD: CB-623 |
| H33 | Tornillo M2 × 10 autorroscante | Cabeza redonda | 2 | u | Por comprar | Pilotos de Ø1,6 en las piezas impresas |
| H34 | Tornillo M2 × 12 | Cabeza redonda; 2 tuercas M2 para el de J1 | 6 | u | Por comprar | Piloto de Ø1,6 en la pared de abajo del alojamiento de CB-301B |
| H35 | Tornillo M2,5 × 8 autorroscante | Cabeza redonda | 4 | u | Por comprar |  |
| H36 | Tirafondo Ø3,5 × 16 | Cabeza redonda | 10 | u | Por comprar | Pilotos de Ø2,5 en el tablero (CB-111) |
| H37 | Tornillo M3 × 25 + tuerca M3 autoblocante |  | 1 | u | Por comprar |  |
| H38 | Tornillo M3 × 20 + tuerca M3 autoblocante |  | 1 | u | Por comprar |  |
| H39 | Tornillo M3 × 4 |  | 2 | u | Por comprar | No pueden asomar por dentro del tubo: por ahí pasa la correa 2:1 |
| H40 | Tornillo M3 × 5 |  | 2 | u | Por comprar | No pueden asomar por dentro del tubo |
| H41 | Tornillo M3 × 10 + placa de apriete impresa |  | 1 | u | Por comprar | Placa no modelada |
| H42 | Tornillo M2 × 6 + placa dentada impresa |  | 2 | u | Por comprar | Placa no modelada |
| H43 | Tornillo M5 × 30 cabeza hexagonal | DIN 933 + 2 tuercas M5 | 1 | u | Por comprar | No modelado |
| H44 | Tornillo M5 × 40 Allen | DIN 912 | 2 | u | Por comprar | No modelado |
| X01 | Tablero contrachapado o MDF | 400 × 300 × 16 mm | 1 | u | Por comprar | Agujeros (v7.24, ver CB-111): eje J1 Ø35, ranura del motor de J1 (40 × 50), 6 × Ø5,5 del carro y del tope del motor de J1, placa 1M2A, 4 × Ø4,5 y paso de cables (12 × 28) de la caja de electrónica, 2 × Ø5,5 del brazo del mástil (cremallera) y 4 patas. Pilotos Ø2,5 de 4 tirafondos de los finales de carrera |
| X02 | Filamento PETG | 1,75 mm | 4 | kg | Por comprar | Estimado 3–4 kg: calcular con el slicer |
| X03 | Epoxi bicomponente |  | 1 | u | Por comprar |  |
| X04 | Cianoacrilato |  | 1 | u | Por comprar |  |
| X05 | Tubo cuadrado de aluminio | 30 × 30 × 2 mm, largo 275 mm | 1 | u | Por comprar | CAD: CB-411B. Se desliza en el canal 31 × 31 de E2: cinta de PTFE (X06). Ventana 14,5 × 9,4 adelante, muesca 3 × 9,4 atrás y 4 agujeros roscados M3 en la cara de arriba (docs/v7_prismatico.md §5.2) |
| X06 | Cinta de PTFE adhesiva | Ancho ≥ 20 mm | 0.5 | m | Por comprar |  |
| X07 | Precinto plástico | ≈ 3 mm de ancho | 2 | u | Por comprar |  |
| X08 | Tubo cuadrado de aluminio | 20 × 20 × 1,5 mm, largo 627 mm | 1 | u | Por comprar | Por ahora no hace falta: soporte provisorio CB-166 (P26b). CAD: CB-152 |
| X09 | Tubo cuadrado de aluminio | 20 × 20 × 1,5 mm, largo 263 mm | 1 | u | Por comprar | CAD: CB-421B. Pasa por el buje delantero CB-414B (20,4 mm) con 0,2 mm de juego |
| X10 | Macho M3 + broca de 2,5 mm |  | 1 | u | Por comprar | Herramienta |

## Por confirmar

| ID | Componente | Origen | Notas |
|---|---|---|---|
| E06 | ProtoScrew Shield | Préstamo laboratorio | Figuraba en la BOM anterior para pedir; confirmar si se usa con la RAMPS |
| M01 | Motorreductor 37D con encoder | Propio | Confirmar reducción real del motor que tienen |
| M03 | Motor paso a paso NEMA 17 | Por definir | El 17HS2408 del riel (M04) es más corto y tiene menos torque: no sirve para J3. Con el 17HS4401, limitar a ≈ 150 rpm (≈ 200 mm/s en la brida). CAD: CB-505 sobre la placa CB-306 |
| M04 | Motor paso a paso NEMA 17 | Propio |  |
| S01 | Módulo AS5600 | Compra grupal | En el pedido figura 'Encoder' (Amazon, USD 7.99): confirmar que es el AS5600 |
| S02 | Imán de neodimio diametral | Compra grupal | Suele venir con el módulo AS5600 |
| T03 | Correa GT2 cerrada | Compra grupal | Puede venir en el 'Kit correa y polea' (T04) |
| X08 | Tubo cuadrado de aluminio | Por comprar | Por ahora no hace falta: soporte provisorio CB-166 (P26b). CAD: CB-152 |
| P04 | CB-143 Caja de electrónica | Impresión 3D | Por ahora se imprime el bastidor CB-145 (P04c) en su lugar. v7.24: reemplaza a CB-141 y CB-142; 212 × 106 × 65 mm. STL: cad/imprimir/01_Base_J0/CB-143_Caja_Electronica.stl |
| P04b | CB-144 Tapa de la caja de electrónica | Impresión 3D | Por ahora se imprime el bastidor CB-145 (P04c) en su lugar. v7.24. STL: cad/imprimir/01_Base_J0/CB-144_Tapa_Caja_Electronica.stl |
| P20 | Anillo de retención del eje hueco | Impresión 3D | Solo en el .scad: no hace falta con el CAD, donde lo reemplazan el separador P29, la arandela P30 y el seguro H32 |
| P23 | CB-153 Cabezal del mástil | Impresión 3D | Por ahora no: las cámaras van en el soporte provisorio CB-166 (P26b). Relleno 100 %. Orejas del pivote de cabeceo M5 |

## BOM por subsistema

### Control y potencia

| ID | Componente | Especificación | Cant. | Un. | Uso | Origen | Estado | Notas |
|---|---|---|---|---|---|---|---|---|
| E01 | Arduino MEGA 2560 | ATmega2560, 5 V | 1 | u | Controlador principal | Préstamo laboratorio | Prestado | Devolver al terminar el TPF |
| E02 | RAMPS 1.4 | Shield para MEGA, 5 zócalos de driver | 1 | u | Drivers paso a paso, finales de carrera y salidas MOSFET | Préstamo laboratorio | Prestado | Devolver al terminar el TPF |
| E03 | Driver A4988 | Paso a paso, 2 A pico, 8–35 V | 1 | u | J3 prismático (NEMA 17 + correa GT2, telescópico 2:1), en zócalo de la RAMPS | Préstamo laboratorio | Prestado | El laboratorio tiene 14: conviene pedir 1 de repuesto. Con un NEMA 17 de 1,7 A, regular a ≈ 1,2 A y poner disipador |
| E04 | Sabertooth dual 25A | 2 canales DC, 6–30 V | 1 | u | J1 cintura (37D) y J2 hombro (5840) | Préstamo laboratorio | Prestado | v7.24: en la caja CB-143 (separadores en 44,45 × 57,15); CAD: CB-518 (modelo simple del 2x25) |
| E05 | Driver TB6600 | Paso a paso 4 A (5 A pico), 9–40 V | 1 | u | J0 riel (NEMA 17) | Préstamo laboratorio | Prestado | Devolver al terminar el TPF |
| E06 | ProtoScrew Shield | Borneras para Arduino | 1 | u | Cableado | Préstamo laboratorio | Por confirmar | Figuraba en la BOM anterior para pedir; confirmar si se usa con la RAMPS |
| E07 | Módulo MOSFET 12 V | Canal lógico 5 V, ≥ 3 A | 2 | u | Bomba de vacío y electroválvula | Por comprar | Falta | Alternativa: salidas D8/D9/D10 de la RAMPS |
| E08 | Módulo PCA9685 | 16 canales PWM, I2C (0x40), 62,7 × 25,3, agujeros a 56,7 × 19,3 | 1 | u | Servos MG996R de J4 y J5; SDA y SCL a D20 y D21 del MEGA, V+ desde el UBEC A02 | Propio | En mano | CAD: CB-517 dentro de la caja CB-143 (v7.24). Agujeros para M2,5 |

### Motores y actuadores

| ID | Componente | Especificación | Cant. | Un. | Uso | Origen | Estado | Notas |
|---|---|---|---|---|---|---|---|---|
| M01 | Motorreductor 37D con encoder | 37Dx70.1L, 12 V, 90:1, encoder cuadratura 64 CPR | 1 | u | J1 cintura (lazo cerrado) | Propio | Por confirmar | Confirmar reducción real del motor que tienen |
| M02 | Motorreductor sinfín 5840-36ZY | 12 V, 12 rpm (9 con carga), eje D8 con plano a 7, fijación 4 × M4 prof. 6 | 1 | u | J2 hombro (direct drive) | Compra grupal | Pedido | Un vendedor da ≈ 70 kg·cm sin decir si es nominal o de bloqueo (bloqueo 6,5 A). Con el prismático telescópico (v7B) el hombro pide ≈ 44 kg·cm de pico (docs/v7_prismatico.md §1): probar colgando 1 kg a 40 cm del eje. Agujeros medidos en el motor comprado (v7.13): M4 a 28,5 mm del eje, separados 27; probar con la pieza CB-211 antes de imprimir CB-210 |
| M03 | Motor paso a paso NEMA 17 | 40 mm, ≈ 4,5 kg·cm, 1,7 A, eje Ø5 (tipo 17HS4401); mejor 48 mm, 0,55 N·m (17HS19), mismo montaje | 1 | u | J3 prismático telescópico (sobre el cubo de E2, mueve la correa GT2 de la etapa 1) | Por definir | Por confirmar | El 17HS2408 del riel (M04) es más corto y tiene menos torque: no sirve para J3. Con el 17HS4401, limitar a ≈ 150 rpm (≈ 200 mm/s en la brida). CAD: CB-505 sobre la placa CB-306 |
| M04 | Motor paso a paso NEMA 17 | 17HS2408 | 1 | u | J0 riel | Propio | Por confirmar |  |
| M05 | Servo MG996R | 180°, engranajes metálicos, 4.8–7.2 V | 2 | u | J4 muñeca (cabeceo) y J5 torsión | Compra grupal | Pedido | Precio del pedido 'Servos'. Se usan los horns redondos de plástico que vienen con el servo (Ø21, 12 agujeros) y sus tornillos: 4 por horn (CB-603 y CB-605) |

### Sensores

| ID | Componente | Especificación | Cant. | Un. | Uso | Origen | Estado | Notas |
|---|---|---|---|---|---|---|---|---|
| S01 | Módulo AS5600 | Encoder magnético 12 bit, I2C | 1 | u | J2 hombro (ángulo real de E2) | Compra grupal | Por confirmar | En el pedido figura 'Encoder' (Amazon, USD 7.99): confirmar que es el AS5600 |
| S02 | Imán de neodimio diametral | Ø6 × 2.5 mm | 1 | u | AS5600 del hombro | Compra grupal | Por confirmar | Suele venir con el módulo AS5600 |
| S03 | Sensor de presión MPS20N0040D | 0–40 kPa, con conversor HX710B | 1 | u | Detectar agarre por vacío | Compra grupal | Pedido |  |
| S04 | Final de carrera | Microswitch con palanca metálica plana (sin rueda), cuerpo 19,8 × 6,4 × 9,5, agujeros Ø2,35 a 9,5 mm, opera a 10,2 sobre los agujeros | 4 | u | Homing de J0 (riel), J1 (cintura), J2 (hombro, v7.15: en la oreja de CB-303, lo aprieta el brazo del imán CB-232 en +45°) y J3 (prismático) | Propio | En mano | CAD: CB-516. Soportes CB-161 (J1), CB-162 (J0) y alojamiento en la pared trasera de CB-301B (J3) |

### Visión

| ID | Componente | Especificación | Cant. | Un. | Uso | Origen | Estado | Notas |
|---|---|---|---|---|---|---|---|---|
| V01 | Cámara web USB Logitech C270 | 720p, 30 fps, foco fijo, ~55° de campo diagonal | 2 | u | Visión estéreo, en el soporte CB-156 (sobre el soporte provisorio CB-166 por ahora, después en el mástil) (71 mm entre lentes) | Compra grupal | Pedido | Precio del pedido 'Cámaras': confirmar si es por unidad o por las dos. CAD: CB-515. Se cuelgan con su propia pinza de monitor en la pared del soporte |
| V02 | Notebook | Python + OpenCV | 1 | u | Visión y control de alto nivel | Propio | En mano |  |
| V03 | Tablero de calibración | Damero 9 × 6 esquinas, cuadro 25 mm, sobre base rígida | 1 | u | Stereo calibration | Propio | Falta | Medidas en vision/config/camaras.yaml |

### Neumática

| ID | Componente | Especificación | Cant. | Un. | Uso | Origen | Estado | Notas |
|---|---|---|---|---|---|---|---|---|
| N01 | Ventosa JXD SAB40 (fuelle) | Ø40, rosca hembra G1/4 | 1 | u | Agarre de la naranja | Compra grupal | Pedido | Pedido 'Ventosa 1'. Su parte de arriba (Ø19, planos a 17) entra en la punta de CB-606; el racor N03 la aprieta desde adentro. CAD: CB-618 (medida, Ø40 × 22) |
| N02 | Ventosa JXD SAF-40 (plana) | Ø40, rosca hembra G1/4 | 1 | u | Alternativa para pruebas | Compra grupal | Pedido | Pedido 'Ventosa 2'. Si su parte de arriba no es igual a la de la N01, no entra en el alojamiento de CB-606 |
| N03 | Racor recto push-in | Recto, manguera 6 mm × rosca macho 1/4" BSP con junta tórica (0,9" de alto) | 1 | u | Dentro del eje hueco de la torsión | Compra grupal | Pedido | Pedido 'Unión neumática'. CAD: CB-619. Hexágono medido: 12 entre caras; falta medir anillo (≈ Ø14 × 1,8), cuello (≈ 3) y rosca (≈ 4,5) |
| N04 | Manguera PU | 6 × 4 mm | 2 | m | Ventosa a bomba | Por comprar | Falta | Largo según el recorrido final |
| N05 | Bomba de vacío 12 V | Mini bomba de diafragma | 1 | u | Generar el vacío | Por definir | Falta | No figura en ninguna lista. Dimensionar con entregas/entrega_06/analisis_torque_ventosa.md |
| N06 | Electroválvula 12 V | 2/2 o 3/2, normalmente cerrada | 1 | u | Romper el vacío para soltar la naranja | Por definir | Falta |  |

### Transmisión

| ID | Componente | Especificación | Cant. | Un. | Uso | Origen | Estado | Notas |
|---|---|---|---|---|---|---|---|---|
| T01 | Polea T5 | 10 dientes, ancho 17 mm, agujero 6 mm, con prisionero | 1 | u | Motor 37D de J1 | Por comprar | Falta |  |
| T02 | Correa T5 cerrada | 16 mm de ancho, 600 mm (120 dientes) | 1 | u | J1, relación 10:1 con el plato 1M1B | Por comprar | Falta | Verificar largo con el montaje real |
| T03 | Correa GT2 cerrada | 6 mm de ancho, 232 mm (116 dientes) | 1 | u | Torsión de la herramienta (poleas impresas 66:66) | Compra grupal | Por confirmar | Puede venir en el 'Kit correa y polea' (T04) |
| T04 | Kit correa GT2 y poleas | Según pedido | 1 | u | Torsión y/o riel | Compra grupal | Pedido | Anotar el contenido real del kit: puede cubrir la correa y las poleas de J3 (T07, T08, T09, T10) |
| T05 | Husillo T8 + tuerca de brida | Ø8, avance 8 mm (4 entradas × paso 2), largo 400 mm | 1 | u | No se usa desde la v7 (J3 con correa GT2): queda de repuesto | Compra grupal | Pedido | Ya pedido ('Rosca p/ Varilla'). Era el husillo de la v6 (CB-511 y CB-512, retirados del CAD) |
| T07 | Polea GT2 | 20 dientes, agujero 5 mm, correa de 6 mm, 2 prisioneros | 1 | u | Eje del NEMA 17 de J3 | Por comprar | Falta | CAD: HW_Polea_GT2_20T_D5. Puede venir en el kit T04 |
| T08 | Polea loca GT2 dentada | 20 dientes, agujero 5 mm, con rodamientos | 1 | u | Punta de la manga de E2, en el pasador Ø5 (J3, etapa 1) | Por comprar | Falta | CAD: HW_Polea_Loca_GT2_20T_D5. Puede venir en el kit T04 |
| T09 | Correa GT2 abierta | 6 mm de ancho, 1,5 m | 1 | u | J3: etapa 1 (≈ 470 mm, extremos en la pinza CB-415B) y multiplicador 2:1 (≈ 570 mm, del anclaje de E2 a la pinza CB-422B) | Por comprar | Falta | CAD: CB-441B y CB-442B. Puede salir del kit T04 |
| T10 | Polea loca GT2 dentada | 16 dientes, agujero 3 mm, con rodamientos | 2 | u | Multiplicador 2:1 del telescopio (puntas del tramo intermedio) | Por comprar | Falta | CAD: HW_Polea_Loca_GT2_16T_D3. Puede venir en el kit T04 |

### Rodamientos y bujes

| ID | Componente | Especificación | Cant. | Un. | Uso | Origen | Estado | Notas |
|---|---|---|---|---|---|---|---|---|
| R01 | Rodamiento 625ZZ | 5 × 16 × 5 mm | 8 | u | Rodillos de la lazy susan J1 | Por comprar | Falta |  |
| R02 | Rodamiento 608ZZ | 8 × 22 × 7 mm | 3 | u | 2 eje central de J1, 1 pivote de la muñeca | Por comprar | Falta |  |
| R03 | Rodamiento 6806-ZZ | 30 × 42 × 7 mm | 2 | u | Eje hueco de la torsión | Compra grupal | Pedido | Pedido 'Rodamientos': confirmar que son estos |
| R04 | Buje autolubricado (bronce sinterizado) | 5 × 8 × 10 mm | 8 | u | Rodillos de la lazy susan | Por comprar | Falta |  |
| R05 | Buje autolubricado (bronce sinterizado) | 8 × 12 × 20 mm | 2 | u | Eje central de J1 | Por comprar | Falta |  |

### Riel J0

| ID | Componente | Especificación | Cant. | Un. | Uso | Origen | Estado | Notas |
|---|---|---|---|---|---|---|---|---|
| L01 | Estructura del riel | 1,2 m (perfil de aluminio o 2 varillas lisas) | 1 | u | Desplazamiento lineal de la base | Por definir | Falta | Riel todavía sin diseñar |
| L02 | Carro del riel | Patines o rodamientos lineales | 1 | u | Lleva la base del brazo | Por definir | Falta |  |
| L03 | Correa GT2 abierta + poleas | ≈ 2,6 m, polea 20 dientes + polea tensora | 1 | u | Transmisión del riel | Por definir | Falta | Revisar si el kit T04 la cubre |

### Alimentación y cableado

| ID | Componente | Especificación | Cant. | Un. | Uso | Origen | Estado | Notas |
|---|---|---|---|---|---|---|---|---|
| A01 | Fuente 12 V DC | Corriente a dimensionar (≥ 10 A estimado) | 1 | u | Motores DC, paso a paso y bomba | Por definir | Falta | Sumar corriente de bloqueo de 37D + 5840 + paso a paso + bomba |
| A02 | Regulador UBEC 6 V | ≥ 5 A | 1 | u | Servos MG996R | Por comprar | Falta | No alimentar los servos desde el 5 V del MEGA. Va a la bornera V+ del PCA9685 (E08). v7.24: dentro de la caja CB-143, entre 2 topes con un precinto (CAD: CB-519) |
| A03 | Parada de emergencia + fusible | Pulsador hongo NC, portafusible | 1 | u | Seguridad: corta la potencia de motores | Por comprar | Falta |  |
| A04 | Cables, borneras y conectores | Dupont, JST, termocontraíble | 1 | lote | Cableado general | Por comprar | Falta |  |

### Tornillería

| ID | Componente | Especificación | Cant. | Un. | Uso | Origen | Estado | Notas |
|---|---|---|---|---|---|---|---|---|
| H01 | Tornillo M3 × 6 Allen | DIN 912 | 14 | u | 4 NEMA 17 → placa CB-306 · 4 AS5600 → tapa de E2 · 6 motor 37D → carro CB-132 (v7.24) | Por comprar | Falta |  |
| H02 | Tornillo M3 × 8 |  | 10 | u | 6 Arduino MEGA → caja CB-143 · 4 Sabertooth → caja CB-143 (autorroscantes; v7.24) | Por comprar | Falta |  |
| H03 | Tornillo M3 × 10 |  | 17 | u | 3 tapa de E2 → E2 · 4 tapa CB-144 → caja CB-143 (v7.24; solo con la caja) · 4 pestañas del servo de torsión → porta-servo · 2 porta-servo → piso de la caja · 4 placa CB-306 → insertos de E2 | Por comprar | Falta |  |
| H04 | Tornillo M3 × 12 |  | 12 | u | 4 tapa de la caja de torsión · 4 pestañas del servo de muñeca → horquilla (Allen, con tuerca H27) · 4 base del soporte estéreo CB-156 → adaptador CB-154 | Por comprar | Falta |  |
| H05 | Tornillo M4 × 30 |  | 6 | u | 2 soporte del imán → torre · 4 caja de electrónica → tablero (v7.24) | Por comprar | Falta |  |
| H06 | Tornillo M4 × 40 |  | 4 | u | Placa fija 1M2A → tablero | Por comprar | Falta |  |
| H07 | Tornillo M4 × 45 |  | 6 | u | Torre 2M1D → plato 1M1B | Por comprar | Falta |  |
| H08 | Tornillo M5 × 20 |  | 8 | u | Ejes de los rodillos | Por comprar | Falta |  |
| H09 | Tornillo M5 × 30 |  | 9 | u | 4 patas → tablero · 4 carro del motor de J1 → tablero (v7.24) · 1 pivote del adaptador CB-154 (en CB-153 o en el soporte provisorio CB-166) | Por comprar | Falta |  |
| H10 | Tornillo M5 × 25 |  | 4 | u | Horquilla → brida de E3 | Por comprar | Falta | No modelado: brida de 10 mm + placa de la horquilla de 8 mm + tuerca |
| H11 | Tornillo M4 × 10 Allen | DIN 912 | 2 | u | Motor 5840 → torre (rosca M4 prof. 6 del motor), con arandela H19 | Por comprar | Falta |  |
| H12 | Tornillo M8 × 25 |  | 1 | u | Pivote libre de la muñeca | Por comprar | Falta | No modelado |
| H13 | Tornillo M8 × 65 hexagonal |  | 1 | u | Eje central de J1 | Por comprar | Falta |  |
| H14 | Tuerca M4 autoblocante |  | 14 | u | 6 torre/plato · 4 placa 1M2A · 4 caja de electrónica | Por comprar | Falta |  |
| H15 | Tuerca M4 |  | 2 | u | Soporte del imán (dentro de la torre) | Por comprar | Falta |  |
| H16 | Tuerca M5 autoblocante |  | 23 | u | 8 rodillos · 4 patas · 4 carro y 2 tope del motor de J1 (v7.24) · 4 horquilla → brida de E3 · 1 pivote de la barra estéreo | Por comprar | Falta |  |
| H17 | Tuerca M8 autoblocante |  | 1 | u | Eje central de J1 | Por comprar | Falta |  |
| H18 | Tuerca M8 |  | 1 | u | Pivote libre de la muñeca | Por comprar | Falta |  |
| H19 | Arandela M4 | DIN 125 (Ø9) | 10 | u | 8 bajo el tablero (placa 1M2A y caja) · 2 bajo la cabeza de los M4 × 10 del 5840 (entran en el avellanado Ø11,5) | Por comprar | Falta |  |
| H20 | Arandela M5 |  | 12 | u | 4 patas · 6 carro y tope del motor de J1 (abajo del tablero) · 1 asiento del tensor en el carro CB-132 · 1 polea loca de J3 (sobre el pasador Ø5) | Por comprar | Falta |  |
| H22 | Separador M5 × 10 |  | 8 | u | Rodillos de la lazy susan | Por comprar | Falta |  |
| H23 | Separador M8 × 20 | Tubo de aluminio 10 × 8 (pared 1), cortado a 20 mm | 2 | u | Eje central de J1 | Por comprar | Falta | El agujero central del plato 1M1B es Ø11: un separador de Ø12 no entra (v7.11). Uno va dentro del plato y el otro entre los dos 608ZZ; apoyan en el anillo interior |
| H24 | Pasador de acero Ø3 | Ø3 × 30 / Ø3 × 25 / Ø3 × 20 mm | 3 | u | Tapón CB-412B → tubo intermedio · buje CB-422B → tubo interior · brida CB-432B → tubo interior | Por comprar | Falta | Al ras: el intermedio desliza en el canal con 0,5 mm de juego y el interior en el buje delantero con 0,2 mm (una cabeza de tornillo roza). Además pegar con epoxi |
| H25 | Pasador de acero Ø5 × 20 mm + clip E de 5 mm |  | 1 | u | Eje de la polea loca de la etapa 1 (a presión en el techo de la manga de E2) | Por comprar | Falta |  |
| H26 | Inserto térmico M3 | Para PETG, Ø ext. ≈ 4,6 mm, largo 5–6 mm | 4 | u | Placa CB-306 del NEMA 17 → E2 (CB-301B) | Por comprar | Falta | Colocar con soldador a ≈ 220 °C |
| H27 | Tuerca M3 |  | 8 | u | 4 base del soporte estéreo → adaptador CB-154 · 4 pestañas del servo de muñeca (atrapadas en la horquilla CB-601) | Por comprar | Falta |  |
| H28 | Prisionero M4 × 6 | Allen, punta plana | 2 | u | Pie y cabezal del mástil → tubo 20 × 20 | Por comprar | Falta | Roscar el plástico o usar inserto M4 |
| H29 | Tirafondo 4 × 12 | Cabeza fresada | 4 | u | Pie del mástil CB-151 → tablero | Por comprar | Falta | No pasantes: debajo está la pata de la base |
| H30 | Tornillo autorroscante Ø3,5 × 10 | Cabeza plana | 4 | u | Tapas CB-157 → postes del soporte estéreo (agujeros de Ø3,25) | Por comprar | Falta |  |
| H32 | Seguro (anillo elástico) para eje de 30 mm | DIN 471, 30 × 1,5 | 1 | u | Frena el eje hueco hacia arriba, debajo del rodamiento del piso | Por comprar | Falta | Se pone con pinza de seguros (exterior). CAD: CB-623 |
| H33 | Tornillo M2 × 10 autorroscante | Cabeza redonda | 2 | u | Final de carrera de J0 → CB-162 | Por comprar | Falta | Pilotos de Ø1,6 en las piezas impresas |
| H34 | Tornillo M2 × 12 | Cabeza redonda; 2 tuercas M2 para el de J1 | 6 | u | 2 final de carrera de J1 → poste CB-161 (con tuerca, en las colisas) · 2 final de carrera de J3 → alojamiento de CB-301B (autorroscantes) · 2 final de carrera de J2 → oreja de CB-303 (autorroscantes, pilotos Ø1,7) | Por comprar | Falta | Piloto de Ø1,6 en la pared de abajo del alojamiento de CB-301B |
| H35 | Tornillo M2,5 × 8 autorroscante | Cabeza redonda | 4 | u | PCA9685 → caja CB-143 (v7.24) | Por comprar | Falta |  |
| H36 | Tirafondo Ø3,5 × 16 | Cabeza redonda | 10 | u | Soportes CB-161 (final de J1) y CB-162 (final de J0) → tablero · 2 bastidor CB-145 → tablero (opcionales) · 4 soporte provisorio de las cámaras CB-166 → tablero | Por comprar | Falta | Pilotos de Ø2,5 en el tablero (CB-111) |
| H37 | Tornillo M3 × 25 + tuerca M3 autoblocante |  | 1 | u | Eje de la polea 16T trasera (tapón CB-412B) | Por comprar | Falta |  |
| H38 | Tornillo M3 × 20 + tuerca M3 autoblocante |  | 1 | u | Eje de la polea 16T delantera (soporte CB-413B) | Por comprar | Falta |  |
| H39 | Tornillo M3 × 4 |  | 2 | u | Soporte CB-413B → tubo intermedio (roscado en la pared) | Por comprar | Falta | No pueden asomar por dentro del tubo: por ahí pasa la correa 2:1 |
| H40 | Tornillo M3 × 5 |  | 2 | u | Pinza CB-415B → tubo intermedio (roscado en la pared) | Por comprar | Falta | No pueden asomar por dentro del tubo |
| H41 | Tornillo M3 × 10 + placa de apriete impresa |  | 1 | u | Anclaje de la correa 2:1 en E2, 72 mm delante de J2 | Por comprar | Falta | Placa no modelada |
| H42 | Tornillo M2 × 6 + placa dentada impresa |  | 2 | u | Correa 2:1 → tubo interior (dentro del buje CB-422B) | Por comprar | Falta | Placa no modelada |
| H43 | Tornillo M5 × 30 cabeza hexagonal | DIN 933 + 2 tuercas M5 | 1 | u | Tensor de la correa de J1: empuja el carro CB-132 desde el tope CB-133; la segunda tuerca es la contratuerca (v7.24) | Por comprar | Falta | No modelado |
| H44 | Tornillo M5 × 40 Allen | DIN 912 | 2 | u | Tope CB-133 → tablero, con arandela y tuerca autoblocante abajo (v7.24) | Por comprar | Falta | No modelado |

### Materia prima y consumibles

| ID | Componente | Especificación | Cant. | Un. | Uso | Origen | Estado | Notas |
|---|---|---|---|---|---|---|---|---|
| X01 | Tablero contrachapado o MDF | 400 × 300 × 16 mm | 1 | u | Base del brazo | Por comprar | Falta | Agujeros (v7.24, ver CB-111): eje J1 Ø35, ranura del motor de J1 (40 × 50), 6 × Ø5,5 del carro y del tope del motor de J1, placa 1M2A, 4 × Ø4,5 y paso de cables (12 × 28) de la caja de electrónica, 2 × Ø5,5 del brazo del mástil (cremallera) y 4 patas. Pilotos Ø2,5 de 4 tirafondos de los finales de carrera |
| X02 | Filamento PETG | 1,75 mm | 4 | kg | Piezas impresas | Por comprar | Falta | Estimado 3–4 kg: calcular con el slicer |
| X03 | Epoxi bicomponente |  | 1 | u | Buje D8 en E2 · brida, bujes y tapón de los tubos del telescopio | Por comprar | Falta |  |
| X04 | Cianoacrilato |  | 1 | u | Imán en el soporte CB-232 | Por comprar | Falta |  |
| X05 | Tubo cuadrado de aluminio | 30 × 30 × 2 mm, largo 275 mm | 1 | u | Tramo intermedio del telescopio (J3) | Por comprar | Falta | CAD: CB-411B. Se desliza en el canal 31 × 31 de E2: cinta de PTFE (X06). Ventana 14,5 × 9,4 adelante, muesca 3 × 9,4 atrás y 4 agujeros roscados M3 en la cara de arriba (docs/v7_prismatico.md §5.2) |
| X06 | Cinta de PTFE adhesiva | Ancho ≥ 20 mm | 0.5 | m | Canal 31 × 31 de E2 y buje delantero CB-414B (guías de J3) | Por comprar | Falta |  |
| X07 | Precinto plástico | ≈ 3 mm de ancho | 2 | u | Extremos de la correa de la etapa 1 en la pinza CB-415B | Por comprar | Falta |  |
| X08 | Tubo cuadrado de aluminio | 20 × 20 × 1,5 mm, largo 627 mm | 1 | u | Mástil de las cámaras | Por comprar | Por confirmar | Por ahora no hace falta: soporte provisorio CB-166 (P26b). CAD: CB-152 |
| X09 | Tubo cuadrado de aluminio | 20 × 20 × 1,5 mm, largo 263 mm | 1 | u | Tramo interior del telescopio = E3 (J3) | Por comprar | Falta | CAD: CB-421B. Pasa por el buje delantero CB-414B (20,4 mm) con 0,2 mm de juego |
| X10 | Macho M3 + broca de 2,5 mm |  | 1 | u | Roscar los 4 agujeros de la cara de arriba del tramo intermedio | Por comprar | Falta | Herramienta |

### Piezas impresas

| ID | Componente | Especificación | Cant. | Un. | Uso | Origen | Estado | Notas |
|---|---|---|---|---|---|---|---|---|
| P01 | CB-112 Pata de la base | PETG, ≥ 4 perímetros | 4 | u |  | Impresión 3D | Falta |  |
| P02 | CB-121 Placa fija J1 (1M2A) | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Falta |  |
| P03 | CB-132 Carro del motor de J1 con tensor (37D) | PETG, 5 perímetros, 40 % | 1 | u | Motor 37D + polea T5; corre en 4 colisas | Impresión 3D | Falta | v7.24: reemplaza a CB-131. STL: cad/imprimir/01_Base_J0/CB-132_Soporte_Motor_J1_Tensor.stl |
| P03b | CB-133 Tope del tensor de J1 | PETG, 100 % | 1 | u | Tornillo empujador M5 × 30 del carro | Impresión 3D | Falta | v7.24. STL: cad/imprimir/01_Base_J0/CB-133_Tope_Tensor_J1.stl |
| P04 | CB-143 Caja de electrónica | PETG, 4 perímetros, 20 % | 1 | u | Mega + RAMPS, Sabertooth 2x25, PCA9685, UBEC | Impresión 3D | Por confirmar | Por ahora se imprime el bastidor CB-145 (P04c) en su lugar. v7.24: reemplaza a CB-141 y CB-142; 212 × 106 × 65 mm. STL: cad/imprimir/01_Base_J0/CB-143_Caja_Electronica.stl |
| P04b | CB-144 Tapa de la caja de electrónica | PETG, 4 perímetros | 1 | u | Rejillas y agujeros de un ventilador de 40 mm opcional | Impresión 3D | Por confirmar | Por ahora se imprime el bastidor CB-145 (P04c) en su lugar. v7.24. STL: cad/imprimir/01_Base_J0/CB-144_Tapa_Caja_Electronica.stl |
| P04c | CB-145 Bastidor abierto de la electrónica (se imprime en lugar de la caja) | PLA o PETG, 4 perímetros, 25 % | 1 | u | En lugar de la caja CB-143 + tapa CB-144: solo los separadores del Mega, el Sabertooth 2x25 y el PCA9685 y la base del UBEC | Impresión 3D | Falta | v7.26; elegido el 2026-12-02 para la entrega parcial. ≈ 3 h de impresión (la caja, ≈ 16 h). Mismos separadores y los mismos 4 agujeros M4 al tablero (H05); sin tapa, así que no van los 4 M3 × 10 de la tapa (H03). 2 tirafondos Ø3,5 opcionales en el medio (H36). Imprimir sin soportes. STL: cad/imprimir/01_Base_J0/CB-145_Bastidor_Electronica.stl |
| P05 | CB-201 Plato giratorio con dientes T5 (1M1B) | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Falta |  |
| P06 | CB-210 Torre de cintura (2M1D mod) | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Falta | 318 mm de alto: hay que partirla para la Ender 3 V2 · leva del final de carrera de J1 en la base (v7.13: aprieta el switch con J1 entre −95° y −68°) · v7.13: asiento Ø18 |
| P07 | CB-232 Soporte del imán | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Falta |  |
| P08 | CB-301B Eslabón E2 telescópico | PETG: cubo ≥ 6 perímetros 50 %, manga 4 perímetros 25 % | 1 | u |  | Impresión 3D | Falta | 305 mm de largo: partir en 2 tramos. Alojamiento del final de carrera de J3 en la pared trasera (v7.12). STL: cad/imprimir/10_Variante_B_Telescopico/03_Hombro_E2_J2/CB-301B_Eslabon_E2_v7B_Telescopico.stl |
| P09 | CB-432B Brida de E3 para tubo 20 × 20 | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Falta | Tapón al 100 % de relleno. STL: cad/imprimir/10_Variante_B_Telescopico/04_Prismatico_E3_J3/CB-432B_Brida_E3_Herramienta_20x20.stl |
| P10 | CB-303 Tapa de E2 / soporte AS5600 | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Falta | v7.15: con la oreja del final de carrera de J2. STL: cad/imprimir/03_Hombro_E2_J2/CB-303_Tapa_E2_Soporte_AS5600.stl |
| P11 | CB-305 Buje D8 del hombro | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Falta | Solo la variante B: la cremallera usa el buje CB-311C (v7.23). Mejor en aluminio. STL: cad/imprimir/10_Variante_B_Telescopico/03_Hombro_E2_J2/CB-305_Buje_D8_Hombro.stl |
| P12 | CB-412B Tapón trasero del intermedio con polea 16T | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Falta | Relleno 100 %. STL: cad/imprimir/10_Variante_B_Telescopico/04_Prismatico_E3_J3/CB-412B_Tapon_Trasero_Intermedio_Polea.stl |
| P13 | CB-601 Horquilla U | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Falta |  |
| P14 | CB-602 Porta-servo | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Falta | Ranura para el cable del servo de torsión (v7.3); el cable sale por la muesca de la caja CB-603. STL: cad/imprimir/00_Herramienta/CB-602_Porta_Servo.stl |
| P15 | CB-603 Caja de torsión | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Falta | Ventana para el cable del servo de torsión (v7.4). STL: cad/imprimir/00_Herramienta/CB-603_Caja_Torsion.stl |
| P16 | CB-604 Tapa de la caja | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Falta |  |
| P17 | CB-605 Polea del servo GT2 66 dientes | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Falta | Relleno 100 % |
| P18 | CB-606 Eje hueco con polea GT2 66 dientes | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Falta | Relleno 100 %. Alojamiento doble D para la ventosa en la punta, fondo de 3 mm para el racor N03 y ranura para el seguro H32 (v7.4: punta 2 mm más larga). Imprimir con la polea abajo, sin soportes. STL: cad/imprimir/00_Herramienta/CB-606_Eje_Hueco_Polea.stl |
| P19 | CB-607 Separador del pivote | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Falta |  |
| P20 | Anillo de retención del eje hueco | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Por confirmar | Solo en el .scad: no hace falta con el CAD, donde lo reemplazan el separador P29, la arandela P30 y el seguro H32 |
| P21 | CB-306 Placa soporte del NEMA 17 (J3) | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Falta | Relleno 100 %. Va a E2 (CB-301B) con 4 insertos M3 (H26) |
| P22 | CB-151 Pie del mástil de las cámaras | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Falta | Relleno 100 % |
| P23 | CB-153 Cabezal del mástil | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Por confirmar | Por ahora no: las cámaras van en el soporte provisorio CB-166 (P26b). Relleno 100 %. Orejas del pivote de cabeceo M5 |
| P24 | CB-154 Adaptador del soporte estéreo | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Falta | Relleno 100 %. Une el pivote del cabezal con la base del soporte. STL: cad/imprimir/01_Base_J0/CB-154_Adaptador_Soporte_Estereo.stl v7.27: recortado (sin los topes, placa de 37 × 27); se imprime boca abajo y sin soportes; para el soporte provisorio alcanzan 6 perímetros y 40 % |
| P25 | CB-156 Base del soporte estéreo (StereoVision_03) | PETG, ≥ 4 perímetros | 1 | u |  | Impresión 3D | Falta | Remodelada del STL del usuario con los 4 agujeros para el adaptador ya hechos. STL: cad/imprimir/01_Base_J0/CB-156_Soporte_Estereo_C270_Base.stl |
| P26 | CB-157 Tapa del soporte estéreo | PETG, ≥ 4 perímetros | 2 | u |  | Impresión 3D | Falta | Traba la pinza de cada C270. STL: cad/imprimir/01_Base_J0/CB-157_Soporte_Estereo_C270_Tapa.stl |
| P26b | CB-166 Soporte provisorio de las cámaras (sin mástil) | PLA o PETG, 4 perímetros, 25 % | 1 | u | Por ahora, en lugar del mástil: en el centro del frente del tablero, con el pivote M5 para el adaptador CB-154 | Impresión 3D | Falta | v7.27. 4 tirafondos Ø3,5 × 16 al tablero (H36) y el M5 × 30 + tuerca autoblocante del pivote (H09, H16). Parado sobre la base, sin soportes. STL: cad/imprimir/01_Base_J0/CB-166_Soporte_Camaras_Provisorio.stl |
| P28 | CB-620 Llave de montaje del racor (herramienta) | PETG, 4 perímetros, 50 % | 1 | u | Apretar el racor N03 contra la ventosa desde el lado de la polea | Impresión 3D | Falta | No va en el robot. Hexágono de 12,4 para el racor de 12. STL: cad/imprimir/00_Herramienta/CB-620_Llave_Montaje_Racor.stl |
| P29 | CB-621 Separador del eje hueco | PETG, 100 % | 1 | u | Entre el cubo de la polea del eje y el rodamiento 6806 de la tapa | Impresión 3D | Falta | Ø30,4 / Ø33,4 × 4,5. STL: cad/imprimir/00_Herramienta/CB-621_Separador_Eje_Hueco.stl |
| P30 | CB-622 Arandela del seguro del eje hueco | PETG, 100 % | 1 | u | Entre el rodamiento 6806 del piso y el seguro H32 | Impresión 3D | Falta | Ø30,3 / Ø33,4 × 1. STL: cad/imprimir/00_Herramienta/CB-622_Arandela_Seguro_Eje.stl |
| P32 | CB-161 Poste del final de carrera de J1 | PETG, ≥ 4 perímetros | 1 | u | Final de carrera de J1 bajo el borde de la torre | Impresión 3D | Falta | Parado sobre la base. STL: cad/imprimir/01_Base_J0/CB-161_Soporte_Final_Carrera_J1.stl |
| P33 | CB-162 Placa del final de carrera de J0 | PETG, ≥ 4 perímetros | 1 | u | Final de carrera de J0 bajo el tablero (provisoria: falta definir el riel) | Impresión 3D | Falta | Plana sobre la cama. STL: cad/imprimir/01_Base_J0/CB-162_Soporte_Final_Carrera_J0.stl |
| P35 | CB-413B Soporte de la polea delantera | PETG, 100 % | 1 | u |  | Impresión 3D | Falta | Sobre la punta delantera del intermedio. STL: cad/imprimir/10_Variante_B_Telescopico/04_Prismatico_E3_J3/CB-413B_Soporte_Polea_Delantera.stl |
| P36 | CB-414B Buje delantero del intermedio | PETG, 100 % | 1 | u |  | Impresión 3D | Falta | Mejor en PTFE o UHMW mecanizado. STL: cad/imprimir/10_Variante_B_Telescopico/04_Prismatico_E3_J3/CB-414B_Buje_Delantero_Intermedio.stl |
| P37 | CB-415B Pinza de la correa de la etapa 1 | PETG, 100 % | 1 | u |  | Impresión 3D | Falta | Une el intermedio con la correa del motor. STL: cad/imprimir/10_Variante_B_Telescopico/04_Prismatico_E3_J3/CB-415B_Pinza_Correa_Etapa1.stl |
| P38 | CB-422B Buje trasero del interior con pinza 2:1 | PETG, 100 % | 1 | u |  | Impresión 3D | Falta | Patines de 25,6 mm: el interior entra por atrás. STL: cad/imprimir/10_Variante_B_Telescopico/04_Prismatico_E3_J3/CB-422B_Buje_Trasero_Interior_Pinza_2a1.stl |
