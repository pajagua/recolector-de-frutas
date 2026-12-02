using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

// Base723.exe <root solidworks> [motor|caja|modelos|tablero|asmMotor|asmCaja ...]   (v7.23, 2026-12-02)
// Montaje en el tablero de madera, rehecho a pedido del usuario (el tablero todavía no está cortado):
//  · Motor de J1 (37D + polea T5 10T): carro cerrado CB-132 que corre en 4 colisas (4 x M5 al tablero) y tope fijo CB-133 con un tornillo
//    empujador M5 x 30 + contratuerca: la correa tira del carro hacia J1 y el tornillo lo sostiene a compresión. Rango del carro respecto del CAD:
//    -2 (hacia J1) … +8 mm (distancia entre ejes de 138.4 a 148.4: correas T5 cerradas de 590 a 605 mm).
//  · Electrónica: caja cerrada CB-143 con tapa CB-144 (Mega + RAMPS con el A4988, Sabertooth 2x25, PCA9685 y UBEC 6 V), 4 x M4 al tablero desde adentro.
// Marcos: CB-130 = origen en el eje del motor sobre el tablero, x alejándose de J1, z arriba (en el mundo: (-y, 140.41 + x, z)).
//         CB-140 = mundo - (14, -145) (marco del árbol: origen en J1 sobre el tablero, x hacia el árbol).
class Base723
{
    static string R;
    const string BJ0 = "01_Base_J0", COM = "05_Comerciales";
    static string ELE = Path.Combine("05_Comerciales", "Electronica"), TOR = Path.Combine("05_Comerciales", "Tornilleria");
    static string P(string sub, string f) { return Path.Combine(R, sub, f); }
    static double[] V(params double[] v) { return v; }

    static void Main(string[] a)
    {
        R = a[0]; SW.Connect();
        foreach (var k in a.Skip(1))
        {
            if (k == "motor") { Carro(); Tope(); }
            if (k == "caja") { Caja(); Tapa(); }
            if (k == "modelos") { Sabertooth(); Ubec(); }
            if (k == "cerrarTablero") { var d = (ModelDoc2)SW.App.GetOpenDocumentByName(P(BJ0, "CB-111_Tablero_Madera_400x300x16.SLDPRT")); if (d != null) { Console.WriteLine("cierro sin guardar " + d.GetTitle() + " (sucio: " + d.GetSaveFlag() + ")"); SW.App.CloseDoc(d.GetTitle()); } }
            if (k == "tablero") Tablero();
            if (k == "asmMotor") AsmMotor();
            if (k == "asmCaja") AsmCaja();
            if (k == "arreglos") Arreglos();
            if (k == "fotos") Fotos();
        }
    }

