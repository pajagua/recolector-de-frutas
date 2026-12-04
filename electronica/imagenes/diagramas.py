"""Diagramas de la electrónica de CitriBot: esquema de conexiones y ubicación en el bastidor CB-145.
Uso: python diagramas.py <carpeta_salida>  -> esquema_conexiones y ubicacion_bastidor (.svg y .png)"""
import sys, os
import matplotlib
matplotlib.use('Agg')
import matplotlib.pyplot as plt
from matplotlib.patches import FancyBboxPatch, Rectangle, Circle, FancyArrowPatch

OUT = sys.argv[1] if len(sys.argv) > 1 else '.'
os.makedirs(OUT, exist_ok=True)
plt.rcParams['font.family'] = 'Segoe UI'
plt.rcParams['svg.fonttype'] = 'none'

C12, CSIG, CI2C, C6V, CMOT, CAC = '#d62728', '#1f5fbf', '#2a9d3a', '#e07b00', '#7b3fb0', '#8c564b'

def caja(ax, x, y, w, h, titulo, lineas=(), fc='#f4f6fa', ec='#55606e', tam=10.5, sub=8.6):
    ax.add_patch(FancyBboxPatch((x, y), w, h, boxstyle='round,pad=0.25,rounding_size=0.8', fc=fc, ec=ec, lw=1.4, zorder=2))
    ax.text(x + w / 2, y + h - 1.6, titulo, ha='center', va='top', fontsize=tam, weight='bold', color='#1d232b', zorder=3)
    for i, l in enumerate(lineas):
        ax.text(x + w / 2, y + h - 4.6 - i * 2.45, l, ha='center', va='top', fontsize=sub, color='#2f3742', zorder=3)

def cable(ax, pts, color, texto=None, at=None, ha='center', va='bottom', tam=8.2):
    xs, ys = zip(*pts)
    ax.plot(xs, ys, color=color, lw=2.0, solid_capstyle='round', zorder=1)
    for p in (pts[0], pts[-1]):
        ax.plot(*p, 'o', color=color, ms=3.6, zorder=4)
    if texto:
        ax.text(at[0], at[1], texto, ha=ha, va=va, fontsize=tam, color=color, zorder=5,
                bbox=dict(boxstyle='round,pad=0.15', fc='white', ec='none', alpha=0.9))

# =============================================================== 1. esquema de conexiones
fig, ax = plt.subplots(figsize=(19, 12.2))
ax.set_xlim(0, 190); ax.set_ylim(0, 122); ax.axis('off')
ax.text(2, 120.5, 'CitriBot – esquema de conexiones (Mega 2560 + RAMPS 1.4)', fontsize=17, weight='bold', va='top')
ax.text(2, 116.6, 'Rojo 12 V · naranja 6 V · azul señales · verde I2C · violeta fases de motor · todas las masas (GND) a la misma barra negativa',
        fontsize=10, va='top', color='#444')

