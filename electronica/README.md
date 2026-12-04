# Electrónica de CitriBot

Este documento define el circuito completo: qué se conecta con qué, con qué cable, con qué ajustes y dónde va cada componente. Los pines de acá son la referencia; `firmware/include/config.h` todavía no los tiene (ver [Pendiente](#8-pendiente)).

![Esquema de conexiones](imagenes/esquema_conexiones.png)

Versión vectorial: [esquema_conexiones.svg](imagenes/esquema_conexiones.svg). Las dos imágenes salen de [imagenes/diagramas.py](imagenes/diagramas.py) (`python electronica/imagenes/diagramas.py electronica/imagenes`).

> **220 V.** Cableá la fuente siempre desenchufada, con ficha de 3 patas y la tierra al borne ⏚ de la fuente. Si la fuente no trae tapa de bornes, cubrilos antes de enchufar. Nunca toques la fuente enchufada, aunque esté apagada.

## 1. Componentes y dónde va cada uno

| Componente | BOM | Dónde va | Fijación |
|---|---|---|---|
| Arduino Mega 2560 + RAMPS 1.4 | E01, E02 | bastidor CB-145 | 6 × M3 × 8 autorroscante (H02), separadores de 9 |
| Sabertooth 2x25 | E04 | bastidor CB-145 | 4 × M3 × 8 autorroscante (H02), separadores de 8 |
| PCA9685 | E08 | bastidor CB-145 | 4 × M2,5 × 8 autorroscante (H35), separadores de 8 |
| UBEC 6 V 5 A | A02 | bastidor CB-145 | entre 4 topes, con precinto |
| A4988 (J3) | E03 | zócalo X de la RAMPS | con disipador |
| TB6600 (J0) | E05 | junto al riel de J0 (el riel no está definido todavía) | – |
| Fuente 12 V, fusible general, relé, caja de fusibles, barra negativa | A01 y nuevos | tablero, cerca de la salida −y del bastidor (sin pieza en el CAD todavía) | – |
| Parada de emergencia (hongo) | nuevo | borde del tablero, a mano del operador y fuera del alcance del brazo | – |
| AS5600 | S01 | tapa de E2, CB-303 | 4 × M3 × 6 (H01) |
| Final de carrera J0 | S04 | placa CB-162, bajo el tablero | 2 × M2 × 10 autorroscante (H33) |
| Final de carrera J1 | S04 | poste CB-161, bajo el borde de la torre | 2 × M2 × 12 + tuerca (H34) |
| Final de carrera J2 | S04 | oreja de la tapa CB-303 | – |
| Final de carrera J3 | S04 | escuadra CB-307, en el canal de E2 | 2 × M2 × 10 |
| MPS20N0040D + HX710B | S03 | en la línea de vacío, entre la ventosa y la electroválvula (con una T) | – |
| Bomba de vacío y electroválvula | N05, N06 | por definir, con la línea de vacío | – |
| Notebook | – | fuera del robot, con cable USB A–B de ≤ 2 m | – |

Componentes nuevos que todavía no están en la BOM:

| Componente | Cantidad | Para qué |
|---|---|---|
| Relé de auto 12 V 40 A (30 / 87 / 85 / 86) con zócalo | 1 | corta los 12 V de todos los motores |
| Hongo de emergencia NC con traba (gira para soltar), 22 mm | 1 | en serie con la bobina del relé |
| Portafusible en línea + fusible de cuchilla de 20 A | 1 | fusible general |
| Caja de fusibles de cuchilla de 6 vías + fusibles de 15, 5, 5 y 3 A | 1 | F1 a F4 (2 vías libres) |
| Barra o bornera de masa | 1 | todas las masas |
| Diodo 1N4007 | 3 | bomba, electroválvula y bobina del relé (si no trae diodo) |
| Capacitor electrolítico 1000 µF 16 V | 1 | V+ del PCA9685 (servos) |
| Capacitor electrolítico 2200 µF 25 V, bajo ESR | 1 | B+ / B− del Sabertooth (frenado regenerativo) |
| Cable de 2,5 / 1,5 / 0,75 / 0,5 / 0,35 mm², cable de señal, punteras, Dupont | – | ver [lista de cables](#5-lista-de-cables) |

## 2. Ubicación en el bastidor CB-145

![Ubicación de las placas en el bastidor CB-145](imagenes/ubicacion_bastidor.png)

Coordenadas en mm, en el marco del bastidor. En el tablero (marco del árbol) son x + 14, y − 145. El +y apunta a J1 (el brazo). El bastidor se imprime en lugar de la caja CB-143 + tapa CB-144.

| Placa | Posición | Notas |
|---|---|---|
| Mega + RAMPS | esquina en (−100, −46); placa de 101,52 × 53,34 | USB y jack hacia −x. La bornera de 12 V y D8–D10 de la RAMPS quedan del lado del USB. |
| Sabertooth 2x25 | centro en (47,5, 0); placa de 65 × 80 | agujeros a ± 22,225 en x y ± 28,575 en y |
| PCA9685 | esquina en (−98, 18); placa de 62,7 × 25,3 | tira de servos hacia +y |
| UBEC | x −32 … 13, y 19 … 44 | – |
| Bastidor al tablero | 4 × M4 en (−102,5, −44,5), (−102,5, 42,5), (80,5, −44,5) y (80,5, 42,5) | 2 tirafondos Ø3,5 × 16 opcionales en (47,5, −47) y (47,5, 45) (H36) |

Salidas de cables:

| Salida | Qué pasa |
|---|---|
| −x (y −17 … 0) | USB del Mega a la notebook. El jack del Mega (y −45 … −31) no se usa. |
| +y (x −30 … 40), hacia J1 | mazo del brazo: motor 5840, AS5600 y final de J2; motor y final de J3; los 2 servos |
| −y, cerca de x 55 | 12 V de F1, F2 y F3 desde la caja de fusibles; cables a la bomba y la electroválvula |
| paso de cables del tablero (x 2 … 14, y −22 … 6) | por debajo del tablero: motor y encoder de J1, final de J0, señales del TB6600 |

Separá los cables de potencia (motores, 12 V) de los de señal (encoder, I2C, finales). Trenzá cada par de motor y cada par señal + GND de los cables largos.

## 3. Alimentación

220 V → fuente de 12 V → fusible general de 20 A → relé (30 → 87) → caja de fusibles → cada placa. Todas las masas van a la barra negativa.

- **Fuente:** 12 V conmutada, 20 A recomendado (240 W), 15 A mínimo. Pico estimado: 37D y 5840 arrancando juntos, más los paso a paso, los servos y la bomba.
- **Parada de emergencia:** 12 V (después del fusible general) → hongo NC → borne 86 del relé; borne 85 → barra negativa. Apretar el hongo abre la bobina y el relé corta los 12 V de todo lo que está después de la caja de fusibles. Si el relé no trae diodo ni resistencia, poné un 1N4007 entre 86 (cátodo, raya) y 85.
- **Con la parada apretada**, el Mega sigue alimentado por el USB: el firmware tiene que arrancar con los drivers deshabilitados y no mover nada hasta que la notebook lo pida. Los paso a paso quedan sin torque de retención.

| Fusible | Valor | Alimenta | Cable |
|---|---|---|---|
| general | 20 A | todo, a la salida de la fuente | 2,5 mm² (14 AWG) |
| F1 | 15 A | Sabertooth B+ (J1 y J2) | 1,5 mm² (16 AWG) |
| F2 | 5 A | RAMPS, entrada de 5 A: A4988 de J3, salidas D9 y D10 y el Vin del Mega | 0,75 mm² (18 AWG) |
| F3 | 5 A | entrada del UBEC 6 V | 0,75 mm² (18 AWG) |
| F4 | 3 A | VCC del TB6600 | 0,75 mm² (18 AWG) |

- La entrada de 11 A de la RAMPS (solo D8) no se usa.
- F2 lleva el A4988, la bomba y la electroválvula: elegí una bomba de ≤ 2 A. Si consume más, va con un módulo MOSFET (E07) en una vía propia de la caja de fusibles.
- El diodo D1 de la RAMPS queda puesto: con 12 V el Mega también toma Vin de la RAMPS y sigue andando si se desenchufa el USB.
- No conectes el 5 V del Sabertooth ni la salida del UBEC al 5 V del Mega.
- **Frenado regenerativo:** al frenar, el Sabertooth devuelve energía a la fuente y puede subirle la tensión. Usá rampas de aceleración y frenado en el firmware y poné el capacitor de 2200 µF 25 V en B+ / B− (+ a B+).

## 4. Pines del Mega (RAMPS 1.4)

| Función | Pin | Dónde se toma en la RAMPS | Modo |
|---|---|---|---|
| J3 STEP / DIR / EN | D54 / D55 / D38 | zócalo X (A4988) | salida; EN en LOW = habilitado |
| J0 STEP / DIR / EN (TB6600) | D60 / D61 / D56 | zócalo Y vacío, con Dupont | salida; EN en HIGH = TB6600 deshabilitado |
| Encoder J1, canal A | D2 | S del conector X+ | entrada con interrupción |
| Encoder J1, canal B | D3 | S del conector X− | entrada con interrupción |
| Final J0 / J1 | D14 / D15 | S de Y− / Y+ | INPUT_PULLUP; HIGH = apretado o cable cortado |
| Final J2 / J3 | D18 / D19 | S de Z− / Z+ | INPUT_PULLUP; HIGH = apretado o cable cortado |
| Sabertooth S1 | D16 (TX2) | AUX-4 | Serial2, 9600 baudios |
| HX710B OUT / SCK | D23 / D25 | AUX-4 | entrada / salida |
| I2C SDA / SCL | D20 / D21 | cables soldados en los agujeros de D20 y D21 de la RAMPS | I2C, 100 kHz |
| Bomba | D10 | bornera D10 (MOSFET a 12 V) | salida, admite PWM |
| Electroválvula | D9 | bornera D9 (MOSFET a 12 V) | salida |
| Notebook | USB (Serial) | conector USB-B del Mega | 115200 baudios |

Los finales ocupan Serial1 (D18 y D19) y Serial3 (D14 y D15), por eso el Sabertooth va en Serial2. Las interrupciones D18 a D21 también están ocupadas, por eso el encoder va en D2 y D3.

## 5. Lista de cables

Los colores del encoder son los del motor Pololu 37D; si el motor es un clon, verificalos con su hoja de datos antes de conectar.

| N.º | Desde | Hasta | Cable | Nota |
|---|---|---|---|---|
| W01 | ficha 220 V (L, N, tierra) | fuente L, N, ⏚ | cordón 3 × 1 mm² | ver la nota de 220 V |
| W02 | fuente V+ | fusible general 20 A | 2,5 mm² rojo | – |
| W03 | fusible general | relé 30 | 2,5 mm² rojo | – |
| W04 | relé 87 | entrada de la caja de fusibles | 2,5 mm² rojo | – |
| W05 | fuente V− | barra negativa | 2,5 mm² negro | – |
| W06 | fusible general (lado del relé) | hongo NC | 0,5 mm² | – |
| W07 | hongo NC | relé 86 | 0,5 mm² | – |
| W08 | relé 85 | barra negativa | 0,5 mm² negro | – |
| W09 | F1 | Sabertooth B+ | 1,5 mm² rojo | – |
| W10 | Sabertooth B− | barra negativa | 1,5 mm² negro | – |
| W11 | F2 | RAMPS 5 A + | 0,75 mm² rojo | – |
| W12 | RAMPS 5 A − | barra negativa | 0,75 mm² negro | – |
| W13 | F3 | UBEC entrada + | 0,75 mm² rojo | – |
| W14 | UBEC entrada − | barra negativa | 0,75 mm² negro | – |
| W15 | F4 | TB6600 VCC | 0,75 mm² rojo | – |
| W16 | TB6600 GND | barra negativa | 0,75 mm² negro | – |
| W17 | UBEC salida + / − | PCA9685 bornera V+ / GND | 0,75 mm² | capacitor de 1000 µF en la bornera |
| W20 | Sabertooth M1A / M1B | 37D (J1) rojo / negro | 0,75 mm², par trenzado | si gira al revés, invertí los dos |
| W21 | Sabertooth M2A / M2B | 5840 (J2) | 0,75 mm², par trenzado | – |
| W22 | conector de motor X de la RAMPS | NEMA 17 de J3 (4 hilos) | 0,35 mm² | – |
| W23 | TB6600 A+ / A− / B+ / B− | 17HS2408 de J0 | 0,35 mm² | medí los pares con el multímetro |
| W24 | bornera D10 + / − | bomba + / − | 0,5 mm² | 1N4007 en paralelo con la bomba, raya al + |
| W25 | bornera D9 + / − | electroválvula + / − | 0,5 mm² | 1N4007 en paralelo, raya al + |
| W26 | PCA9685 canal 0 / canal 1 | MG996R J4 / J5 | prolongador de servo de 0,35 mm² | marrón GND, rojo V+, naranja señal |
| W30 | zócalo Y: STEP, DIR, EN, GND | TB6600 PUL+, DIR+, ENA+ y PUL− / DIR− / ENA− juntos | 4 hilos de señal | ver el zócalo en la [sección 6](#6-ajustes-de-cada-placa) |
| W31 | conectores X+ / X− | encoder del 37D | 4 hilos de señal, blindado si es largo | amarillo A → S de X+; blanco B → S de X−; azul Vcc → + de X+; verde GND → − de X+ |
| W32 | Y− (S y −) | final de J0 | 2 hilos | común → −, NC → S |
| W33 | Y+ (S y −) | final de J1 | 2 hilos | común → −, NC → S |
| W34 | Z− (S y −) | final de J2 | 2 hilos | común → −, NC → S |
| W35 | Z+ (S y −) | final de J3 | 2 hilos | común → −, NC → S |
| W36 | AUX-4: D16 y GND | Sabertooth S1 y 0V | 2 hilos | – |
| W37 | AUX-4: 5 V, GND, D23, D25 | HX710B VCC, GND, OUT, SCK | 4 hilos | – |
| W38 | D20, D21, 5 V, GND del Mega | PCA9685 SDA, SCL, VCC, GND (header de un lado) | 4 hilos | OE y V+ del header sin conectar |
| W39 | PCA9685 GND, SCL, SDA, VCC (header del otro lado) | AS5600 GND, SCL, SDA, VCC | 4 hilos trenzados | **nunca el V+ del header (6 V)**; DIR del AS5600 → GND |
| W40 | notebook | USB-B del Mega | USB A–B, ≤ 2 m | lejos de los cables de motor |

Secciones: 2,5 mm² = 14 AWG, 1,5 mm² = 16 AWG, 0,75 mm² = 18 AWG, 0,5 mm² = 20 AWG, 0,35 mm² = 22 AWG; las señales, de 24 a 26 AWG. Poné punteras en todos los cables que van a borneras de tornillo.

Finales de carrera: el pin + (5 V) del conector no se usa. Nunca conectes el switch entre + y −, porque cortocircuita los 5 V del Mega.

## 6. Ajustes de cada placa

**A4988 (J3, zócalo X)**
- Los 3 jumpers MS1, MS2 y MS3 debajo del zócalo X puestos: 1/16 de paso.
- Corriente ≈ 1,2 A con disipador. Vref = 8 × Rs × I: con Rs = R050 son 0,48 V; con R068, 0,65 V; con R100, 0,96 V (Rs está escrita en las resistencias junto al chip).
- Ajustá el Vref con 12 V puestos y el motor conectado. Nunca conectes ni desconectes un motor con el driver alimentado: se quema el A4988.
- Con la cremallera: π × 18 = 56,55 mm por vuelta del piñón, o sea 200 × 16 / 56,55 ≈ 56,6 pasos por mm.

**Zócalo Y (para el TB6600)**
- Sin driver y sin jumpers. La fila de 8 del lado de los jumpers MS es la de lógica: EN, MS1, MS2, MS3, RST, SLP, STEP, DIR. La otra fila es VMOT, GND, 2B, 2A, 1A, 1B, VDD, GND.
- Tomá EN, STEP y DIR de la fila de lógica y el GND de al lado de VDD. No toques VMOT: tiene 12 V.

**TB6600 (J0)**
- Corriente 0,5 A y 8 micropasos (1600 pasos por vuelta), con los switches según la tabla impresa en el driver.
- Entradas en cátodo común: PUL−, DIR− y ENA− a GND; PUL+, DIR+ y ENA+ a D60, D61 y D56.
- Pulsos de STEP de ≥ 5 µs y DIR estable ≥ 5 µs antes del primer pulso.

**Sabertooth 2x25**
- DIP: 1 y 2 en OFF (serie por paquetes), 3 en ON (sin corte de litio: va con fuente), 4, 5 y 6 en ON (dirección 128). Confirmalo con el DIP Switch Wizard de Dimension Engineering.
- 9600 baudios, con autobaud (0xAA) al arrancar. Con la librería Sabertooth de Dimension Engineering: `Serial2.begin(9600); Sabertooth ST(128, Serial2); ST.autobaud();`.
- Configurá el timeout serie (`ST.setTimeout`) para que los motores paren si el Mega deja de mandar comandos, y una rampa (`ST.setRamping`).
- M1 = J1 (37D), M2 = J2 (5840).

**Encoder del 37D (J1)**
- 64 cuentas por vuelta del motor con los dos flancos de los dos canales: ≈ 5760 por vuelta de la salida con 90:1 (confirmar la reducción, ver M01 en la BOM).
- Interrupción en D2 y D3, en los dos flancos.

**PCA9685**
- Dirección 0x40 (sin puentes soldados), 50 Hz para los servos.
- Canal 0 = J4 (muñeca), canal 1 = J5 (torsión).
- Centrá los servos (1500 µs) antes de montar los horns.

**UBEC:** si tiene selector, en 6 V. Medí la salida antes de conectarla al PCA9685.

**AS5600 (J2):** dirección fija 0x36, VCC a 5 V, DIR a GND, PGO sin conectar. El cable hasta E2 es largo para I2C: trenzado, a 100 kHz. Si da errores, bajá a 50 kHz o agregá pull-ups de 2,2 kΩ en SDA y SCL.

**HX710B:** VCC a 5 V. Lectura por OUT (D23) con pulsos en SCK (D25).

## 7. Armado y primera prueba

Hacé los pasos en orden, con la parada de emergencia a mano. Poné y sacá los fusibles siempre con el hongo apretado.

1. Imprimí el bastidor CB-145 y atornillá el Mega, el Sabertooth y el PCA9685 a sus separadores. Poné cinta aislante sobre el conector USB del Mega: la bornera de 12 V de la RAMPS queda justo encima.
2. Encastrá la RAMPS sobre el Mega y soldá los cables de D20 y D21. Poné los 3 jumpers del zócalo X y el A4988 con disipador, con la orientación de la serigrafía.
3. Cableá la potencia (W01 a W16) sin fusibles en la caja. Enchufá y medí 12,0 V en la entrada de la caja de fusibles.
4. Probá la parada: con el hongo apretado, 0 V en la caja de fusibles; al soltarlo, 12 V.
5. Poné F3, soltá el hongo y medí 6 V a la salida del UBEC. Recién ahí conectá W17 y el capacitor.
6. Conectá el Mega por USB y cargá un programa de prueba. Con un escáner I2C tienen que aparecer 0x36 (AS5600), 0x40 y 0x70 (PCA9685).
7. Finales: en reposo LOW; apretados, HIGH; con el cable desconectado, HIGH.
8. Encoder: girá el eje del 37D a mano y verificá que cuenta en los dos sentidos.
9. Poné F2 y ajustá el Vref del A4988 (con el motor de J3 ya conectado). Mové J3 despacio y verificá el sentido.
10. Poné F4 y probá J0 a baja velocidad.
11. Poné F1. Con el brazo libre, mandá velocidades bajas al Sabertooth y verificá el sentido de J1 y J2 contra el encoder y el AS5600.
12. Probá los servos, la bomba y la electroválvula.

## 8. Pendiente

- Elegir la fuente (A01: 12 V 20 A), la bomba (N05, ≤ 2 A) y la electroválvula (N06).
- Pasar los pines de la [sección 4](#4-pines-del-mega-ramps-14) a `firmware/include/config.h`. `J3_PASOS_POR_MM` sigue con el telescópico (40) y con la cremallera es ≈ 56,6.
- Agregar a la BOM los componentes nuevos de la [sección 1](#1-componentes-y-dónde-va-cada-uno). E07 (módulos MOSFET) no hace falta si la bomba es de ≤ 2 A, y E06 (ProtoScrew Shield) no se usa.
- Ubicar en el CAD la fuente, el relé, la caja de fusibles y la barra negativa en el tablero, y el TB6600 cuando se defina el riel.
- Confirmar el DIP del Sabertooth con el DIP Switch Wizard, la reducción y los colores del encoder del 37D, y que el I2C ande con el cable largo hasta el AS5600.
