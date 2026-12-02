# Basurero

Lo que ya no se usa, movido acá en la v7.25 (2026-12-02) para elegir qué borrar. Cada archivo conserva **la ruta que tenía**, con `_basurero/` adelante: por ejemplo, `_basurero/cad/solidworks/01_Base_J0/CB-131_…` estaba en `cad/solidworks/01_Base_J0/CB-131_…`.

Ningún ensamblaje usa estos archivos: después de mover todo, ninguna referencia de los `.SLDASM` del repo apunta a esta carpeta, y CB-000C, CB-000T, CB-000 y CB-001 (variante B), CB-450C y CB-450B abren sin problemas.

## Qué hay

| Archivo | Estaba en | Por qué ya no se usa | ¿En el historial de git? |
|---|---|---|---|
| `CB-131_Soporte_Motor_J1_37D` (`.SLDPRT` y `.stl`) | `cad/solidworks/01_Base_J0` y `cad/imprimir/01_Base_J0` | v7.24: lo reemplazan el carro CB-132 y el tope CB-133. El soporte viejo sostenía la tensión de la correa solo con el roce de 4 × M4 en colisas | sí |
| `CB-141_Bandeja_Electronica` (`.SLDPRT` y `.stl`) | `cad/solidworks/01_Base_J0` y `cad/imprimir/01_Base_J0` | v7.24: la reemplaza la caja cerrada CB-143 con la tapa CB-144. Sus separadores del Mega seguían al modelo CB-507, que está agrandado ≈ 4 %: no coinciden con el Mega real | sí |
| `CB-142_Soporte_PCA9685` (`.SLDPRT` y `.stl`) | `cad/solidworks/01_Base_J0` y `cad/imprimir/01_Base_J0` | v7.24: el PCA9685 va dentro de la caja CB-143 | sí |
| `CB-510_Sabertooth_2x60.SLDPRT` | `cad/solidworks/05_Comerciales/Electronica` | v7.24: el Sabertooth del laboratorio es el 2x25 (modelo CB-518) | sí |
| `CB-617_Ventosa_5427A638.SLDPRT` | `cad/solidworks/09_Herramienta` | v7.2: la reemplazó la ventosa JXD Ø40 (CB-618) | sí |
| `CB-401P1_Tubo_E3_Impreso_Trasero` y `CB-401P2_Tubo_E3_Impreso_Delantero` (`.SLDPRT` y `.stl`) | `cad/solidworks/14_Prismatico_Alternativas` y `cad/imprimir/14_Prismatico_Alternativas` | v7.17: tubo de E3 impreso, opcional en lugar del de aluminio. Se va a usar el de aluminio y ningún ensamblaje lo tenía. Era ≈ 25 veces más flexible | sí, desde la v7.25 (antes nunca se habían subido) |
| `CB-000_CitriBot_Ensamblaje_General.step` (82 MB) | `cad/solidworks/07_STEP` | exportado antes de la v7.12: tiene la variante A (correa), que se borró en la v7.15 | sí |
| `CB-000C_CitriBot_v7C_Cremallera.step` (98 MB) y `CB-450C_Prismatico_Cremallera_Solo.step` | `cad/solidworks/07_STEP` | v7.16: no tienen los cambios de la v7.17 a la v7.24 (E2 en 3 piezas, unión nueva del 5840, base nueva). Si los compañeros con SolidWorks 2021 los necesitan, hay que volver a exportarlos (ver `cad/solidworks/README.md` §1) | sí |
| `correa.svg`, `husillo.svg`, `largo_comparado.svg`, `telescopica.svg`, `v6_husillo_front.png` | `docs/imagenes/prismatico` | imágenes de versiones viejas del prismático que ya no usa ningún documento | sí |

## Para borrar o devolver algo

- **Borrar un archivo**: `git rm <archivo>`. Todo lo de esta carpeta está en el historial de git, así que se puede recuperar después.
- **Borrar todo**: `git rm -r _basurero`.
- **Devolver un archivo a su lugar**: `git mv _basurero/<ruta> <ruta>` (la misma ruta sin `_basurero/`). Una pieza de SolidWorks que tiene que ir en un ensamblaje hay que volver a insertarla.