# --- potencia (arriba)
caja(ax, 2, 96, 15, 12, '220 V', ['ficha con tierra', 'L, N y tierra'], fc='#fbeee9')
caja(ax, 22, 96, 22, 12, 'Fuente 12 V', ['conmutada, 20 A (240 W)', 'mínimo 15 A'], fc='#fdeaea')
caja(ax, 49, 96, 17, 12, 'Fusible 20 A', ['general, a la salida', 'de la fuente'], fc='#fdeaea')
caja(ax, 71, 96, 23, 12, 'Relé 12 V 40 A', ['de auto (30 / 87 / 85 / 86)', 'corta todos los motores'], fc='#fdeaea')
caja(ax, 40, 81.5, 27, 10, 'Parada de emergencia', ['hongo NC con traba,', 'en serie con la bobina'], fc='#ffe3e3', ec='#c0392b')
caja(ax, 100, 94, 40, 15.5, 'Caja de fusibles (6 vías)', ['F1 15 A → Sabertooth B+', 'F2 5 A → RAMPS (entrada 5 A)', 'F3 5 A → UBEC 6 V', 'F4 3 A → TB6600 (riel)'], fc='#fdeaea')
caja(ax, 146, 94, 42, 15.5, 'Barra negativa (GND)', ['− fuente, B− Sabertooth, − RAMPS,', 'GND UBEC, GND TB6600', '(la masa del Mega llega por la RAMPS)'], fc='#eeeeee', ec='#333')
cable(ax, [(17, 102), (22, 102)], CAC, '220 V', at=(19.5, 102.5))
cable(ax, [(44, 102), (49, 102)], C12, '+12', at=(46.5, 102.5))
cable(ax, [(66, 102), (71, 102)], C12, '30', at=(68.5, 102.5))
cable(ax, [(94, 102), (100, 102)], C12, '87', at=(97, 102.5))
cable(ax, [(82.5, 96), (82.5, 86.5), (67, 86.5)], C12, 'bobina 85/86', at=(75, 87))

# --- Mega + RAMPS (centro)
MX, MY, MW, MH = 58, 28, 62, 46
ax.add_patch(FancyBboxPatch((MX, MY), MW, MH, boxstyle='round,pad=0.3,rounding_size=1', fc='#fff6f6', ec='#b03030', lw=2, zorder=2))
ax.text(MX + MW / 2, MY + MH - 1.2, 'Arduino Mega 2560 + RAMPS 1.4', ha='center', va='top', fontsize=13, weight='bold', color='#8b1d1d', zorder=3)
filas = [
    ('Entrada 5 A (+/−)', '← F2, 12 V'),
    ('Zócalo X: A4988 (1/16)', 'J3: STEP D54, DIR D55, EN D38'),
    ('Zócalo Y (vacío)', 'J0 → TB6600: STEP D60, DIR D61, EN D56'),
    ('X− / X+ (D3 / D2)', 'encoder J1, canales B / A'),
    ('Y− / Y+ (D14 / D15)', 'finales J0 / J1'),
    ('Z− / Z+ (D18 / D19)', 'finales J2 / J3'),
    ('AUX-4: D16 (TX2)', 'Sabertooth S1 (Serial2)'),
    ('AUX-4: D23 / D25', 'HX710B OUT / SCK'),
    ('D20 / D21 (soldados)', 'I2C SDA / SCL'),
    ('Salida D10 / D9', 'bomba / electroválvula'),
    ('USB', 'notebook (también alimenta el Mega)'),
]
for i, (a, b) in enumerate(filas):
    y = MY + MH - 6.2 - i * 3.55
    ax.text(MX + 2, y, a, fontsize=9.2, weight='bold', va='center', color='#3a1010', zorder=3)
    ax.text(MX + 29, y, b, fontsize=9.2, va='center', color='#3a1010', zorder=3)

# --- salidas de la caja de fusibles (por abajo): F4 x 103, F2 x 112, F1 x 124, F3 x 133
cable(ax, [(103, 94), (103, 79), (17, 79), (17, 77)], C12, 'F4 3 A → VCC del TB6600', at=(60, 79.4))
cable(ax, [(112, 94), (112, MY + MH)], C12, 'F2 5 A → +', at=(112.5, 84), ha='left', va='center')
cable(ax, [(124, 94), (124, 84), (150, 84), (150, 78)], C12, 'F1 15 A → B+', at=(142, 84.4))
cable(ax, [(133, 94), (133, 36), (136, 36)], C12, 'F3 5 A', at=(133.5, 88.5), ha='left', va='center')