    // ================= motor de J1 =================
    const double CX0 = -24, CX1 = 36, CY = 32, CH = 60, TW = 5;          // carro: caja cerrada de 60 x 64 x 60, paredes de 5
    const double CMenos = 2, CMas = 8;                                     // corrimiento del carro respecto del CAD: -2 (hacia J1) … +8 (tensa)
    static readonly double[][] PernosCarro = { V(-6, -21), V(-6, 21), V(24, -21), V(24, 21) };
    const double BX0 = -40.5, BX1 = -28.5, BY = 20, BH = 30, ZT = 15;     // tope fijo y altura del tornillo tensor
    static double[][] AgujerosM3()   // patrón Pololu 37D: 6 x M3 en D31 alrededor del centro de la caja reductora (7, 0)
    {
        var l = new List<double[]>();
        for (int i = 0; i < 6; i++) { double t = (30 + 60 * i) * Math.PI / 180; l.Add(V(7 + 15.5 * Math.Cos(t), 15.5 * Math.Sin(t))); }
        return l.ToArray();
    }
    static void EstadioY(double x, double y0, double y1, double w)   // ranura a lo largo de y, de y0 a y1 (centros), ancho w
    {
        double r = w / 2;
        PB.Line(x + r, y0, x + r, y1); PB.Arc(x, y1, x + r, y1, x - r, y1);
        PB.Line(x - r, y1, x - r, y0); PB.Arc(x, y0, x - r, y0, x + r, y0);
    }
    static void Colisa(double x, double y, double w)   // ranura a lo largo de x: el perno (fijo al tablero) va de x - CMas a x + CMenos respecto del carro
    {
        double x0 = x - CMas, x1 = x + CMenos, r = w / 2;
        PB.Line(x0, y - r, x1, y - r); PB.Arc(x1, y, x1, y - r, x1, y + r);
        PB.Line(x1, y + r, x0, y + r); PB.Arc(x0, y, x0, y + r, x0, y - r);
    }
    static void Carro()
    {
        PB.NewPart();
        PB.Sketch('F'); PB.Rect(CX0, -CY, CX1, CY); PB.Extrude(0, CH, false, "Caja_60x64x60");
        PB.Sketch('F'); PB.Rect(CX0 + TW, -CY + TW, CX1 - TW, CY - TW); PB.Extrude(TW, CH - 2 * TW, true, "Hueco_interior");
        PB.Sketch('F'); PB.Circle(7, 0, 40); PB.Extrude(-1, TW + 2, true, "Paso_motor_D40");
        PB.Sketch('F'); foreach (var p in PernosCarro) Colisa(p[0], p[1], 5.5); PB.Extrude(-1, TW + 2, true, "Colisas_4xM5_10mm");
        PB.Sketch('F'); PB.Circle(0, 0, 13); PB.Extrude(CH - TW - 1, TW + 2, true, "Paso_buje_D13");
        PB.Sketch('F'); foreach (var q in AgujerosM3()) PB.Circle(q[0], q[1], 3.4); PB.Extrude(CH - TW - 1, TW + 2, true, "Agujeros_6xM3_D31");
        PB.Sketch('F'); foreach (var q in AgujerosM3()) PB.Circle(q[0], q[1], 6.5); PB.Extrude(CH - 2, 3, true, "Cajeados_M3_2mm");
        PB.Sketch('F'); foreach (var p in PernosCarro) Colisa(p[0], p[1], 10); PB.Extrude(CH - TW - 1, TW + 2, true, "Accesos_llave_pernos");
        PB.Sketch('R'); PB.Circle(ZT, 0, 10.5); PB.Extrude(CX0 - 0.01, 1.2, true, "Asiento_arandela_M5_tensor");
        PB.PartColor(0.12, 0.12, 0.13);
        PB.Prop("Descripcion", "Carro del motor de J1 (37D 90:1 + polea T5 10T) con tensor: caja cerrada que corre en 4 colisas sobre el tablero");
        PB.Prop("Material", "PETG, 5 perimetros, 40 % de relleno; imprimir con la base en la cama (la tapa es un puente de 50 mm) o con soportes adentro (salen por el agujero de 40)");
        PB.Prop("Notas", "v7.23, marco de CB-130 (eje del motor en el origen sobre el tablero, x alejandose de J1). Motor desde abajo por el D40, 6 x M3 x 6 desde arriba (cajeado de 2: la cabeza no toca el cubo de la polea). 4 x M5 x 30 + arandela + tuerca autoblocante abajo del tablero, en colisas de 10 mm (-2 .. +8 respecto del CAD: distancia entre ejes 138.4 .. 148.4, correas T5 cerradas de 590 a 605). La cabeza se aprieta con llave Allen de 4 larga por los accesos de la tapa. En la cara de adelante, asiento de una arandela M5 donde empuja el tornillo del tope CB-133.");
        PB.Report("Carro"); PB.Save(P(BJ0, "CB-132_Soporte_Motor_J1_Tensor.SLDPRT")); SW.App.CloseDoc(PB.M.GetTitle());
    }
    static void Tope()
    {
        PB.NewPart();
        double xm = (BX0 + BX1) / 2;
        PB.Sketch('F'); PB.Rect(BX0, -BY, BX1, BY); PB.Extrude(0, BH, false, "Tope_12x40x30");
        PB.Sketch('R'); PB.Circle(ZT, 0, 5.5); PB.Extrude(BX0 - 1, BX1 - BX0 + 2, true, "Paso_M5_tensor");
        PB.Sketch('F'); PB.Rect(xm - 2.15, -4.1, xm + 2.15, 4.1); PB.Extrude(ZT - 4.7, BH, true, "Ranura_tuerca_M5");
        PB.Sketch('F'); PB.Circle(xm, -14, 5.5); PB.Circle(xm, 14, 5.5); PB.Extrude(-1, BH + 2, true, "Agujeros_2xM5_tablero");
        PB.Sketch('F'); PB.Circle(xm, -14, 9.5); PB.Circle(xm, 14, 9.5); PB.Extrude(14, BH, true, "Cajeados_cabezas_M5");
        PB.PartColor(0.12, 0.12, 0.13);
        PB.Prop("Descripcion", "Tope fijo del tensor de la correa de J1: el tornillo M5 x 30 empuja el carro CB-132 hacia atras");
        PB.Prop("Material", "PETG, 100 % (o 5 perimetros y 50 %); imprimir parado sobre la base");
        PB.Prop("Notas", "v7.23, marco de CB-130. Tuerca M5 en la ranura de arriba; tornillo M5 x 30 de cabeza hexagonal desde el lado de J1 con contratuerca; 2 x M5 x 40 + arandela + tuerca autoblocante al tablero (cabezas en los cajeados).");
        PB.Report("Tope"); PB.Save(P(BJ0, "CB-133_Tope_Tensor_J1.SLDPRT")); SW.App.CloseDoc(PB.M.GetTitle());
    }

