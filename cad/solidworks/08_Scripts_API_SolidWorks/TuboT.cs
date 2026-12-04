using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

// TuboT.exe <root solidworks> piezas | ver [imp|alu]   (v7.29, 2026-12-03)
// Tubo de E3 impreso, provisorio, para el diseño con cremallera y tubo de 31.75 (CB-300T / CB-400T), en lugar del CB-401T de aluminio.
// Es el tubo impreso de 30 (CB-401P1/P2, Alternativas.cs tuboImp) con 31.75 por fuera, centrado en (y -0.875, z 0) como el CB-401T:
//   - la cara de arriba queda en y 15: la cremallera, el piñón, los resaltes Ø9 y los pilotos Ø2.5 de la cremallera son los mismos;
//   - los encastres de las puntas son el adentro del aluminio (28.75, centrados en y -0.875, 22 de hondo): reciben el tapón de 28.5 x 20
//     de la brida CB-402T y el del tapón CB-403T, con los agujeros de los pasadores Ø3.2 en x 5 y x -415;
//   - paredes de 4 mm (hueco de 23.75 centrado en y -0.875); en la unión (x -195 … -175) el tramo delantero tiene el encastre de 22 x 22
//     centrado en (0, 0) del tubo de 30, así la espiga (21.6, hueca 16.6) es la misma y las paredes de los costados ahí son de 4.875;
//   - los 2 M3 x 30 avellanados de la unión quedan donde estaban en el de 30 (cabeza en z 15, punta en z -15): rebaje Ø6.6 de 0.875
//     sobre el cono y alojamiento de la tuerca de 3.49 (fondo en z -12.4, como en el de 30). Nada sale del 31.75 (el canal de E2-T es 32.75).
// ver: choques del tubo (impreso o de aluminio) + brida + tapón + 2 cremalleras contra CB-300T (marco de E2), las placas CB-308C,
//      la torre y el 5840, con q3 = 0, 54π y 108π (múltiplos del paso: los dientes quedan en fase), y de las piezas de E3 entre sí.
//      Todo con copias de cuerpos e intersecciones (los documentos se abren sin ventana y no se guardan).
class TuboT
{
    static string R;
    const string J = "04_Prismatico_E3_J3", JT = @"04_Prismatico_E3_J3\Tubo_31.75", H = "03_Hombro_E2_J2", HT = @"03_Hombro_E2_J2\Tubo_31.75";
    static string P(string sub, string f) { return Path.Combine(R, sub, f); }
    static double[] V(params double[] v) { return v; }

    const double XCrem0 = -410; static readonly double LTramo = 58 * Math.PI;
    const double TXr = -425, TXf = 15, TXj = -195, TEsp = 20, TPared = 4;
    const double Lado = 31.75, Yc = 15 - Lado / 2, HL = Lado / 2, HH = Lado / 2 - TPared, HE = (Lado - 2 * 1.5) / 2, HI30 = 11;
    public const string N1 = "CB-401TP1_Tubo_E3_Impreso_31.75_Trasero", N2 = "CB-401TP2_Tubo_E3_Impreso_31.75_Delantero";

    static void Main(string[] a)
    {
        R = a[0]; SW.Connect();
        string k = a.Length > 1 ? a[1] : "";
        if (k == "piezas") Piezas();
        else if (k == "ver") Ver(a.Length > 2 ? a[2] : "imp");
        else Console.WriteLine("modos: piezas | ver [imp|alu]");
    }

