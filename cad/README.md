# CAD

| Carpeta | Contenido |
|---|---|
| [solidworks/](solidworks/README.md) | **Ensamblaje completo** del brazo con la herramienta (SolidWorks 2026), con una carpeta por subsistema. Abrir `CB-000C_CitriBot_v7C_Cremallera.SLDASM` (tubo de 30 × 30) o `CB-000T_CitriBot_Cremallera_Tubo31.75.SLDASM` (tubo de 31,75). La variante B (telescópica) está en `solidworks/10_Variante_B_Telescopico/` |
| [imprimir/](imprimir/README.md) | STL finales, listos para imprimir, en las mismas carpetas que `solidworks/` |

La herramienta está en `solidworks/09_Herramienta/` (CB-6xx) y sus STL en `imprimir/00_Herramienta/`. Lo que ya no se usa está en [`_basurero/`](../_basurero/LEEME.md), en la raíz del repo.

## Convención de nombres

`CB-XYZ_Descripcion` (CB = CitriBot). La centena indica el eslabón:
`1xx` base/J0 · `2xx` cintura/J1 · `3xx` hombro-E2/J2 · `4xx` prismático-E3/J3 · `5xx` comerciales · `6xx` herramienta.
`HW_` = tornillería y piezas normalizadas.

## Reglas

- Mové o copiá siempre la carpeta `solidworks/` completa: las referencias del ensamblaje son relativas a ella.
- No guardes versiones con otro nombre (`_v2`, `_final`): Git guarda el historial.
- Antes de editar una pieza, avisá al grupo o usá `git lfs lock <archivo>`.