    // ================= caja de electrónica =================
    // Marco de CB-140. Interior x -106 … 84, y -48 … 46 (en el mundo x -92 … 98, y -193 … -99), piso de 3, paredes de 3 hasta z 65; tapa de 3.
    const double IX0 = -106, IX1 = 84, IY0 = -48, IY1 = 46, ZP = 3, ZC = 65, EW = 3;
    const double MegaX = -100, MegaY = -46, MegaZ = 9;                     // esquina del PCB del Mega (patrón oficial de agujeros), cara de abajo
    static readonly double[][] MegaH = { V(13.97, 2.54), V(15.24, 50.8), V(66.04, 7.62), V(66.04, 35.56), V(90.17, 50.8), V(96.52, 2.54) };
    const double StX = 47.5, StY = 0, StZ = 8;                             // Sabertooth 2x25: centro del PCB de 65 x 80; agujeros 44.45 x 57.15
    static readonly double[][] StH = { V(-22.225, -28.575), V(-22.225, 28.575), V(22.225, -28.575), V(22.225, 28.575) };
    const double PcaX = -98, PcaY = 18, PcaZ = 8;                          // PCA9685: esquina del PCB de 62.7 x 25.3; agujeros a 3 de los bordes
    static readonly double[][] PcaH = { V(3, 3), V(59.7, 3), V(3, 22.3), V(59.7, 22.3) };
    static readonly double[][] PernosCaja = { V(-102.5, -44.5), V(-102.5, 42.5), V(80.5, -44.5), V(80.5, 42.5) };
    static readonly double[][] Columnas = { V(-113, -47), V(-113, 45), V(91, -47), V(91, 45) };   // centros de las columnas de la tapa (8 x 8)
    static void Caja()
    {
        PB.NewPart();
        PB.Sketch('F'); PB.Rect(IX0 - EW, IY0 - EW, IX1 + EW, IY1 + EW); PB.Extrude(0, ZC, false, "Caja_196x100x65");
        PB.Sketch('F'); PB.Rect(IX0, IY0, IX1, IY1); PB.Extrude(ZP, ZC, true, "Hueco");
        PB.Sketch('F'); foreach (var c in Columnas) PB.Rect(c[0] - 4, c[1] - 4, c[0] + 4, c[1] + 4); PB.Extrude(0, ZC, false, "Columnas_tapa_8x8");
        PB.Sketch('F'); foreach (var c in Columnas) PB.Circle(c[0], c[1], 2.6); PB.Extrude(ZC - 12, 13, true, "Pilotos_M3_tapa");
        // separadores
        PB.Sketch('F'); foreach (var h in MegaH) PB.Circle(MegaX + h[0], MegaY + h[1], 6.5); PB.Extrude(ZP, MegaZ - ZP, false, "Separadores_Mega_h6");
        PB.Sketch('F'); foreach (var h in StH) PB.Circle(StX + h[0], StY + h[1], 7); PB.Extrude(ZP, StZ - ZP, false, "Separadores_Sabertooth_h5");
        PB.Sketch('F'); foreach (var h in PcaH) PB.Circle(PcaX + h[0], PcaY + h[1], 5); PB.Extrude(ZP, PcaZ - ZP, false, "Separadores_PCA9685_h5");
        PB.Sketch('F'); foreach (var h in MegaH) PB.Circle(MegaX + h[0], MegaY + h[1], 2.6); foreach (var h in StH) PB.Circle(StX + h[0], StY + h[1], 2.6);
        PB.Extrude(1, MegaZ, true, "Pilotos_M3");
        PB.Sketch('F'); foreach (var h in PcaH) PB.Circle(PcaX + h[0], PcaY + h[1], 2.1); PB.Extrude(1, PcaZ, true, "Pilotos_M2.5");
        // UBEC: dos topes y un precinto que pasa por el piso (canal abajo)
        PB.Sketch('F'); PB.Rect(-33, 16.5, 14, 18.5); PB.Extrude(ZP, 4, false, "Tope_UBEC");
        PB.Sketch('F'); PB.Rect(-12, 19.5, -8, 22); PB.Rect(-12, 41.5, -8, 44); PB.Extrude(-1, ZP + 2, true, "Ranuras_precinto_UBEC");
        PB.Sketch('F'); PB.Rect(-12, 19.5, -8, 44); PB.Extrude(-1, 2.5, true, "Canal_precinto_UBEC");
        // tornillos al tablero (desde adentro) y paso de cables por el piso
        PB.Sketch('F'); foreach (var p in PernosCaja) PB.Circle(p[0], p[1], 4.5); PB.Extrude(-1, ZP + 2, true, "Agujeros_4xM4_tablero");
        PB.Sketch('F'); EstadioY(8, -16, 0, 8); PB.Extrude(-1, ZP + 2, true, "Paso_cables_piso");
        // aberturas: USB y jack del Mega (-x), mazo del brazo (+y, hacia J1), entrada de 12 V (-y)
        PB.Sketch('R'); PB.Rect(MegaZ, -17, 25, 0); PB.Rect(MegaZ, -45, 25, -31); PB.Extrude(IX0 - EW - 1, EW + 2, true, "Aberturas_USB_jack");
        PB.Sketch('T'); PB.Rect(-30, 38, 40, 56); PB.Extrude(IY1 - 1, EW + 2, true, "Abertura_mazo_brazo");
        PB.Sketch('T'); PB.Circle(55, 30, 9); PB.Extrude(IY0 - EW - 1, EW + 2, true, "Entrada_12V");
        // anclajes de precintos afuera de la cara +y (contrafuertes de 10 x 6 con una ranura)
        PB.Sketch('F'); PB.Rect(-25, IY1 + EW, -15, IY1 + EW + 6); PB.Rect(25, IY1 + EW, 35, IY1 + EW + 6); PB.Extrude(0, 36, false, "Anclajes_precintos");
        PB.Sketch('R'); PB.Rect(29.5, IY1 + EW + 2, 34, IY1 + EW + 4); PB.Extrude(-26, 12, true, "Tunel_precinto_1");
        PB.Sketch('R'); PB.Rect(29.5, IY1 + EW + 2, 34, IY1 + EW + 4); PB.Extrude(24, 12, true, "Tunel_precinto_2");
        PB.PartColor(0.15, 0.15, 0.16);
        PB.Prop("Descripcion", "Caja de electronica de la base: Mega + RAMPS (A4988), Sabertooth 2x25, PCA9685 y UBEC 6 V; con tapa CB-144");
        PB.Prop("Material", "PETG, 4 perimetros, 20 % de relleno; imprimir con el piso en la cama, sin soportes");
        PB.Prop("Notas", "v7.23, marco de CB-140 (mundo - (14, -145)). Interior 190 x 94 x 62. Separadores para M3 autorroscante (Mega con el patron oficial de agujeros, Sabertooth 2x25 en 44.45 x 57.15) y M2.5 (PCA9685). 4 x M4 x 25 desde adentro al tablero (arandela y tuerca autoblocante abajo). USB y jack del Mega por -x, mazo del brazo por +y (hacia J1) con 2 anclajes de precintos, 12 V por -y, cables del motor de J1 y del final de J0 por el piso.");
        PB.Report("Caja"); PB.Save(P(BJ0, "CB-143_Caja_Electronica.SLDPRT")); SW.App.CloseDoc(PB.M.GetTitle());
    }
    static void Tapa()
    {
        PB.NewPart();
        PB.Sketch('F'); PB.Rect(IX0 - EW - 8, IY0 - EW, IX1 + EW + 8, IY1 + EW); PB.Extrude(ZC, 3, false, "Tapa_212x100x3");
        PB.Sketch('F'); PB.Rect(IX0 + 0.3, IY0 + 0.3, IX1 - 0.3, IY1 - 0.3); PB.Rect(IX0 + 2.3, IY0 + 2.3, IX1 - 2.3, IY1 - 2.3); PB.Extrude(ZC - 3, 3, false, "Pestana_centrado");
        PB.Sketch('F'); foreach (var c in Columnas) PB.Circle(c[0], c[1], 3.4); PB.Extrude(ZC - 1, 5, true, "Agujeros_4xM3");
        // rejilla sobre el Sabertooth y sobre los drivers (con agujeros para un ventilador de 40 mm opcional)
        PB.Sketch('F'); for (int i = 0; i < 8; i++) PB.Rect(21 + 7 * i, -30, 24 + 7 * i, 30); PB.Extrude(ZC - 1, 5, true, "Rejilla_Sabertooth");
        PB.Sketch('F'); for (int i = 0; i < 4; i++) PB.Rect(-55 + 6 * i, -22, -52 + 6 * i, 6); PB.Extrude(ZC - 1, 5, true, "Rejilla_drivers");
        PB.Sketch('F'); foreach (var s in new[] { -1.0, 1.0 }) foreach (var t in new[] { -1.0, 1.0 }) PB.Circle(-45 + 16 * s, -8 + 16 * t, 3.4); PB.Extrude(ZC - 1, 5, true, "Agujeros_ventilador_40");
        PB.PartColor(0.15, 0.15, 0.16);
        PB.Prop("Descripcion", "Tapa de la caja de electronica CB-143");
        PB.Prop("Material", "PETG, 4 perimetros; imprimir con la cara de arriba en la cama (la pestana queda arriba)");
        PB.Prop("Notas", "v7.23, marco de CB-140. 4 x M3 x 10 autorroscantes a las columnas de la caja. Rejilla sobre el Sabertooth y sobre los drivers de la RAMPS, con los 4 agujeros de un ventilador de 40 mm (opcional, soplando hacia adentro).");
        PB.Report("Tapa"); PB.Save(P(BJ0, "CB-144_Tapa_Caja_Electronica.SLDPRT")); SW.App.CloseDoc(PB.M.GetTitle());
    }