# --- izquierda: TB6600 + riel, notebook
caja(ax, 2, 60, 30, 17, 'TB6600 (J0, riel)', ['VCC 9–40 V ← F4', 'PUL+ D60 · DIR+ D61 · ENA+ D56', 'PUL− DIR− ENA− → GND', 'corriente 0,5 A · 8 micropasos'], fc='#eef3fb')
caja(ax, 2, 45, 30, 10, 'NEMA 17 17HS2408 (J0)', ['A+ A− B+ B− (medí los pares)'], fc='#f3eefb')
cable(ax, [(17, 60), (17, 55)], CMOT, '4 fases', at=(18.5, 57.5), ha='left', va='center')
cable(ax, [(32, 69), (MX, 69)], CSIG, 'STEP · DIR · EN · GND (zócalo Y)', at=(45, 69.5))
caja(ax, 2, 32, 30, 10, 'Notebook', ['visión, cinemática y planificación', 'serial por USB'], fc='#f1f1f1')
cable(ax, [(32, 39), (MX, 39)], '#555555', 'USB', at=(45, 39.5))

# --- derecha: Sabertooth y motores
caja(ax, 136, 60, 28, 18, 'Sabertooth 2x25', ['B+ ← F1 · B− → barra', 'S1 ← D16 · 0V → GND del Mega', 'DIP: 1↓ 2↓ 3↑ 4↑ 5↑ 6↑', '(serial por paquetes, dir. 128)'], fc='#eef7ee')
caja(ax, 168, 67, 20, 10, '5840 sinfín (J2)', ['M2A / M2B'], fc='#f3eefb')
caja(ax, 168, 51, 20, 12, '37D 90:1 (J1)', ['M1A / M1B', 'encoder → X+ / X−'], fc='#f3eefb')
cable(ax, [(164, 72), (168, 72)], CMOT)
cable(ax, [(164, 62), (166, 62), (166, 57), (168, 57)], CMOT)
cable(ax, [(MX + MW, 63), (136, 63)], CSIG, 'D16 → S1\nGND → 0V', at=(126.5, 63.5))
cable(ax, [(178, 51), (178, 47.5), (126, 47.5), (126, 51.5), (MX + MW, 51.5)], CSIG, 'encoder: A → D2, B → D3, Vcc 5 V, GND', at=(155, 47.9))

# --- derecha abajo: UBEC, PCA9685, servos y AS5600
caja(ax, 136, 31, 24, 10, 'UBEC 6 V 5 A', ['entrada ← F3 · salida 6 V'], fc='#fff3e3')
caja(ax, 136, 9, 28, 16, 'PCA9685 (0x40)', ['VCC 5 V · GND · SDA · SCL', 'V+ ← UBEC 6 V (+ 1000 µF)', 'canal 0 → J4 · canal 1 → J5', 'el AS5600 se cuelga del 2º header'], fc='#fff3e3')
caja(ax, 168, 12, 20, 10, '2 × MG996R', ['J4 muñeca, J5 torsión', 'marrón GND · rojo V+'], fc='#f3eefb')
caja(ax, 166, 29, 22, 14, 'AS5600 (J2, 0x36)', ['VCC 5 V · GND', 'SDA / SCL al bus I2C', 'DIR → GND'], fc='#eef7ee')
cable(ax, [(148, 31), (148, 25)], C6V, '6 V → V+', at=(149, 28), ha='left', va='center')
cable(ax, [(164, 15), (168, 15)], CSIG)
cable(ax, [(MX + MW, 41), (129, 41), (129, 21), (136, 21)], CI2C, 'SDA D20 · SCL D21\n5 V · GND', at=(129.5, 28), ha='left', va='center')
cable(ax, [(166, 33), (165, 33), (165, 21), (164, 21)], CI2C)