    // ================= piezas =================
    static double[] AgujerosCremallera()   // como Alternativas.cs: 3 agujeros por tramo (x0 + 20, x0 + L/2, x1 - 20), tramos en XCrem0 y XCrem0 + L
    {
        var l = new List<double>();
        foreach (double x0 in new[] { XCrem0, XCrem0 + LTramo }) { l.Add(x0 + 20); l.Add(x0 + LTramo / 2); l.Add(x0 + LTramo - 20); }
        return l.ToArray();
    }
    static void Resaltes(double xa, double xb)
    {
        var xs = AgujerosCremallera().Where(x => x > xa && x < xb).ToArray();
        if (xs.Length == 0) return;
        double yIn = 15 - TPared;
        PB.Sketch('T'); foreach (var x in xs) PB.Circle(x, 2, 9); PB.Extrude(yIn, -8, false, "Resaltes_D9_tornillos_cremallera");
        PB.Sketch('T'); foreach (var x in xs) PB.Circle(x, 2, 2.5); PB.Extrude(15.5, -15, true, "Pilotos_D2.5_M3_autorroscante");
    }
    static void Guardar(string path)
    {
        var m = PB.M; int e = 0, w = 0;
        m.ForceRebuild3(false);
        try { m.ShowNamedView2("*Isometric", -1); m.ViewZoomtofit2(); } catch (Exception ex) { Console.WriteLine("  (vista: " + ex.Message + ")"); }
        bool ok = m.Extension.SaveAs3(path, 0, (int)swSaveAsOptions_e.swSaveAsOptions_Silent, null, null, ref e, ref w);
        Console.WriteLine((ok ? "guardado " : "NO GUARDADO ") + path + (e != 0 ? " e=" + e : ""));
        SW.App.CloseDoc(m.GetTitle());
    }
    static void Piezas()
    {
        foreach (var n in new[] { N1, N2 })
            if (SW.App.GetOpenDocumentByName(P(JT, n + ".SLDPRT")) != null) throw new Exception("esta abierto en SolidWorks: " + n);
        const string Mat = "PETG, 100 % de relleno (paredes macizas), capa de 0.32; acostado con la cara de la cremallera (y +15) en la cama, sin soportes";
        // ---- tramo trasero: x -425 … -195 + espiga hasta -175 (250 mm, entra en diagonal en la cama)
        PB.NewPart();
        PB.Sketch('R'); PB.Rect(-HL, Yc - HL, HL, Yc + HL); PB.Extrude(TXr, TXj - TXr, false, "Tubo_31.75_pared4");
        PB.Sketch('R'); PB.Rect(-HE, Yc - HE, HE, Yc + HE); PB.Extrude(TXr, 22, true, "Encastre_tapon_CB-403T_28.75x22");
        PB.Sketch('R'); PB.Rect(-HH, Yc - HH, HH, Yc + HH); PB.Extrude(TXr + 22, (TXj - 5) - (TXr + 22), true, "Hueco_23.75");
        PB.Sketch('R'); PB.Rect(-HI30 + 0.2, -HI30 + 0.2, HI30 - 0.2, HI30 - 0.2); PB.Extrude(TXj, TEsp, false, "Espiga_21.6x20");
        PB.Sketch('R'); PB.Rect(-HI30 + 2.7, -HI30 + 2.7, HI30 - 2.7, HI30 - 2.7); PB.Extrude(TXj, TEsp, true, "Espiga_hueca_16.6");
        Resaltes(TXr, TXj);
        PB.Sketch('T'); PB.Circle(TXr + 10, 0, 3.2); PB.Extrude(-18, 34, true, "Agujero_pasador_tapon");
        PB.Sketch('F'); foreach (var dx in new[] { 6.0, 14.0 }) PB.Circle(TXj + dx, 0, 3.2); PB.Extrude(-17, 34, true, "Agujeros_tornillos_union_M3");
        PB.PartColor(0.95, 0.55, 0.1);
        PB.Prop("Descripcion", "Tubo de E3 impreso para el tubo de 31.75 (diseno con cremallera), tramo trasero: provisorio en lugar del tubo de aluminio CB-401T");
        PB.Prop("Material", Mat);
        PB.Prop("Notas", "v7.29, coordenadas de E2, J3 retraido: x -425 .. -195 + espiga de 20 hasta -175. 31.75 x 31.75 centrado en (y -0.875, z 0) como CB-401T, paredes de 4, encastre del tapon CB-403T de 28.75 x 22. La espiga (21.6, hueca 16.6) es la del tubo de 30. Union con el tramo delantero: 2 tornillos M3 x 30 avellanados + tuerca (z), sin pegamento.");
        PB.Report("Tubo impreso 31.75 trasero"); Guardar(P(JT, N1 + ".SLDPRT"));
        // ---- tramo delantero: x -195 … 15 (210 mm)
        PB.NewPart();
        PB.Sketch('R'); PB.Rect(-HL, Yc - HL, HL, Yc + HL); PB.Extrude(TXj, TXf - TXj, false, "Tubo_31.75_pared4");
        PB.Sketch('R'); PB.Rect(-HI30, -HI30, HI30, HI30); PB.Extrude(TXj, TEsp, true, "Encastre_espiga_22x22");
        PB.Sketch('R'); PB.Rect(-HH, Yc - HH, HH, Yc + HH); PB.Extrude(TXj + TEsp, (TXf - 22) - (TXj + TEsp), true, "Hueco_23.75");
        PB.Sketch('R'); PB.Rect(-HE, Yc - HE, HE, Yc + HE); PB.Extrude(TXf - 22, 22, true, "Encastre_brida_CB-402T_28.75x22");
        Resaltes(TXj + TEsp, TXf);
        PB.Sketch('T'); PB.Circle(TXf - 10, 0, 3.2); PB.Extrude(-18, 34, true, "Agujero_pasador_brida");
        PB.Sketch('F'); foreach (var dx in new[] { 6.0, 14.0 }) PB.Circle(TXj + dx, 0, 3.2); PB.Extrude(-17, 34, true, "Agujeros_tornillos_union_M3");
        // M3 x 30 avellanado de lado a lado, en el mismo lugar que en el tubo de 30: cabeza en z 15 (rebaje Ø6.6 de 0.875 + cono de 90°),
        // tuerca hundida en -z con el fondo en z -12.4 (hexágono 5.7 x 3.49): nada sobresale del 31.75
        PB.Sketch('F'); foreach (var dx in new[] { 6.0, 14.0 }) PB.Circle(TXj + dx, 0, 6.6); PB.Extrude(HL + 0.01, -(HL + 0.01 - 15), true, "Rebajes_cabezas_M3_0.875");
        PB.Sketch('F'); foreach (var dx in new[] { 6.0, 14.0 }) PB.Circle(TXj + dx, 0, 6.6); PB.ExtrudeDraft(15, -1.8, true, "Avellanados_M3", 45, false);
        PB.Sketch('F'); foreach (var dx in new[] { 6.0, 14.0 }) PB.Hex(TXj + dx, 0, 5.7); PB.Extrude(-HL - 0.01, (HL + 0.01) - 12.4, true, "Alojamientos_tuercas_M3");
        PB.PartColor(0.95, 0.55, 0.1);
        PB.Prop("Descripcion", "Tubo de E3 impreso para el tubo de 31.75 (diseno con cremallera), tramo delantero: provisorio en lugar del tubo de aluminio CB-401T");
        PB.Prop("Material", Mat);
        PB.Prop("Notas", "v7.29, coordenadas de E2, J3 retraido: x -195 .. 15. 31.75 x 31.75 centrado en (y -0.875, z 0) como CB-401T, paredes de 4. Recibe la espiga del tramo trasero en un encastre de 22 x 22 centrado en (0, 0) (2 x M3 x 30 avellanados de +z a -z, cabeza 0.875 hundida y tuerca hundida, nada sobresale) y el tapon de la brida CB-402T en un encastre de 28.75 x 22.");
        PB.Report("Tubo impreso 31.75 delantero"); Guardar(P(JT, N2 + ".SLDPRT"));
    }