    // ================= modelos simples de lo comprado =================
    static void Sabertooth()
    {
        PB.NewPart();
        PB.Sketch('F'); PB.Rect(-32.5, -40, 32.5, 40); PB.Extrude(0, 1.6, false, "PCB_65x80");
        PB.Sketch('F'); PB.Rect(-26, -24, 26, 22); PB.Extrude(1.6, 17.4, false, "Disipador_y_componentes");
        PB.Sketch('F'); PB.Rect(-30, 26, 30, 37); PB.Extrude(1.6, 12, false, "Borneras");
        PB.Sketch('F'); foreach (var h in StH) PB.Circle(h[0], h[1], 3.2); PB.Extrude(-1, 3, true, "Agujeros_4xD3.2");
        PB.PartColor(0.1, 0.45, 0.2);
        PB.Prop("Descripcion", "Sabertooth dual 25A (Dimension Engineering), modelo simplificado: 65 x 80 x 21, agujeros D3.2 en 1.75 x 2.25 pulgadas (44.45 x 57.15)");
        PB.Prop("Notas", "v7.23. Medidas del manual del fabricante; la posicion de los agujeros respecto del borde se supone centrada. Origen en el centro del PCB, cara de abajo.");
        PB.Report("Sabertooth 2x25"); PB.Save(P(ELE, "CB-518_Sabertooth_2x25.SLDPRT")); SW.App.CloseDoc(PB.M.GetTitle());
    }
    static void Ubec()
    {
        PB.NewPart();
        PB.Sketch('F'); PB.Rect(-22.5, -12.5, 22.5, 12.5); PB.Extrude(0, 12, false, "UBEC_45x25x12");
        PB.PartColor(0.15, 0.35, 0.75);
        PB.Prop("Descripcion", "UBEC 6 V 5 A, modelo simplificado (45 x 25 x 12, sin cables)");
        PB.Prop("Notas", "v7.23. Origen en el centro de la cara de abajo.");
        PB.Report("UBEC"); PB.Save(P(ELE, "CB-519_UBEC_6V.SLDPRT")); SW.App.CloseDoc(PB.M.GetTitle());
    }

