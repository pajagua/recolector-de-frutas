using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

// Bastidor.exe <root solidworks> [pieza|ver]   (v7.26, 2026-12-02)
// Bastidor abierto de la electrónica CB-145: alternativa a la caja CB-143 para imprimir en pocas horas. Tiene solo los
// separadores (mismos lugares, alturas y pilotos que la caja: las placas quedan donde estaban), la base del UBEC y un marco
// de barras de 8 x 3 con los mismos 4 agujeros M4 al tablero. Marco de CB-140 (mundo - (14, -145)).
//  · pieza: crea 01_Base_J0\CB-145_Bastidor_Electronica.SLDPRT
//  · ver:   choques del bastidor y de la caja contra cada componente de CB-140 (por intersección de cuerpos, sin guardar)
class Bastidor
{
    static string R;
    const string BJ0 = "01_Base_J0";
    static string P(string sub, string f) { return Path.Combine(R, sub, f); }
    static double[] V(params double[] v) { return v; }

    // mismas constantes que la caja CB-143 (Base723.cs)
    const double MegaX = -100, MegaY = -46, MegaZ = 9;
    static readonly double[][] MegaH = { V(13.97, 2.54), V(15.24, 50.8), V(66.04, 7.62), V(66.04, 35.56), V(90.17, 50.8), V(96.52, 2.54) };
    const double StX = 47.5, StY = 0, StZ = 8;
    static readonly double[][] StH = { V(-22.225, -28.575), V(-22.225, 28.575), V(22.225, -28.575), V(22.225, 28.575) };
    const double PcaX = -98, PcaY = 18, PcaZ = 8;
    static readonly double[][] PcaH = { V(3, 3), V(59.7, 3), V(3, 22.3), V(59.7, 22.3) };
    static readonly double[][] PernosCaja = { V(-102.5, -44.5), V(-102.5, 42.5), V(80.5, -44.5), V(80.5, 42.5) };
    // marco: el contorno de la caja (196 x 100), barras de 8 de ancho y 3 de alto (el piso de la caja)
    const double X0 = -109, X1 = 87, Y0 = -51, Y1 = 49, W = 8, H = 3;
    static readonly double[][] Tirafondos = { V(47.5, -47), V(47.5, 45) };   // opcionales, en el medio de los lados largos

    static void Main(string[] a)
    {
        R = a[0]; SW.Connect();
        foreach (var k in a.Skip(1)) { if (k == "pieza") Pieza(); if (k == "ver") Ver(); }
    }

    static void Barra(double x0, double y0, double x1, double y1, string n) { PB.Sketch('F'); PB.Rect(x0, y0, x1, y1); PB.Extrude(0, H, false, n); }

