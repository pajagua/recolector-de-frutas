# CitriBot – Ensamblaje mecánico (SolidWorks)

> **En el repo**: esta carpeta es la copia de `Desktop\CitriBot_Ensamblaje`. Las rutas a `Desktop\...` de abajo son de dónde salieron los modelos originales. No se incluyen `Cambios\` (modelos originales de electrónica), `Ensamblaje1.glb` ni el STEP duplicado `Ensemblaje1.step`. La lista de materiales está en [bom/BOM.md](../../bom/BOM.md).

Ensamblaje completo del brazo **CitriBot** (Robótica 1, FIUNA 2026-S2), **con la herramienta** (muñeca + torsión + ventosa) montada en el extremo de E3.
Combina cuatro fuentes:

| Tramo | Origen | Qué se usa |
|---|---|---|
| Base y articulación 1 (cintura, J1) | **BCN3D Moveo** (`Desktop\BCN3D-Moveo-master`) | tablero y patas, lazy susan (`Rotary Plate`), plato dentado `1M1B`, eje M8, tornillería |
| Eslabón de cintura (torre) | **Diseño del usuario** `Desktop\2M1D.STEP` | Torre `2M1D` (derivada de `E1` del Rx-rcp-003), adaptada al motor 5840 |
| Hombro (J2) | **Rx-rcp-003** (`Proyecto\3D\Rx-rcp-003`) | cubo de `E2` |
| Prismático (J3), v7B telescópico (oficial de la v7.12 a la v7.24; alternativa desde la v7.25) | **Diseño nuevo** (`08_Scripts_API_SolidWorks\V7.cs`, `Tele.cs`) | E2 con manga corta, telescopio 2:1 de dos tubos de aluminio (30 × 30 y 20 × 20), brida, tapones, bujes y pinzas impresos, NEMA 17 + correas GT2 |
| Prismático (J3), cremallera (v7.14; el que se está armando) | **Diseño nuevo** (`Alternativas.cs`) | E2-C de 470 mm (en 3 piezas), un tubo de 440 mm (30 × 30 × 2 o 31,75 × 31,75 × 1,5) con 2 tramos de cremallera m1, piñón de 18 dientes en el NEMA 17; mástil de las cámaras detrás del tablero |
| Herramienta | **Diseño del usuario** (`09_Herramienta\Ensamblaje.step`) | horquilla U, porta-servo, caja de torsión, 2 × MG996R, polea, eje hueco, rodamientos, ventosa |
| Electrónica | **Modelos del usuario** (`Cambios\`) y modelos simples nuevos | Arduino Mega 2560, RAMPS 1.4, A4988, AS5600; Sabertooth 2x25, PCA9685, UBEC 6 V, microswitch y C270 (nuevos) |

Motores:
- **Cintura J1**: motorreductor **37D 90:1 con encoder 64 CPR** (37Dx70.1L), con la correa T5 del BCN3D.
- **Hombro J2**: motorreductor sinfín-corona **5840** (12 V, 12 rpm) en *direct drive*, con un **AS5600** que mide el ángulo real de E2. Modelado según el plano del vendedor (§6.2).
- **Prismático J3** (cremallera, el que se está armando): **NEMA 17** vertical sobre el cubo de E2 (placa CB-306) con un **piñón m1 de 18 dientes** que mueve las 2 cremalleras atornilladas arriba del tubo: π × 18 = **56,5 mm por vuelta**. Driver A4988. Carrera **340 mm**.
- **Prismático J3 de la variante B** (alternativa, telescópico 2:1): **NEMA 17** vertical sobre el cubo de E2 (placa CB-306) con **correa GT2** (polea de 20 dientes) que mueve el tramo intermedio 40 mm por vuelta; un multiplicador 2:1 lleva el tramo interior (E3) al doble: **80 mm por vuelta en la brida**. Driver A4988. Carrera **340 mm** (170 + 170): con la ventosa alineada con el brazo, el labio va de 227.8 a 567.8 mm del eje J2 y cubre la esfera de trabajo ([docs/espacio_de_trabajo.md](../../docs/espacio_de_trabajo.md)). Detalle y montaje: [docs/v7_prismatico.md](../../docs/v7_prismatico.md) §3 y §5.2.

Todo está hecho en **SolidWorks 2026** (plantillas Z-arriba). Archivos principales, en esta carpeta:

- **`CB-000C_CitriBot_v7C_Cremallera.SLDASM`**: el diseño que se está armando, un solo tubo de **30 × 30 × 2** movido por **cremallera y piñón**, con el mástil de las cámaras fuera del barrido de la cola (§6.19).
- **`CB-000T_CitriBot_Cremallera_Tubo31.75.SLDASM`** (v7.23): el mismo para el tubo de aluminio de **31,75 × 31,75 × 1,5** (1¼"), el que se consigue (§6.20).

La **variante B** (prismático telescópico 2:1, oficial de la v7.12 a la v7.24) queda como alternativa en `10_Variante_B_Telescopico\CB-000_CitriBot_Ensamblaje_General.SLDASM`. La variante A (correa) se borró en la v7.15; está en el historial de git. Lo que ya no se usa está en `_basurero\`, en la raíz del repo (§5).

![Conjunto (cremallera)](06_Imagenes/CB-000C_trimetric.png)

---

## Historial de cambios

| Versión | Cambios |
|---|---|
| v1 (2026-10-17) | Primer ensamblaje: base BCN3D + torre 2M1D + brazo Rx-rcp-003. AS5600 en un soporte fijo e imán en TE2. |
| **v2 (2026-10-17)** | **La tapa de E2 es ahora el soporte del AS5600** (CB-303) y los cables van por dentro de E2. **El imán pasa al soporte fijo** (CB-232). **Bandeja de electrónica abierta** (CB-140/141) con Mega + RAMPS + A4988 y Sabertooth, en lugar de la caja del BCN3D. **NEMA 14 del BCN3D** en lugar del motor DC del prismático. Se usa el modelo real del AS5600. |
| **v3 (2026-10-17)** | **Sin errores ni advertencias** en el ensamblaje: venían de los modelos de electrónica. Arduino Mega reconvertido a sólido sin historial; Sabertooth importado desde su STEP. **RAMPS reemplazada por el STEP** `Shield Ramps 1.4.stp` (en lugar del STL) y A4988 en su zócalo real. El soporte CB-232 y el AS5600 quedan como en v2. |
| **v4 (2026-10-17)** | **Herramienta agregada** (CB-600, desde `09_Herramienta\Ensamblaje.step`) en el extremo de E3, como un bloque rígido dentro de CB-400. |
| **v5 (2026-10-17)** | **Colores realistas en los componentes comprados** (las piezas impresas no se tocaron): tornillos Allen pavonados, tuercas y arandelas cincadas, rodamientos de acero, polea de aluminio, imán niquelado, Sabertooth con PCB verde, disipador de aluminio y condensadores negros, AS5600 azul, ventosa de goma negra con racor metálico, MG996R negros, horns de aluminio. La RAMPS, el Mega, el A4988, el NEMA 14 y los motores 37D/5840 ya tenían colores realistas. |
| **v7.29 (2026-12-03)** | **Tubo de E3 impreso también para el tubo de 31,75** (pedido del usuario: tener las dos opciones): `CB-401TP1` + `CB-401TP2` en `04_Prismatico_E3_J3/Tubo_31.75/` (`TuboT.cs`). Es el de 30 con 31,75 por fuera, centrado en (y −0,875, z 0) como CB-401T: la cara de arriba sigue en y 15 (cremallera, resaltes y pilotos iguales), encastres de 28,75 × 22 para los tapones de 28,5 de CB-402T y CB-403T, pasadores en x 5 y −415, paredes de 4. En la unión, el tramo delantero tiene el encastre de 22 × 22 del de 30, así la espiga es la misma; los 2 M3 × 30 quedan donde estaban (rebaje de 0,875 sobre el avellanado y tuerca 0,875 más adentro) y nada sobresale del 31,75. **Verificado:** los 6 pilotos Ø2,5 de los dos tubos impresos (30 y 31,75) coinciden con los agujeros Ø3,4 de las dos cremalleras CB-431C medidos en el CAD (x −390, −318,89, −247,79, −207,79, −136,68, −65,58; z 2; `VerAgujeros.cs`). Con CB-300T, las placas CB-308C, la torre y el 5840 aparecen los mismos choques que con el tubo de aluminio en q3 = 0, 54π y 108π (la palanca del final de carrera apretada por el tapón en q3 = 0 y un roce de 0,02 mm³ de un diente con el piñón): nada nuevo, y nada entre las piezas de E3. Placas de OrcaSlicer: 5 h 13 min + 4 h 32 min. |
| **v7.28 (2026-12-03)** | **El tubo de E3 impreso vuelve como tubo provisorio** (pedido del usuario): CB-401P1 + CB-401P2 salen de `_basurero/` a `04_Prismatico_E3_J3/Tubo_30x30/` (va con el E2 de 30 × 30). Placas de OrcaSlicer listas en `cad/imprimir`: capa de 0,32, 4 paredes y 100 %, sin soportes, 5 h 06 min + 4 h 14 min (con la configuración de siempre, 16 h 26 min; con 20 % gyroid se ahorra poco y queda más flexible). |
| **v7.27 (2026-12-03)** | **Soporte provisorio de las cámaras CB-166, sin mástil y lo más bajo posible**, en el centro del frente del tablero (pedido del usuario: apoyado en la base y con la cámara apuntando un poco hacia arriba). Las orejas del pivote M5 del cabezal CB-153 salen directo de la base (pivote a 20 mm del tablero), así se usan el adaptador CB-154, el soporte StereoVision_03 y las C270 como en el mástil; las cámaras se inclinan de horizontal a unos 45° hacia arriba (lentes a 7,8 cm del tablero horizontales). Módulo `CB-150P` (a 15°). Verificado leyendo CB-000C sin moverlo, con las cámaras a 0°, 30° y 45°: nada contra la base y **0 choques** en toda la vuelta de J1 con J2 de −45° a +45° y q3 de 0 a 340, también en barridos finos del frente (con el módulo 10 mm más alto) y de la cintura (J1 cada 2°). La primera versión, con las lentes a 15 cm, chocaba con la herramienta a J2 = −45°. A pedido del usuario, el adaptador CB-154 se recortó: sin los topes de las puntas y con la placa del ancho de la placa del medio de CB-156 (37 × 27 en lugar de 121 × 37); así se imprime boca abajo y sin soportes. Placa lista para OrcaSlicer con el bastidor y las piezas de las cámaras (`cad/imprimir`). Script `SoporteCam.cs` (modos `pieza`, `asm` y `ver`; `CAM_PITCH` cambia la inclinación). |
| **v7.26 (2026-12-02)** | **Bastidor abierto de la electrónica CB-145**, alternativa a la caja CB-143 + tapa CB-144 para imprimir en ≈ 3 h en lugar de ≈ 16 h con la configuración de OrcaSlicer del grupo (laminado por línea de comandos con la configuración del proyecto abierto, que da lo mismo que Orca). Tiene solo los separadores de la caja (mismos lugares, alturas y pilotos: las placas no se mueven), la base del UBEC y un marco de barras de 8 × 3 con los mismos 4 agujeros M4 al tablero; sin tapa. Contra los componentes de CB-140 toca lo mismo que la caja. En la caja, las ranuras del precinto del UBEC quedaron debajo del UBEC; en el bastidor van por afuera (§9). Script `Bastidor.cs` (modos `pieza` y `ver`). |
| **v7.25 (2026-12-02)** | **Carpetas reorganizadas por subsistema** (lo pidió el usuario). Cada pieza está en la carpeta de su eslabón: lo del hombro en `03_Hombro_E2_J2`, lo del prismático en `04_Prismatico_E3_J3` y lo de la base (también el mástil de la cremallera) en `01_Base_J0`; lo que depende del tubo, en `Tubo_30x30\` o `Tubo_31.75\`, y las piezas de prueba en `03_Hombro_E2_J2\Pruebas\`. Se vaciaron y borraron `11_v7B_Prismatico_Telescopico`, `13_Brazo_Solo`, `14_Prismatico_Alternativas` y `15_Cremallera_Tubo_31.75`. La **variante B** (telescópica) queda como alternativa en `10_Variante_B_Telescopico\`, con sus subcarpetas por subsistema (con CB-000, CB-100, CB-150, CB-151, CB-305 y el brazo solo CB-001). **Lo que ya no se usa** pasó a `_basurero\`, en la raíz del repo y con la misma ruta, para decidir qué borrar: CB-131, CB-141, CB-142, CB-510, CB-617, el tubo impreso CB-401P1/P2 y los STEP de la v7.16 (viejos). Las referencias de los ensamblajes se corrigieron con `ReplaceReferencedDocument` sobre los archivos cerrados (67 referencias, sin fallos). Verificado: CB-000C, CB-000T, CB-000 y CB-001 (B), CB-450C y CB-450B, 140 documentos sin problemas. Los STL de `cad/imprimir` tienen la misma estructura. Los scripts de `08_Scripts_API_SolidWorks` siguen con las rutas viejas (§10). |
| **v7.24 (2026-12-02)** | **Montaje en el tablero, rehecho (el tablero todavía no está cortado).** **Motor de J1**: el soporte CB-131 (dos paredes y 4 × M4 en colisas que solo sostenían por roce) pasa a ser un **carro cerrado CB-132** (60 × 64 × 60, paredes de 5) que corre en 4 colisas de 10 mm con 4 × M5 al tablero, más un **tope fijo CB-133** con un tornillo M5 × 30 empujador y contratuerca: la correa tira del carro hacia J1 y el tornillo lo sostiene a compresión. Distancia entre ejes de 138,4 a 148,4 mm (correas T5 cerradas de 590 a 605). Motor con 6 × M3 × 6 en cajeados de 2 mm (la cabeza ya no queda a 0,3 del cubo de la polea). **Electrónica**: caja cerrada **CB-143** con tapa **CB-144** (196 × 100 × 68) para el Mega + RAMPS (A4988), el **Sabertooth 2x25** (el del laboratorio, modelo simple CB-518, agujeros de 44,45 × 57,15), el PCA9685 y el **UBEC 6 V** (CB-519, con precinto); 4 × M4 al tablero desde adentro, USB y jack del Mega por −x, mazo del brazo por +y con 2 anclajes de precintos, 12 V por −y, cables del motor de J1 y del final de J0 por un paso en el piso. Separadores del Mega con el **patrón oficial de agujeros**: el modelo CB-507 está agrandado ≈ 4 % y sus agujeros no coinciden con el Mega real (la bandeja vieja CB-141 seguía al modelo). Ya no se usan CB-131, CB-141, CB-142 ni el modelo del Sabertooth 2x60 (CB-510). **Tablero CB-111**: agujeros nuevos (ranura del motor, 6 × M5 del carro y del tope, 4 × M4 y paso de cables de la caja, 2 × M5 del brazo del mástil de la cremallera); se sacaron los del soporte viejo, la bandeja y CB-142, y de CB-100 y CB-100C la tornillería del soporte viejo. Verificado: CB-000, CB-000C y CB-000T con 0 problemas; interferencias de la base solo de roscas modeladas y del modelo del Mega. Script `Base723.cs` (modos `motor`, `caja`, `modelos`, `tablero`, `asmMotor`, `asmCaja`, `arreglos`). |
| **v7.23 (2026-12-02)** | **Unión del 5840 con E2 que no se sale, y E2 para un tubo de 31,75 × 31,75 × 1,5 (1¼").** El cubo de E2 colgaba del eje del 5840 solo por el roce del buje en D (CB-305, pegado en un cuello de 1,6 mm de pared): nada lo frenaba hacia afuera de la torre. En el diseño con cremallera, un buje nuevo **CB-311C** (doble D de Ø17,6: pasa por el asiento Ø18,3 de la torre junto con el motor) entra a presión en el eje D8 hasta que la punta toca la tuerca M4 que lleva adentro; E2 se calza encima (cuello relleno a Ø29 con asiento doble D) y se aprieta con **1 × M4 × 14 desde el canal**, que se mete por la ventana del AS5600 antes de la tapa y del tubo. Piloto opcional para un prisionero M3 sobre el plano del eje (solo con el motor fuera de la torre); admite epoxi. La torre y el motor no cambian. Cambiaron `CB-301C`, `CB-301C3` y `CB-300C` (CB-305 → CB-311C). **Tubo de 31,75**: carpeta nueva `15_Cremallera_Tubo_31.75` con `CB-301T` (canal de 32,75; la cara de arriba del tubo queda en y 15, así que la cremallera, el piñón, el NEMA y la placa no cambian), sus 3 piezas `CB-301T1/T2/T3`, el tubo `CB-401T`, la brida `CB-402T` (la placa no se mueve; el tapón de 28,5 baja 0,875) y el tapón `CB-403T` (sin la pinza de la correa de la variante A), más `CB-300T`, `CB-400T` y `CB-000T`. Verificado: CB-000C y CB-000T con 0 problemas (237 componentes, 7 relaciones); en un ensamblaje temporal con la torre y el 5840, sin choques nuevos en q3 = 0, 169,6 y 339,3 (solo roscas modeladas, el home de J3 y 0,01 mm³ entre dientes). Script `Alternativas.cs` (modos `bujeJ2`, `unionJ2`, `piezasT`, `asmT`, `verT`, `verC2`, `fotosV723`). |
| **v7.22 (2026-11-26)** | **Adaptador del hombro para el banco** `CB-310C`: el cubo de J2 de E2-C (disco r 29: buje del 5840, cara y ventana de la tapa CB-303) con el lugar del banco CB-309C arriba de y 5. Banco + adaptador = el cubo de prueba en 2 impresiones, para probar J2 con el piñón y la cremallera. Se unen con 4 × M3 × 20 desde abajo a insertos en el piso del banco; el banco suma esos agujeros y un rebaje para la espiga de la tapa. Sin choques nuevos con la tapa, el AS5600, el switch de J2, el buje, el eje, la placa, el NEMA, el piñón ni la cremallera. Script `Alternativas.cs` (modos `pruebaHombro`, `verHombro`, `asmPiezas:`, `info:`). |
| **v7.21 (2026-11-26)** | **Banco de prueba del piñón y la cremallera** `CB-309C`: el tramo del cubo de E2-C con el asiento del NEMA (x −95 … −21), con el canal del tubo lleno hasta y 15 (la cara de arriba del tubo) para que una cremallera suelta corra por su ranura y engrane con el piñón a la misma distancia que en el brazo. Para probar el NEMA, el piñón y la cremallera solos, con 111 cm³ (110 desde la v7.22). Sin choques con la placa, el NEMA ni la cremallera en 3 posiciones (solo el contacto de los dientes, 0,01 mm³). Script `Alternativas.cs` (modos `pruebaPinon`, `verPinon`, `asmBanco`). |
| **v7.20 (2026-11-25)** | **Pieza de prueba del mecanismo** `CB-301C3P`: el cubo de E2-C aligerado (con el cubo de J2 para montarlo en el 5840, sin los lóbulos de afuera, con ventanas) para probar el montaje del NEMA, el piñón, la cremallera y el tubo y mover J2 con mucho menos material (47 % del volumen). Sin choques en q3 = 0, 170 y 340. Script `Alternativas.cs` (modos `pruebaCubo`, `verPrueba`). |
| **v7.19 (2026-11-25)** | **Uniones de E2-C con placas laterales.** La v7.18 ponía M3 × 40 a lo largo de E2 con la cabeza en un bolsillo de 7 mm: no se podían meter ni apretar (lo notó el usuario). Ahora cada corte lleva una placa CB-308C de 4 mm a cada lado (4 en total) con 4 × M3 × 12 avellanados perpendiculares a la cara; la tuerca entra por una ranura que se abre arriba o abajo de E2. Todo se arma desde afuera. Las placas no tocan E2, el tubo, la brida ni el tapón en q3 = 0, 170 y 340 (ensamblaje temporal). Por geometría, quedan a ≥ 19 mm del plano de la torre y a ≥ 9 mm del brazo del imán CB-232 en todo el rango de J2. Script `Alternativas.cs placasE2`. |
| **v7.18 (2026-11-25)** | **E2-C en 3 piezas atornilladas** para la Ender 3 V2: `CB-301C1` (cola trasera, 154 mm), `CB-301C2` (cola del medio, 153) y `CB-301C3` (cubo del hombro, 163). Cortes en la cola lisa (x −303 y −150), cada uno con 4 × M3 × 40 + tuerca en bolsillos abiertos arriba y abajo, y un rebaje de 1 mm en el canal; las 3 piezas suman el volumen de CB-301C. **Unión del tubo impreso con tornillos** en lugar de epoxi: 2 × M3 × 30 avellanados con tuerca hundida, al ras. Sin choques nuevos en q3 = 0, 170 y 340. Imagen `06_Imagenes/CB-301C_piezas_impresas_trimetric.png`. Script `Alternativas.cs` (modos `partirE2`, `tuboImp`, `fotoPiezas`); `PB.cs` suma `ExtrudeDraft` (avellanados) y `Hex`. |
| **v7.17 (2026-11-25)** | **Tubo de E3 impreso** para el diseño con cremallera, en lugar de comprar el perfil de aluminio: `CB-401P1` + `CB-401P2` (250 + 210 mm, entran en la Ender 3 V2), mismo exterior que CB-401, paredes de 4 mm, espiga de unión y resaltes para los tornillos de la cremallera. Sin choques en q3 = 0, 170 y 340 (ensamblaje temporal). Flecha estimada en la ventosa con 0,5 kg y J3 extendido: ≈ 1,5 mm (aluminio: 0,06). Script `Alternativas.cs` (modos `tuboImp`, `verTuboImp`). |
| **v7.16 (2026-11-19)** | **STEP para versiones anteriores de SolidWorks** (los compañeros con SolidWorks 2021 no pueden abrir archivos de 2026): `07_STEP\CB-000C_CitriBot_v7C_Cremallera.step` y `07_STEP\CB-450C_Prismatico_Cremallera_Solo.step`, STEP AP214 con colores y árbol de subensamblajes, importados de vuelta en SolidWorks sin errores (§1). Scripts `ExportStep.cs`, `VerStep.cs` y `PoseShot.cs archivo=`. |
| **v7.15 (2026-11-17)** | **Limpieza: quedan solo los dos diseños finales**, el telescópico (`CB-000`) y el de cremallera (`CB-000C`). Se borraron la variante A (`CB-000A`, CB-300, CB-301, CB-400, correa CB-514, sus imágenes y su STL de E2), el prismático de cable (CB-450D y sus piezas), `12_Pruebas` (CB-158, CB-159, CB-211, Body1/2), `cad/herramienta` (la `.scad` vieja), `simulink/brazo` y `matlab/CB_001_Brazo_Solo.slx` (exportación de A), `docs/prismatico_opciones.md`, `docs/montaje_prismatico.md` y los scripts `J3Largo.cs`, `Alcance.cs`, `Hombro5840.cs`, `Promote.cs` y `Bola.cs`. Siguen en el historial de git. **CB-000C** (robot completo con la cremallera): copia de la A con `CB-300C` (E2-C, piñón, sin poleas ni correa), `CB-400C` (tubo con 2 tramos de cremallera), `CB-100C` y `CB-150C` (cámaras atrás, §6.19). **Final de carrera de J2** en los dos diseños, sin tocar la cintura: switch CB-516 en una oreja nueva de la tapa CB-303, apretado por el brazo del imán CB-232 con J2 = +45° (§6.17). El final de J3 de la cremallera es el de la A (CB-307 dentro del canal de E2). Verificado: CB-000C con 7 relaciones sin errores; barrido de J1 cada 15° con J2 −45°, 0° y +45° y q3 0 y 340: sin choques con q3 = 0 en toda la vuelta, y con q3 = 340 solo de +150° a −165° (apuntando hacia atrás, contra el mástil). Script `Alternativas.cs` (modos `copiarC`, `armarC`, `camC`, `finJ2`). |
| **v7.14 (2026-11-17)** | **Dos prismáticos más, solos, para comparar** (`14_Prismatico_Alternativas`), los dos sobre la variante A (un tubo de 440 mm, NEMA 17 vertical en el cubo de E2) y sin tocar los archivos de A ni de B. **C · cremallera y piñón** (`CB-450C_Prismatico_Cremallera_Solo`): piñón m1 de 18 dientes (Ø18 primitivo, 56.5 mm por vuelta) en el eje del NEMA, en el lugar de la polea GT2; 2 tramos de cremallera m1 de 58 dientes (182.2 mm, entran en la Ender) atornillados arriba del tubo; E2-C (`CB-301C`) = copia de CB-301 con una ranura para que la cremallera salga por el frente. **D · cable con tambor** (`CB-450D_Prismatico_Cable_Solo`): tambor Ø13 × 13 en el eje del NEMA, polea acanalada Ø13 en la cola (en el lugar de la polea loca, pestañas Ø18) y cable Ø1 con los dos extremos en la pinza del tapón CB-403; E2 sin cambios. Cada uno con su relación cremallera-piñón (el piñón o el tambor gira con el tubo) y su estudio de movimiento (`Movimiento_cremallera`, `Movimiento_cable`: 0 → 340 mm en 5 s, ida y vuelta). Verificado en 0, 170 y 340 mm: D sin choques; C solo con 0.01–0.05 mm³ entre los dientes (el perfil de evolvente es una poligonal). Script `Alternativas.cs`. Comparación y referencias: [docs/prismatico_alternativas.md](../../docs/prismatico_alternativas.md). |
| **v7.13 (2026-11-12)** | **Montaje del motor del hombro con las medidas del 5840 comprado.** El usuario midió la cara de la caja reductora y la dibujó en Fusion (`Desktop\CaraCajaReductora_5840.step`): agujeros M4 del par de abajo a **28.5 mm** del eje y separados **27.0** (el plano del vendedor daba 29.0 / 27.5; también se contradecía: 29.0 con la cota de 9 al borde y 29.4 con 11.05 + 40.45), par de arriba a 10.5, resaltes Ø7 × 2, buje Ø18 × 4. Con el plano, cada tornillo quedaba corrido 0.56 mm y el agujero Ø4.5 de la torre admite 0.25. **CB-210**: los 2 agujeros Ø4.5 pasan a (−28.5, ±13.5) del eje J2 (`CB_v713_Agujeros_M4_motor5840_medido`). Los avellanados pasan a **Ø11.5 centrados** en esos agujeros y **atraviesan el anillo Ø44/Ø56** de la cara de afuera (`CB_v713_Avellanado_M4_D11.5`, de y 173 a 187.7): con los agujeros medidos, a 31.54 del eje, la cabeza Ø7 del M4 pasaba a 0.04 mm del anillo al meter el tornillo (con 0.2 mm de tolerancia de impresión, chocaba). El anillo queda con un rebaje de 2.1 mm en su cara externa y el alojamiento Ø44 de E2 conserva 3.8 mm de pared. Ø11.5 y no Ø11 para tapar el Ø10 × 4 de la versión M6 (centro viejo, 0.61 mm corrido). **CB-502**: resaltes Ø7 y agujeros M4 en las posiciones medidas, con la colisa del inferior izquierdo a 45°; el buje pasa a Ø18 (medido; el largo queda en 5) cambiando el radio del croquis, así la relación de J2 sigue sana. **CB-200**: los 2 × M4x10 sobre los agujeros nuevos (concéntricos con la rosca del motor: 18.1 mm³ de rosca modelada, sin roce con la torre). **CB-211** (`12_Pruebas`): pieza de prueba de 62 × 20 × 73.5, el trozo de la torre alrededor del motor: pared de 12 mm con el agujero Ø32 del buje, 2 × Ø4.5, los avellanados Ø11.5 y el anillo Ø44/Ø56 (por donde pasa la cabeza del tornillo); cara de apoyo de los resaltes. Es idéntica a la torre en ese trozo (diferencia de volumen 0) y el STL está orientado como se imprime la torre (parada, agujeros horizontales). Verificado con `VerMontaje5840.cs`: agujeros de la torre, de CB-211, del motor, de la cara medida por el usuario y de los tornillos en el mismo centro; tornillos sin roce con la torre ni con CB-211; cabeza Ø7 (y Ø8) libre en todo el camino; los 7 resaltes apoyan en la pared; el motor queda a ≥ 5 mm de la torre en todas las direcciones y entra en línea recta desde el lado abierto. CB-000 con 0 problemas (243 componentes, 106 documentos). **Asiento del buje** (después de probar CB-211): el buje Ø18 quedaba suelto en el Ø32 (7 mm de juego) y al motor lo ubicaban solo los 2 M4, así que contra el par de J2 lo sostenía el rozamiento de dos tornillos a 27 mm entre sí (estimado: 1.1 a 1.5 veces el pico de 44 kg·cm). CB-210 tiene ahora un anillo de 2 mm dentro del Ø32, en la cara donde apoya el motor, que deja Ø18.3 (`CB_v713_Asiento_buje_D18.3`, y 191.2 … 193.2): el buje entra 2 mm (sobresale 4 y los resaltes ocupan 2) con 0.15 mm de juego por lado, el motor queda centrado en J2 y los M4 frenan el giro a 31.5 mm del eje (2.3 veces más agarre). Los resaltes del medio y de arriba, que apoyaban en parte sobre el Ø32, apoyan completos. El cubo de E2 tiene la punta más fina que Ø18.3 y no llega al asiento. CB-211 se rehízo con el asiento. **Final de carrera de J1**: J1 nunca pasa de −70°, así que la leva entra siempre por el mismo lado, y en la v7.11 llegaba a la punta libre de la palanca y la empujaba a lo largo, hacia la bisagra, con 0.3 mm entre la punta y la cara recta de la leva. Ahora el switch va girado 180° en su poste (mismos agujeros) y la leva llega por el lado de la bisagra; la leva es más corta (de 243.6° a 272.9° respecto del brazo, antes de 250° a 308°) y tiene rampas de 4 × 4 en las aristas de abajo. Opera de −68° a −95.5° (§6.17). Todos los ensamblajes con 0 problemas. Scripts `Montaje5840.cs` (modos `asiento` y `buje`), `VerMontaje5840.cs`, `Finales.cs` (modos `leva2` y `girarj1`) y `VerLevaJ1.cs`. |
| **v7.12 (2026-11-07)** | **El prismático telescópico (variante B) es el diseño oficial.** `CB-000_CitriBot_Ensamblaje_General.SLDASM` es ahora el robot con el telescópico (era `CB-000B_CitriBot_v7B_Telescopico`); la variante A (correa, un tubo de 440 mm) queda como alternativa en `CB-000A_CitriBot_v7A_Correa.SLDASM`, con sus archivos de siempre (CB-300, CB-301, CB-307, CB-400 …). Lo que tenía solo la A pasa a la B: **final de carrera de J3** en un alojamiento de la pared trasera de E2-B (CB-301B: ventana y 2 × M2x12; lo aprieta el tapón del intermedio CB-412B en home), **sistemas de referencia DH** SR2 en CB-301B y SR3 en CB-421B (copiados, misma transformación), BOM (dos tubos, correa de 1,5 m, poleas 16T, tornillería del telescopio, piezas impresas de la B), firmware (J3 a 40 pasos por mm de q3) y documentos. Imágenes: `CB-000_*.png` muestra ahora el telescópico y `CB-000A_*.png` la A (las dos de la v7, con el tablero viejo). Verificado: 0 errores en CB-000, CB-000A y CB-450B; barrido de 24 poses (J1 −70°, −67°, 0°, +100°; J2 ±45°; J3 0 y 340) sin choques. CB-001 (brazo solo) también se rehízo con el telescópico (`BrazoSolo.cs telescopico`). Script `Telescopico.cs`. |
| **v7.11 (2026-11-06)** | **Finales de carrera de J0, J1 y J3, PCA9685 y separador del eje de J1** (ver §6.17). Microswitch con palanca CB-516 (cuerpo 19.8 × 6.4 × 9.5, agujeros Ø2.35 a 9.5, opera a 10.2 sobre los agujeros) y módulo PCA9685 CB-517 (62.7 × 25.3, agujeros a 56.7 × 19.3), con las medidas del usuario. **PCA9685** en el soporte CB-142 sobre el tablero, al lado de la bandeja y sin tapar el USB del Mega (dentro de CB-140). **J1**: leva en la base de la torre CB-210 (sector de anillo r 76 … 98 con rampas) que aprieta el switch del poste CB-161 con J1 entre −127° y −66° (home en −67°, fuera del rango de software). **J3**: escuadra CB-307 en el fondo del canal de E2, atravesada por el M5 de la polea loca; el tapón CB-403 aprieta el switch con q3 = 0, 2 mm antes del tope; paso de cables Ø6 en la pared trasera de E2. **J0** (provisorio, el riel no está definido): placa CB-162 bajo el tablero, palanca 4 mm afuera del borde −y. Subconjunto nuevo **CB-160** en CB-100. Pilotos Ø2.5 de los 6 tirafondos en CB-111. **Separador M8 x 20** a Ø10 × Ø8 (tubo de aluminio 10 × 1): ya entra en el agujero Ø11 del plato. Scripts `Finales.cs`, `VerFinales.cs`, `Separador.cs`. |
| **v7.10 (2026-11-06)** | **Revisión de uniones atornilladas de la base, la cintura, el motor de J1 y la electrónica** (interferencias tornillo ↔ pieza en CB-000 y posición de cada tornillo contra los agujeros, `IntfH.cs` y `Agujeros.cs`). Coinciden: tablero ↔ patas (4 × M5), placa 1M2A ↔ tablero (4 × M4x40), módulo del motor de J1 ↔ tablero (4 × M4 en colisas), 37D ↔ CB-131 (6 × M3), plato 1M1B ↔ torre (6 × M4x45), 5840 ↔ torre (2 × M4x10), soporte del imán ↔ torre (2 × M4x30), bandeja ↔ tablero (4 × M4x30), Mega (5 × M3) y Sabertooth (4 × M3) ↔ bandeja. Corregido: **CB-121** no tenía los agujeros de los ejes M5 de los 4 rodillos diagonales (se agregaron Ø5.3 radiales) y en **CB-201** el rebaje de la cabeza del M8 x 65 pasa de Ø13.5 a Ø16 (la cabeza hexagonal mide 15 entre puntas). Pendiente: el separador M8 x 20 del modelo es Ø12 y el agujero central del plato es Ø11. Script `Uniones.cs`. |
| **v7.9 (2026-11-04)** | **J1 en el centro del tablero**: el tablero de 400 × 300 se corre 35 mm hacia atrás y queda a **150 mm** de J1 del lado del árbol y del trasero (antes 185 / 115) y a 200 mm de cada costado. CB-111 se rehízo en el mismo archivo con todos sus agujeros; las 4 patas (CB-112) y su tornillería M5 se corren con las esquinas (pernos en x = ±125, y = ±175). Lo que va atornillado respecto de J1 no se mueve: lazy susan, placa 1M2A, módulo del motor de J1 y el mástil de las cámaras. **Bandeja de electrónica** en x −91 … 119 (centro en x = 14, antes 47): con 19 la punta tocaba la arandela M5 de la pata delantera, y con menos de 12 sus tuercas M4 de abajo tocan la pata trasera. La **esfera se deja a 385 mm de J1** (ahora a 85 mm del borde, no a 50): a 50 mm del borde el lado cercano queda 17 mm fuera de alcance (`control/espacio_trabajo.py`). Barrido de `SweepJ1.cs`: J1 sigue libre de −70° a +100° (lo limita el mástil) y J2 libre a ±45° con J3 retraído y extendido en J1 = −70°, +15° y +100°. Script: `Base3040.cs centrar`. |
| **v7.8 (2026-11-02)** | **Prismático telescópico solo** (`11_v7B_Prismatico_Telescopico\CB-450B_Prismatico_Telescopico_Solo.SLDASM`), para ver el mecanismo de la variante B sin el resto del robot: E2 transparente, NEMA 17, correa de la etapa 1, tramo intermedio CB-410B y tramo interior nuevo CB-420B (tubo 20 × 20, buje y brida, sin herramienta). Estudio de movimiento **Movimiento_telescopico** (pestaña de abajo, Reproducir): dos motores lineales respecto de E2, 340 mm el interior y 170 mm el intermedio en 5 s con curva en S, ida y vuelta. Límites de carrera 0–170 y 0–340. Sin choques de 0 a 340 mm. La correa del multiplicador CB-442B pasa a ser un lazo cerrado y va dentro de CB-410B (antes estaba fija en CB-300B y no acompañaba el movimiento). Animación: [docs/imagenes/prismatico/telescopica_movimiento.gif](../../docs/imagenes/prismatico/telescopica_movimiento.gif). Script: `Tele.cs`. |
| **v7.7 (2026-11-02)** | **Tablero de 400 × 300 × 16** (`CB-111_Tablero_Madera_400x300x16`, nuevo, modelado en el marco del árbol) en lugar del 550 × 550 del BCN3D: 400 a lo largo del riel, 300 hacia el árbol. J1, la lazy susan y el módulo del motor de J1 no se mueven. **J1 a 185 mm del borde del árbol** (115 del trasero, 200 de cada lado). Bandeja de electrónica al costado −y, girada 90° (x −58 … 152, y −195 … −95). Mástil de las cámaras a la esquina trasera +y (pie en −80, 130), re-apuntado: rumbo −15.6°, 43.8° hacia abajo, 565 mm al centro de la esfera. Patas en las esquinas nuevas. J1 libre de −70° a +100°. Script: `Base3040.cs`. **Herramienta**: horn de plástico medido del MG996R (Ø21, resalte 8.5 × 1, 12 agujeros en Ø14.5) en CB-603 y CB-605, y agujeros de las pestañas en 9 × 49 con tuerca atrapada en CB-601 (`Horn21.cs`; las operaciones se llaman `CB_v75_*`). |
| **v7.6 (2026-10-30)** | **Ensamblaje solo del brazo** `13_Brazo_Solo\CB-001_Brazo_Solo.SLDASM`: sin tablero ni patas, electrónica, cámaras ni motores (37D, 5840, NEMA 17 y los dos MG996R), con las mismas articulaciones que CB-000. SR0 pasa del tablero CB-111 a la placa fija de J1 (CB-121). Ver §6.16. |
| **v7.5 (2026-10-30)** | **Sistemas de referencia de Denavit-Hartenberg** en cada eslabón: SR0 … SR5 en CB-111, CB-210, CB-301, CB-401, CB-603 y CB-606 (z = eje de la articulación siguiente; SR5 en el labio de la ventosa). Tabla DH en [docs/sistemas_de_referencia.md](../../docs/sistemas_de_referencia.md). Corrige las distancias de la herramienta que estaban mal desde la v7.2: eje de cabeceo a 67.6 mm de la brida y labio a 41.2 mm del eje de cabeceo. Ver §6.15. |
| **v7.4 (2026-10-30)** | **Eje hueco fijo en altura y cable de la torsión por el costado.** Separador CB-621 de 4.5 mm entre el cubo de la polea y el rodamiento de la tapa (la polea queda a la altura de la del servo) y seguro DIN 471-30 con la arandela CB-622 debajo del rodamiento del piso (el eje ya no sube); la punta del eje se alarga 2 mm para la ranura. Ventana de 10 × 9 en la caja CB-603 para sacar el cable del servo de torsión lejos de la correa. Racor con hexágono de 12 (medido) y llave CB-620 de 12.4. Ver §6.14. |
| **v7.3 (2026-10-29)** | **Porta-servo de la torsión (CB-602) con ranura para el cable**: el pasacables del MG996R chocaba con la pared y el servo no entraba. Ranura de 6.6 en esa pared y agujeros de las orejas corridos 0.6 mm; el cable sale por la muesca que ya tenía la caja CB-603. Ver §6.13. |
| **v7.2 (2026-10-28)** | **Ventosa JXD Ø40 × 22 (medida) en el eje hueco, la torsión gira la ventosa**: la parte de arriba de la ventosa (Ø19 con dos planos a 17) entra en un alojamiento doble D en la punta de CB-606. El racor de 6 mm × G1/4 baja por dentro del eje, apoya en un fondo de 3 mm y aprieta la ventosa contra el fondo (llave de montaje CB-620). En CB-600 la McMaster CB-617 se cambió por **CB-618** (ventosa) + **CB-619** (racor). Labio a 63.5 mm del eje de cabeceo. Ver §6.12. |
| **v7.1 (2026-10-27)** | **Cámaras estéreo**: módulo **CB-150** dentro de CB-100 (fijo a la base, se mueve con el riel): pie CB-151 atornillado en la esquina trasera del tablero del lado opuesto al brazo, mástil de aluminio 20 × 20 × 1.5 (CB-152), cabezal con pivote de cabeceo M5 (CB-153), adaptador (CB-154) y el **soporte StereoVision_03 del usuario** (base CB-156 + 2 tapas CB-157), donde cada **Logitech C270** (CB-515) se cuelga con su propia pinza: **71 mm entre lentes**. Lentes a 676 mm del tablero, mirando al centro de la esfera (765 mm, rumbo −18°, 32° hacia abajo). **J1 queda limitado a −40° … +120°** respecto del árbol (barrido `SweepJ1.cs`). Scripts: `Vision.cs`, `SweepJ1.cs`, `OccSweep.cs`. |
| **v7 (2026-10-27)** | **Prismático J3 con correa GT2, más corto.** Pasa al ensamblaje principal la variante A de [docs/v7_prismatico.md](../../docs/v7_prismatico.md): E3 = tubo 30 × 30 × 2 de **440 mm** movido por un lazo de **correa GT2** (polea 20T en el NEMA 17, polea loca 20T en la punta de la cola). El **NEMA 17 va vertical arriba del cubo de E2**, sobre la placa **CB-306**, y la cola de E2 queda en **377 mm** detrás de J2 (antes 451.5 mm con el motor). Carrera **340 mm**. Salen el husillo T8, la tuerca, el acople y el portatuerca (CB-511/512/513/403 v6, en el historial de git); entran el tapón con pinza **CB-403**, la correa **CB-514** y las poleas `HW_Polea_*`. El hombro (5840 + AS5600), la cintura y la herramienta no cambian. Brida y tubo con **pasadores al ras** en vez de M3 pasantes. La variante B (telescópica) queda como alternativa en `11_v7B_Prismatico_Telescopico\` (`CB-000B_CitriBot_v7B_Telescopico.SLDASM`). Scripts: `V7.cs`, `Promote.cs`, `Sweep7.cs`. |
| **v6 (2026-10-22)** | **Prismático J3 de carrera larga para cubrir la esfera de trabajo** (con E3 v2 + TSF-E3 la ventosa quedaba entre 357 y 411 mm del eje J2; hace falta de 254 a 554 mm). E2 cortado a 93 mm por delante del eje J2 y con una **cola de 55 × 55** hacia atrás. **E3 = tubo de aluminio 30 × 30 × 2 de 460 mm** que se retrae por detrás del hombro. **NEMA 17 + husillo T8 de 400 mm** en el extremo de la cola. Carrera **350 mm**. Herramienta en la brida nueva CB-402. Se sacaron del ensamblaje E3 v2, TSF-E3 y NEMA 14. Script: `J3Largo.cs`; verificación: `Alcance.cs`. **Motor del hombro según el plano del vendedor** (`Hombro5840.cs`): rosca **M4** (no M6), resaltes de apoyo de 2 mm, buje Ø18.5 × 5, eje a 20 mm del borde; torre con agujeros M4 y tornillos M4x10. Verificación de torques: `control/torques.py`. |

---

## 1. Cómo abrirlo

1. Copiá o mové **siempre la carpeta `CitriBot_Ensamblaje` completa**. Las referencias son internas: ningún archivo apunta a las carpetas originales del BCN3D, del Rx-rcp-003 ni a `Cambios\`.
2. Abrí `CB-000C_CitriBot_v7C_Cremallera.SLDASM` (tubo de 30 × 30) o `CB-000T_CitriBot_Cremallera_Tubo31.75.SLDASM` (tubo de 31,75). La variante B está en `10_Variante_B_Telescopico\CB-000_CitriBot_Ensamblaje_General.SLDASM`. Si SolidWorks pregunta por referencias, elegí la carpeta `CitriBot_Ensamblaje`.
3. Los eslabones son subensamblajes **rígidos**; las articulaciones son relaciones de posición en el ensamblaje general. Para mover el brazo, arrastrá la torre (J1), el eslabón E2 (J2) o el eslabón E3 (J3). En el telescópico (variante B) el tramo intermedio (CB-410B) y el interior (CB-400B) tienen relaciones de límite separadas: para moverlo a mano, llevá el intermedio a la mitad de q3.
4. **Con una versión de SolidWorks anterior a la 2026** (por ejemplo 2021), o con Fusion 360, FreeCAD u otro CAD: los `.SLDPRT`/`.SLDASM` están guardados en SolidWorks 2026 y **no se abren en versiones anteriores**. SolidWorks 2026 solo puede guardar como versión anterior hasta 2 versiones atrás (2025 y 2024, desde *Archivo → Guardar como → versión anterior*). Para 2021 y cualquier otro programa hay que exportar **STEP AP214** (conservan el árbol de subensamblajes, las posiciones y los colores; no traen relaciones de posición ni operaciones, así que las piezas no se pueden mover como articulaciones ni editar sus cotas) con `PoseShot.cs` (`archivo=<ruta.step>`, en cualquier pose) o `ExportStep.cs` (§10).
   - Los STEP de la v7.16 (`CB-000C_CitriBot_v7C_Cremallera.step`, 103 MB, ≈ 9 min para importarse en SolidWorks 2026; `CB-450C_Prismatico_Cremallera_Solo.step`; `CB-000_CitriBot_Ensamblaje_General.step`, con la variante A) quedaron viejos: no tienen los cambios de la v7.17 a la v7.24. Desde la v7.25 están en `_basurero\cad\solidworks\07_STEP\`. Hay que volver a exportarlos.
   En SolidWorks 2021: *Archivo → Abrir*, tipo **STEP AP203/214/242 (*.step)**; arma un ensamblaje con una pieza por componente.

> La RAMPS (`CB-508`) viene del STEP `Shield Ramps 1.4.stp`. El cuerpo principal de ese STEP no forma un sólido válido, así que SolidWorks lo importa como **superficie**: se ve bien, pero no entra en el cálculo de interferencias ni de masa.

---

## 2. Estructura de carpetas

```
CitriBot_Ensamblaje\
├─ CB-000C_CitriBot_v7C_Cremallera.SLDASM        ← diseño con cremallera, tubo de 30 × 30 × 2 (abrir este)
├─ CB-000T_CitriBot_Cremallera_Tubo31.75.SLDASM  ← el mismo con el tubo de 31,75 × 31,75 × 1,5 (v7.23)
├─ README.md
├─ 01_Base_J0\              eslabón 0 (fijo): tablero y patas, lazy susan fija, carro del motor de J1, caja de electrónica, cámaras y su mástil (CB-150C), finales de carrera de J0 y J1, CB-100C
├─ 02_Cintura_J1\           eslabón 1: plato 1M1B + torre 2M1D mod + motor del hombro + soporte del imán
├─ 03_Hombro_E2_J2\         eslabón 2, lo común: tapa-soporte del AS5600 (con el final de J2), buje del 5840 (CB-311C), placa del NEMA 17, escuadra del final de J3 (CB-307), placas de unión (CB-308C) y piñón (CB-432C)
│   ├─ Tubo_30x30\          E2 para el tubo de 30 × 30 (CB-301C y sus 3 piezas) y CB-300C
│   ├─ Tubo_31.75\          E2 para el tubo de 31,75 (CB-301T y sus 3 piezas) y CB-300T
│   └─ Pruebas\             piezas de prueba: cubo aligerado (CB-301C3P), banco del piñón (CB-309C) y su adaptador (CB-310C)
├─ 04_Prismatico_E3_J3\     eslabón 3, lo común: cremallera (CB-431C)
│   ├─ Tubo_30x30\          tubo de 440 mm y el impreso provisorio (CB-401P1/P2), brida, tapón, CB-400C, CB-420C y el mecanismo solo (CB-450C)
│   └─ Tubo_31.75\          tubo de 440 mm y el impreso provisorio (CB-401TP1/TP2), brida, tapón y CB-400T
├─ 05_Comerciales\          motores, imán, rodamientos, poleas
│   ├─ Electronica\         Arduino Mega, RAMPS 1.4, A4988, Sabertooth 2x25, PCA9685, UBEC, AS5600, microswitch, C270
│   └─ Tornilleria\         tornillos, tuercas, arandelas, separadores (prefijo HW_)
├─ 06_Imagenes\             capturas de cada ensamblaje
├─ 07_STEP\                 2M1D.STEP original del usuario
├─ 08_Scripts_API_SolidWorks\  código C# (API SolidWorks) con el que se generó todo
├─ 09_Herramienta\          herramienta (CB-600) + STEP original del usuario
├─ 10_Variante_B_Telescopico\  variante B (telescópica, alternativa): CB-000 y sus piezas por subsistema
│   ├─ 01_Base_J0\          CB-100 y las cámaras con el pie (CB-150, CB-151)
│   ├─ 03_Hombro_E2_J2\     E2 telescópico (CB-300B, CB-301B) y buje D8 (CB-305)
│   ├─ 04_Prismatico_E3_J3\ tramo intermedio (CB-410B), tramo interior = E3 (CB-400B, CB-420B) y el mecanismo solo (CB-450B)
│   └─ 13_Brazo_Solo\       CB-001: el brazo solo, con copias S de los subconjuntos (§6.16)
└─ Cambios\                 archivos originales de electrónica que pasó el usuario (no se usan directo)
```

En el repo, lo que ya no se usa está en `_basurero\` (en la raíz, fuera de `cad\`), con la misma ruta que tenía: ver §5 y [_basurero/LEEME.md](../../_basurero/LEEME.md).

### Convención de nombres

`CB-XYZ_Descripcion` (CB = CitriBot). La centena indica el eslabón:
`1xx` base/J0 · `2xx` cintura/J1 · `3xx` hombro-E2/J2 · `4xx` prismático-E3/J3 · `5xx` comerciales.
`HW_` = tornillería y piezas normalizadas. Los ensamblajes terminan en `00`, `10`, `30` o `40` (`CB-100`, `CB-110`, …).

---

## 3. Árbol del ensamblaje

El árbol de abajo es el de la variante B (`10_Variante_B_Telescopico\CB-000`); lo que cambia en los de la cremallera está debajo.

```
CB-000_CitriBot_Ensamblaje_General
├─ CB-100_Base_J0                         (FIJO)
│   ├─ CB-110_Base_Tablero_Patas          tablero 400x300 + 4 patas
│   ├─ CB-120_LazySusan_Fija_J1           1M2A + 8 rodillos 625ZZ + 2 x 608ZZ
│   ├─ CB-130_Modulo_Motor_J1             carro CB-132 con tensor (tope CB-133) + motor 37D + polea T5 + 6 x M3x6 + 4 x M5x30 (v7.24)
│   ├─ CB-140_Modulo_Electronica          caja CB-143 con tapa CB-144: Mega + RAMPS + A4988 + Sabertooth 2x25 + PCA9685 + UBEC + tornillería (v7.24)
│   ├─ CB-150_Modulo_Camaras              pie + mástil 20x20 + cabezal + adaptador + soporte StereoVision_03 + 2 C270
│   ├─ CB-160_Finales_Carrera_Base        poste CB-161 + final de carrera de J1; placa CB-162 + final de carrera de J0 (provisorio)
│   └─ tornillería de base (M4x40, M4x30, M5x30, arandelas, tuercas, tuercas de rodillos)
├─ CB-200_Cintura_J1                      (gira en J1)
│   ├─ CB-201 plato dentado 1M1B, CB-210 torre 2M1D mod (con la leva del final de carrera de J1)
│   ├─ CB-502 motor 5840 (caja+motor) + 2 x M4x10
│   ├─ CB-232 soporte del imán + CB-504 imán + 2 x M4x30 + 2 x tuerca M4
│   └─ 6 x M4x45 + 6 x tuerca M4 autoblocante, M8x65 + separador + tuerca M8
├─ CB-300B_Hombro_E2_v7B                 (gira en J2)
│   ├─ CB-301B E2 telescópico (cubo + manga de 297 mm + alojamiento del final de carrera de J3), CB-305 buje D8, CB-506 eje de salida del 5840
│   ├─ CB-306 placa del NEMA 17, CB-505 NEMA 17, polea GT2 20T, polea loca GT2 20T (pasador Ø5), CB-441B correa de la etapa 1
│   ├─ CB-303 tapa-soporte del AS5600 + CB-503 AS5600 + 4 x M3x6 + 3 x M3x10
│   └─ CB-516 final de carrera de J3 + 2 x M2x12
├─ CB-410B_Tramo_Intermedio_v7B           (desliza q3/2)
│   └─ CB-411B tubo 30x30x2 L275, CB-412B tapón con polea 16T, CB-413B soporte de la polea delantera, 2 poleas locas 16T, CB-414B buje delantero, CB-415B pinza de la etapa 1, CB-442B correa 2:1
└─ CB-400B_Prismatico_E3_v7B             (desliza q3; home = retraído)
    ├─ CB-421B tubo 20x20x1.5 L263, CB-422B buje trasero con pinza 2:1, CB-432B brida de la herramienta
    └─ CB-600_Herramienta                 (fija a la brida; muñeca y torsión todavía sin articular)
        ├─ CB-601 horquilla U, CB-602 porta-servo, CB-603 caja de torsión, CB-604 tapa
        ├─ CB-605 polea servo GT2, CB-606 eje hueco con polea, CB-607 separador
        ├─ CB-610 / CB-611 servos MG996R (muñeca / torsión), con CB-612 cuerpo y CB-613
        └─ 2 × CB-614 horn D20, 2 × CB-615 + CB-616 rodamientos, CB-618 ventosa JXD Ø40, CB-619 racor 6 mm × G1/4