# --- abajo: finales, J3, vacío
caja(ax, 2, 4, 30, 19, 'Finales de carrera (4)', ['J0 → Y−   J1 → Y+', 'J2 → Z−   J3 → Z+', 'común → pin −, NC → pin S', 'el pin + (5 V) no se usa'], fc='#eef3fb')
cable(ax, [(32, 14), (46, 14), (46, 33), (MX, 33)], CSIG, 'S y − de\ncada conector', at=(45.2, 27.5), ha='right', va='center')
caja(ax, 34, 2, 22, 8, 'NEMA 17 (J3)', ['17HS4401 · conector X'], fc='#f3eefb')
cable(ax, [(52, 10), (52, 24), (64, 24), (64, MY)], CMOT, '4 fases', at=(58, 24.4))
caja(ax, 66, 2, 19, 16, 'Bomba 12 V', ['+ → D10 +', '− → D10 −', 'diodo 1N4007', 'en paralelo'], fc='#eef7f7')
caja(ax, 88, 2, 19, 16, 'Electroválvula', ['12 V NC', '+ → D9 + · − → D9 −', 'diodo 1N4007', 'en paralelo'], fc='#eef7f7')
cable(ax, [(75.5, 18), (75.5, MY)], C12)
cable(ax, [(97.5, 18), (97.5, MY)], C12)
caja(ax, 110, 2, 22, 16, 'HX710B + MPS20N0040D', ['VCC 5 V · GND', 'OUT → D23', 'SCK → D25', 'toma en la línea de vacío'], fc='#eef3fb')
cable(ax, [(118, 18), (118, MY)], CSIG)
fig.savefig(os.path.join(OUT, 'esquema_conexiones.svg'), bbox_inches='tight')
fig.savefig(os.path.join(OUT, 'esquema_conexiones.png'), dpi=110, bbox_inches='tight')
plt.close(fig)

# =============================================================== 2. bastidor CB-145 (marco de CB-140, mm)
fig, ax = plt.subplots(figsize=(15, 10.4))
ax.set_aspect('equal'); ax.set_xlim(-150, 125); ax.set_ylim(-92, 100); ax.axis('off')
ax.text(-148, 98, 'Bastidor CB-145: dónde va cada placa (vista de arriba, mm)', fontsize=16, weight='bold', va='top')
ax.text(-148, 91, 'Coordenadas del bastidor; en el tablero (marco del árbol): x + 14, y − 145. +y apunta a J1 (el brazo), −x es el lado del USB.',
        fontsize=10, va='top', color='#444')
X0, X1, Y0, Y1, W = -109, 87, -51, 49, 8
ax.add_patch(Rectangle((X0, Y0), X1 - X0, Y1 - Y0, fc='#e9e3d6', ec='#6b5e45', lw=1.6))
ax.add_patch(Rectangle((X0 + W, Y0 + W), X1 - X0 - 2 * W, Y1 - Y0 - 2 * W, fc='white', ec='#6b5e45', lw=1.0))
for (x0, y0, x1, y1) in [(-105, 0.8, -2, 8.8), (-14, 8, 25, 16.8), (-37.96, -47, -29.96, 45), (21.275, -47, 29.275, 45),
                         (65.725, -47, 73.725, 45), (25, -4, 70, 4), (-101, 2, -91, 45), (-33, 13, 14, 45)]:
    ax.add_patch(Rectangle((x0, y0), x1 - x0, y1 - y0, fc='#e9e3d6', ec='#b7ab92', lw=0.6))
def placa(x0, y0, w, h, fc, ec, titulo, sub, ty):
    ax.add_patch(Rectangle((x0, y0), w, h, fc=fc, ec=ec, lw=1.8, alpha=0.92))
    ax.text(x0 + w / 2, ty, titulo, ha='center', va='center', fontsize=11.5, weight='bold', color='#1d232b')
    ax.text(x0 + w / 2, ty - 6.5, sub, ha='center', va='top', fontsize=8.6, color='#2f3742')