    static void Pieza()
    {
        PB.NewPart();
        PB.Sketch('F'); PB.Rect(X0, Y0, X1, Y1); PB.Rect(X0 + W, Y0 + W, X1 - W, Y1 - W); PB.Extrude(0, H, false, "Marco_196x100_barras_8x3");
        PB.Sketch('F'); PB.Rect(X0, Y0, X0 + 14, Y0 + 14); PB.Rect(X0, Y1 - 14, X0 + 14, Y1); PB.Rect(X1 - 14, Y0, X1, Y0 + 14); PB.Rect(X1 - 14, Y1 - 14, X1, Y1);
        PB.Extrude(0, H, false, "Esquinas_pernos_14x14");
        Barra(-105, 0.8, -2, 8.8, "Barra_Mega_y4.8");                 // M2 y M5 del Mega
        Barra(-14, 8, 25, 16.8, "Barra_UBEC_Sabertooth");             // pasa por arriba del paso de cables del tablero (x 2..14, y -22..6)
        Barra(-37.96, -47, -29.96, 45, "Barra_Mega_x-34");            // M3 y M4 del Mega; toca P2 y P4 del PCA9685
        Barra(21.275, -47, 29.275, 45, "Barra_Sabertooth_x25.3");
        Barra(65.725, -47, 73.725, 45, "Barra_Sabertooth_x69.7");
        Barra(25, -4, 70, 4, "Barra_Sabertooth_centro");
        Barra(-101, 2, -91, 45, "Barra_PCA9685_x-95");
        Barra(-33, 13, 14, 45, "Base_UBEC");
        // separadores: mismos diámetros, alturas y pilotos que la caja, pero desde la cama (z 0)
        PB.Sketch('F'); foreach (var h in MegaH) PB.Circle(MegaX + h[0], MegaY + h[1], 6.5); PB.Extrude(0, MegaZ, false, "Separadores_Mega_z9");
        PB.Sketch('F'); foreach (var h in StH) PB.Circle(StX + h[0], StY + h[1], 7); PB.Extrude(0, StZ, false, "Separadores_Sabertooth_z8");
        PB.Sketch('F'); foreach (var h in PcaH) PB.Circle(PcaX + h[0], PcaY + h[1], 5); PB.Extrude(0, PcaZ, false, "Separadores_PCA9685_z8");
        PB.Sketch('F'); foreach (var h in MegaH) PB.Circle(MegaX + h[0], MegaY + h[1], 2.6); foreach (var h in StH) PB.Circle(StX + h[0], StY + h[1], 2.6);
        PB.Extrude(1, MegaZ, true, "Pilotos_M3");
        PB.Sketch('F'); foreach (var h in PcaH) PB.Circle(PcaX + h[0], PcaY + h[1], 2.1); PB.Extrude(1, PcaZ, true, "Pilotos_M2.5");
        // UBEC (x -32..13, y 19..44): 4 topes con 1 mm de juego y un precinto que pasa por afuera del UBEC y por un canal debajo de la base
        PB.Sketch('F'); PB.Rect(-32, 16, -22, 18); PB.Rect(3, 16, 13, 18); PB.Rect(-32, 45, -22, 47); PB.Rect(3, 45, 13, 47); PB.Extrude(H, 4, false, "Topes_UBEC");
        PB.Sketch('F'); PB.Rect(-12, 15.5, -8, 18); PB.Rect(-12, 45, -8, 47.5); PB.Extrude(-1, H + 2, true, "Ranuras_precinto_UBEC");
        PB.Sketch('F'); PB.Rect(-12, 15.5, -8, 47.5); PB.Extrude(-1, 2.5, true, "Canal_precinto_UBEC");
        // al tablero: los mismos 4 x M4 que la caja y 2 tirafondos opcionales
        PB.Sketch('F'); foreach (var p in PernosCaja) PB.Circle(p[0], p[1], 4.5); PB.Extrude(-1, H + 2, true, "Agujeros_4xM4_tablero");
        PB.Sketch('F'); foreach (var p in Tirafondos) PB.Circle(p[0], p[1], 3.8); PB.Extrude(-1, H + 2, true, "Agujeros_2_tirafondos");
        PB.PartColor(0.15, 0.15, 0.16);
        PB.Prop("Descripcion", "Bastidor abierto de la electronica (alternativa a la caja CB-143): separadores del Mega, el Sabertooth 2x25 y el PCA9685, base del UBEC 6 V y 4 x M4 al tablero; sin tapa");
        PB.Prop("Material", "PLA o PETG, 3 perimetros, 25 % de relleno; plano sobre la cama, sin soportes");
        PB.Prop("Notas", "v7.26, marco de CB-140 (mundo - (14, -145)). Mismos separadores, alturas y pilotos que CB-143 (las placas y los tornillos quedan en el mismo lugar) y los mismos 4 agujeros M4 al tablero. Marco de 196 x 100 con barras de 8 x 3; el paso de cables del tablero queda libre. UBEC entre 4 topes, con un precinto por afuera y un canal debajo. 2 agujeros de 3.8 para tirafondos de 3.5 opcionales (taladrar el tablero al montar).");
        PB.Report("Bastidor"); PB.Save(P(BJ0, "CB-145_Bastidor_Electronica.SLDPRT")); SW.App.CloseDoc(PB.M.GetTitle());
    }