    // ================= verificación =================
    class Cuerpo { public string Nombre; public Body2 B; public double[] Box; }
    static List<string> abiertas = new List<string>();
    static ModelDoc2 Parte(string path)
    {
        var d = (ModelDoc2)SW.App.GetOpenDocumentByName(path);
        if (d != null) return d;
        int e = 0, w = 0; SW.App.DocumentVisible(false, (int)swDocumentTypes_e.swDocPART);
        try { d = (ModelDoc2)SW.App.OpenDoc6(path, (int)swDocumentTypes_e.swDocPART, (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref e, ref w); }
        finally { SW.App.DocumentVisible(true, (int)swDocumentTypes_e.swDocPART); }
        if (d == null) throw new Exception("no abre " + path + " e=" + e);
        abiertas.Add(d.GetTitle());
        return d;
    }
    static List<Cuerpo> Copiar(object[] bs, Xf x, string nombre)
    {
        var l = new List<Cuerpo>();
        if (bs != null) foreach (Body2 b in bs) { var k = (Body2)b.Copy(); k.ApplyTransform(x.ToMath()); l.Add(new Cuerpo { Nombre = nombre, B = k, Box = (double[])k.GetBodyBox() }); }
        return l;
    }
    static List<Cuerpo> DePieza(string path, Xf x, string nombre = null)
    {
        var bs = ((PartDoc)Parte(path)).GetBodies2((int)swBodyType_e.swSolidBody, true) as object[];
        return Copiar(bs, x, nombre ?? Path.GetFileNameWithoutExtension(path));
    }
    static List<Cuerpo> DeComp(Component2 c, Xf aE2)
    {
        object bi; var bs = c.GetBodies3((int)swBodyType_e.swSolidBody, out bi) as object[];
        if (bs == null) bs = ((PartDoc)Parte(c.GetPathName())).GetBodies2((int)swBodyType_e.swSolidBody, true) as object[];
        return Copiar(bs, Xf.FromComp(c).Then(aE2), c.Name2.Split('/').Last());
    }
    static void Hojas(Component2 c, List<Component2> l)
    {
        if (c.IsSuppressed()) return;
        var ch = c.GetChildren() as object[];
        if (ch == null || ch.Length == 0) { if (c.GetPathName().ToUpper().EndsWith(".SLDPRT")) l.Add(c); return; }
        foreach (Component2 k in ch) Hojas(k, l);
    }
    static bool Toca(double[] p, double[] q) { return p[0] <= q[3] && q[0] <= p[3] && p[1] <= q[4] && q[1] <= p[4] && p[2] <= q[5] && q[2] <= p[5]; }
    static double Inter(Body2 a, Body2 b)
    {
        int err; double v = 0;
        try
        {
            var r = ((Body2)a.Copy()).Operations2((int)swBodyOperationType_e.SWBODYINTERSECT, (Body2)b.Copy(), out err) as object[];
            if (r != null) foreach (Body2 rb in r) { var mp = rb.GetMassProperties(1.0) as double[]; if (mp != null) v += mp[3] * 1e9; }
        }
        catch (Exception ex) { Console.WriteLine("      (interseccion fallo: " + ex.Message + ")"); return -1; }
        return v;
    }
    // como Alternativas.cs (VerT): torre y 5840 en el marco de E2 como en CB-000C; placas de unión de E2 a los costados de los cortes x -303 y -150
    static readonly Xf XTorre = Xf.Rows(V(0.05509, 0.998481, 0), V(0, 0, -1), V(-0.998481, 0.05509, 0), V(-177.067773, -185.10466, 138));
    static readonly Xf X5840 = Xf.Rows(V(0.998481, -0.05509, 0), V(0.05509, 0.998481, 0), V(0, 0, 1), V(-80, 0, -54.999961));
    static Xf PlacaXf(double c, double lado) { return lado > 0 ? Xf.Tr(c, 0, 27.5) : Xf.Rows(V(-1, 0, 0), V(0, 1, 0), V(0, 0, -1), V(c, 0, -27.5)); }

    static void Ver(string v)
    {
        string f300 = P(HT, "CB-300T_Hombro_E2_Tubo31.75.SLDASM");
        var doc = (ModelDoc2)SW.App.GetOpenDocumentByName(f300); bool abri = false;
        if (doc == null)
        {
            int e = 0, w = 0; SW.App.DocumentVisible(false, (int)swDocumentTypes_e.swDocASSEMBLY);
            try { doc = (ModelDoc2)SW.App.OpenDoc6(f300, (int)swDocumentTypes_e.swDocASSEMBLY, (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref e, ref w); }
            finally { SW.App.DocumentVisible(true, (int)swDocumentTypes_e.swDocASSEMBLY); }
            if (doc == null) throw new Exception("no abre CB-300T e=" + e);
            abri = true;
        }
        Console.WriteLine("CB-300T " + (abri ? "abierto sin ventana" : "ya abierto (solo se lee)"));
        var hojas = new List<Component2>();
        foreach (Component2 c in (object[])((AssemblyDoc)doc).GetComponents(true)) Hojas(c, hojas);
        var e2 = hojas.First(c => Path.GetFileName(c.GetPathName()).StartsWith("CB-301T", StringComparison.OrdinalIgnoreCase));
        var aE2 = Xf.FromComp(e2).Inv();
        Console.WriteLine("  E2 = " + Path.GetFileName(e2.GetPathName()));
        var fijo = new List<Cuerpo>();
        foreach (var c in hojas) fijo.AddRange(DeComp(c, aE2));
        foreach (var c in new[] { -303.0, -150.0 }) foreach (var lado in new[] { 1.0, -1.0 }) fijo.AddRange(DePieza(P(H, "CB-308C_Placa_Union_E2.SLDPRT"), PlacaXf(c, lado)));
        fijo.AddRange(DePieza(P("02_Cintura_J1", "CB-210_Torre_Cintura_2M1D_mod.SLDPRT"), XTorre));
        fijo.AddRange(DePieza(P("05_Comerciales", "CB-502_Motor_Sinfin_5840-36ZY.SLDPRT"), X5840));
        var movil = new List<Cuerpo>();
        if (v == "alu") movil.AddRange(DePieza(P(JT, "CB-401T_Tubo_E3_Aluminio_31.75x1.5.SLDPRT"), new Xf()));
        else { movil.AddRange(DePieza(P(JT, N1 + ".SLDPRT"), new Xf())); movil.AddRange(DePieza(P(JT, N2 + ".SLDPRT"), new Xf())); }
        movil.AddRange(DePieza(P(JT, "CB-402T_Brida_E3_Tubo31.75.SLDPRT"), new Xf()));
        movil.AddRange(DePieza(P(JT, "CB-403T_Tapon_Trasero_Tubo31.75.SLDPRT"), new Xf()));
        movil.AddRange(DePieza(P(J, "CB-431C_Cremallera_m1_58d.SLDPRT"), new Xf(), "CB-431C_tramo1"));
        movil.AddRange(DePieza(P(J, "CB-431C_Cremallera_m1_58d.SLDPRT"), Xf.Tr(LTramo, 0, 0), "CB-431C_tramo2"));
        Console.WriteLine("cuerpos: fijos " + fijo.Count + ", E3 " + movil.Count + " (" + string.Join(", ", movil.Select(m => m.Nombre)) + ")");
        // 1) piezas de E3 entre sí (no cambia con q3)
        int n = 0;
        for (int i = 0; i < movil.Count; i++)
            for (int j = i + 1; j < movil.Count; j++)
            {
                if (!Toca(movil[i].Box, movil[j].Box)) continue;
                double vol = Inter(movil[i].B, movil[j].B);
                if (vol > 0.01 || vol < 0) { n++; Console.WriteLine(string.Format("  E3: {0} <-> {1}  {2:0.00} mm3", movil[i].Nombre, movil[j].Nombre, vol)); }
            }
        Console.WriteLine("  E3 entre si: " + n + " choques");
        // 2) E3 contra E2 y lo fijo
        foreach (double q in new[] { 0.0, 54 * Math.PI, 108 * Math.PI })
        {
            n = 0; var tq = Xf.Tr(q, 0, 0);
            foreach (var m in movil)
            {
                var k = (Body2)m.B.Copy(); k.ApplyTransform(tq.ToMath()); var bx = (double[])k.GetBodyBox();
                foreach (var f in fijo)
                {
                    if (!Toca(bx, f.Box)) continue;
                    double vol = Inter(k, f.B);
                    if (vol > 0.01 || vol < 0) { n++; Console.WriteLine(string.Format("  q3 {0,5:0.0}: {1} <-> {2}  {3:0.00} mm3", q, m.Nombre, f.Nombre, vol)); }
                }
            }
            Console.WriteLine("  q3 = " + q.ToString("0.0") + ": " + n + " choques");
        }
        foreach (var t in abiertas) SW.App.CloseDoc(t);
        if (abri) SW.App.CloseDoc(doc.GetTitle());
    }
}