placa(-100, -46, 101.52, 53.34, '#f6c9c9', '#b03030', 'Arduino Mega + RAMPS 1.4', '6 × M3 autorroscante (separadores de 9)\nla RAMPS encima, encastrada en el Mega\nbornera de 12 V y D8–D10 del lado del USB', -16)
placa(15, -40, 65, 80, '#cfe8cf', '#2e7d32', 'Sabertooth 2x25', '4 × M3 × 8 autorroscante\n(separadores de 8, en 44,45 × 57,15)', 10)
placa(-98, 18, 62.7, 25.3, '#ffe3bf', '#c46a00', 'PCA9685', '4 × M2,5 × 8 (separadores de 8)\ntira de servos hacia +y', 33.5)
placa(-32, 19, 45, 25, '#ffd9a6', '#c46a00', 'UBEC 6 V', 'entre 4 topes,\nprecinto por afuera', 34.5)
MegaH = [(13.97, 2.54), (15.24, 50.8), (66.04, 7.62), (66.04, 35.56), (90.17, 50.8), (96.52, 2.54)]
for hx, hy in MegaH: ax.add_patch(Circle((-100 + hx, -46 + hy), 3.25, fc='#8a7f6a', ec='black', lw=0.6, zorder=3))
for hx, hy in [(-22.225, -28.575), (-22.225, 28.575), (22.225, -28.575), (22.225, 28.575)]: ax.add_patch(Circle((47.5 + hx, hy), 3.5, fc='#8a7f6a', ec='black', lw=0.6, zorder=3))
for hx, hy in [(3, 3), (59.7, 3), (3, 22.3), (59.7, 22.3)]: ax.add_patch(Circle((-98 + hx, 18 + hy), 2.5, fc='#8a7f6a', ec='black', lw=0.6, zorder=3))
for px, py in [(-102.5, -44.5), (-102.5, 42.5), (80.5, -44.5), (80.5, 42.5)]:
    ax.add_patch(Circle((px, py), 2.25, fc='white', ec='black', lw=1.2, zorder=3)); ax.text(px, py - 4.6, 'M4', ha='center', va='top', fontsize=7.5)
for px, py in [(47.5, -47), (47.5, 45)]: ax.add_patch(Circle((px, py), 1.9, fc='white', ec='#555', lw=1, ls='--', zorder=3))
ax.add_patch(FancyBboxPatch((2, -22), 12, 28, boxstyle='round,pad=0,rounding_size=6', fc='#cfd8e3', ec='#3d5a80', lw=1.4, zorder=2))
ax.text(8, -8, 'paso de cables\ndel tablero', ha='center', va='center', fontsize=7.2, color='#1d3557', zorder=4, rotation=90)
def flecha(x0, y0, x1, y1, t, color, ha='center', dx=0, dy=0):
    ax.add_patch(FancyArrowPatch((x0, y0), (x1, y1), arrowstyle='-|>', mutation_scale=16, lw=2.2, color=color, zorder=5))
    ax.text(x1 + dx, y1 + dy, t, ha=ha, va='center', fontsize=9.4, color=color, weight='bold', zorder=5)
flecha(-109, -8, -128, -8, 'USB\n(notebook)', '#444', ha='right', dx=-2)
flecha(-109, -38, -128, -38, 'jack del Mega\n(no se usa)', '#888', ha='right', dx=-2)
flecha(5, 49, 5, 64, 'mazo del brazo (+y, hacia J1): J2 (motor, AS5600, final),\nJ3 (motor, final) y los 2 servos', CSIG, dy=8)
flecha(55, -51, 55, -66, '12 V desde la caja de fusibles (F1, F2, F3)\ny cables a la bomba y la válvula', C12, dy=-7)
flecha(8, -22, 8, -84, 'por debajo del tablero: motor y encoder de J1, final de J0', '#3d5a80', dy=-3.5)
fig.savefig(os.path.join(OUT, 'ubicacion_bastidor.svg'), bbox_inches='tight')
fig.savefig(os.path.join(OUT, 'ubicacion_bastidor.png'), dpi=110, bbox_inches='tight')
plt.close(fig)
print('ok')