    // ================= tablero =================
    // Del marco de CB-130 al del árbol: (x, y) -> (-y, 140.41 + x). Del de CB-140: (x, y) -> (x + 14, y - 145).
    static double[] M130(double x, double y) { return V(-y, 140.41 + x); }
    static double[] M140(double x, double y) { return V(x + 14, y - 145); }
    static void Borrar(ModelDoc2 m, string n)
    {
        var f = (Feature)((PartDoc)m).FeatureByName(n); if (f == null) { Console.WriteLine("  (no esta " + n + ")"); return; }
        m.ClearSelection2(true); f.Select2(false, 0); m.Extension.DeleteSelection2((int)swDeleteSelectionOptions_e.swDelete_Absorbed);
        Console.WriteLine("  borrado " + n);
    }
    static void Tablero()
    {
        string f = P(BJ0, "CB-111_Tablero_Madera_400x300x16.SLDPRT");
        if (SW.App.GetOpenDocumentByName(f) != null) throw new Exception("el tablero esta abierto en SolidWorks");
        var m = SW.Open(f); m.Visible = true; int er = 0; SW.App.ActivateDoc3(m.GetTitle(), false, 0, ref er);
        if (((PartDoc)m).FeatureByName("CB_v723_Paso_motor_J1") != null) { Console.WriteLine("ya tiene los agujeros de la v7.23"); SW.App.CloseDoc(m.GetTitle()); return; }
        foreach (var n in new[] { "CB_v711_Pilotos_tirafondos_arriba", "Bandeja_electronica_4xD4.5", "Ranuras_modulo_motor_J1", "Modulo_motor_J1_8xD4.3", "Paso_motor_37D_D42" }) Borrar(m, n);
        m.ForceRebuild3(false); PB.Use(m); PB.Report("Tablero antes");
        // motor de J1: paso del cuerpo (D40 de x 5 a 15 del marco de CB-130: el carro corre -2 … +8)
        { var c0 = M130(7 - CMenos, 0); var c1 = M130(7 + CMas, 0);
          PB.Sketch('F'); EstadioY(c0[0], c0[1], c1[1], 40); PB.Extrude(-17, 18, true, "CB_v723_Paso_motor_J1"); }
        PB.Sketch('F'); foreach (var p in PernosCarro) { var w = M130(p[0], p[1]); PB.Circle(w[0], w[1], 5.5); }
        { double xm = (BX0 + BX1) / 2; foreach (var s in new[] { -14.0, 14.0 }) { var w = M130(xm, s); PB.Circle(w[0], w[1], 5.5); } }
        PB.Extrude(-17, 18, true, "CB_v723_Agujeros_6xM5_carro_y_tope_J1");
        // caja de electrónica: 4 x M4 y paso de cables debajo del paso del piso de la caja
        PB.Sketch('F'); foreach (var p in PernosCaja) { var w = M140(p[0], p[1]); PB.Circle(w[0], w[1], 4.5); } PB.Extrude(-17, 18, true, "CB_v723_Agujeros_4xM4_caja");
        { var a0 = M140(8, -16); var a1 = M140(8, 0);
          PB.Sketch('F'); EstadioY(a0[0], a0[1], a1[1], 12); PB.Extrude(-17, 18, true, "CB_v723_Paso_cables_caja"); }
        // pilotos de los tirafondos del poste del final de J1 (CB-161), que estaban en la operación borrada junto con los de CB-142
        PB.Sketch('F'); PB.Circle(-118, 9.5, 2.5); PB.Circle(-118, -9.5, 2.5); PB.Extrude(-14, 14.5, true, "CB_v723_Pilotos_CB-161");
        // brazo del mástil de las cámaras del diseño con cremallera (CB-163C): 2 x M5 en x -80 y -140, y 115
        PB.Sketch('F'); PB.Circle(-80, 115, 5.5); PB.Circle(-140, 115, 5.5); PB.Extrude(-17, 18, true, "CB_v723_Agujeros_2xM5_brazo_mastil");
        PB.Prop("Notas", "v7.23: agujeros nuevos del carro del motor de J1 con tensor (CB-132/CB-133) y de la caja de electronica (CB-143); sin los del soporte viejo CB-131, la bandeja CB-141 y CB-142.");
        PB.Report("Tablero despues");
        int e = 0, w2 = 0; m.ForceRebuild3(false);
        Console.WriteLine((m.Save3((int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref e, ref w2) ? "guardado " : "NO GUARDADO ") + f);
        SW.App.CloseDoc(m.GetTitle());
    }

    // ================= ensamblajes =================
    static ModelDoc2 AbrirOculto(string full)
    {
        int e = 0, w = 0, t = full.ToUpper().EndsWith(".SLDASM") ? (int)swDocumentTypes_e.swDocASSEMBLY : (int)swDocumentTypes_e.swDocPART;
        SW.App.DocumentVisible(false, t);
        ModelDoc2 m;
        try { m = (ModelDoc2)SW.App.OpenDoc6(full, t, (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref e, ref w); }
        finally { SW.App.DocumentVisible(true, t); }
        if (m == null) throw new Exception("no abre " + full + " e=" + e);
        Console.WriteLine("abierto sin ventana " + Path.GetFileName(full) + " e=" + e + " w=" + w);
        return m;
    }
    static Component2 Add(ModelDoc2 m, string path, Xf x)
    {
        var a = (AssemblyDoc)m; int e = 0, w = 0;
        int t = path.ToUpper().EndsWith(".SLDASM") ? (int)swDocumentTypes_e.swDocASSEMBLY : (int)swDocumentTypes_e.swDocPART;
        if (SW.App.GetOpenDocumentByName(path) == null)
        { SW.App.DocumentVisible(false, t); SW.App.OpenDoc6(path, t, (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref e, ref w); SW.App.DocumentVisible(true, t); }
        var tr = new double[16];
        for (int i = 0; i < 9; i++) tr[i] = x.R[i];
        for (int i = 0; i < 3; i++) tr[9 + i] = x.T[i] / 1000;
        tr[12] = 1;
        var r = a.AddComponents3(new[] { path }, tr, new[] { "" }) as object[];
        var c = r == null || r.Length == 0 ? null : (Component2)r[0];
        if (c == null) throw new Exception("AddComponents3 fallo " + path);
        c.Transform2 = x.ToMath();
        m.ClearSelection2(true); c.Select4(false, null, false); a.FixComponent(); m.ClearSelection2(true);
        return c;
    }
    static Component2[] Comps(ModelDoc2 m) { return ((object[])((AssemblyDoc)m).GetComponents(true)).Cast<Component2>().ToArray(); }
    static void Sacar(ModelDoc2 m, Func<string, bool> cual)
    {
        foreach (var c in Comps(m).Where(c => cual(c.Name2)).ToList())
        { string n = c.Name2; m.ClearSelection2(true); c.Select4(false, null, false); m.Extension.DeleteSelection2(0); Console.WriteLine("  saco " + n); }
    }
    // orientaciones de la tornillería (ver los modelos): cabeza arriba, vástago hacia -z
    static Xf Ty(double x, double y, double z) { return Xf.Rows(V(1, 0, 0), V(0, 0, 1), V(0, -1, 0), V(x, y, z)); }    // y local -> z (M3x6, M4x30): z = apoyo
    static Xf TyN(double x, double y, double z) { return Xf.Rows(V(1, 0, 0), V(0, 0, -1), V(0, 1, 0), V(x, y, z)); }  // y local -> -z (M3x8/10, M5x30, arandelas, tuercas)
    static void Desc(ModelDoc2 m, string d) { m.Extension.CustomPropertyManager[""].Add3("Descripcion", (int)swCustomInfoType_e.swCustomInfoText, d, 2); }
    static void Guardar(ModelDoc2 m)
    {
        int e = 0, w = 0; m.ForceRebuild3(false);
        Console.WriteLine((m.Save3((int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref e, ref w) ? "guardado " : "NO GUARDADO ") + Path.GetFileName(m.GetPathName()));
    }
    // v7.23: tornillos del Sabertooth M3 x 8 (los M3 x 10 pasaban 0.4 mm al tablero) y fuera la tornillería del soporte viejo CB-131
    // (4 x M4 x 30 + arandela + tuerca en (±32.4, 108.01) y (±32.4, 172.81) del tablero), que está en CB-100 y CB-100C, no en CB-130
    static void Arreglos()
    {
        var m = AbrirOculto(P(BJ0, "CB-140_Modulo_Electronica.SLDASM"));
        string tor = Path.Combine(R, TOR); int n = 0;
        foreach (var c in Comps(m).Where(c => c.Name2.StartsWith("HW_M3x10")).ToList())
        {
            var t = Xf.FromComp(c).T;
            if (!StH.Any(h => Math.Abs(t[0] - (StX + h[0])) < 0.5 && Math.Abs(t[1] - (StY + h[1])) < 0.5)) continue;
            string nm = c.Name2; m.ClearSelection2(true); c.Select4(false, null, false); m.Extension.DeleteSelection2(0); n++;
            Add(m, Path.Combine(tor, "HW_M3x8.SLDPRT"), TyN(t[0], t[1], StZ + 1.6 + 2.6));
            Console.WriteLine("  " + nm + " -> M3x8");
        }
        Guardar(m); SW.App.CloseDoc(m.GetTitle());
        var viejos = new[] { V(32.4, 108.01), V(-32.4, 108.01), V(32.4, 172.81), V(-32.4, 172.81) };
        foreach (var asm in new[] { Path.Combine(R, "14_Prismatico_Alternativas", "CB-100C_Base_J0_Camaras_Atras.SLDASM"), P(BJ0, "CB-100_Base_J0.SLDASM") })
        {
            var a = AbrirOculto(asm);
            var todos = ((object[])((AssemblyDoc)a).GetComponents(false)).Cast<Component2>().ToList();
            var tab = Xf.FromComp(todos.First(c => c.Name2.Split('/').Last().StartsWith("CB-111")));
            foreach (var c in Comps(a).Where(c => c.Name2.StartsWith("HW_M4x30") || c.Name2.StartsWith("HW_Arandela_M4") || c.Name2.StartsWith("HW_Tuerca_M4")).ToList())
            {
                var t = Xf.FromComp(c).Then(tab.Inv()).T;
                if (!viejos.Any(v => Math.Abs(t[0] - v[0]) < 1 && Math.Abs(t[1] - v[1]) < 1)) continue;
                string nm = c.Name2; a.ClearSelection2(true); c.Select4(false, null, false); a.Extension.DeleteSelection2(0);
                Console.WriteLine("  saco " + nm + " en (" + t[0].ToString("0.0") + ", " + t[1].ToString("0.0") + ") de " + Path.GetFileName(asm));
            }
            Guardar(a); SW.App.CloseDoc(a.GetTitle());
        }
    }
    // imágenes: ensamblajes temporales visibles (no se guardan) sin los modelos pesados del Mega y la RAMPS (la GPU se colgó mostrando CB-140)
    static ModelDoc2 NuevoVisible()
    {
        string tpl = SW.App.GetUserPreferenceStringValue((int)swUserPreferenceStringValue_e.swDefaultTemplateAssembly);
        return (ModelDoc2)SW.App.NewDocument(tpl, 0, 0, 0);
    }
    static void AddV(ModelDoc2 m, string path, Xf x)
    {
        int e = 0, w = 0, t = (int)swDocumentTypes_e.swDocPART;
        SW.App.DocumentVisible(false, t); SW.App.OpenDoc6(path, t, (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref e, ref w); SW.App.DocumentVisible(true, t);
        var c = (Component2)((AssemblyDoc)m).AddComponent5(path, 0, "", false, "", 0, 0, 0);
        if (c == null) throw new Exception("AddComponent5 fallo " + path);
        c.Transform2 = x.ToMath();
    }
    static void Foto(ModelDoc2 m, string nombre)
    {
        m.EditRebuild3(); int er = 0; SW.App.ActivateDoc3(m.GetTitle(), false, 0, ref er);
        m.ShowNamedView2("*Trimetric", -1); m.ViewZoomtofit2(); m.GraphicsRedraw2(); System.Threading.Thread.Sleep(800);
        int e = 0, w = 0; string o = Path.Combine(R, "06_Imagenes", nombre);
        Console.WriteLine((m.Extension.SaveAs3(o, 0, 1, null, null, ref e, ref w) ? "imagen " : "FALLO imagen ") + nombre);
    }
    static void Fotos()
    {
        string tor = Path.Combine(R, TOR);
        var m = NuevoVisible();
        AddV(m, P(BJ0, "CB-132_Soporte_Motor_J1_Tensor.SLDPRT"), new Xf());
        AddV(m, P(BJ0, "CB-133_Tope_Tensor_J1.SLDPRT"), new Xf());
        AddV(m, P(COM, "CB-501_Motor_37D_90-1_Encoder64CPR.SLDPRT"), Xf.Rows(V(1, 0, 0), V(0, 0, 1), V(0, -1, 0), V(0, 0, 55)));
        AddV(m, P(COM, "HW_Polea_T5_10T_eje6.SLDPRT"), Xf.Rows(V(0, 0, 1), V(-1, 0, 0), V(0, -1, 0), V(0, 0, 61.5)));
        foreach (var q in AgujerosM3()) AddV(m, Path.Combine(tor, "HW_M3x6_Allen_DIN912.SLDPRT"), Ty(q[0], q[1], CH - 2));
        foreach (var p in PernosCarro) AddV(m, Path.Combine(tor, "HW_M5x30.SLDPRT"), TyN(p[0], p[1], TW + 4.3));
        Foto(m, "CB-130_Modulo_Motor_J1_trimetric.png");
        SW.App.QuitDoc(m.GetTitle());
        m = NuevoVisible();
        AddV(m, P(BJ0, "CB-143_Caja_Electronica.SLDPRT"), new Xf());
        AddV(m, P(BJ0, "CB-144_Tapa_Caja_Electronica.SLDPRT"), Xf.Tr(0, 0, 60));
        AddV(m, P(ELE, "CB-518_Sabertooth_2x25.SLDPRT"), Xf.Tr(StX, StY, StZ));
        AddV(m, P(ELE, "CB-519_UBEC_6V.SLDPRT"), Xf.Tr(-9.5, 31.5, ZP));
        AddV(m, P(ELE, "CB-517_Modulo_PCA9685.SLDPRT"), Xf.Tr(PcaX, PcaY, PcaZ));
        Foto(m, "CB-140_Modulo_Electronica_trimetric.png");
        SW.App.QuitDoc(m.GetTitle());
        SW.CloseMine();
    }
    static void AsmMotor()
    {
        var m = AbrirOculto(P(BJ0, "CB-130_Modulo_Motor_J1.SLDASM"));
        Sacar(m, n => n.StartsWith("CB-131") || n.StartsWith("HW_M3x8"));
        string tor = Path.Combine(R, TOR);
        Add(m, P(BJ0, "CB-132_Soporte_Motor_J1_Tensor.SLDPRT"), new Xf());
        Add(m, P(BJ0, "CB-133_Tope_Tensor_J1.SLDPRT"), new Xf());
        foreach (var q in AgujerosM3()) Add(m, Path.Combine(tor, "HW_M3x6_Allen_DIN912.SLDPRT"), Ty(q[0], q[1], CH - 2));
        foreach (var p in PernosCarro)
        {
            Add(m, Path.Combine(tor, "HW_M5x30.SLDPRT"), TyN(p[0], p[1], TW + 4.3));
            Add(m, Path.Combine(tor, "HW_Arandela_M5.SLDPRT"), TyN(p[0], p[1], -16));
            Add(m, Path.Combine(tor, "HW_Tuerca_M5_Autoblocante.SLDPRT"), TyN(p[0], p[1], -16.45));
        }
        Desc(m, "Motor de J1 (v7.23): 37D 90:1 con encoder y polea T5 10T en el carro CB-132, que corre en 4 colisas; tope CB-133 con tornillo empujador M5 x 30 + contratuerca (el tornillo y los 2 M5 x 40 del tope no estan modelados).");
        Guardar(m); SW.App.CloseDoc(m.GetTitle());
    }
    static void AsmCaja()
    {
        var m = AbrirOculto(P(BJ0, "CB-140_Modulo_Electronica.SLDASM"));
        Sacar(m, n => n.StartsWith("CB-141") || n.StartsWith("CB-142") || n.StartsWith("CB-510") || n.StartsWith("HW_"));
        string tor = Path.Combine(R, TOR);
        // placas que quedan: se corren a la caja nueva (el modelo del Mega está ≈ 4 % agrandado: se centra en el patrón oficial)
        var dm = Xf.Tr(-7.225, -21.345, -1);
        foreach (var c in Comps(m).Where(c => c.Name2.StartsWith("CB-507") || c.Name2.StartsWith("CB-508") || c.Name2.StartsWith("CB-509")))
            c.Transform2 = Xf.FromComp(c).Then(dm).ToMath();
        foreach (var c in Comps(m).Where(c => c.Name2.StartsWith("CB-517"))) c.Transform2 = Xf.Tr(PcaX, PcaY, PcaZ).ToMath();
        Add(m, P(BJ0, "CB-143_Caja_Electronica.SLDPRT"), new Xf());
        Add(m, P(BJ0, "CB-144_Tapa_Caja_Electronica.SLDPRT"), new Xf());
        Add(m, P(ELE, "CB-518_Sabertooth_2x25.SLDPRT"), Xf.Tr(StX, StY, StZ));
        Add(m, P(ELE, "CB-519_UBEC_6V.SLDPRT"), Xf.Tr(-9.5, 31.5, ZP));
        foreach (var h in MegaH) Add(m, Path.Combine(tor, "HW_M3x8.SLDPRT"), TyN(MegaX + h[0], MegaY + h[1], MegaZ + 1.6 + 2.6));
        foreach (var h in StH) Add(m, Path.Combine(tor, "HW_M3x8.SLDPRT"), TyN(StX + h[0], StY + h[1], StZ + 1.6 + 2.6));
        foreach (var h in PcaH) Add(m, Path.Combine(tor, "HW_M2.5x8.SLDPRT"), Xf.Tr(PcaX + h[0], PcaY + h[1], PcaZ + 1.6));
        foreach (var p in PernosCaja)
        {
            Add(m, Path.Combine(tor, "HW_M4x30.SLDPRT"), Ty(p[0], p[1], ZP));
            Add(m, Path.Combine(tor, "HW_Arandela_M4.SLDPRT"), TyN(p[0], p[1], -16));
            Add(m, Path.Combine(tor, "HW_Tuerca_M4_Autoblocante.SLDPRT"), TyN(p[0], p[1], -16.45));
        }
        foreach (var c in Columnas) Add(m, Path.Combine(tor, "HW_M3x10.SLDPRT"), TyN(c[0], c[1], ZC + 3 + 2.6));
        Desc(m, "Electronica de la base (v7.23): caja CB-143 con tapa CB-144; Mega + RAMPS 1.4 (A4988), Sabertooth 2x25 (CB-518), PCA9685 y UBEC 6 V (CB-519).");
        Guardar(m); SW.App.CloseDoc(m.GetTitle());
    }
}