```

El de cremallera (`CB-000C`, en la raíz) tiene CB-100C (base con las cámaras atrás, CB-150C), CB-300C (E2-C con cola de 377 mm, buje CB-311C del 5840, piñón, final de carrera de J3 en la escuadra CB-307) y CB-400C (tubo 30 × 30 × 2 de 440 mm, brida CB-402 y tapón con pinza CB-403). `CB-000T` es igual, con CB-300T y CB-400T (tubo de 31,75 × 31,75 × 1,5, brida CB-402T y tapón CB-403T).

### Relaciones de posición (articulaciones) en `CB-000`

| Articulación | Relación | Entidades | Resultado |
|---|---|---|---|
| J1 cintura | `J1_plano_base` (coincidente) | plano horizontal de CB-200 ↔ plano horizontal de CB-100 | fija la altura |
| | `J1_eje_cintura` (concéntrica) | agujero central Ø11 del 1M1B ↔ agujero Ø8 del 608ZZ | **revoluta vertical** |
| J2 hombro | `J2_eje_hombro` (concéntrica) | buje Ø18.5 de la caja 5840 ↔ eje de salida Ø8 (CB-506) | eje del hombro |
| | `J2_cara_hombro` (coincidente) | cara del aro Ø56 de la torre ↔ cara anular de E2 | **revoluta horizontal** |
| J3 prismático | `J3_plano_medio` / `J3_plano_eje` (coincidentes) | planos Z e Y de la brida CB-432B ↔ los de E2 (CB-301B) | eje del prismático, sin giro |
| | `J3_limite_carrera` (límite de distancia) | cara interior de la brida ↔ frente de E2: **2 – 342 mm** (inicial 2) | **carrera 340 mm** (q3 = distancia − 2 = x del origen de la brida en E2) |
| | `J3B_intermedio_plano_medio` / `J3B_intermedio_plano_eje` (coincidentes) | planos del tubo intermedio CB-411B ↔ los de E2 | el intermedio sobre el mismo eje |
| | `J3B_intermedio_limite` (límite de distancia) | frente del intermedio ↔ frente de E2: **0 – 170 mm** | el intermedio va a q3/2 (lo impone la correa 2:1, no una relación) |

Las piezas de E2 y E3 están modeladas en las mismas coordenadas (las de E2, con J3 retraído). Por eso las dos primeras relaciones son entre planos de referencia.

Verificado con la API: 0 errores de relaciones (v7.12: 10 relaciones en CB-000). Barrido de J2 con J3 retraído y extendido: ver los rangos más abajo.

---

## 4. Sistema de referencia y geometría útil (para cinemática)

- **Origen** del ensamblaje general: sobre el eje J1, en la **cara superior del tablero**. **Z hacia arriba**.
- Suelo (pie de las patas, sin riel): **z = −80 mm**. Tablero de 400 × 300: desde la v7.9 el eje J1 está en el centro, a **150 mm** del borde del árbol y del trasero y a **200 mm** de cada costado (400 a lo largo del riel; en la v7.7 era 185 / 115). La esfera sigue a 385 mm de J1, ahora a 85 mm del borde. La bandeja de electrónica va al costado −y, y el mástil de las cámaras en la esquina trasera +y.
- Cara superior del plato 1M1B (apoyo de la torre): **z = 91.5 mm**.
- **Eje J2**: horizontal, a **z = 355.5 mm**, y **corta al eje J1** (sin desplazamiento en planta).
- El plano medio de E2 (y el eje del prismático J3) está desplazado **83.0 mm** del eje J1, medido a lo largo del eje J2 (offset lateral del hombro).
- El eje del prismático (canal de E2) **corta al eje J2**.
- Cara exterior de la brida de E3: **105 mm + q3** del eje J2 (q3 = 0 … 340).
- Herramienta (CAD), con la cara de la brida como referencia: eje de cabeceo y torsión a **67.6 mm** (igual que la `.scad` v4.2). La ventosa del CAD (CB-618, medida: Ø40 × 22) entra 6.8 mm en la punta del eje hueco: labio a **41.2 mm** del eje de cabeceo (la punta del eje queda a 26 mm, como en la `.scad`). Sistemas de referencia y parámetros DH: [docs/sistemas_de_referencia.md](../../docs/sistemas_de_referencia.md).
- Coordenadas de E2 (todas las piezas de E2 y E3, en las dos variantes): eje J2 = eje Z en (x = −80, y = 0), eje del prismático = eje X. Las piezas que se mueven tienen el origen en x = 0 con J3 retraído: q3 es la x del origen de la brida y el intermedio va en q3/2. Frente de E2 en x = 13, extremo trasero de E2-B en x = −284 (204 mm detrás de J2; el alojamiento del final de carrera llega a −292). En la A: −457 (377 mm). NEMA 17 vertical sobre el cubo: eje en x = −40 y cara a y = 50 en la B (x = −58 e y = 47 en la A).
- Pose guardada: **E2 a +32.3° sobre la horizontal**, J3 retraído (q3 = 0).

### Rangos de movimiento (verificados por interferencias)

| Articulación | Rango libre | Limita |
|---|---|---|
| J1 | **−70° a +100°** respecto del árbol (v7.7, barrido de `SweepJ1.cs` cada 10° con J2 = 0 y J3 retraído; igual con J1 centrado en la v7.9). Límite por software recomendado: −65° … +95°. Home con el final de carrera en −68° (v7.13; en la v7.11, −67°). v7.12, con el telescópico: libre en −70°, −67°, 0° y +100° con J2 a −45°, 0° y +45° y J3 en 0 y 340 mm (`IntfCuerpos.cs`) | de −80° a −110° la cola de E2 y el tubo de E3 tocan el mástil de las cámaras; de +110° a +180° la herramienta y el cubo de E2 tocan el mástil; además, los cables |
| J2 | con el brazo apuntando al árbol: **−45° a +45°** libre con J3 retraído y extendido (barrido de `Sweep7.cs` cada 15°; con el tablero de 400 × 300, `SweepJ1.cs` a −45°, −30°, +30° y +45°; v7.9, con J1 centrado: ±45° libre también con J1 a −70° y +100°). No se probó más allá de ±45° | en la v6: abajo, horquilla contra la torre; arriba, el NEMA de la cola contra el tablero (en la v7 el NEMA ya no está en la cola) |
| J3 | 340 mm = 170 + 170 (relaciones de límite del interior y del intermedio) | con J3 extendido quedan 95 mm del intermedio dentro de E2 y 93 mm del interior dentro del intermedio. En la A: 98 mm de tubo dentro de E2 |

La esfera de trabajo necesita J2 entre −35° y +10° (sin carro de riel). Con el brazo apuntando a otro lado, la cola de E2 (20 cm en la B, 38 cm en la A) puede tocar la bandeja de electrónica o el tablero antes: revisar con `Sweep7.cs` si hace falta.

---

## 5. Lista de archivos

Desde la v7.25 cada pieza está en la carpeta de su subsistema; lo que depende del tubo, en `Tubo_30x30\` o `Tubo_31.75\`. La variante B tiene su propia carpeta (`10_Variante_B_Telescopico`) y lo que ya no se usa está en `_basurero\` (al final de esta sección).

### Raíz (ensamblajes generales)

| Archivo | Tipo | Cant. | Notas |
|---|---|---|---|
| CB-000C_CitriBot_v7C_Cremallera.SLDASM | ensamblaje | – | diseño con cremallera, tubo de 30 × 30 × 2: CB-100C + CB-200 + CB-300C + CB-400C (§3) |
| CB-000T_CitriBot_Cremallera_Tubo31.75.SLDASM | ensamblaje | – | v7.23: copia de CB-000C con CB-300T y CB-400T (las mismas 7 relaciones), tubo de 31,75 × 31,75 × 1,5 (§6.20) |

### 01_Base_J0 (eslabón fijo)

| Archivo | Origen | Tipo | Cant. | Notas |
|---|---|---|---|---|
| CB-100C_Base_J0_Camaras_Atras.SLDASM | **nuevo** (cremallera) | ensamblaje | – | eslabón 0 de la cremallera (CB-000C y CB-000T): CB-110, CB-120, CB-130, CB-140, CB-150C y CB-160. El de la variante B (CB-100, con CB-150) está en `10_Variante_B_Telescopico` |
| CB-110_Base_Tablero_Patas.SLDASM | nuevo (con piezas BCN3D) | ensamblaje | 1 | tablero + patas en la posición del `Base assembly` del BCN3D |
| CB-111_Tablero_Madera_400x300x16 | **nuevo** (v7.7; reemplaza al `Base fusta` 550 × 550 del BCN3D) | madera | 1 | origen en el eje J1, x hacia el árbol. Agujeros (v7.24): eje J1 Ø35, ranura del motor de J1 (40 × 50), 6 × Ø5,5 del carro y del tope del motor de J1, placa 1M2A 4 × Ø4.5, 4 × Ø4,5 y paso de cables (12 × 28) de la caja de electrónica, 2 × Ø5,5 del brazo del mástil (cremallera), patas 4 × Ø5.5; pilotos Ø2.5 para los tirafondos de CB-161 (arriba, 14 mm) y CB-162 (abajo, 12 mm) |
| CB-112_Pata_Base | BCN3D `Potes base B` | impreso | 4 | |
| CB-120_LazySusan_Fija_J1.SLDASM | BCN3D `Rotary Plate` | ensamblaje | 1 | |
| CB-121_Placa_Fija_J1_1M2A | BCN3D `1M2A` | impreso | 1 | |
| CB-122_Rodillo_LazySusan.SLDASM | BCN3D `Sistema rodaments` | ensamblaje | 8 | 625ZZ + M5x20 + separador M5x10 |
| CB-130_Modulo_Motor_J1.SLDASM | **nuevo** | ensamblaje | 1 | v7.24: carro CB-132 + tope CB-133, motor 37D, polea T5 10T; origen en el eje del motor sobre el tablero, x alejándose de J1 |
| CB-132_Soporte_Motor_J1_Tensor | **nuevo** (v7.24) | impreso PETG | 1 | carro del motor de J1: caja cerrada de 60 × 64 × 60 con paredes de 5; el 37D entra por abajo (Ø40) y se atornilla con 6 × M3 × 6 desde arriba (cajeados de 2); 4 colisas de 10 mm (−2 … +8 respecto del CAD) para 4 × M5 × 30 al tablero, que se aprietan desde arriba por los accesos de la tapa; asiento de una arandela M5 en la cara de adelante, donde empuja el tensor (§6.1) |
| CB-133_Tope_Tensor_J1 | **nuevo** (v7.24) | impreso PETG | 1 | tope fijo de 12 × 40 × 30 entre el carro y la lazy susan: tuerca M5 atrapada y tornillo M5 × 30 hexagonal empujador con contratuerca; 2 × M5 × 40 al tablero |
| CB-140_Modulo_Electronica.SLDASM | **nuevo** | ensamblaje | 1 | v7.24: caja CB-143 con tapa CB-144 y todo lo de adentro |
| CB-143_Caja_Electronica | **nuevo** (v7.24) | impreso PETG | 1 | caja de 196 × 100 × 65 (interior 190 × 94 × 62, paredes y piso de 3): separadores del Mega (patrón oficial), del Sabertooth 2x25 y del PCA9685, topes y precinto del UBEC, 4 × M4 al tablero desde adentro, aberturas del USB y del jack, del mazo del brazo (70 × 18, con 2 anclajes de precintos) y de 12 V, paso de cables en el piso; 4 columnas para la tapa (§6.9) |
| CB-144_Tapa_Caja_Electronica | **nuevo** (v7.24) | impreso PETG | 1 | tapa de 3 mm con pestaña de centrado, rejillas sobre el Sabertooth y sobre los drivers y agujeros para un ventilador de 40 mm opcional; 4 × M3 × 10 autorroscantes |
| CB-145_Bastidor_Electronica | **nuevo** (v7.26) | impreso | 1 (alternativa) | bastidor abierto, alternativa a la caja CB-143 + tapa CB-144 para imprimir en ≈ 3 h: marco de 196 × 100 con barras de 8 × 3, los separadores de la caja (mismos lugares, alturas y pilotos), base del UBEC con 4 topes y el precinto por afuera, los mismos 4 agujeros M4 al tablero y 2 agujeros para tirafondos de 3,5 opcionales; el paso de cables del tablero queda libre. No está en CB-140 (el ensamblaje sigue con la caja), pero está en su marco: verificado contra sus componentes, toca lo mismo que la caja (solo las roscas de los tornillos en los pilotos) |
| CB-160_Finales_Carrera_Base.SLDASM | **nuevo** (v7.11) | ensamblaje | 1 | marco árbol; finales de carrera de J1 y J0 |
| CB-161_Soporte_Final_Carrera_J1 | **nuevo** (v7.11) | impreso PETG | 1 | poste de 89 mm con nervio; colisas de ±2 mm para la altura del switch (M2x12 + tuerca); 2 tirafondos |
| CB-162_Soporte_Final_Carrera_J0 | **nuevo** (v7.11) | impreso PETG | 1 | placa 48 × 22 × 4 bajo el tablero, en el borde −y (provisoria); 2 tirafondos |
| CB-150C_Modulo_Camaras_Atras.SLDASM | **nuevo** (cremallera) | ensamblaje | – | mástil en (−415, 115), sobre el brazo CB-163C y el codo CB-165C (sin el pie CB-151) |
| CB-152_Mastil_Camaras_20x20x1.5 | **nuevo** | aluminio | 1 | tubo cuadrado 20 × 20 × 1.5, 627 mm |
| CB-153_Cabezal_Mastil | **nuevo** | impreso PETG 100 % | 1 | encastre del tubo + orejas del pivote de cabeceo (M5 × 30 + tuerca autoblocante) |
| CB-154_Adaptador_Soporte_Estereo | **nuevo** | impreso PETG | 1 | placa con lengüeta del pivote; la base del soporte va encima con 4 × M3x12 + tuerca (alojamientos hexagonales). v7.27: recortada a 37 × 27 × 8 (el ancho de la placa del medio de CB-156) y sin los topes de las puntas (operación `CB_v727_Recorte_placa`); se imprime boca abajo, sin soportes |
| CB-156_Soporte_Estereo_C270_Base | **usuario** (StereoVision_03) | impreso PETG | 1 | remodelada con las cotas del STL (sin los redondeos de 1 mm) + **4 agujeros Ø3.2 para el adaptador**: pared de 5.3 mm para las pinzas de las C270, 71 mm entre centros de tramo. Imprimir `cad/imprimir/01_Base_J0/CB-156_Soporte_Estereo_C270_Base.stl` (exportado de este modelo) |
| CB-157_Soporte_Estereo_C270_Tapa | **usuario** (StereoVision_03) | impreso PETG | 2 | importada del STL; traba la pinza de cada cámara (2 tornillos autorroscantes Ø3.5 × 10 a los postes) |
| CB-150P_Modulo_Camaras_Provisorio.SLDASM | **nuevo** (v7.27) | ensamblaje | – | módulo de cámaras provisorio, en el marco del árbol como CB-150: soporte CB-166 + adaptador CB-154 + StereoVision_03 (CB-156 + 2 × CB-157) + 2 C270 inclinadas 15° hacia arriba. No está en CB-100C (el mástil sigue en el CAD) |
| CB-166_Soporte_Camaras_Provisorio | **nuevo** (v7.27) | impreso | 1 | soporte sin mástil y lo más bajo posible en el centro del frente del tablero: base de 38 × 80 × 5 (de x 112 a 150, 4 tirafondos de 3,5 × 16) con las orejas del pivote M5 del cabezal CB-153 directamente encima (pivote a 20 mm del tablero) y un chaflán adelante para inclinar las cámaras de horizontal a unos 45° hacia arriba. Lentes (marco del árbol): (182,8; ±35,5; 78,0) horizontales, (166,1; ±35,5; 88,7) a 15° y (147,3; ±35,5; 94,6) a 30° |
| CB-163C_Brazo_Mastil_20x20x1.5_L367 | **nuevo** (cremallera) | aluminio | 1 | tubo 20 × 20 × 1,5 de 367 mm apoyado en el tablero (y 105 … 125); 2 × M5 pasantes al tablero en x −80 y −140 (agujerear al montar) |
| CB-165C_Codo_Mastil | **nuevo** (cremallera) | impreso PETG 40 % | 1 | 44 × 44 × 62: encastre del brazo y del mástil (girado −8.18°), 2 × M4 × 50 con tuerca |

### 02_Cintura_J1 (eslabón 1)

| Archivo | Origen | Tipo | Cant. | Notas |
|---|---|---|---|---|
| CB-200_Cintura_J1.SLDASM | nuevo | ensamblaje | – | |
| CB-201_Plato_Giratorio_Polea_J1_1M1B | BCN3D `1M1B` | impreso | 1 | plato con dientes T5 |
| CB-210_Torre_Cintura_2M1D_mod | **usuario** `2M1D.STEP` | impreso PETG | 1 | **modificado** (ver §6.3); v7.11: leva del final de carrera de J1 en la base (§6.17); v7.13: asiento Ø18.3 del buje del 5840 (§6.3) y leva de J1 más corta |
| CB-232_Soporte_Iman_J2 | **nuevo** | impreso PETG | 1 | sostiene el imán del AS5600 (ver §6.6) |

### 03_Hombro_E2_J2 (eslabón 2)

Las piezas de la cremallera están en coordenadas de E2 (eje del prismático = X, J2 en x = −80), con J3 retraído; las de las cámaras (CB-150C, CB-163C, CB-165C), en el marco del árbol (§6.19).

Lo común a los dos tubos:

| Archivo | Origen | Tipo | Cant. | Notas |
|---|---|---|---|---|
| CB-303_Tapa_E2_Soporte_AS5600 | **nuevo** | impreso PETG | 1 | reemplaza a `TE2` (ver §6.6). v7.15: oreja con el final de carrera de J2 (§6.17). Los dos tubos y la variante B |
| CB-306_Placa_Soporte_NEMA17_Prismatico | **nuevo** (v7) | impreso PETG 100 % | 1 | placa 62 × 62 × 5: el NEMA 17 se atornilla en la mesa (4 × M3x6) y la placa va a E2 con 4 × M3x10 en insertos. Los dos tubos y la variante B |
| CB-307_Soporte_Final_Carrera_J3 | **nuevo** (v7.11) | impreso PETG | 1 | **solo cremallera** (los dos tubos; con el de 31,75 va 1,75 mm más abajo): escuadra en el fondo del canal de E2 (x −452 … −434.5): base en el piso atravesada por el M5 del agujero de la polea loca (en la cremallera sin polea) y brazo lateral para el switch; imprimir apoyada sobre la cara exterior del brazo |
| CB-308C_Placa_Union_E2 | **nuevo** | impreso PETG 100 % | 4 | v7.19: placa de 44 × 63.5 × 4 con 4 agujeros avellanados para M3 × 12; va en las caras laterales de E2 (z ±27.5 … ±31.5), centrada en cada corte; la del lado −z es la misma pieza girada 180° |
| CB-311C_Buje_Eje_5840_E2 | **nuevo** | impreso PETG 100 % | 1 | v7.23: buje del eje del 5840 para E2 del diseño con cremallera (§6.20): doble D de Ø17,6 × 20,8 (planos a 13,6), agujero en D a presión (Ø8,05, plano a 3,0) hasta la punta del eje, tuerca M4 arriba de la punta (ranura lateral), tapa con paso Ø4,5 y piloto Ø2,5 de un prisionero M3 opcional. En CB-300C y CB-300T reemplaza a CB-305 |
| CB-432C_Pinon_m1_18d | **nuevo** | impreso o comprado | 1 | 18 dientes, Ø5, cubo Ø12 × 8 con prisionero M3 |

#### 03_Hombro_E2_J2\Tubo_30x30 (E2 para el tubo de 30 × 30 × 2)

| Archivo | Tipo | Cant. | Notas |
|---|---|---|---|
| CB-300C_Hombro_E2_Cremallera.SLDASM | ensamblaje | – | E2-C + NEMA 17 + piñón + AS5600 + finales de carrera de J2 y J3 |
| CB-301C_Eslabon_E2_Cremallera | impreso PETG | 1 (en 3 piezas) | E2 de la variante A (470 mm, cola de 377 mm detrás de J2) con la ranura de la cremallera (z −14.5…−7.5, y 14.8…28.5, de x −415 al frente) y la del pie (z −14.5…6.5, y 14.8…18, desde x −62). v7.18–v7.19: rebaje del canal en las 2 uniones (x −303 y −150) y, en las paredes laterales, los agujeros y las ranuras de las tuercas de las placas de unión (`CB_v719_*`). Es la pieza que usan los ensamblajes. v7.23: unión nueva del 5840 (`CB_v723_*`: cuello relleno a Ø29, asiento doble D de Ø17,8 para el buje CB-311C, paso Ø4,5 y cajeado Ø8 del M4 × 14 desde el canal; §6.20) |
| CB-301C1 / CB-301C2 / CB-301C3 (`_E2_Cremallera_Pieza_Trasera / _Media / _Cubo`) | impreso PETG | 1 + 1 + 1 | v7.18: las 3 piezas para imprimir, copias de CB-301C recortadas en x −303 y −150 (154, 153 y 163 mm; entran en la Ender 3 V2). v7.19: se unen con placas laterales CB-308C; en cada corte, agujeros Ø3.4 en (c ± 15, y −18 y 27) en las dos paredes (z ±17 … ±28) y ranuras de 5.9 × 2.8 para la tuerca (z ±19.8 … ±22.6) abiertas abajo (y −27.5) y arriba (y 36); rebaje de 1 mm del canal en la unión. v7.23: CB-301C3 tiene la unión nueva del 5840 (las mismas operaciones que CB-301C) |

#### 03_Hombro_E2_J2\Tubo_31.75 (E2 para el tubo de 31,75 × 31,75 × 1,5, v7.23)

Ver §6.20. Usa además todo lo de la cremallera que no depende del tubo (lo común de arriba, CB-431C, CB-505, CB-100C, CB-150C y la herramienta).

| Archivo | Tipo | Cant. | Notas |
|---|---|---|---|
| CB-300T_Hombro_E2_Tubo31.75.SLDASM | ensamblaje | – | copia de CB-300C con CB-301T; la escuadra CB-307, el switch de J3 y sus 2 M2 van 1,75 mm más abajo, con el piso del canal |
| CB-301T_Eslabon_E2_Tubo31.75 | impreso PETG | 1 (en 3 piezas) | copia de CB-301C (ya con la unión nueva del 5840) + canal de 32,75 × 32,75 (`CB_T_Canal_31.75`: z ±16,375, y −17,25 … 15,5) y rebajes de 0,7 en las uniones (x −303 y −150). La cara de arriba del tubo queda en y 15, como con el de 30. Queda a 2,1 mm del túnel de cables del AS5600 (antes 3) y a 3,4 mm de las ranuras de las tuercas de las placas |
| CB-301T1 / CB-301T2 / CB-301T3 (`_E2_Tubo31.75_Pieza_Trasera / _Media / _Cubo`) | impreso PETG | 1 + 1 + 1 | las 3 piezas para imprimir (154, 153 y 163 mm), cortadas como CB-301C1/C2/C3; se unen con las mismas placas CB-308C |

#### 03_Hombro_E2_J2\Pruebas (piezas de prueba, no van en el robot)

Siguen con el cuello en D viejo y el buje CB-305 (que está en `10_Variante_B_Telescopico\03_Hombro_E2_J2`).

| Archivo | Tipo | Cant. | Notas |
|---|---|---|---|
| CB-301C3P_Prueba_Mecanismo_Cremallera | impreso PETG (prueba) | 1 | v7.20: copia de CB-301C3 recortada a la unión del canal con sus paredes (x −150 … 13, y −22 … 36, z ±24), el asiento del NEMA (x −95 … −21, y 30 … 50, z ±33) y el cubo de J2 (disco r 29 alrededor de (−80, 0) en todo el espesor), con 3 ventanas hexagonales en las paredes laterales (y ±12) y una de inspección del piñón del lado −z (x −76 … −40, y 17 … 29, z −24 … −14). 299 cm³ (el cubo, 631). Como es un recorte de E2-C, se monta en el 5840 igual que el cubo y no puede chocar donde E2-C no choca. Verificada en un ensamblaje temporal con placa, NEMA, piñón, tubo impreso, cremalleras, brida y tapón: sin choques en q3 = 0, 170 y 340. Imagen `06_Imagenes/CB-301C3P_Prueba_Mecanismo_trimetric.png` |
| CB-309C_Banco_Prueba_Pinon_Cremallera | impreso PETG (prueba) | 1 | v7.21: copia de CB-301C3 recortada a x −95 … −21 (el largo del asiento del NEMA, así el perfil solo se achica hacia adelante y se imprime parada sin soportes), y ≥ 5, z ±24 abajo de y 30 y ±33 arriba. Se agregan el piso del canal (z ±16, y 5 … 15: la cremallera CB-431C apoya el pie en y 15, como sobre el tubo) y las paredes enteras (z ±15.5 … ±24, y 5 … 30: tapan el hueco r 20 alrededor del eje J2). Mismo asiento de la placa CB-306 (insertos en x −83/−33, z ±25), hueco del piñón, ranura de la cremallera (z −14.5 … −7.5, techo en y 28.5) y ranura del pie (desde x −62). 74 × 44 × 70 mm, 110 cm³ (v7.22). Verificado en un ensamblaje temporal con placa, NEMA, piñón y una cremallera corrida 59, 83 y 107 pasos (piñón cerca de un extremo, en el medio y cerca del otro): solo el contacto de los dientes (0,01 mm³). Imagen `06_Imagenes/CB-309C_Banco_Prueba_Pinon_Cremallera_trimetric.png` |
| CB-310C_Adaptador_Hombro_Banco_Prueba | impreso PETG (prueba) | 1 | v7.22: copia de CB-301C3 recortada al disco r 29 alrededor de J2 (−80, 0), con el canal del tubo lleno (z ±16, y −16 … 5) y la ventana del AS5600 llena debajo de la espiga (z 15 … 21) y vaciada con un cono de 45° desde z 21 (Ø40.6). Se quita todo lo de arriba de y 5 entre z ±24.2 (lugar del banco) y, del lado de la torre, lo de arriba de y 10.5 (queda el buje del 5840, con chaflán de 45° desde z −24.2). 4 × M3 × 20 desde abajo en (x, z) = (−91, ±6) y (−62, ±6): paso Ø3.4 de y −10 a 5 y cabeza en Ø6.5 abierto abajo; insertos M3 en el piso del banco (Ø4.2, y 5 … 12). El banco suma el rebaje r 20.3 en z 21 … 24.1 para la espiga de CB-303 (llega a z 22). 58 × 58 × 85.5 mm, 104 cm³; se imprime con la cara z 35 en la cama. Verificado en un ensamblaje temporal con el banco, CB-305, CB-506, CB-303, el AS5600, el switch de J2, la placa, el NEMA, el piñón y una cremallera: solo los contactos que ya tiene CB-300C (buje en D, 0.3 mm³) y el de los dientes. Como banco + adaptador están dentro del volumen de E2-C, J2 gira con el mismo espacio que E2. Imágenes `06_Imagenes/CB-310C_Adaptador_Hombro_Banco_Prueba_{trimetric,dimetric}.png` |

### 04_Prismatico_E3_J3 (eslabón 3 de la cremallera)

Lo común a los dos tubos:

| Archivo | Origen | Tipo | Cant. | Notas |
|---|---|---|---|---|
| CB-431C_Cremallera_m1_58d | **nuevo** | impreso PETG 100 % | 2 | módulo 1, 20°, 58 dientes = 182.2 mm (número entero de pasos: los dos tramos siguen sin salto); pie de 20 × 2.5 sobre el tubo con 3 agujeros M3 avellanados (remaches o tornillos) |

#### 04_Prismatico_E3_J3\Tubo_30x30

| Archivo | Tipo | Cant. | Notas |
|---|---|---|---|
| CB-400C_Prismatico_E3_Cremallera.SLDASM | ensamblaje | – | tubo + brida + tapón + 2 tramos de cremallera + herramienta; se mueve q3 |
| CB-401_Tubo_E3_Aluminio_30x30x2 | aluminio | 1 | v7: tubo cuadrado 30 × 30 × 2, largo 440 mm, 2 agujeros Ø3.2 para los pasadores (ver §6.5) |
| CB-401P1_Tubo_E3_Impreso_Trasero / CB-401P2_Tubo_E3_Impreso_Delantero | impreso | 1 + 1 | v7.17, en lugar del tubo de aluminio CB-401 (tubo provisorio: volvió del basurero en la v7.28): mismo exterior 30 × 30 y mismos encastres de la brida y del tapón (26 × 26 × 22) y agujeros de los pasadores; paredes de 4 mm; tramos x −425 … −195 (+ espiga hueca 21.6 × 20 hasta −175) y −195 … 15; resaltes Ø9 con piloto Ø2.5 bajo los 6 agujeros de la cremallera (v7.29: medidos en el CAD, coinciden con los de CB-431C). v7.18: la unión va con 2 × M3 × 30 avellanados (cono de 90° en +z) y tuerca hundida (hexágono 5.7 × 2.6 en −z) en x −189 y −181, al ras: sin pegamento. Verificado en un ensamblaje temporal con CB-300C, brida, tapón y cremalleras: sin choques en q3 = 0, 170 y 340. Los ensamblajes siguen con el de aluminio (por fuera son iguales) |
| CB-402_Brida_E3_Herramienta | impreso PETG | 1 | v6: placa 80 × 80 × 10 con 4 × Ø5.4 en rombo r = 28.5 + tapón 25.8 × 20 dentro del tubo |
| CB-403_Tapon_Trasero_Pinza_Correa | impreso PETG 100 % | 1 | v7: tapón trasero del tubo; aprieta el final de carrera de J3 (la pinza de correa quedó de la variante A y no se usa) |
| CB-420C_Tramo_E3_Cremallera.SLDASM | ensamblaje | – | tubo + brida + tapón + 2 tramos de cremallera (sin herramienta; lo usa CB-450C) |
| CB-450C_Prismatico_Cremallera_Solo.SLDASM | ensamblaje | – | el mecanismo solo: relación `Pinon_cremallera_D18` y estudio `Movimiento_cremallera` |

#### 04_Prismatico_E3_J3\Tubo_31.75

| Archivo | Tipo | Cant. | Notas |
|---|---|---|---|
| CB-400T_Prismatico_E3_Tubo31.75.SLDASM | ensamblaje | – | copia de CB-400C con el tubo, la brida y el tapón nuevos |
| CB-401T_Tubo_E3_Aluminio_31.75x1.5 | aluminio | 1 | 31,75 × 31,75 × 1,5, 440 mm (x −425 … 15), centrado en y −0,875; 2 agujeros Ø3,2 de arriba abajo a 10 mm de cada punta; SR3 igual que en CB-401 (copia). 216 g y 94 % de la rigidez del de 30 × 30 × 2 |
| CB-401TP1_Tubo_E3_Impreso_31.75_Trasero / CB-401TP2_Tubo_E3_Impreso_31.75_Delantero | impreso | 1 + 1 | v7.29, provisorio en lugar del tubo de aluminio CB-401T: 31,75 × 31,75 centrado en (y −0,875, z 0), paredes de 4 (hueco de 23,75), encastres de 28,75 × 22 para los tapones de CB-402T y CB-403T y agujeros de los pasadores Ø3,2 en x 5 y −415; tramos x −425 … −195 (+ espiga hueca 21,6 × 20 hasta −175, la misma del de 30) y −195 … 15 (encastre de la espiga de 22 × 22 centrado en (0, 0)); resaltes Ø9 con piloto Ø2,5 bajo los 6 agujeros de la cremallera. Unión con 2 × M3 × 30 avellanados en x −189 y −181 (cabeza en z 15 con rebaje Ø6,6 de 0,875, tuerca hundida 3,49 con el fondo en z −12,4). 104,7 + 89,6 cm³. Verificado con CB-300T (`TuboT.cs ver`). Los ensamblajes siguen con el de aluminio (por fuera son iguales) |
| CB-402T_Brida_E3_Tubo31.75 | impreso PETG | 1 | copia de CB-402: la misma placa de 80 × 80 × 10 en el mismo lugar (la herramienta no se mueve); tapón de 28,5 × 20 con chaflanes de 1 (radio de adentro del tubo), centrado en el tubo (0,875 más abajo) |
| CB-403T_Tapon_Trasero_Tubo31.75 | impreso PETG 100 % | 1 | copia de CB-403 sin la pinza de la correa (venía de la variante A): tapón de 28,5 × 20 y tapa de 31,55 × 5 centrados en el tubo; aprieta el final de carrera de J3 |

### 09_Herramienta

| Archivo | Pieza del STEP | Notas |
|---|---|---|
| CB-600_Herramienta.SLDASM | `Ensamblaje` | ensamblaje de la herramienta (importado, piezas separadas) |
| CB-601_Horquilla_U | HorquillaU | placa de 8 mm con 4 × Ø5.4 en rombo de radio 28.5 (mismo patrón que la brida CB-402) |
| CB-602_Porta_Servo | PortaServo | v7.3: ranura para el cable del servo de torsión |
| CB-603_Caja_Torsion / CB-604_Tapa_Caja | Caja / Tapa | v7.4: ventana para el cable del servo de torsión en la caja |
| CB-605_Polea_Servo_GT2 / CB-606_Eje_Hueco_Polea | PoleaServo / EjeHueco_Polea | transmisión de la torsión; v7.4: punta 2 mm más larga con ranura para seguro |
| CB-607_Separador | Separador | |
| CB-610_Servo_MG996R_Muneca / CB-611_Servo_MG996R_Torsion | MG996R_1-0 / MG996R | subensamblajes; comparten CB-612_MG996R_Cuerpo y CB-613_MG996R_Componente1 |
| CB-614_Horn_Servo_D20 | servo_Horn_round_20mm | 2 |
| CB-615_Rodamiento_5972K217 / CB-616_Rodamiento_5972K91 | rodamientos McMaster | 2 + 1 |
| CB-618_Ventosa_JXD_40 | (nuevo, v7.2) | ventosa medida por el usuario: goma con labio Ø40 y cuello Ø25 (15) + inserto de 7, Ø19 con planos a 17 y rosca hembra G1/4 |
| CB-619_Racor_6mm_G1-4 | (nuevo, v7.2) | racor recto push-in 6 mm × 1/4" BSP con junta, alto 22.9; hexágono 12 (medido), anillo Ø14 estimado |
| CB-620_Llave_Montaje_Racor | (nuevo, v7.2) | herramienta impresa, no va en el robot: tubo Ø19.8 × 77 con hexágono de 12.4 en la punta para apretar el racor desde el lado de la polea |
| CB-621_Separador_Eje_Hueco | (nuevo, v7.4) | impreso, Ø30.4 / Ø33.4 × 4.5: entre el cubo del eje y el rodamiento de la tapa |
| CB-622_Arandela_Seguro_Eje | (nuevo, v7.4) | impresa, Ø30.3 / Ø33.4 × 1: entre el rodamiento del piso y el seguro |
| CB-623_Seguro_DIN471_30 | (nuevo, v7.4) | seguro DIN 471 para eje de 30 (comprado), modelo simplificado |

### 05_Comerciales

| Archivo | Descripción | Cant. |
|---|---|---|
| CB-501_Motor_37D_90-1_Encoder64CPR | motorreductor 37D 90:1, 6/12 V, encoder 64 CPR (modelo según plano Pololu 37D) | 1 |
| CB-502_Motor_Sinfin_5840-36ZY | motorreductor sinfín 5840 (caja + motor), según el plano del vendedor (§6.2) | 1 |
| CB-506_Eje_Salida_5840_D8 | eje de salida del 5840 (Ø8, plano a 7, 15 mm desde el buje), modelado aparte porque gira con E2 (es parte del mismo motor) | (1) |
| CB-504_Iman_Diametral_D6x2.5 | imán de neodimio diametral Ø6 × 2.5 mm | 1 |
| CB-505_Motor_NEMA17_Prismatico | NEMA 17 de 40 mm (tipo 17HS4401); en la v7 va vertical sobre el cubo de E2 | 1 |
| HW_Polea_GT2_20T_D5 | polea GT2 20 dientes, agujero 5 mm (eje del NEMA 17 de J3) | 1 |
| HW_Polea_Loca_GT2_20T_D5 | polea loca GT2 20 dientes, agujero 5 mm, con rodamientos (punta de la cola) | 1 |
| HW_Polea_Loca_GT2_16T_D3 | polea loca GT2 16 dientes, agujero 3 mm (solo variante B) | – |
| HW_Polea_T5_10T_eje6 | polea T5 10 dientes, ancho 17, **agujero 6 mm** | 1 |
| HW_Rodamiento_608ZZ_8x22x7 | rodamiento 608ZZ | 2 |
| HW_Rodamiento_625ZZ_5x16x5 | rodamiento 625ZZ (rodillos de la lazy susan) | 8 |
| Correa T5 de 16 mm (no modelada) | según BOM del BCN3D | 1 |

### 05_Comerciales\Electronica (modelos que pasó el usuario en `Cambios\`)

| Archivo | Origen | Notas |
|---|---|---|
| CB-503_Modulo_AS5600 | `as5600-5\AS5600.stp` | convertido a pieza multicuerpo; **se quitó el imán** que traía el modelo |
| CB-507_Arduino_Mega_2560 | `arduino-mega-19\Adruino Mega.SLDPRT` | reconvertido a sólido sin historial: el original tenía errores en `Body-Move/Copy1..3` |
| CB-508_RAMPS_1.4 | `shield-ramps-1-4-1\Shield Ramps 1.4.stp` | trae solo la RAMPS (sin Mega); cuerpo principal como superficie (ver §1). Encastrada sobre los conectores del Mega |
| CB-509_Driver_A4988 | `a4988-8\A4988.stp` | convertido a pieza multicuerpo; ubicado en un zócalo de la RAMPS (el del prismático) |
| CB-515_Camara_Logitech_C270 | **nuevo** (modelo simplificado) | cuerpo 73 × 32 × 22, lente Ø14 centrada (en la real está algo corrida); la pinza de monitor no está modelada y la altura de la cámara sobre el soporte es aproximada |
| CB-518_Sabertooth_2x25 | **nuevo** (v7.24) | modelo simple del Sabertooth dual 25A: PCB 65 × 80, disipador y borneras (21 de alto), 4 agujeros Ø3,2 en 44,45 × 57,15 (1,75 × 2,25 pulgadas, manual del fabricante; se supone centrado en el PCB) |
| CB-519_UBEC_6V | **nuevo** (v7.24) | modelo simple del UBEC 6 V 5 A: 45 × 25 × 12, sin cables |
| CB-516_Microswitch_Palanca_19.8x6.4 | **nuevo** (v7.11, medidas del usuario) | cuerpo 19.8 × 6.4 × 9.5, agujeros Ø2.35 a 9.5 y a 2.9 de la base, palanca metálica plana sin rueda (confirmado) que opera a 10.2 sobre los agujeros (13.1 sobre la base); terminales 1-3-2 abajo. Se usa 3 veces |
| CB-517_Modulo_PCA9685 | **nuevo** (v7.11, medidas del usuario) | 62.7 × 25.3, agujeros para M2.5 a 3 mm de los bordes (56.7 × 19.3; Ø2.7 en el modelo); tira de 16 salidas en un borde largo, bornera V+ en el otro, headers de control en las puntas |

### Tornillería (05_Comerciales\Tornilleria)

> Esta tabla no se actualizó en la v7.24: las filas que nombran CB-131, la bandeja (CB-141) o CB-142 cuentan la tornillería vieja de la base. La de la v7.24 (carro CB-132 con el tope CB-133, caja CB-143 con la tapa CB-144) está en la [BOM](../../bom/BOM.md) (H01–H44).

| Pieza | Cant. | Uso |
|---|---|---|
| HW_M3x6_Allen_DIN912 | 4 (+ 4 no modelados) | 4 AS5600 → tapa-soporte; los 4 del NEMA 17 → placa CB-306 no están modelados |
| HW_M3x8 | 11 | 6 motor 37D → soporte CB-131 (máx. 3 mm de rosca en la caja); 5 Arduino Mega → bandeja |
| HW_M3x10 | 7 (+ 4 no modelados) | 3 tapa-soporte → E2; 4 Sabertooth → bandeja; los 4 de la placa CB-306 → insertos de E2 no están modelados |
| (no modelados, v7) | – | 1 M5x70 + tuerca autoblocante + 2 arandelas (eje de la polea loca); 4 insertos térmicos M3; 2 pasadores Ø3 × 30 (tubo → brida y tapón) |
| HW_M4x30 | 10 | 4 soporte motor J1 → tablero; 2 soporte del imán → torre; 4 bandeja → tablero |
| HW_M4x40 | 4 | placa 1M2A → tablero |
| HW_M4x45 | 6 | torre → plato 1M1B |
| HW_M5x20 + HW_Separador_M5x10 | 8 + 8 | ejes de los rodillos |
| HW_M5x30 | 4 | patas → tablero |
| HW_M4x10_Allen_DIN912 | 2 | motor 5840 → torre (5.5 mm de pared + 4.5 mm en la rosca M4 del motor, que tiene 6). En el montaje lleva arandela M4 DIN 125 (no modelada): quedan 3.7 mm de rosca, alcanza |
| HW_M8x65 + HW_Separador_M8x20 (2) + HW_Tuerca_M8_Autoblocante | 1 + 2 + 1 | eje central de J1; el separador es un tubo de aluminio 10 × 8 de 20 mm (v7.11: el de Ø12 no entraba en el agujero Ø11 del plato) |
| HW_M2x10 | 4 | autorroscantes: 2 final de carrera de J0 → CB-162, 2 final de carrera de J3 → CB-307 |
| HW_M2x12 + HW_Tuerca_M2 | 2 + 2 | final de carrera de J1 → poste CB-161 (colisas) |
| HW_M2.5x8 | 4 | autorroscantes: PCA9685 → CB-142 |
| HW_Tirafondo_3.5x16 | 6 | CB-142, CB-161 y CB-162 → tablero (pilotos Ø2.5 en CB-111) |
| HW_Tuerca_M4_Autoblocante | 18 | 6 torre/plato, 4 placa 1M2A, 4 soporte J1, 4 bandeja |
| HW_Tuerca_M4 | 2 | soporte del imán (dentro de la torre) |
| HW_Tuerca_M5_Autoblocante | 12 | 8 rodillos, 4 patas |
| HW_Arandela_M4 / HW_Arandela_M5 | 12 / 4 | bajo el tablero |

### 10_Variante_B_Telescopico (variante B, telescópica: alternativa)

Fue el prismático oficial de la v7.12 a la v7.24; desde la v7.25 queda como alternativa, con sus piezas ordenadas por subsistema. Usa además lo común de `01_Base_J0`, `02_Cintura_J1`, `03_Hombro_E2_J2` (CB-303 y CB-306), `05_Comerciales` y `09_Herramienta`.

| Carpeta | Archivo | Tipo | Cant. | Notas |
|---|---|---|---|---|
| `10_Variante_B_Telescopico\` | CB-000_CitriBot_Ensamblaje_General.SLDASM | ensamblaje | – | el robot con el telescópico: CB-100 + CB-200 + CB-300B + CB-410B + CB-400B (§3) |
| `10_Variante_B_Telescopico\01_Base_J0` | CB-100_Base_J0.SLDASM | ensamblaje | – | eslabón 0 de la variante B: como CB-100C, con CB-150 en lugar de CB-150C |
| `10_Variante_B_Telescopico\01_Base_J0` | CB-150_Modulo_Camaras.SLDASM | ensamblaje | 1 | marco: origen en el eje J1 sobre el tablero, x hacia el árbol (ver §6.11) |
| `10_Variante_B_Telescopico\01_Base_J0` | CB-151_Pie_Mastil_Camaras | impreso PETG 100 % | 1 | 60 × 60 × 6 + encastre del tubo; 4 tirafondos 4 × 12 al tablero, prisionero M4 |
| `10_Variante_B_Telescopico\03_Hombro_E2_J2` | CB-300B_Hombro_E2_v7B.SLDASM | ensamblaje | – | E2 + NEMA 17 + poleas 20T + correa de la etapa 1 + AS5600 + final de carrera de J3 |
| `10_Variante_B_Telescopico\03_Hombro_E2_J2` | CB-301B_Eslabon_E2_v7B_Telescopico | impreso PETG | 1 | cubo del Rx + manga de 297 mm (canal 31 × 31 y ranura de la correa), pasador Ø5 de la polea loca en el techo, anclaje de la correa 2:1 a 72 mm delante de J2, SR2 y alojamiento del final de carrera de J3 en la pared trasera (v7.12) |
| `10_Variante_B_Telescopico\03_Hombro_E2_J2` | CB-305_Buje_D8_Hombro | impreso o aluminio | 1 | acople eje D8 ↔ cubo de E2. En la cremallera lo reemplaza el buje CB-311C (v7.23); lo usan todavía las piezas de `03_Hombro_E2_J2\Pruebas` |
| `10_Variante_B_Telescopico\04_Prismatico_E3_J3` | CB-410B_Tramo_Intermedio_v7B.SLDASM | ensamblaje | – | se mueve q3/2 |
| `10_Variante_B_Telescopico\04_Prismatico_E3_J3` | CB-411B_Tubo_Intermedio_30x30x2_L275 | aluminio | 1 | ventana 14.5 × 9.4 adelante y muesca 3 × 9.4 atrás para las poleas 16T, 4 agujeros roscados M3 arriba |
| `10_Variante_B_Telescopico\04_Prismatico_E3_J3` | CB-412B_Tapon_Trasero_Intermedio_Polea | impreso PETG 100 % | 1 | tapón trasero con la polea 16T trasera (M3x25); aprieta el final de carrera de J3 en home |
| `10_Variante_B_Telescopico\04_Prismatico_E3_J3` | CB-413B_Soporte_Polea_Delantera | impreso PETG 100 % | 1 | polea 16T delantera (M3x20), 2 × M3x4 al tubo |
| `10_Variante_B_Telescopico\04_Prismatico_E3_J3` | CB-414B_Buje_Delantero_Intermedio | impreso PETG 100 % | 1 | guía del interior (20.4 mm), en U abierta arriba para la correa |
| `10_Variante_B_Telescopico\04_Prismatico_E3_J3` | CB-415B_Pinza_Correa_Etapa1 | impreso PETG 100 % | 1 | une el intermedio con la correa del motor, 2 × M3x5 |
| `10_Variante_B_Telescopico\04_Prismatico_E3_J3` | CB-441B_Correa_GT2_6mm_Etapa1 / CB-442B_Correa_GT2_6mm_Multiplicador | correa | 1 + 1 | dibujadas sin dientes; la 2:1 va dentro de CB-410B |
| `10_Variante_B_Telescopico\04_Prismatico_E3_J3` | CB-400B_Prismatico_E3_v7B.SLDASM | ensamblaje | – | tramo interior (E3) + herramienta; se mueve q3 |
| `10_Variante_B_Telescopico\04_Prismatico_E3_J3` | CB-421B_Tubo_Interior_20x20x1.5_L263 | aluminio | 1 | E3; SR3 (v7.12) |
| `10_Variante_B_Telescopico\04_Prismatico_E3_J3` | CB-422B_Buje_Trasero_Interior_Pinza_2a1 | impreso PETG 100 % | 1 | patines de 25.6 mm y pinza de la correa 2:1 |
| `10_Variante_B_Telescopico\04_Prismatico_E3_J3` | CB-432B_Brida_E3_Herramienta_20x20 | impreso PETG 100 % en el tapón | 1 | misma placa que CB-402, tapón para el tubo de 20 × 20 |
| `10_Variante_B_Telescopico\04_Prismatico_E3_J3` | CB-420B_Tramo_Interior_v7B.SLDASM | ensamblaje | – | interior sin la herramienta (lo usa CB-450B) |
| `10_Variante_B_Telescopico\04_Prismatico_E3_J3` | CB-450B_Prismatico_Telescopico_Solo.SLDASM | ensamblaje | – | el mecanismo solo, con el estudio de movimiento `Movimiento_telescopico` |
| `10_Variante_B_Telescopico\13_Brazo_Solo` | CB-001_Brazo_Solo.SLDASM + CB-100S, CB-200S, CB-300BS, CB-400BS y CB-600S | ensamblajes | – | el brazo solo (sin base de madera, electrónica, cámaras ni motores), con copias S de los subconjuntos (§6.16) |

### `_basurero` (ya no se usa, v7.25)

En la raíz del repo, con la misma ruta que tenían (`_basurero\cad\solidworks\…`). Ningún ensamblaje los usa. Detalle y STL: [_basurero/LEEME.md](../../_basurero/LEEME.md).

| Archivo | Estaba en | Por qué |
|---|---|---|
| CB-131_Soporte_Motor_J1_37D | `01_Base_J0` | v7.24: lo reemplazan el carro CB-132 y el tope CB-133 |
| CB-141_Bandeja_Electronica | `01_Base_J0` | v7.24: la reemplaza la caja CB-143 (sus separadores del Mega seguían al modelo agrandado CB-507) |
| CB-142_Soporte_PCA9685 | `01_Base_J0` | v7.24: el PCA9685 va dentro de la caja CB-143 |
| CB-510_Sabertooth_2x60 | `05_Comerciales\Electronica` | v7.24: el del laboratorio es el 2x25 (CB-518) |
| CB-617_Ventosa_5427A638 | `09_Herramienta` | v7.2: la reemplazó la ventosa JXD (CB-618) |
| CB-000_CitriBot_Ensamblaje_General.step, CB-000C_CitriBot_v7C_Cremallera.step, CB-450C_Prismatico_Cremallera_Solo.step | `07_STEP` | v7.16: quedaron viejos (el de CB-000 tiene la variante A; los de la cremallera no tienen los cambios de la v7.17 a la v7.24). Hay que volver a exportarlos (§1) |

---

## 6. Qué se cambió y por qué

### 6.1 Motor de la cintura: 37D en lugar del NEMA 17 (CB-130 / CB-131 / tablero)

> **v7.24: carro con tensor (CB-132 + CB-133).** El soporte CB-131 sostenía la tensión de la correa solo con el roce de 4 × M4 en colisas, y el pico de la correa (hasta ≈ 600 N si J1 se traba: 4,9 N·m del 37D sobre la polea de Ø15,9) lo podía correr. Ahora el motor va en un carro cerrado que corre en 4 colisas de 10 mm (4 × M5 × 30, apretados desde arriba con una llave Allen de 4 larga por los accesos de la tapa) y un **tope fijo** entre el carro y la lazy susan, con una tuerca M5 atrapada y un **tornillo M5 × 30 hexagonal que empuja el carro** (asiento de una arandela M5 en su cara) **con contratuerca**: la correa tira del carro hacia J1 y el tornillo lo frena a compresión. Para tensar: aflojar los 4 M5 del carro, girar el tornillo con una llave de 8 (de costado), apretar la contratuerca y los 4 M5. Rango: distancia entre ejes de 138,4 a 148,4 mm, para correas T5 cerradas de 590 a 605 mm (600 mm: 144,3). En el CAD el carro está en 140,41, como antes.

- El 37D tiene la caja Ø36.8 con el **eje descentrado 7 mm**. Con el eje en la misma posición que el NEMA (para no tocar la correa ni el plato 1M1B), la caja no entra en la cavidad de 44.3 mm del `1M3A`. Se diseñó **CB-131**: mismo patrón de 4 × M4 (64.8 × 64.8 mm, mismos agujeros del tablero), placa superior con 6 × M3 en círculo Ø31 (patrón Pololu) y paso Ø13 para el buje del motor.
- La polea tiene que quedar a la altura de los dientes del 1M1B, y el motor mide 70.1 mm + 6 mm de buje. Por eso el motor **sobresale 15.1 mm por debajo de la cara del tablero**: se agregó un **agujero pasante Ø42** en `CB-111`.
- Polea: T5 de 10 dientes como el BCN3D pero con **agujero de 6 mm**, en la misma posición. Correa T5 de 16 mm del BOM del BCN3D. Relación ≈ 10:1.

### 6.2 Motor del hombro: el Rx-rcp-003 **no** usaba un 5840

El ensamblaje del Rx-rcp-003 usa un **JGY-370** en el hombro, no un 5840. El 5840 se modeló desde cero. En la v6 se rehízo con el **plano del vendedor** ("Product size"):

| Cota | Plano (modelo v6) | Modelo anterior (v1–v5) |
|---|---|---|
| Caja | 40 × 58 × 27; eje a 20 mm del borde superior y 38 del lado motor | 40 × 58 × 26.8; eje a 19 / 39 |
| Fijación | **4 × M4 prof. 6** en resaltes Ø7.6 que sobresalen **2 mm** de la caja; pares a 11.05 y 29 mm del eje, separación 27.5 (el inferior izquierdo es colisa) | 4 × M6 a 27.7 × 39.7, caja plana |
| Buje frontal | Ø18.5 × 5 desde la caja | Ø18.6 × 4 |
| Eje | Ø8, plano a 7 mm de 13 mm, punta a 20 mm de la caja | Ø8, punta a 19 mm |
| Atrás | buje Ø18.5 × 4.45 | tapa Ø17 × 4 |
| Motor | Ø36 × 62, corrido 2 mm hacia un costado | Ø36 × 63 centrado |

- El plano de apoyo contra la torre son los **resaltes de 2 mm**, no la caja. El origen del modelo está en ese plano, así que la posición del motor en CB-200 no cambió.
- Datos de catálogo del 5840 de 12 V y 12 rpm: ≈ 70 kg·cm (un vendedor; no aclara si es nominal o de bloqueo), 9 rpm con carga, 0.3 A en vacío y 6.5 A en bloqueo. El Sabertooth 2x25 alcanza.

> **v7.13: medido en el motor comprado** (cara de la caja dibujada por el usuario en Fusion): eje a 20 mm del borde superior (igual), par de abajo a **28.5** del eje y separado **27.0**, par de arriba a 10.5, resaltes Ø7 × 2, resaltes lisos en (±5.5, −15.5), buje Ø18 × 4. CB-502 tiene los resaltes, los agujeros y el diámetro del buje medidos (el largo del buje queda en 5: pasa el asiento de la torre y entra 1 mm en el Ø32). Antes de imprimir la torre, probar el motor en la pieza CB-211 (`12_Pruebas`).

### 6.3 Torre 2M1D (CB-210)

Tu 2M1D trae la base Ø160 con los 6 × M4 en Ø136 que coinciden con el plato 1M1B del BCN3D (se monta con los mismos M4x45). El alojamiento del motor del hombro es el del E1 original del Rx y **no coincide con el 5840**. Se agregó:

- `CB_v713_Avellanado_M4_D11.5` + `CB_v713_Agujeros_M4_motor5840_medido`: 2 × Ø4.5 para el **par de agujeros del lado motor** del 5840 (M4, a 28.5 mm bajo el eje y ±13.5, medidos en el motor comprado; hasta la v7.12, `CB_v6_…` a 29 y ±13.75 según el plano del vendedor), con la cabeza Allen M4 hundida 2.5 mm en el avellanado Ø11.5 (el faldón de E2 pasa a 1 mm). El avellanado atraviesa el anillo Ø56 de la cara de afuera para que entre la cabeza (v7.13; antes era Ø11 en el centro de los pasos M6, `CB_Avellanado_M6_D11x6.5`). Los pasos Ø6.4 de la versión M6 se rellenaron (`CB_v6_Relleno_pasos_M6`).
- `CB_v713_Asiento_buje_D18.3`: anillo de 2 mm dentro del agujero Ø32, en la cara donde apoya el motor (y 191.2 … 193.2), que deja Ø18.3. El buje Ø18 del 5840 entra 2 mm, con 0.15 mm de juego por lado, y centra el motor en el eje J2: así los 2 M4 solo frenan el giro. Del lado de E2 el agujero sigue Ø32 (ahí entra el cubo de E2).
- El **otro par** del 5840 cae dentro del alojamiento Ø44 donde gira el anillo de E2: **no se usa**.
- Los 2 agujeros originales (Ø6.4 + Ø10, a 49.2 mm bajo el eje J2 y ±18.1) quedan libres. No sirven para una abrazadera de la lata del 5840: la lata (Ø36, corrida 2 mm) queda delante de uno de ellos.
- `CB_Agujeros_M4_soporte_AS5600`: 2 × Ø4.4 para el soporte del imán (tuercas por dentro de la torre, debajo del motor).

### 6.4 E2 (CB-301) y buje (CB-305)

- Cubo recortado **4.5 mm** (`CB_Recorte_cubo_4.5mm`) para no chocar con el buje del 5840. Con el motor del plano quedan **1.5 mm** entre el buje Ø18.5 y el cubo, y el eje entra 13.5 mm en el buje CB-305.
- El cubo de E2 tiene agujero en **D (Ø12.4 con plano a 5.12 mm)**. El buje **CB-305** tiene el exterior en D (calza en E2) y el interior en D para el eje D8 del 5840. Pegar con epoxi; si se imprime, PETG al 100 % o mejor en aluminio.
- El eje Ø8 del 5840 está modelado aparte (**CB-506**) para que gire con E2 al mover J2.
- **v6**: del E2 del Rx solo queda el cubo del hombro, con el anillo, el agujero en D, la ventana Ø40 y los pilotos de la tapa. Features `CB_v6_*`:
  - se corta el frente a 93 mm del eje J2 (x = 13) y el boss trasero;
  - se rellenan el alojamiento del NEMA 14 y el canal viejo;
  - cola 55 × 55 hasta x = −491.5 (411.5 mm detrás del eje J2);
  - canal 31 × 31 para el tubo, abierto adelante;
  - placa trasera de 6 mm con paso Ø23 para el buje del NEMA 17 y 4 × M3 con alojamiento de cabeza desde el canal;
  - túnel de 10 × 5 para los cables del AS5600, desde la ventana hasta la salida lateral del extremo trasero.
- **v7** (features `CB_v7A_*` y `CB_v7_*`):
  - cola cortada a x = −457 (**377 mm** detrás del eje J2) con pared trasera de 5 mm;
  - techo de la cola subido de y = 27.5 a **y = 36** y **ranura de 22 × 15.5 mm** sobre el canal, donde corre el lazo de la correa;
  - base de la placa CB-306 sobre el cubo (y = 42, el cubo del Rx se rebaja ahí), 4 agujeros Ø4.2 para insertos M3, paso Ø8 del eje del motor y bolsillo de 36 × 36 × 10 para la polea;
  - agujero vertical Ø5.3 del eje de la polea loca, 362 mm detrás de J2;
  - salida del túnel de cables del AS5600 movida al nuevo extremo trasero.

- **v7.23 (solo el diseño con cremallera)**: el cuello en D con CB-305 se reemplazó por el buje CB-311C a presión en el eje y un M4 desde el canal (§6.20). El telescópico (CB-301B) sigue con CB-305.

### 6.5 E3 de un tubo (v7, hoy el de la cremallera): tubo de aluminio de 440 mm

- **CB-401**: tubo cuadrado de aluminio 30 × 30 × 2, largo **440 mm**. Desliza en el canal 31 × 31 de E2 (0.5 mm de juego por lado; cinta de PTFE o patines si baila). Con J3 retraído va de x = −425 a 15. El tubo pasa por debajo de la ventana del AS5600, y la espiga de la tapa CB-303 queda 7 mm por encima.
- **CB-402** (brida): placa 80 × 80 × 10 con los 4 × Ø5.4 de la horquilla y tapón 25.8 × 20 que entra en el tubo. Cara exterior a 105 mm del eje J2 con J3 retraído.
- **CB-403** (tapón trasero con pinza): tapa el extremo trasero del tubo y sujeta los dos extremos de la correa en una ranura de 1.8 mm (dientes enfrentados + precinto).
- Brida y tapón van con **epoxi + pasador de acero Ø3 × 30 al ras**: una cabeza de tornillo rozaría el canal.
- Con J3 extendido al máximo (340 mm) quedan **98 mm de tubo dentro de E2**.
- Antes: v1–v5, el `E3__v2` del Rx-rcp-003 con 53.5 mm de carrera; v6, tubo de 460 mm con husillo T8 y portatuerca.

### 6.6 AS5600 del hombro: la tapa de E2 es el soporte (v2)

Con *direct drive*, el eje del 5840 gira junto con E2. Por eso el sensor y el imán tienen que estar en eslabones distintos: uno en E2 y el otro fijo a la torre. Como pediste que la tapa de E2 sea el soporte del sensor:

- **CB-303 (tapa-soporte, gira con E2)**: reemplaza a `TE2`. Brida Ø56 × 6 sobre la cara exterior de E2, con espiga hueca Ø39.6 que entra en la ventana Ø40 de E2. Al estilo del *AS5600 testing jig*, el **AS5600 va en un alojamiento con la placa al ras** y el **chip hacia afuera, sobre el eje J2**. Se fija con 4 × M3x6 y la tapa va a E2 con 3 × M3x10 avellanados.
- **Cables por dentro**: los pines del header bajan por **dos ranuras** de la brida a la **espiga hueca Ø30**. Desde la v6 siguen por el **túnel de 10 × 5** de la cola de E2 (no por el canal del tubo) y salen al costado del extremo trasero. En la v7 el NEMA 17 está arriba del cubo, así que su cable cruza J2 cerca del eje: juntarlo con el del AS5600 en un mismo mazo con lazo de servicio.
- **CB-232 (soporte del imán, fijo a la torre)**: el mismo pie y brazo que antes (2 × M4x30 + tuerca a la torre). La placa ahora solo tiene un **boss Ø12 con el imán Ø6 × 2.5 pegado**, frente al chip y **a 1.5 mm** (recomendado 0.5–3 mm). **Este soporte no lleva cables.**
- Se usa el **modelo real del AS5600** que pasaste: placa 22.96 × 23.03, agujeros ovalados a 16.2 × 16.2 mm.
- Igual que antes, el soporte pasa por debajo del eje J2: **E2 no puede apuntar más de ≈ 55° hacia abajo**.

### 6.7 Por qué no se puede eliminar el soporte fijo

Si el sensor va en la tapa (que gira con E2), el imán tiene que quedar quieto respecto de la torre y sobre el eje J2, del lado de afuera de E2. El eje del 5840 no sale por atrás de la caja y no es hueco, así que la única forma de llegar al eje J2 desde la torre es rodeando E2 por afuera (CB-232). La alternativa que evita el soporte es medir J2 con otro sensor (ver la nota sobre la IMU en §9).

### 6.8 Prismático de la variante A (v7, borrada en la v7.15): NEMA 17 + correa GT2. La cremallera usa su E2 y su placa del motor

- **Por qué**: la ventosa tiene que llegar de 254 a 554 mm del eje J2 para cubrir la esfera de trabajo ([docs/espacio_de_trabajo.md](../../docs/espacio_de_trabajo.md)), con ≥ 300 mm de carrera y el brazo retraído de menos de ≈ 25 cm. En la v6 eso dejaba 451.5 mm de brazo detrás del hombro (cola + NEMA en la punta). Con la correa, el motor sube al cubo y la cola se acorta a 377 mm. Comparación con la variante telescópica: [docs/v7_prismatico.md](../../docs/v7_prismatico.md).
- **Cadena de cotas** (x de E2, J3 retraído; u = x + 80 es la distancia al eje J2):

  | x | Pieza |
  |---|---|
  | −457 … −452 | pared trasera de E2 |
  | −442 | eje de la polea loca GT2 20T (M5 vertical) |
  | −430 … −412 | pinza de la correa (tapón CB-403) |
  | −425 … 15 | tubo |
  | −58 | eje del NEMA 17 y de la polea GT2 20T (cara del motor a y = 47, placa CB-306 de y = 42 a 47) |
  | 13 | frente de E2 |
  | 15 … 25 | brida |

  Correa: lazo de 810 mm entre las dos poleas, en y = 22.5 … 28.5, por encima del tubo. Con J3 = 340 la pinza llega a x = −72, a 6 mm de la polea del motor.
- **Ventosa** alineada con el brazo: de **227.8 a 567.8 mm** del eje J2 con la SAB40 de la BOM, o de 213.8 a 553.8 mm con la ventosa medida del CAD (CB-618): el lado lejano de la esfera (554.0) queda 0.2 mm afuera.
- **Motor**: 40 mm por vuelta → **80 pasos/mm** con el A4988 a 1/16. Con J3 extendido y J2 a 45° pide ≈ 18 N = 1.2 kg·cm (`control/torques.py`), contra 4.5 kg·cm de retención. La correa **no es autobloqueante**: dejar el driver habilitado para que el brazo inclinado no deslice.
- El A4988 del prismático va en la RAMPS (CB-140). Con un NEMA 17 de 1.7 A, regular a ≈ 1.2 A con disipador.
- **Antes**: v2–v5, NEMA 14 del BCN3D dentro de E2 con el tornillo impreso TSF-E3 (53.5 mm de carrera); v6, NEMA 17 en la punta de la cola con husillo T8 de 400 mm, acople 5 × 8 y portatuerca. Esas piezas están en el historial de git.

### 6.9 Electrónica: bandeja abierta (CB-140 / CB-141)

> **v7.24: caja cerrada con tapa (CB-143 + CB-144)**, a pedido del usuario: Mega + RAMPS (A4988), Sabertooth 2x25 (el del laboratorio), PCA9685 y UBEC 6 V; la fuente de 12 V queda afuera. Interior de 190 × 94 × 62; en el tablero ocupa x −103 … 109, y −196 … −96 del marco del árbol (la cara de +y queda a 96 mm de J1, afuera de la lazy susan). Separadores para M3 autorroscante (Mega con el patrón oficial de agujeros: el modelo CB-507 está agrandado ≈ 4 %) y M2,5 (PCA9685); el UBEC va entre 2 topes con un precinto que pasa por el piso. 4 × M4 × 30 al tablero desde adentro (se ponen antes de las placas). Aberturas: USB y jack del Mega por −x, mazo del brazo por +y (70 × 18, con 2 anclajes de precintos), 12 V por −y, y un paso en el piso (con su agujero en el tablero) para los cables del motor de J1 y del final de carrera de J0, que van por debajo del tablero. La tapa (4 × M3 × 10) tiene rejillas sobre el Sabertooth y sobre los drivers, con los agujeros de un ventilador de 40 mm opcional. Lo de abajo es la bandeja vieja.

- Reemplaza la caja de electrónica del BCN3D (6 × TB6560), en el mismo lugar del tablero, detrás del robot.
- **CB-141** mide 210 × 100 × 4 mm (entra en la Ender 3 V2). Tiene:
  - separadores para el **Arduino Mega** (5 × M3 autorroscante, h = 6) y para el **Sabertooth 2x60** (4 × M3, h = 5);
  - pared trasera y lateral de 30 mm con ranuras para cables, y pared frontal baja de 12 mm;
  - el lado del USB y el jack del Mega abierto, y ranuras de ventilación bajo el Sabertooth.
- La **RAMPS 1.4** va montada sobre el Mega: la base de la placa apoya sobre el plástico de los pines macho, sobre los conectores hembra del Mega. El **A4988** va en el zócalo que usa el prismático.
- Se fija al tablero con 4 × M4x30 + arandela + tuerca; los agujeros Ø4.5 ya están en `CB-111`.
- No se cerró la parte superior, como pediste. Más adelante se puede agregar una tapa calada.

### 6.10 Herramienta (CB-600) – v4

- Importada desde tu `09_Herramienta\Ensamblaje.step` **conservando las piezas separadas**, con nombres CB-6xx (el STEP original queda en la carpeta).
- **Montaje**: la cara de la placa de la horquilla U apoya sobre la cara exterior de la brida de E3 (CB-402 desde la v6). Los **4 agujeros Ø5.4 en rombo (r = 28.5)** coinciden con los de la brida. En la v6 la herramienta se corrió 153.5 mm hacia el hombro junto con la brida (J3 retraído en el home de CB-400).
- **Orientación**: eje de cabeceo de la muñeca **paralelo a J2**. Con la muñeca a 0°, la **ventosa queda perpendicular al prismático y hacia abajo** (pose natural). En el STEP la muñeca venía girada ≈ 1.9°; se respetó tal cual.
- Por ahora la herramienta es un **bloque rígido fijo dentro de CB-400**: se mueve con J3. Las articulaciones de cabeceo y torsión todavía no tienen relaciones de posición.
- Los 4 tornillos M5 de la horquilla a la brida (M5 × 25 + tuerca) no están modelados.
- En la pose inicial no hay interferencias entre la herramienta y el resto del robot.

---

### 6.11 Cámaras estéreo (CB-150) – v7.1

![CB-150](06_Imagenes/CB-150_Modulo_Camaras_trimetric.png)

- **Dónde**: fijas a la base (se mueven con el riel, no con J1), en un mástil en la **esquina trasera del tablero del lado opuesto al brazo**. Con J1 apuntando al árbol el brazo trabaja en y = −82 mm; el pie está en (x, y) = (−80, 130) en el marco del árbol (v7.7; con el tablero de 550 × 550 estaba en (−290, 222)).
- **Geometría** (marco del árbol: origen en el eje J1 sobre el tablero, x hacia el árbol):

  | | Valor |
  |---|---|
  | Soporte | StereoVision_03 del usuario: cada C270 colgada de su pinza (CB-156 + 2 × CB-157), sobre el adaptador CB-154 |
  | Lente izquierda / derecha | (2.1, 143.9, 661.1) / (−17.0, 75.5, 661.1) mm (aprox.: falta medir dónde queda la C270 en su pinza) |
  | Línea de base | 71 mm, cámaras paralelas |
  | Eje óptico | (0.6949, −0.1943, −0.6924): rumbo −15.6°, 43.8° hacia abajo, al centro de la esfera (385, 0, 270) |
  | Distancia al centro de la esfera | 565 mm |

- **Campo de visión** (C270 nominal, 55° diagonal → 49° × 29° en 720p): a 565 mm la esfera ocupa ±15.4°. Entra con ≈ 9° de margen horizontal, pero en vertical se pasa ≈ 0.9° (≈ 9 mm arriba y abajo) en 720p. En 640 × 480 (≈ 35° vertical) entra con ≈ 2° de margen. 2.5 px/mm sobre la esfera (naranja de 75 mm ≈ 185 px); disparidad ≈ 175 px y error de profundidad ≈ ±1.6 mm con medio píxel. Con el tablero de 550 × 550 (765 mm) entraba con 3.2° vertical.
- **Ancho de las C270**: con 71 mm entre centros, si el cuerpo mide 72.9 mm (ficha de Logitech, que incluye la pinza) las cámaras quedan pegadas; en el modelo se pisan ≈ 2 mm. Si al armar no entran, separar los dos tramos del soporte. **Medir el campo real** con el damero: en 720p la C270 puede recortar el sensor.
- **Oclusión** (`OccSweep.cs`: un cono por cámara desde la lente hasta la esfera, J1 al árbol, J3 retraído): v7.7, con **J2 = −45°, −40° y −30° la vista está libre** y con J2 = 0 la herramienta la tapa. Antes (v7.1): con **J2 = −45° o −40° la vista está libre** (verificado también con el soporte StereoVision_03); de −30° a +45° la herramienta tapa parte de la esfera. E2, el tubo, la torre y la base nunca la tapan. **Pose de observación: J3 retraído y J2 = −45°.**
- **Choques** (`SweepJ1.cs` y `Sweep7.cs`): con J1 al árbol, J2 libre de −45° a +45° con J3 retraído y extendido. **J1 libre de −70° a +100°** (v7.7, mástil en (−80, 130)). Con el tablero de 550 × 550 era de −40° a +120°: a −45° … −55° el cubo de E2 toca el tubo del mástil (J2 = 0); a +125° … +175° la herramienta toca las cámaras (J3 extendido, J2 = +45°) y a +155° el tubo de E3 toca el mástil. Los cajones de descarga tienen que quedar dentro de −65° … +95°.
- **Ajuste**: el cabeceo se regula con el M5 del pivote; el rumbo, girando el tubo en el pie y en el cabezal (prisioneros M4).

### 6.12 Ventosa JXD Ø40 en el eje hueco: la torsión gira la ventosa (CB-606, CB-618, CB-619, CB-620) – v7.2

- La punta de CB-606 traía un hexágono abierto de 17.6 entre caras para la ventosa McMaster 5427A638. Se rellenó y la punta quedó así, de afuera hacia adentro:
  - **Alojamiento doble D** (Ø19.4 con dos planos a 17.4, 6.8 de hondo) para la parte de arriba de la ventosa JXD (inserto de 7 mm, Ø19 con planos a 17). **El eje gira la ventosa por los planos**: el giro no pasa por la rosca.
  - **Fondo de 3 mm** con un paso de Ø14.2 para la rosca y la junta del racor.
  - **Asiento de Ø17.2 × 1.8** para el anillo del racor y, arriba, el paso de Ø20.5 de siempre.
  - El resto del eje (polea de 66 dientes, cubo, Ø30 para los rodamientos) no cambió.
- El racor (6 mm × 1/4" BSP con junta tórica) baja por dentro del eje, apoya el anillo en el fondo y se enrosca en la ventosa. Al apretarlo, el fondo queda entre el anillo del racor y el inserto de la ventosa: eso retiene la ventosa. El alojamiento es 0.2 mm más corto que el inserto, así que el apriete es contra el fondo y no contra la goma.
- **Montaje**, en este orden:
  1. Poner teflón en la rosca del racor y bajarlo por el lado de la polea, con la rosca hacia la punta, hasta que la junta entre en el paso del fondo.
  2. Meter la ventosa desde afuera, con los planos alineados con el alojamiento, y sostenerla.
  3. Por el lado de la polea, meter la **llave de montaje CB-620** (tubo de Ø19.8 con hexágono de 12.4 en la punta) y girar el racor hasta apretarlo contra la ventosa. La llave no queda en el robot.
  4. Meter la manguera de 6 mm por el lado de la polea hasta el racor.
- **Imprimir CB-606 con la polea abajo** (la punta arriba), PETG al 100 %: no lleva soportes. CB-620 de pie, con el mango arriba. STL en `cad/imprimir/00_Herramienta/`. El STL original (`cad/herramienta/stl/EjeHueco_Polea.stl`) no se tocó.
- **Ventosa CB-618** (medidas del usuario): goma de 15 de alto (labio Ø40 con 3 mm a 45°, cono hasta Ø25 a 10 mm del labio, cuello Ø25) + inserto de 7 (Ø19 con planos a 17, rosca hembra G1/4). El ángulo y el labio son aproximados.
- **Medidas del racor a confirmar con calibre antes de imprimir** (estimadas de la foto, 0.9" de alto total): anillo (≈ Ø14 × 1.8), cuello con la junta (3 = espesor del fondo) y rosca (4.5; tiene que entrar en el inserto de 7). El hexágono ya está medido: 12 entre caras. Si cambia algo, se corrigen las constantes de `Ventosa4.cs` y se vuelve a correr.
- Interferencias en CB-600 y en CB-000: ninguna con las piezas nuevas.
- El labio queda **15.2 mm afuera de la punta del eje y a 41.2 mm del eje de cabeceo** (v7.4 sumó 2 mm de punta; hasta la v7.4 se documentó mal como 65.5): ρ = 213.8 … 553.8 mm, con el lado lejano de la esfera 0.2 mm afuera (ver §6.15).
- Corte del conjunto: `06_Imagenes/CB-600_Herramienta_Ventosa_corte_front.png`.

### 6.13 Cable del servo de torsión (CB-602) – v7.3

- El MG996R de la torsión (CB-611) saca el cable por la cara del extremo que está bajo el eje de salida, a 7-10 mm de su base, con un pasacables que sobresale ≈ 3 mm. La pared de ese extremo del porta-servo CB-602 estaba cerrada: el pasacables se clavaba 5.7 mm en ella y el servo no podía bajar.
- **Ranura de 6.6 mm** en esa pared, de arriba hasta 5.5 mm del fondo y en todo el espesor (7.7 mm). El servo baja con el pasacables dentro de la ranura.
- Los dos agujeros de las orejas de ese lado se corrieron **0.6 mm hacia afuera** (quedan a 11.2 mm entre centros en vez de 10) para no quedar pegados a la ranura. Los tornillos siguen entrando en las ranuras de las orejas del MG996R.
- El agujero del tornillo de abajo de ese lado queda de 5.5 mm de hondo (antes 10): usar un tornillo más corto.
- **Recorrido del cable**: desde la v7.4 sale derecho por la ranura y por una ventana en la pared de la caja (§6.14), lejos de la correa. La muesca de arriba de la caja sigue estando.
- Sin interferencias entre el servo y el porta-servo (antes había 110 mm³). Imagen: `06_Imagenes/CB-602_Porta_Servo_trimetric.png`. STL: `cad/imprimir/00_Herramienta/CB-602_Porta_Servo.stl`.

### 6.14 Eje hueco fijo en altura, cable por el costado y llave de 12 – v7.4

- **Problema**: el cubo de Ø35 que está debajo de la polea del eje quedaba 4.52 mm por encima del rodamiento de la tapa y nada lo frenaba hacia arriba. El eje habría bajado 4.5 mm (la polea desalineada con la del servo) y subía al apoyar la ventosa.
- **Separador CB-621** (impreso, Ø30.4 / Ø33.4 × 4.5): va en el eje, entre el cubo y la pista de adentro del rodamiento de la tapa. Con él la polea del eje queda a la altura de la del servo.
- **Seguro DIN 471 para eje de 30** (1.5 mm) en una ranura de Ø28.6 × 1.6 justo debajo del rodamiento del piso, con la **arandela CB-622** (impresa, Ø30.3 / Ø33.4 × 1) en el medio para que el seguro no roce el blindaje del rodamiento. El eje queda atrapado entre los dos rodamientos con ≈ 0.2 mm de juego.
- Para que entre la ranura con material debajo, **la punta del eje se alargó 2 mm** (de 67 a 69 en sus coordenadas): la ranura queda en z 65.0 … 66.6 y la punta en 69. Todo lo de la punta (alojamiento de la ventosa, fondo, asiento) bajó 2 mm.
- **Ventana en la caja CB-603** de 10 × 9 en la pared, frente a la ranura del porta-servo y a la altura del pasacables: el cable del servo de torsión sale derecho hacia la placa de la horquilla (hay 26 mm libres hasta ella), lejos de la correa y las poleas. Pasa el conector del servo.
- **Racor**: el hexágono medido es de **12 entre caras** (no 14). El modelo CB-619 y la llave CB-620 (hexágono de 12.4, ahora de 77 mm de largo) se corrigieron. El collar negro del racor tiene que pasar por ese hexágono (≈ Ø12.2 según la foto).
- Sin interferencias nuevas en CB-600 ni en CB-000. Corte: `06_Imagenes/CB-600_Herramienta_Ventosa_corte_front.png`. Lámina de montaje: `06_Imagenes/CB-600_Herramienta_Montaje.png`.

### 6.15 Sistemas de referencia (Denavit-Hartenberg) – v7.5

- Un **sistema de coordenadas por articulación**, con la convención DH estándar (z<sub>i</sub> = eje de la articulación i+1, x<sub>i</sub> por la normal común). Cada uno está en la pieza de su eslabón, así que se mueve con él:
  `SR0_base_eje_J1` (CB-121, placa fija de J1; hasta la v7.5 estaba en el tablero CB-111), `SR1_cintura_eje_J2` (CB-210), `SR2_E2_eje_J3` (CB-301), `SR3_E3_eje_J4` (CB-401), `SR4_caja_eje_J5` (CB-603), `SR5_ventosa_TCP` (CB-606).
- Calculados con la geometría del CAD en la pose guardada (`Marcos.cs`) y verificados en CB-000 (`VerMarcos.cs`): origen y ejes coinciden. Las normales comunes miden menos de 0.1 mm.
- Parámetros DH (θ, d, a, α): (q1, 355.5, 0, 90°), (q2 + 90°, 83.0, 0, 90°), (0, 172.6 + q3, 0, 90°), (q4 + 90°, −2.2, 0, −90°), (q5, 41.2, 0, 0). Detalle y lámina: [docs/sistemas_de_referencia.md](../../docs/sistemas_de_referencia.md), `06_Imagenes/CB-000_Sistemas_Referencia_DH.png`.
- **Corrección**: la medición dejó ver que las distancias de la herramienta que se venían documentando estaban mal. Eje de cabeceo a **67.6 mm** de la brida (no 65.4) y labio a **41.2 mm** del eje de cabeceo (no 65.5; con la McMaster eran ≈ 53, no 77.2). Con la ventosa alineada con el brazo ρ = 213.8 … 553.8 mm: el lado lejano de la esfera (554.0) queda **0.2 mm afuera**.

### 6.16 Ensamblaje solo del brazo (CB-001) – v7.6

- `10_Variante_B_Telescopico\13_Brazo_Solo\CB-001_Brazo_Solo.SLDASM` (hasta la v7.24, en `13_Brazo_Solo\`): copia de CB-000 que apunta a copias de los subconjuntos, así los originales no se tocan:
  - `CB-100S_Base_Brazo`: solo la lazy susan fija de J1 (CB-120) y su tornillería. Sin tablero ni patas (CB-110), electrónica (CB-140), módulo del motor de J1 (CB-130) ni cámaras (CB-150).
  - `CB-200S_Cintura_J1_Sin_Motor`: sin el motor 5840 (CB-502) ni sus 2 × M4x10.
  - `CB-300BS_Hombro_E2_v7B_Sin_Motor` (v7.12): E2 del telescópico sin el NEMA 17 (CB-505). Las poleas, la correa de la etapa 1 y el final de carrera de J3 quedan.
  - `CB-400BS_Prismatico_E3_v7B` (v7.12): tramo interior del telescópico con la herramienta sin servos. El tramo intermedio es el original, CB-410B.
  - Hasta la v7.11 CB-001 tenía la variante A (copias `CB-300S` y `CB-400S`, borradas en la v7.12).
  - `CB-600S_Herramienta_Sin_Servos`: sin los dos MG996R (CB-610 y CB-611).
- **Articulaciones**: las mismas relaciones que CB-000. La concéntrica de J2 tomaba el buje del motor 5840, así que se rehízo como `J2_eje_hombro_iman`: eje de salida CB-506 ↔ imán del AS5600 (CB-504), que está sobre el eje J2. Todas las relaciones sin errores.
- Los sistemas de referencia SR0 … SR5 están en CB-001 en el mismo lugar que en CB-000. SR0 se pasó a la placa fija CB-121 porque el tablero no está en el brazo solo.
- Las copias tienen el mismo ID interno que los originales: si se cambia un subconjunto original (por ejemplo, CB-200), la copia S no se actualiza sola. Para rehacerlas: `BrazoSolo.cs` (`copiar limpiar superior relaciones`).
- Imágenes: `06_Imagenes/CB-001_Brazo_Solo_trimetric.png`, `CB-001_Brazo_Solo_front.png` (de la v7.6, con la variante A).

### 6.17 Finales de carrera y PCA9685 – v7.11

Medidas del usuario: microswitch con palanca de 19.8 × 6.4 × 9.5 (agujeros Ø2.35 a 9.5 mm y a 2.9 de la base; la palanca opera a 10.2 sobre los agujeros) y PCA9685 de 62.7 × 25.3 con agujeros a 56.7 × 19.3. Los switches del usuario tienen **palanca metálica plana, sin rueda**, como el modelo; las levas y el tapón la aprietan con rampa o de frente. Los agujeros del PCA9685 son para M2.5. El hombro (AS5600, ángulo absoluto) y la herramienta (servos) no llevan final de carrera.

- **PCA9685 (CB-517 en CB-142, dentro de CB-140)**: sobre el tablero, al lado de la bandeja, del lado de la RAMPS (marco árbol x −148 … −79, y −94 … −51). La bandeja está llena y el USB del Mega sale por −x en y −170 … −115, así que el módulo queda fuera de esa franja. Tira de servos hacia el brazo, bornera V+ hacia la bandeja. Conexión: SDA/SCL a D20/D21 del Mega, VCC 5 V, V+ desde el UBEC de 6 V (A02 del BOM), nunca desde el 5 V del Mega.
- **J1 (CB-161 + leva en CB-210)**: el switch va en un poste del lado de atrás del tablero (x = −92, r = 92 mm del eje), con la palanca hacia arriba justo debajo del borde de la torre. **v7.13**: el switch va girado 180° respecto de la v7.11, con la bisagra de la palanca en y −8.7 y la punta en y +7.4 (los agujeros, los M2 y el poste no cambian). Como J1 nunca pasa de −70°, la leva entra siempre por el mismo lado: en la v7.11 llegaba a la punta libre de la palanca y la empujaba a lo largo, hacia la bisagra, con 0.3 mm entre la punta y la cara recta de la leva. Ahora llega por el lado de la bisagra, y la palanca, que sube hacia la leva, hace de rampa. La leva es un sector de anillo impreso con la torre (r 76 … 98, z 91.5 … 96.5, **de 243.6° a 272.9°** respecto del brazo; en la v7.11, de 250° a 308°), con rampas de 4 × 4 en las aristas de abajo de las dos puntas (la cara recta queda 1.3 mm sobre la punta de la palanca), por encima de la correa T5 (que llega a z ≈ 83). Verificado con `VerLevaJ1.cs`, que gira la palanca sobre su bisagra hasta que deja de chocar con la leva (el switch opera con 6.7° de giro y la leva la gira hasta 9.4°): libre hasta −64.5°, empieza a tocar en −65°, **opera de −68° a −95.5°** y suelta de a poco hasta −97°. Con `VerFinales.cs`, la leva solo toca la palanca (ni el poste ni los tornillos). **Home en −68°** girando en negativo; si al arrancar el switch ya está apretado, el brazo está más allá del home: girar en positivo hasta que suelte. Altura del switch ajustable ±2 mm (colisas, M2x12 + tuerca).
- **J3, telescópico (CB-301B en CB-300B, v7.12)**: detrás de la cara del tapón del intermedio (x −276 en home) quedan solo 3 mm hasta la pared trasera (x −284 … −279), así que el switch no entra en el canal. CB-301B tiene un **alojamiento de 8 mm detrás de la pared** (x −292 … −284) con una ventana pasante de 20.4 × 7: el switch entra desde atrás, acostado (largo en z, espesor en y, de y −12 a −5.6), con la base en x −289.1 y la palanca asomando en el canal. Opera con la cara del tapón CB-412B en x −276 (**q3 = 0**, el intermedio en 0); con el tope (la brida contra el frente de E2, q3 = −2, el intermedio en −1) quedan 2.6 mm hasta el cuerpo. 2 × M2x12 de arriba hacia abajo: pasantes Ø2.4 en la pared de arriba y piloto Ø1.6 en la de abajo. Los cables salen por atrás.
- **J3, cremallera (CB-307 en CB-300C; era el de la variante A)**: escuadra en el fondo del canal de E2, pegada a la pared trasera (x −452 … −434.5): la base apoya en el piso del canal y la atraviesa el M5 de la polea loca, y el brazo lateral lleva el switch al costado del M5 (base en x −443.1; opera con la cara del tapón CB-403 en x −430). Paso de cables Ø6 en la pared trasera de CB-301.
- **J0 (CB-162 en CB-160, provisorio)**: el riel no está definido. Placa bajo el tablero en el borde −y (x ±24), switch con la palanca hacia −y, 4 mm afuera del borde: lo aprieta un tope fijo en la punta del riel. Cuando se defina el carro, el switch pasa al carro.

| J2 en home (+45°): el brazo del imán aprieta la palanca | J2 = 0: palanca libre |
|---|---|
| ![J2 home](06_Imagenes/CB-000_final_J2_home.png) | ![J2 libre](06_Imagenes/CB-000_final_J2_libre.png) |

- **J2 (v7.15, los dos diseños; `Alternativas.cs finJ2`)**: sin tocar la cintura. El switch va en una **oreja nueva de la tapa CB-303** (gira con E2), entre la cara del cubo de E2 (z 35 en el marco de E2) y el brazo del imán **CB-232**, que es fijo a la torre y pasa por afuera de la tapa (z 46.5 … 52, 23.6 mm de ancho, a 1.7° de la vertical). Con J2 = +45° (home arriba, lejos de la zona de trabajo de −35° a +10°) el borde del brazo del lado de la cola aprieta la palanca: la punta libre toca desde ≈ +40° y opera en +45°. El cuerpo del switch recién chocaría a ≈ +52°. Oreja de z 35 a 46.05 con 2 pilotos Ø1.7 para 2 × M2 × 12 autorroscantes (no modelados); el switch (CB-516) queda en z 46.05 … 52.45, la palanca en el plano del brazo del imán. Verificado con `IntfCuerpos.cs` en CB-000 y CB-000C: sin contacto a −45°, 0° y +38°; a +41°, 43°, 45° y 47° solo la palanca contra CB-232 (5 a 26 mm³). La oreja no toca nada. Cables por el costado de la tapa, junto al mazo del AS5600.

### 6.18 Prismático telescópico oficial (variante B) – v7.12

- `CB-000_CitriBot_Ensamblaje_General` es el robot con el telescópico (el archivo que era `CB-000B_CitriBot_v7B_Telescopico`); la A quedó como `CB-000A_CitriBot_v7A_Correa` (borrada en la v7.15). Los dos usan los mismos CB-100 (base, electrónica, finales de J0 y J1) y CB-200 (cintura con la leva de J1), así que lo de la base y la cintura vale para los dos.
- Cómo funciona y cómo se arma: [docs/v7_prismatico.md](../../docs/v7_prismatico.md) §3 y §5.2. En resumen: el NEMA mueve el **tramo intermedio** (tubo 30 × 30 × 2 de 275 mm) con la correa de la etapa 1; una segunda correa, anclada en E2 y sujeta al **tramo interior** (tubo 20 × 20 × 1.5 de 263 mm, con la brida), pasa por una polea 16T en cada punta del intermedio y lleva el interior al doble. La brida queda en el mismo lugar que en la A con J3 retraído, así que la herramienta, el alcance y los parámetros DH no cambian.
- **Sistemas de referencia DH**: SR2_E2_eje_J3 en CB-301B y SR3_E3_eje_J4 en CB-421B, copiados de CB-301 y CB-401 con la misma transformación (las piezas de las dos variantes están en las coordenadas de E2).
- **Final de carrera de J3**: alojamiento en la pared trasera de E2-B (§6.17).
- **Firmware** (`firmware/include/config.h`): 40 pasos por mm de q3 a 1/16 (80 mm por vuelta en la brida); con el 17HS4401, limitar el motor a ≈ 150 rpm.
- **Hombro**: ≈ 44 kg·cm de pico con el telescópico, contra 39 de la A (docs/v7_prismatico.md §1). `control/torques.py` todavía modela la A.
- `CB-001` (brazo solo) se rehízo con el telescópico (`BrazoSolo.cs telescopico`): 121 componentes, 10 relaciones sin errores. La exportación a Simscape del telescópico está en `simulink/brazo_telescopico` (la de la A, `simulink/brazo`, se borró en la v7.15).

### 6.19 Diseño con cremallera (CB-000C) y cámaras fuera del barrido de la cola – v7.14/v7.15

![CB-000C](06_Imagenes/CB-000C_trimetric.png)

- **Prismático**: un tubo de 440 mm (como la variante A) movido por un **piñón m1 de 18 dientes** en el NEMA 17 (56.5 mm por vuelta, **56.6 pasos/mm** a 1/16) y **2 tramos de cremallera m1** atornillados arriba del tubo. E2-C (`CB-301C`) es E2 de la A con una ranura para que la cremallera salga por el frente. El mecanismo solo, con estudio de movimiento: `CB-450C_Prismatico_Cremallera_Solo`. Comparación y referencias: [docs/prismatico_alternativas.md](../../docs/prismatico_alternativas.md) §4.
- **Por qué se mueven las cámaras**: la cola de E2 llega a 377 mm detrás de J2 y el plano del brazo está a 83 mm de J1, así que al girar J1 la cola barre un círculo de ≈ 400 mm de radio y **todo el tablero de 400 × 300 queda adentro** (esquinas a 250 mm). Con el mástil en el tablero (−80, 130), J1 quedaba en −70° … +100°.
- **Dónde quedan**: mástil a **431 mm de J1**, en (x, y) = (−415, 115) del marco del árbol: 265 mm detrás del borde trasero y del lado +y (opuesto al plano del brazo cuando apunta al árbol). Lo sostiene un brazo de tubo 20 × 20 × 1.5 de 367 mm (`CB-163C`, apoyado en el tablero con 2 × M5) y un codo impreso (`CB-165C`). El mástil (CB-152) y el cabezal son los mismos, 16 mm más arriba: cámaras a z ≈ 680 … 735, rumbo −8.18°, 31.4° hacia abajo, al centro de la esfera (385, 0, 270), a ≈ 880 mm. Con eso: ≈ 1.6 px/mm y ±3.9 mm de error de profundidad (antes 565 mm). La línea de vista pasa sobre J1 a ≈ 460 mm de altura, encima de la torre (409.5).
- **Verificado** (`IntfCuerpos.cs brazo`, J1 cada 15°, J2 −45°, 0° y +45°): con q3 = 0 **J1 da la vuelta entera** sin choques; con q3 = 170 tampoco en el sector de atrás (150° … 175°); con q3 = 340 la herramienta toca el mástil o su brazo solo con J1 de +150° a −165° (apuntando hacia atrás). **J1 libre de −160° a +145° con el brazo extendido** (305°). Límite por software recomendado: −155° … +140°, o la vuelta entera con q3 ≤ 170 mm.
- El pie CB-151 no se usa en este diseño; CB-100 y CB-150 (los del telescópico) no cambian.

### 6.20 Unión del 5840 con E2 y E2 para el tubo de 31,75 – v7.23

| Unión nueva, vista desde la torre (despiece a lo largo de J2) | Piezas impresas para el tubo de 31,75 |
|---|---|
| ![Unión](06_Imagenes/CB-311C_Union_5840_E2_trimetric.png) | ![Piezas T](06_Imagenes/CB-301T_piezas_impresas_trimetric.png) |

**Unión de E2 con el eje del 5840 (diseño con cremallera, los dos tubos).** Hasta la v7.22 el cubo de E2 tenía un cuello fino en D (Ø12,4, pared de 1,6 mm) con el buje CB-305 pegado adentro, y el eje D8 del 5840 entraba en CB-305 sin nada que lo frenara hacia afuera: un tirón a lo largo de J2 sacaba el brazo del eje, y el cuello fino llevaba todo el par de J2 (≈ 35 MPa en el plano del D con el pico de 44 kg·cm).

- **CB-311C** (buje impreso, PETG 100 %): doble D de Ø17,6 (planos a 13,6) y 20,8 de largo, con agujero en D a presión (Ø8,05, plano a 3,0 del centro) hasta la punta del eje. Arriba de la punta lleva una **tuerca M4** (entra por una ranura del costado) y una tapa de 3,6 mm con paso Ø4,5. Pasa por el asiento Ø18,3 de la torre, así que se pone en el eje con el motor afuera o adentro de la torre.
- **E2**: el cuello viejo se rellena (Ø29, a 1,5 mm del agujero Ø32 de la torre y a 1,7 mm del asiento) y lleva el asiento doble D de Ø17,8 hasta z −30, donde E2 apoya en la tapa del buje; un paso Ø4,5 hasta el canal y el cajeado Ø8 de la cabeza del M4, que queda 2 a 3 mm debajo de la pared del canal (el tubo pasa por encima).
- **Fijación**: 1 × M4 × 14 Allen desde el canal, por la ventana del AS5600 (antes de la tapa CB-303 y del tubo), a la tuerca del buje. El M4 aprieta E2 contra el buje, y el buje queda en el eje a presión (con epoxi, si se quiere permanente). Con el motor fuera de la torre se puede sumar un prisionero M3 sobre el plano del eje (piloto Ø2,5 a 6,8 mm de la cara de abajo del buje, roscado M3); con el motor adentro no se alcanza y no hace falta.
- **Par**: del eje al buje por el plano del eje; del buje a E2 por los dos planos de 13,6 mm de ancho (≈ 10 MPa con el pico de 44 kg·cm).
- La torre y el 5840 no cambian. En el CAD, E2 apoya en el aro de la torre (como antes) y la punta del eje toca la tuerca. Si al montarlo E2 toca el aro antes de asentar en el buje, van arandelas finas entre el buje y E2: si no, el M4 aprieta E2 contra la torre y J2 frena.
- Las piezas de prueba CB-301C3P y CB-310C (y el telescópico CB-301B) siguen con el cuello en D y CB-305.

**E2 para el tubo de 31,75 × 31,75 × 1,5** (1¼"; `CB-000T`, con las piezas en `15_Cremallera_Tubo_31.75` hasta la v7.24 y desde la v7.25 en las carpetas `Tubo_31.75` de `03_Hombro_E2_J2` y `04_Prismatico_E3_J3`): el perfil que se consigue en lugar del de 30 × 30 × 2.

- La **cara de arriba del tubo queda en y 15**, igual que con el de 30: la cremallera, el piñón, el NEMA, la placa CB-306 y sus insertos no cambian. El canal crece hacia abajo y hacia los costados: 32,75 × 32,75 (z ±16,375, y −17,25 … 15,5), con 0,5 mm de juego por lado como antes, y rebajes de 0,7 mm en las uniones de las piezas. El tubo queda centrado en y −0,875.
- La **brida CB-402T** mantiene la placa en el mismo lugar (la herramienta, el alcance y los parámetros DH no cambian) y solo corre el tapón (28,5 × 20, con chaflanes de 1 mm para el radio de adentro del tubo). El **tapón trasero CB-403T** no tiene la pinza de la correa de la variante A.
- La escuadra CB-307 (la misma pieza) y el switch de J3 bajan 1,75 mm con el piso del canal y siguen apretados por el tapón en home.
- El tubo de 31,75 × 1,5 pesa 216 g (el de 30 × 30 × 2, 266 g) y tiene el 94 % de la rigidez a flexión. Los tapones (28,5) entran con 0,1 mm por lado en el interior de 28,75; los pasadores Ø3 × 30 quedan 0,9 mm hundidos de cada lado.

## 7. Interferencias (resultado del análisis en la pose inicial)

Revisado en la v7.11 y otra vez en la v7.12, con el telescópico, con `IntfCuerpos.cs` (intersección de cuerpos de todos los pares de CB-000, con el documento abierto sin ventana; no incluye los pares internos de la herramienta) en J1 = 0, J2 = 0 y q3 = 0, y barrido del brazo contra la base y entre eslabones en J1 −70°, −67°, 0° y +100°, J2 −45°, 0° y +45° y J3 0 y 340 mm. No hay choques entre piezas. Lo que queda son roscas, apoyos y ajustes de los modelos:

| Volumen | Entre | Explicación |
|---|---|---|
| 52–61 mm³ × 6 | tablero ↔ tirafondos 3.5 × 16 | rosca del tirafondo en el piloto Ø2.5 (v7.11) |
| 4–18 mm³ | tornillos M2, M2.5, M3 y M4x10 ↔ piezas impresas, 5840 | **autorroscantes en agujero piloto** o rosca modelada (intencional) |
| 5–6 mm³ × 2 | M3x8 ↔ Arduino Mega | la cabeza toca componentes de la placa: usar cabeza chica o arandela de nylon |
| 14 mm³ | tapón del intermedio CB-412B ↔ palanca del final de carrera de J3 (con q3 = 0) | es el home: la palanca libre está modelada y el tapón la aprieta 1.9 mm (en la A, el tapón CB-403) |
| 1–21 mm³ | leva de CB-210 ↔ palanca del final de carrera de J1 (con J1 entre −66° y −127°) | idem para J1; con el brazo en otro ángulo no se tocan |
| 4.4 mm³ × 8 | rodillos 625ZZ ↔ placa 1M2A | modelo BCN3D: el rodamiento roza el borde de su ranura |
| 0.3–0.6 mm³ | E2 ↔ buje, rodillos 625ZZ ↔ 1M1B, M8x65 ↔ separador | ajuste a presión / contacto de la lazy susan / apoyo de la cabeza |
| 0.7–7 mm³ | tablero ↔ patas, bandeja, 1M2A y CB-142; M5x30 ↔ arandela M5 | apoyos de los modelos |
| 0 mm³ (contacto) | 5840 ↔ torre | los 6 resaltes de 2 mm apoyan contra la pared; el resto del motor no toca |
| 934 mm³ / 28 mm³ | C270 ↔ C270 / cabezal ↔ adaptador del mástil | cámaras: el modelo de la C270 es más ancho que los 71 mm entre lentes, y el adaptador roza el cabezal a 44° (§8, paso 13). Pendiente de la revisión de las cámaras |
| hasta 32 000 mm³ | piezas internas de la herramienta (MG996R, horns, rodamientos) | vienen del STEP de la herramienta (modelos de servo superpuestos); no tocan al resto del robot |

Resueltos: 1M1B ↔ separador M8x20 (359 mm³, v7.11: separador Ø10), 1M2A ↔ M5x20 de los rodillos diagonales (172 mm³ × 4, v7.10: faltaban los agujeros), 1M1B ↔ M8x65 (v7.10: rebaje Ø16) y tablero ↔ M5x30 de las patas (agujeros en el tablero desde la v7.7).

---

## 8. Secuencia de montaje sugerida

1. **Base**: cortar el tablero de 400 × 300 y perforarlo según `CB-111` (eje J1 Ø35, motor Ø42, placa 1M2A, ranuras del módulo del motor, bandeja y patas). Patas al tablero (4 × M5x30 + arandela + tuerca).
2. **Lazy susan fija**: armar los 8 rodillos (M5x20 + 625ZZ + separador M5x10) en la 1M2A, colocar los 2 × 608ZZ y atornillar la 1M2A al tablero (4 × M4x40 + arandela + tuerca autoblocante).
3. **Módulo motor J1** (v7.24): motor 37D en el carro CB-132 desde abajo y 6 × M3 × 6 desde arriba; polea T5 en el eje (prisionero sobre el plano D). Carro al tablero con 4 × M5 × 30 + arandela + tuerca autoblocante abajo (sin apretar), tope CB-133 con 2 × M5 × 40 y la tuerca M5 en su ranura; tornillo M5 × 30 hexagonal desde el lado de J1 con contratuerca. Después de poner la correa (paso 5): tensarla con el tornillo, apretar la contratuerca y los 4 M5 del carro.
4. **Electrónica** (v7.24): caja CB-143 al tablero con 4 × M4 × 30 desde adentro (arandela y tuerca autoblocante abajo). Mega (6 × M3 × 8), Sabertooth 2x25 (4 × M3 × 8) y PCA9685 (4 × M2,5 × 8) a sus separadores, UBEC entre los topes con un precinto; RAMPS sobre el Mega y A4988 en su zócalo. Cables del motor de J1 y del final de J0 por debajo del tablero y el paso del piso; mazo del brazo por la abertura de +y, sujeto a los anclajes con precintos. Tapa CB-144 con 4 × M3 × 10. **Finales de carrera de la base**: poste CB-161 al tablero (2 tirafondos) y switch en la cara del lado del eje con 2 × M2x12 + tuerca en las colisas, a mitad de recorrido; ajustar la altura con la torre puesta (la leva tiene que apretar la palanca sin tocar el cuerpo). Placa CB-162 bajo el tablero (2 tirafondos) y su switch con 2 × M2x10.
   **Finales de carrera de la base**: poste CB-161 al tablero (2 tirafondos) y switch en la cara del lado del eje con 2 × M2x12 + tuerca en las colisas, a mitad de recorrido; ajustar la altura con la torre puesta (la leva tiene que apretar la palanca sin tocar el cuerpo). Placa CB-162 bajo el tablero (2 tirafondos) y su switch con 2 × M2x10.
5. **Plato 1M1B**: separador M8x20 (tubo de aluminio 10 × 8 de 20 mm) en el cubo, apoyar sobre los rodillos, eje M8x65 desde arriba y tuerca M8 autoblocante abajo. Correa T5 de 16 mm, tensar.
6. **Motor del hombro**: meter el 5840 por el lado abierto de la torre, con el buje Ø18 en el asiento Ø18.3 y los resaltes contra la pared, y poner los 2 × M4x10 desde afuera con arandela M4 (DIN 125, Ø9: entra en el avellanado Ø11.5). Apretar firme sin forzar (es plástico) y reapretar a los pocos días.
7. **Torre**: sobre el plato 1M1B con 6 × M4x45 + tuerca M4 autoblocante.
8. **E2 y telescopio** (CB-301B, CB-410B, CB-400B): seguir [docs/v7_prismatico.md §5.2](../../docs/v7_prismatico.md#52-variante-b): insertos M3 y cinta de PTFE en E2, pasador Ø5 de la polea loca, NEMA 17 con la placa CB-306 y la polea 20T, intermedio (ventana, muesca, 4 roscas M3, buje CB-414B, soporte CB-413B, pinza CB-415B y polea 16T delantera), interior (brida CB-432B y buje CB-422B con pasadores), correa 2:1 y tapón CB-412B, telescopio a E2, anclaje de la correa 2:1 y correa de la etapa 1.
9. **AS5600**: soldar el header con los pines hacia la tapa y atornillar el AS5600 a CB-303 (4 × M3x6). Pasar los cables por las ranuras y la espiga, y después por el túnel de la cola hasta la salida trasera. Atornillar la tapa a E2 (3 × M3x10).
10. **Imán**: pegar el imán en el boss de CB-232 y atornillar el soporte a la torre (2 × M4x30 + tuerca por dentro). Verificar 1–2 mm entre el chip y el imán.
11. **Final de carrera de J3**: meter el switch desde atrás en el alojamiento de la pared trasera de CB-301B, palanca hacia adentro, y atornillarlo con 2 × M2x12 de arriba hacia abajo. Con el telescopio retraído a mano, la palanca tiene que hacer clic contra el tapón CB-412B antes del tope.
12. **Herramienta**: horquilla CB-601 a la brida con 4 × M5 × 25 + tuerca. Armado completo de la herramienta, paso a paso y con lámina: [docs/montaje_herramienta.md](../../docs/montaje_herramienta.md).
13. **Cámaras**: pie CB-151 al tablero (4 tirafondos), tubo en el pie y cabezal arriba (prisioneros M4). Atornillar la base CB-156 al adaptador CB-154 por sus 4 agujeros de la placa del centro (4 × M3x12 desde arriba + tuerca en los alojamientos hexagonales del adaptador). Colgar cada C270 de la pared con su pinza y trabarla con su tapa CB-157 (2 autorroscantes Ø3.5 × 10). Adaptador al cabezal con el M5 × 30 y apretar a ≈ 44° hacia abajo, apuntando al centro de la esfera (a 44° el adaptador roza el cabezal ≈ 14 mm³ en el CAD: limar la esquina si traba). Cables USB por el mástil con precintos. Después, calibración estéreo y cámara → robot (`vision/`).

---

## 9. Pendientes / a revisar

- **Caja de electrónica CB-143 (v7.24)**: las ranuras del precinto del UBEC quedaron debajo del UBEC (de 0,5 a 3 mm adentro de su contorno), así que el precinto no lo puede rodear. Corregirlas antes de imprimir la caja; el bastidor CB-145 ya las tiene por afuera.
- **Motor del hombro (5840)**: los agujeros ya están con las medidas del motor comprado (v7.13) y probados con la pieza CB-211 (borrada en la v7.15, está en el historial de git).
- **Tamaño de impresión**: CB-210 mide 318 mm de alto y E2 (CB-301B) 305 mm, así que no entran en la Ender 3 V2 (220 × 220 × 250) y hay que partirlos. E2 va en 2 tramos, con uniones a media madera + tornillos. La caja de electrónica CB-143 sí entra.
- **Torque del hombro**: pico ≈ 44 kg·cm con el telescópico (39 con la A; [docs/v7_prismatico.md](../../docs/v7_prismatico.md) §1 y §6; `control/torques.py` todavía modela la A). Medir el 5840 colgando 1 kg a 40 cm del eje antes de imprimir. Imprimir el cubo de E2 macizo y la manga liviana, y hacer el buje CB-305 en aluminio.
- **J3**: imprimir primero el telescopio (intermedio + interior + bujes) y probar el juego antes de imprimir E2: el intermedio va en el canal 31 × 31 con 0.5 mm y el interior en el buje delantero con 0.2 mm. La correa no es autobloqueante: driver siempre habilitado. Modelar las placas de apriete de las correas (anclaje de E2 y placa dentada del interior).
- **Carro del riel**: sube todo el robot; con la carrera de 340 mm el brazo cubre la esfera mientras el carro mida hasta **77 mm** (con el tablero de 550 × 550 eran 51 y con la v6, 79). Si el carro tiene que ser más alto, alargar el tubo y la cola 10 mm recupera 350 mm de carrera.
- **Cables**: mazo AS5600 + NEMA 17 que cruza J2 cerca del eje y después J1; dejar lazo de servicio. Desde la v7.11 se suman los 2 cables del final de carrera de J3 (salen por la pared trasera de E2) y los de los 2 servos de la herramienta hasta el PCA9685 de la base.
- **Finales de carrera (v7.11)**: el de J0 es provisorio hasta definir el riel y el carro. J2 (v7.15): firmware con home en +45° y tope por software antes de +45°; los M2 de la oreja no están modelados.
- **Cremallera (CB-000C)**: el tubo tiene 0.5 mm de juego en el canal y puede alejar la cremallera del piñón; si salta un diente, agregar un patín del lado +z. Agujerear el tablero para los 2 × M5 del brazo del mástil (CB-163C). Los STEP de la v7.16 quedaron viejos y están en `_basurero` (§1): volver a exportarlos. v7.23: medir el tubo que se compre antes de imprimir E2 (30 × 30 o 31,75 × 31,75; el canal deja 0,5 mm por lado) e imprimir primero el buje CB-311C para probarlo en el eje del 5840. El STEP de CB-000C no tiene la unión nueva.
- **IMU en vez del AS5600 (opcional)**: una IMU sobre E2 mide la inclinación de E2 respecto de la gravedad, que es directamente el ángulo de J2 porque J1 es vertical. Eliminaría el soporte CB-232 y la restricción de rango. Ver la respuesta en el chat.
- **Herramienta**: articular cabeceo (servo MG996R de la muñeca) y torsión (MG996R + polea GT2) con relaciones; agregar los 4 × M5 horquilla–brida. Medir el racor (hexágono, anillo, cuello y rosca) antes de imprimir CB-606 y CB-620.

---

## 10. Regenerar / modificar con la API

`08_Scripts_API_SolidWorks` tiene el código C# (API de SolidWorks 2026) que generó todo:

> **v7.25:** los scripts tienen las rutas de cuando se escribieron. Desde la reorganización de la v7.25 muchas piezas cambiaron de carpeta (§2): antes de volver a correr uno, corregí sus rutas (las constantes del principio, por ejemplo `DIR` y `DT` en `Alternativas.cs`).

| Archivo | Qué hace |
|---|---|
| `Parts.cs` | piezas nuevas |
| `Mods.cs` | modificaciones a piezas copiadas |
| `Pack.cs` | Pack and Go con renombre |
| `ImportStep.cs` / `Stl.cs` / `Imp2.cs` / `Knit.cs` | importación de STEP y STL, reparación de superficies |
| `Wrong.cs` | lista de errores y advertencias (What's Wrong) del ensamblaje y de cada pieza |
| `Colorize.cs` | colores de los componentes comprados |
| `Build.cs` | subensamblajes de eslabones con transformaciones exactas |
| `Top.cs` | ensamblaje general y relaciones |
| `Check.cs` / `Pose.cs` / `Sweep.cs` | relaciones, interferencias y rango de J2 |
| `Montaje5840.cs` | v7.13: agujeros del 5840 con las medidas del motor comprado en la torre CB-210 (y avellanados centrados que atraviesan el anillo Ø56), el motor CB-502 y los M4x10 de CB-200, y la pieza de prueba CB-211; modos `asiento` (asiento Ø18.3 × 2 del buje en CB-210) y `buje` (buje de CB-502 a Ø18 cambiando el radio del croquis, sin perder la relación de J2) |
| `VerMontaje5840.cs` | v7.13, solo lectura: verifica CB-211 contra la torre, la alineación de agujeros (torre, prueba, motor, STEP medido, tornillos), interferencias, apoyo de los resaltes, lugar del motor, camino de la cabeza del tornillo y asiento del buje (cuánto entra y juego de costado); con `e2`, E2 de CB-000 contra el asiento |
| `V7.cs` | v7: piezas, E2 modificados, subensamblajes y ensamblajes generales de las variantes A (correa, borrada) y B (telescópica), en `10_v7A_…` y `11_v7B_…` |
| `Sweep7.cs` | v7: barre J2 con J3 fijo; parte de la pose guardada y mueve también el tramo intermedio de B (a q3/2) |
| `PropFix.cs` | v7: corrige la propiedad "Notas" de las piezas (fijaciones al ras) |
| `Intf.cs` | v7: lista las interferencias de uno o varios ensamblajes, sin guardar |
| `MechShot.cs` | v7: capturas con J3 extendido o con E2, base y torre ocultos, sin guardar |
| `Vision.cs` | v7.1: piezas del mástil de las cámaras, CB-150 y su inserción en CB-100 |
| `SweepJ1.cs` | v7.1: gira J1 con J2 y J3 fijos e informa choques (rango de J1 con el mástil). Desde la v7.7, J1 = 0 apunta al árbol |
| `Tele.cs` | v7.8: prismático telescópico solo (CB-450B) movido por la variable `q3`, CB-420B, correa 2:1 en el intermedio, e imágenes del recorrido para la animación |
| `Telescopico.cs` | v7.12: la variante B pasa a oficial: copia SR2 y SR3 a CB-301B y CB-421B (`sr`) y agrega el final de carrera de J3 en la pared trasera de E2-B (`j3b`) |
| `Alternativas.cs` | v7.14: prismáticos solos C (cremallera y piñón) y D (cable con tambor): piezas, E2-C, tramos E3, ensamblajes con la relación cremallera-piñón, estudio de movimiento, choques en 0/170/340 e imágenes (modos `piezasC subC asmC estudioC verC infoC tuboImp verTuboImp partirE2 fotoPiezas` (los de D quedaron, pero sus archivos se borraron en la v7.15), `copiarC armarC camC infoCam finJ2 caras:<pieza> cerrar`; v7.17–v7.23: `tuboImp verTuboImp partirE2 placasE2 pruebaCubo verPrueba pruebaPinon verPinon pruebaHombro verHombro asmPiezas: info: bujeJ2 unionJ2 arreglarBuje piezasT asmT verT verC2 fotosV723`; compilar con `-r:SolidWorks.Interop.swmotionstudy.dll`) |
| `PoseShot.cs` | v7.15: capturas de un ensamblaje en cualquier pose (J1, elevación de J2, q3, como `IntfCuerpos.cs`), con vistas `vista[:ocultar|solo=prefijos[:nombre]]`; v7.16: `archivo=<ruta.step>` exporta en esa pose. Abre con ventana y cierra sin guardar |
| `ExportStep.cs` / `VerStep.cs` | v7.16: exporta una pieza o ensamblaje a STEP AP214 con colores (sin guardarlo) / importa un STEP, cuenta componentes y cierra lo importado |
| `Base3040.cs` | v7.7: tablero de 400 × 300 (CB-111 nuevo), patas, bandeja de electrónica y mástil de las cámaras en su lugar nuevo. v7.9 (`centrar`): J1 en el centro del tablero, patas y bandeja corridas |
| `Base723.cs` | v7.24: montaje en el tablero: carro del motor de J1 con tensor (CB-132) y tope (CB-133), caja de electrónica con tapa (CB-143/CB-144), modelos simples del Sabertooth 2x25 y del UBEC, agujeros nuevos de CB-111 y actualización de CB-130, CB-140, CB-100 y CB-100C (modos `motor caja modelos tablero asmMotor asmCaja arreglos cerrarTablero`) |
| `Bastidor.cs` | v7.26: bastidor abierto de la electrónica CB-145 (modo `pieza`) y choques del bastidor y de la caja contra los componentes de CB-140 (modo `ver`, por intersección de cuerpos, sin guardar) |
| `SoporteCam.cs` | v7.27: soporte provisorio de las cámaras CB-166 (`pieza`), recorte del adaptador CB-154 (`recortar154`), módulo CB-150P (`asm`, informa las lentes) y choques del módulo contra la base y el brazo de CB-000C en un barrido de J1, J2 y q3 (`ver [dz [J1 inicio:fin:paso  J2,...  q3,...]]`, con la variable `CAM_PITCH` para otra inclinación): lee CB-000C sin moverlo (transforma copias de los cuerpos), así funciona aunque esté abierto con ventana |
| `TuboT.cs` | v7.29: tubo de E3 impreso para el de 31,75, CB-401TP1/TP2 (`piezas`), y choques del tubo (`ver imp`, o el de aluminio con `ver alu`), la brida, el tapón y las 2 cremalleras contra CB-300T, las placas CB-308C, la torre y el 5840 en q3 = 0, 54π y 108π, y entre sí (por intersección de cuerpos, sin guardar). Usa las rutas de la v7.25 |
| `VerAgujeros.cs` | v7.29, solo lectura: ejes de los agujeros de un diámetro en una o varias piezas (`<diámetro> <pieza>[@dx] …`, dx corre la pieza en x), para comparar agujeros entre piezas |
| `Horn21.cs` | v7.7: asiento del horn de plástico del MG996R en CB-603 y CB-605, y pestañas del servo de muñeca en 9 × 49 en CB-601 |
| `ExportStl.cs` | exporta un STL por pieza impresa a `cad/imprimir/<carpeta>/` (la herramienta a `00_Herramienta`) e informa si entra en la Ender 3 V2. v7.11: activa la pieza antes de exportar y no reemplaza el STL si su volumen difiere más de 1 % del de la pieza (`STL_OUT=<carpeta>` para exportar a otro lado) |
| `CableServo.cs` | v7.3: ranura para el cable del servo de torsión en CB-602 y agujeros de las orejas corridos |
| `Ventosa4.cs` | v7.2–v7.4: punta de CB-606 (alojamiento doble D, fondo, asiento del racor, punta +2 mm, ranura del seguro), ventosa CB-618, racor CB-619, llave CB-620, separador CB-621, arandela CB-622, seguro CB-623, cambio en CB-600 y STL; medidas como constantes al principio |
| `BrazoSolo.cs` | v7.6: arma CB-001 (brazo solo) con copias de los subconjuntos, borra base, electrónica, cámaras y motores, rehace la relación de J2 y pasa SR0 a CB-121. v7.12 (`telescopico`): lo rehace con el prismático telescópico (copias CB-300BS y CB-400BS) |
| `Lista.cs` / `Abiertos.cs` | componentes y relaciones de un ensamblaje / documentos abiertos en SolidWorks |
| `Marcos.cs` | v7.5: calcula los sistemas de referencia DH con la geometría del CAD y los crea en las piezas de cada eslabón |
| `VerMarcos.cs` | v7.5: verifica origen y ejes de SR0 … SR5 en CB-000 (sin guardar) |
| `CajaVentana.cs` | v7.4: ventana para el cable del servo de torsión en la caja CB-603 |
| `Corte.cs` | v7.2: vista en corte por un plano paralelo al plano derecho y captura PNG, sin guardar |
| `Agujeros156.cs` | v7.1: agrega a la base CB-156 los 4 agujeros del adaptador y exporta su STL |
| `Explode.cs` | v7.1: vista explotada del cabezal con el soporte estéreo (sin guardar) |
| `Vision2.cs` | v7.1: cambia la barra propia por el soporte StereoVision_03 (base remodelada, tapa importada del STL, adaptador CB-154) y rearma CB-150 |
| `OccSweep.cs` | v7.1: agrega sin guardar un cono de visión por cámara hasta la esfera y lista qué lo tapa en cada pose de J2 |
| `Uniones.cs` / `IntfH.cs` / `Agujeros.cs` / `Pos.cs` | v7.10: agujeros de los rodillos diagonales en CB-121 y rebaje Ø16 en CB-201 / interferencias con la ruta de cada componente / agujeros de una pieza contra los tornillos / cajas y ejes de componentes |
| `Finales.cs` | v7.11 (los modos `j3` y `j3mover` son de la variante A): switch CB-516, PCA9685 CB-517, tornillería M2/M2.5/tirafondos, soportes CB-142/161/162/307, CB-160, leva en CB-210, paso de cables en CB-301 y pilotos en CB-111 (modos `partes pca base j3 torre tablero`). Abre los ensamblajes sin ventana y agrega con `AddComponents3`. v7.13: modos `leva2` (leva de J1 nueva, con las rampas elegidas por sus vértices y no con `SelectByID2`, que elige la arista según la vista) y `girarj1` (switch de J1 girado 180° en CB-160) |
| `VerFinales.cs` | v7.11: mueve J1 y J3 en CB-000 (sin ventana, sin guardar) y calcula por intersección de cuerpos los choques de las piezas nuevas y de la torre contra la base |
| `VerLevaJ1.cs` | v7.13, solo lectura: para cada J1, cuánto baja la leva de la torre la palanca del switch de J1 (la gira sobre su bisagra hasta que deja de chocar), por qué lado llega la leva y en qué ángulos toca, opera y suelta |
| `Separador.cs` | v7.11: separador M8 x 20 a Ø10 × Ø8 cambiando la cota del croquis (un corte rompía la concéntrica de CB-120) |
| `Verificar.cs` | v7.11: abre ensamblajes sin ventana, reconstruye y lista errores y advertencias de cada documento, componentes sin archivo o fuera del repo y relaciones con error (no guarda) |
| `IntfCuerpos.cs` | v7.11: interferencias de CB-000 por intersección de cuerpos en cualquier pose (J1, elevación de J2, q3), sin ventana; con `brazo`, solo brazo-base y entre eslabones |
| `Mates.cs` | v7.11: relaciones del nivel superior de un ensamblaje con su estado y sus entidades |
| `Slice.cs` / `Local.cs` / `Radial.cs` / `Frames.cs` | v7.11: corte en ASCII por un plano / cajas en el marco de una pieza / radio y altura respecto del eje J1 / transformaciones de componentes |

`Common.cs` cierra solo los documentos de las carpetas listadas en `SW.Mine` (incluye la copia del repo).

Compilar con `build.sh` (usa `csc` de .NET Framework y los `SolidWorks.Interop.*.dll` de la instalación).