    // ---------------- verificación ----------------
    static ModelDoc2 Doc(string full, out bool abri)
    {
        var d = (ModelDoc2)SW.App.GetOpenDocumentByName(full); abri = false;
        if (d != null) return d;
        int e = 0, w = 0, t = full.ToUpper().EndsWith(".SLDASM") ? (int)swDocumentTypes_e.swDocASSEMBLY : (int)swDocumentTypes_e.swDocPART;
        SW.App.DocumentVisible(false, t);
        try { d = (ModelDoc2)SW.App.OpenDoc6(full, t, (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref e, ref w); }
        finally { SW.App.DocumentVisible(true, t); }
        if (d == null) throw new Exception("no abre " + full + " e=" + e);
        abri = true; return d;
    }
    static Body2 Cuerpo(ModelDoc2 m)
    {
        var bs = (object[])((PartDoc)m).GetBodies2((int)swBodyType_e.swSolidBody, true);
        if (bs == null || bs.Length != 1) throw new Exception(m.GetTitle() + ": cuerpos = " + (bs == null ? 0 : bs.Length));
        return (Body2)bs[0];
    }
    static double Vol(Body2 b) { var mp = b.GetMassProperties(1.0) as double[]; return mp == null ? 0 : mp[3] * 1e9; }
    static double Inter(Body2 a, Body2 b)
    {
        int err; double v = 0;
        var r = ((Body2)a.Copy()).Operations2((int)swBodyOperationType_e.SWBODYINTERSECT, (Body2)b.Copy(), out err) as object[];
        if (r != null) foreach (Body2 rb in r) v += Vol(rb);
        return v;
    }
    static void Ver()
    {
        bool a1, a2, a3;
        var bas = Doc(P(BJ0, "CB-145_Bastidor_Electronica.SLDPRT"), out a1);
        var caja = Doc(P(BJ0, "CB-143_Caja_Electronica.SLDPRT"), out a2);
        var asm = Doc(P(BJ0, "CB-140_Modulo_Electronica.SLDASM"), out a3);
        var B = Cuerpo(bas); var C = Cuerpo(caja);
        Console.WriteLine("volumen: bastidor " + Vol(B).ToString("0") + " mm3, caja " + Vol(C).ToString("0") + " mm3");
        Console.WriteLine("caja del bastidor " + SW.Box((double[])B.GetBodyBox()));
        Console.WriteLine("choques (mm3)                          bastidor     caja");
        int n = 0;
        foreach (Component2 c in (object[])((AssemblyDoc)asm).GetComponents(false))
        {
            if (c.IsSuppressed()) continue;
            string nm = c.Name2;
            if (nm.Contains("CB-143") || nm.Contains("CB-144")) continue;
            object bi; var bs = c.GetBodies3((int)swBodyType_e.swSolidBody, out bi) as object[];
            if (bs == null) continue;
            n++;
            double vb = 0, vc = 0;
            foreach (Body2 b in bs) { var k = (Body2)b.Copy(); k.ApplyTransform((MathTransform)c.Transform2); vb += Inter(B, k); vc += Inter(C, k); }
            if (vb > 0.0005 || vc > 0.0005) Console.WriteLine("  " + nm.PadRight(36) + vb.ToString("0.000").PadLeft(10) + vc.ToString("0.000").PadLeft(10));
        }
        Console.WriteLine(n + " componentes revisados");
        if (a3) SW.App.CloseDoc(asm.GetTitle());
        if (a2) SW.App.CloseDoc(caja.GetTitle());
        if (a1) SW.App.CloseDoc(bas.GetTitle());
    }
}
