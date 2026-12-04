using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

// SoporteCam.exe <root solidworks> [pieza|asm|ver [dz]]   (v7.27, 2026-12-02)
// Soporte provisorio de las cámaras (CB-166), sin mástil: va al centro del frente del tablero (frente a J1, hacia el árbol) y
// repite el pivote de cabeceo del cabezal CB-153 (2 orejas de 6, M5 x 30 + tuerca autoblocante), así se usan el adaptador CB-154,
// el soporte StereoVision_03 (CB-156 + 2 x CB-157) y las 2 C270 tal como en el mástil. Marco del árbol (el de CB-111/CB-150):
// origen en el eje J1 sobre el tablero, x hacia el árbol, z arriba.
//  · pieza: crea 01_Base_J0\CB-166_Soporte_Camaras_Provisorio.SLDPRT
//  · asm:   crea 01_Base_J0\CB-150P_Modulo_Camaras_Provisorio.SLDASM (soporte + adaptador + StereoVision_03 + 2 C270) e informa las lentes
//  · ver:   choques del módulo contra la base y contra el brazo de CB-000C en un barrido de J1, J2 y q3. Solo lee CB-000C (si está
//           abierto con ventana no lo mueve: transforma copias de los cuerpos). dz opcional: sube el módulo dz mm (para ver el margen).
class SoporteCam
{
    static string R;
    const string BJ0 = "01_Base_J0";
    static string ELE = Path.Combine("05_Comerciales", "Electronica");
    static string P(string sub, string f) { return Path.Combine(R, sub, f); }
    static double[] V(params double[] v) { return v; }
    static double Rad(double d) { return d * Math.PI / 180; }

    // ubicación
    const double X0 = 134;        // centro de las orejas (la base va de x 112 a 150, el borde del tablero)
    const double HP = 20;         // altura del pivote M5 sobre el tablero: lo más bajo posible, las orejas salen de la base (v7.27b)
    static double PITCH = -15;    // cabeceo de las cámaras en el CAD (negativo = hacia arriba); se ajusta en el pivote (CAM_PITCH para verificar otros)
    // adaptador CB-154 y soporte StereoVision_03 (Vision2.cs)
    const double TX = 40.3, TZ = 8, LENS_Y = -6.5, LENS_Z = 50;
    static readonly double[] ZONAS = { 22, 93 };
    // pieza (marco del soporte: a = x del árbol, b = y, origen en la columna sobre el tablero)
    const double A0 = -22, A1 = 16, BB = 40, T = 5, C = 12;
    static readonly double[][] Tirafondos = { V(-16, -33), V(-16, 33), V(10, -33), V(10, 33) };

    static void Main(string[] a)
    {
        R = a[0]; SW.Connect();
        var cp = System.Environment.GetEnvironmentVariable("CAM_PITCH");
        if (cp != null) PITCH = double.Parse(cp, System.Globalization.CultureInfo.InvariantCulture);
        if (a[1] == "pieza") Pieza();
        if (a[1] == "asm") Asm();
        if (a[1] == "recortar154") Recortar154();
        if (a[1] == "ver")
        {
            // ver [dz [J1 inicio:fin:paso  J2 a,b,...  q3 a,b,...]]
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            if (a.Length > 3)
            {
                var j = a[3].Split(':').Select(s => double.Parse(s, ci)).ToArray();
                J1s = new List<double>(); for (double v = j[0]; v <= j[1] + 1e-9; v += j[2]) J1s.Add(v);
                J2s = a[4].Split(',').Select(s => double.Parse(s, ci)).ToArray();
                Q3s = a[5].Split(',').Select(s => double.Parse(s, ci)).ToArray();
            }
            Ver(a.Length > 2 ? double.Parse(a[2], ci) : 0);
        }
    }
    static List<double> J1s = Enumerable.Range(0, 36).Select(i => -180.0 + 10 * i).ToList();
    static double[] J2s = { -45, -30, -15, 0, 15, 30, 45 };
    static double[] Q3s = { 0, 85, 170, 255, 340 };

    // ---------------- pieza ----------------
    static void Pieza()
    {
        PB.NewPart();
        // las orejas salen de la base; el pivote queda 15 por encima de su pie (como en CB-153) para que la lengüeta del adaptador
        // no toque la base al inclinarlo hasta 45°
        double hb = HP - 15;
        if (Math.Abs(hb - T) > 0.01) throw new Exception("con HP = " + HP + " las orejas no arrancan en la base");
        PB.Sketch('F'); PB.RRect(A0, -BB, A1, BB, 4); PB.Extrude(0, T, false, "Base_38x80x5");
        PB.Sketch('F'); PB.Rect(-12, 5.5, 12, 11.5); PB.Rect(-12, -11.5, 12, -5.5); PB.Extrude(hb, 23, false, "Orejas_pivote");
        PB.Sketch('T'); PB.Circle(0, HP, 5.3); PB.Extrude(-12, 24, true, "Pivote_M5");
        // chaflán adelante arriba de las orejas: deja inclinar las cámaras hacia arriba más de 40°
        PB.Sketch('T'); PB.Poly(12.5, HP + 8.5, 12.5, HP + 3, 7, HP + 8.5); PB.Extrude(-12, 24, true, "Chaflan_orejas");
        PB.Sketch('F'); foreach (var p in Tirafondos) PB.Circle(p[0], p[1], 4); PB.Extrude(-1, T + 2, true, "Agujeros_4_tirafondos");
        PB.PartColor(0.95, 0.55, 0.1);
        PB.Prop("Descripcion", "Soporte provisorio de las camaras, sin mastil y lo mas bajo posible: base en el centro del frente del tablero con las orejas del pivote de cabeceo (M5) del adaptador CB-154");
        PB.Prop("Material", "PLA o PETG, 4 perimetros, 25 %; sobre la base, sin soportes");
        PB.Prop("Notas", "v7.27, marco del soporte = marco del arbol corrido a x " + X0 + " (orejas centradas en y 0; base de x 112 a 150). Pivote M5 a " + HP + " mm del tablero; orejas de 6 con 11 de luz como en el cabezal CB-153: M5 x 30 + tuerca autoblocante, apretar en el angulo de las camaras (de horizontal a unos 45 grados hacia arriba). 4 tirafondos de 3.5 x 16 al tablero.");
        PB.Report("Soporte"); PB.Save(P(BJ0, "CB-166_Soporte_Camaras_Provisorio.SLDPRT")); SW.App.CloseDoc(PB.M.GetTitle());
    }

    // ---------------- adaptador CB-154 recortado (v7.27, pedido del usuario) ----------------
    // Sin los 2 topes de las puntas y con la placa solo del ancho de la placa del medio de CB-156 (y ±13.5), alrededor de los
    // 4 agujeros M3 con sus tuercas. La lengüeta y el pivote no cambian. Sin los topes se imprime boca abajo y sin soportes.
    static void Recortar154()
    {
        string f = P(BJ0, "CB-154_Adaptador_Soporte_Estereo.SLDPRT");
        var m = (ModelDoc2)SW.App.GetOpenDocumentByName(f); bool abri = false;
        if (m == null)
        {
            int e = 0, w = 0;
            m = (ModelDoc2)SW.App.OpenDoc6(f, (int)swDocumentTypes_e.swDocPART, (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref e, ref w);
            abri = true;
        }
        if (m.GetSaveFlag()) throw new Exception("CB-154 tiene cambios sin guardar: no lo toco");
        if (((PartDoc)m).FeatureByName("CB_v727_Recorte_placa") != null) { Console.WriteLine("ya estaba recortado"); return; }
        bool visible = m.Visible; m.Visible = true; int er = 0; SW.App.ActivateDoc3(m.GetTitle(), false, 0, ref er);
        PB.Use(m); PB.Report("CB-154 antes");
        var t = (Feature)((PartDoc)m).FeatureByName("Topes_extremos_soporte");
        if (t != null) { m.ClearSelection2(true); t.Select2(false, 0); m.Extension.DeleteSelection2((int)swDeleteSelectionOptions_e.swDelete_Absorbed); Console.WriteLine("  borrados los topes"); }
        PB.Sketch('F'); PB.Rect(TX - 27, 13.5, TX + 13, 62); PB.Rect(TX - 27, -62, TX + 13, -13.5); PB.Extrude(-12, 25, true, "CB_v727_Recorte_placa");
        PB.Prop("Notas", "La base del soporte (CB-156) se fija con 4 x M3x12 + tuerca (agujeros ya hechos en la base) sobre la placa, que desde la v7.27 es solo del ancho de la placa del medio de CB-156 (sin los topes de las puntas). Pivote M5x30 + tuerca autoblocante.");
        PB.Prop("Material", "PETG o PLA, 6 perimetros y 40 % (100 % para el mastil); boca abajo, con la cara de arriba de la placa en la cama, sin soportes");
        PB.Report("CB-154 despues");
        int e2 = 0, w2 = 0; m.ForceRebuild3(false);
        Console.WriteLine((m.Save3((int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref e2, ref w2) ? "guardado " : "NO GUARDADO ") + f + " e=" + e2 + " w=" + w2);
        if (abri) SW.App.CloseDoc(m.GetTitle()); else m.Visible = visible;
    }

    // ---------------- módulo ----------------
    static Xf Mast() { return Xf.Tr(X0, 0, 0); }
    static Xf Bar() { double c = Math.Cos(Rad(PITCH)), s = Math.Sin(Rad(PITCH)); return Xf.Rows(V(c, 0, -s), V(0, 1, 0), V(s, 0, c), V(0, 0, HP)).Then(Mast()); }
    static Xf Holder() { return Xf.Rows(V(0, 1, 0), V(-1, 0, 0), V(0, 0, 1), V(TX, -57.5, TZ)).Then(Bar()); }
    static Xf Cam(double xz) { return Xf.Rows(V(0, -1, 0), V(1, 0, 0), V(0, 0, 1), V(xz, LENS_Y, LENS_Z)).Then(Holder()); }
    static List<KeyValuePair<string, Xf>> Grupo()
    {
        var l = new List<KeyValuePair<string, Xf>>();
        l.Add(new KeyValuePair<string, Xf>(P(BJ0, "CB-166_Soporte_Camaras_Provisorio.SLDPRT"), Mast()));
        l.Add(new KeyValuePair<string, Xf>(P(BJ0, "CB-154_Adaptador_Soporte_Estereo.SLDPRT"), Bar()));
        l.Add(new KeyValuePair<string, Xf>(P(BJ0, "CB-156_Soporte_Estereo_C270_Base.SLDPRT"), Holder()));
        foreach (double x0 in new[] { 0.0, 71.0 }) l.Add(new KeyValuePair<string, Xf>(P(BJ0, "CB-157_Soporte_Estereo_C270_Tapa.SLDPRT"), Xf.Tr(x0, 0, 25).Then(Holder())));
        foreach (double xz in ZONAS) l.Add(new KeyValuePair<string, Xf>(P(ELE, "CB-515_Camara_Logitech_C270.SLDPRT"), Cam(xz)));
        return l;
    }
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
    static List<string> abiertas = new List<string>();
    static void Asm()
    {
        string tpl = SW.App.GetUserPreferenceStringValue((int)swUserPreferenceStringValue_e.swDefaultTemplateAssembly);
        var m = (ModelDoc2)SW.App.NewDocument(tpl, 0, 0, 0); SW.Created.Add(m.GetTitle());
        var a = (AssemblyDoc)m;
        foreach (var kv in Grupo())
        {
            Parte(kv.Key);
            var x = kv.Value; var tr = new double[16];
            for (int i = 0; i < 9; i++) tr[i] = x.R[i];
            for (int i = 0; i < 3; i++) tr[9 + i] = x.T[i] / 1000;
            tr[12] = 1;
            var r = a.AddComponents3(new[] { kv.Key }, tr, new[] { "" }) as object[];
            var c = r == null || r.Length == 0 ? null : (Component2)r[0];
            if (c == null) throw new Exception("AddComponents3 fallo " + kv.Key);
            c.Transform2 = x.ToMath();
            m.ClearSelection2(true); c.Select4(false, null, false); a.FixComponent(); m.ClearSelection2(true);
        }
        foreach (double xz in ZONAS)
        {
            var lens = Xf.Tr(2, 0, 0).Then(Cam(xz)).T; var o = Cam(xz).Apply(V(0, 0, 0)); var f = Cam(xz).Apply(V(1, 0, 0));
            Console.WriteLine((xz == ZONAS[1] ? "lente izq" : "lente der") + " (marco del arbol): " + string.Join(", ", lens.Select(v => v.ToString("0.0"))) +
                "  eje: " + string.Join(", ", new[] { f[0] - o[0], f[1] - o[1], f[2] - o[2] }.Select(v => v.ToString("0.0000"))));
        }
        m.Extension.CustomPropertyManager[""].Add3("Descripcion", (int)swCustomInfoType_e.swCustomInfoText,
            "Modulo de camaras provisorio (v7.27): soporte CB-166 en el centro del frente del tablero + adaptador CB-154 + StereoVision_03 (CB-156 + 2 x CB-157) + 2 x C270, inclinadas " + (-PITCH) + " grados hacia arriba. Marco del arbol (como CB-150): origen en el eje J1 sobre el tablero, x hacia el arbol.", 2);
        int e2 = 0, w2 = 0; m.ForceRebuild3(false);
        bool ok = m.Extension.SaveAs3(P(BJ0, "CB-150P_Modulo_Camaras_Provisorio.SLDASM"), 0, (int)swSaveAsOptions_e.swSaveAsOptions_Silent, null, null, ref e2, ref w2);
        Console.WriteLine((ok ? "guardado " : "NO GUARDADO ") + "CB-150P_Modulo_Camaras_Provisorio.SLDASM e=" + e2 + " w=" + w2);
        SW.App.CloseDoc(m.GetTitle());
        foreach (var t in abiertas) SW.App.CloseDoc(t);
    }

    // ---------------- verificación ----------------
    static Xf Rot(double[] p, double[] u, double deg)
    {
        double t = deg * Math.PI / 180, c = Math.Cos(t), s = Math.Sin(t), n = Math.Sqrt(u[0] * u[0] + u[1] * u[1] + u[2] * u[2]);
        double x = u[0] / n, y = u[1] / n, z = u[2] / n;
        double[,] M = { { c + x * x * (1 - c), x * y * (1 - c) - z * s, x * z * (1 - c) + y * s },
                        { y * x * (1 - c) + z * s, c + y * y * (1 - c), y * z * (1 - c) - x * s },
                        { z * x * (1 - c) - y * s, z * y * (1 - c) + x * s, c + z * z * (1 - c) } };
        var r = new Xf();
        for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) r.R[i * 3 + j] = M[j, i];
        return Xf.Tr(-p[0], -p[1], -p[2]).Then(r).Then(Xf.Tr(p[0], p[1], p[2]));
    }
    static Component2 Find(Component2 parent, string start)
    {
        var ch = parent.GetChildren() as object[]; if (ch == null) return null;
        foreach (Component2 c in ch)
        {
            if (Path.GetFileName(c.GetPathName()).StartsWith(start, StringComparison.OrdinalIgnoreCase)) return c;
            var r = Find(c, start); if (r != null) return r;
        }
        return null;
    }
    static void Hojas(Component2 c, List<Component2> l)
    {
        if (c.IsSuppressed()) return;
        var ch = c.GetChildren() as object[];
        if (ch == null || ch.Length == 0) { if (c.GetPathName().ToUpper().EndsWith(".SLDPRT")) l.Add(c); return; }
        foreach (Component2 k in ch) Hojas(k, l);
    }
    static double[] Dir(Xf x, double[] v) { var a = x.Apply(new double[] { 0, 0, 0 }); var b = x.Apply(v); return new[] { b[0] - a[0], b[1] - a[1], b[2] - a[2] }; }
    static double Elev(double[] d) { return Math.Asin(d[2] / Math.Sqrt(d[0] * d[0] + d[1] * d[1] + d[2] * d[2])) * 180 / Math.PI; }
    static double[] Caja(double[] bb, Xf t)   // caja de una caja transformada (bb en m, resultado en m)
    {
        var r = new[] { 1e9, 1e9, 1e9, -1e9, -1e9, -1e9 };
        for (int i = 0; i < 8; i++)
        {
            var p = t.Apply(new[] { ((i & 1) == 0 ? bb[0] : bb[3]) * 1000, ((i & 2) == 0 ? bb[1] : bb[4]) * 1000, ((i & 4) == 0 ? bb[2] : bb[5]) * 1000 });
            for (int k = 0; k < 3; k++) { r[k] = Math.Min(r[k], p[k] / 1000); r[k + 3] = Math.Max(r[k + 3], p[k] / 1000); }
        }
        return r;
    }
    static bool Toca(double[] p, double[] q) { return p[0] <= q[3] && q[0] <= p[3] && p[1] <= q[4] && q[1] <= p[4] && p[2] <= q[5] && q[2] <= p[5]; }
    static double Inter(Body2 a, Body2 b)
    {
        int err; double v = 0;
        var r = ((Body2)a.Copy()).Operations2((int)swBodyOperationType_e.SWBODYINTERSECT, (Body2)b.Copy(), out err) as object[];
        if (r != null) foreach (Body2 rb in r) { var mp = rb.GetMassProperties(1.0) as double[]; if (mp != null) v += mp[3] * 1e9; }
        return v;
    }
    class Cuerpo { public string Nombre; public Body2 B; public double[] Box; public int Grupo; }
    static List<Cuerpo> Cuerpos(Component2 c, int grupo)
    {
        var l = new List<Cuerpo>(); object bi;
        var bs = c.GetBodies3((int)swBodyType_e.swSolidBody, out bi) as object[];
        if (bs == null) { var d = Parte(c.GetPathName()); bs = ((PartDoc)d).GetBodies2((int)swBodyType_e.swSolidBody, true) as object[]; }
        if (bs == null) return l;
        foreach (Body2 b in bs)
        {
            var k = (Body2)b.Copy(); k.ApplyTransform((MathTransform)c.Transform2);
            l.Add(new Cuerpo { Nombre = Path.GetFileNameWithoutExtension(c.GetPathName()), B = k, Box = (double[])k.GetBodyBox(), Grupo = grupo });
        }
        return l;
    }
    static void Ver(double dz)
    {
        string f0 = Path.Combine(R, "CB-000C_CitriBot_v7C_Cremallera.SLDASM");
        var doc = (ModelDoc2)SW.App.GetOpenDocumentByName(f0); bool abri = false;
        if (doc == null)
        {
            int e = 0, w = 0; SW.App.DocumentVisible(false, (int)swDocumentTypes_e.swDocASSEMBLY);
            try { doc = (ModelDoc2)SW.App.OpenDoc6(f0, (int)swDocumentTypes_e.swDocASSEMBLY, (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref e, ref w); }
            finally { SW.App.DocumentVisible(true, (int)swDocumentTypes_e.swDocASSEMBLY); }
            abri = true;
        }
        Console.WriteLine("CB-000C " + (abri ? "abierto sin ventana" : "ya abierto (solo se lee)"));
        var asm = (AssemblyDoc)doc;
        var top = ((object[])asm.GetComponents(true)).Cast<Component2>().ToDictionary(c => c.Name2.Substring(0, 6));
        Component2 c100 = top["CB-100"], c200 = top["CB-200"], c300 = top["CB-300"], c400 = top["CB-400"];
        // pose actual (como IntfCuerpos.cs); J1 = 0 con el brazo hacia el árbol
        var Ttree = Xf.FromComp(Find(c100, "CB-111"));
        var tx = Dir(Ttree, V(1, 0, 0));
        var e2w = Xf.FromComp(Find(c300, "CB-301"));
        double[] ax = Dir(e2w, V(1, 0, 0)); double axh = Math.Sqrt(ax[0] * ax[0] + ax[1] * ax[1]), th = Math.Sqrt(tx[0] * tx[0] + tx[1] * tx[1]);
        double j1now = Math.Atan2((tx[0] * ax[1] - tx[1] * ax[0]) / (axh * th), (tx[0] * ax[0] + tx[1] * ax[1]) / (axh * th)) * 180 / Math.PI;
        double el0 = Elev(ax);
        var brida = Find(c400, "CB-402");
        double q30 = e2w.Inv().Apply(Xf.FromComp(brida).T)[0];
        var tw = Xf.FromComp(Find(c200, "CB-210"));
        double[] p2 = tw.Apply(V(190.171, 0, -86.723)), p2b = tw.Apply(V(190.171, 1, -86.723));
        double[] u2 = { p2b[0] - p2[0], p2b[1] - p2[1], p2b[2] - p2[2] };
        double sgn = Elev(Dir(Rot(p2, u2, 1), ax)) > el0 ? 1 : -1;
        Console.WriteLine(string.Format("pose actual: J1 {0:0.0}  J2 {1:0.0}  q3 {2:0.0}", j1now, el0, q30));
        // módulo provisorio en el mundo
        var grupo = new List<Cuerpo>();
        foreach (var kv in Grupo())
        {
            var d = Parte(kv.Key); var bs = ((PartDoc)d).GetBodies2((int)swBodyType_e.swSolidBody, true) as object[];
            var x = kv.Value.Then(Xf.Tr(0, 0, dz)).Then(Ttree);
            foreach (Body2 b in bs) { var k = (Body2)b.Copy(); k.ApplyTransform(x.ToMath()); grupo.Add(new Cuerpo { Nombre = Path.GetFileNameWithoutExtension(kv.Key), B = k, Box = (double[])k.GetBodyBox() }); }
        }
        var gb = new[] { 1e9, 1e9, 1e9, -1e9, -1e9, -1e9 };
        foreach (var g in grupo) for (int k = 0; k < 3; k++) { gb[k] = Math.Min(gb[k], g.Box[k]); gb[k + 3] = Math.Max(gb[k + 3], g.Box[k + 3]); }
        // base (fija) y brazo
        var hojas = new List<Component2>[4]; var comps = new[] { c100, c200, c300, c400 };
        var cuerpos = new List<Cuerpo>();
        for (int i = 0; i < 4; i++) { hojas[i] = new List<Component2>(); Hojas(comps[i], hojas[i]); foreach (var h in hojas[i]) cuerpos.AddRange(Cuerpos(h, i)); }
        Console.WriteLine("cuerpos: modulo " + grupo.Count + ", base " + cuerpos.Count(c => c.Grupo == 0) + ", brazo " + cuerpos.Count(c => c.Grupo > 0) + (dz != 0 ? "   (modulo subido " + dz + " mm)" : ""));
        // 1) contra la base
        foreach (var b in cuerpos.Where(c => c.Grupo == 0))
            foreach (var g in grupo)
            {
                if (!Toca(b.Box, g.Box)) continue;
                double v = Inter(b.B, g.B);
                if (v > 0.05) Console.WriteLine(string.Format("  base: {0} <-> {1}  {2:0.00} mm3", g.Nombre, b.Nombre, v));
            }
        // 2) barrido del brazo
        var t0 = DateTime.Now; int poses = 0, conChoque = 0;
        var peor = new Dictionary<string, string>();
        foreach (double j1 in J1s)
            foreach (double el in J2s)
                foreach (double q3 in Q3s)
                {
                    poses++;
                    var r1 = Rot(V(0, 0, 0), V(0, 0, 1), j1 - j1now); var r2 = Rot(p2, u2, sgn * (el - el0));
                    var T = new[] { (Xf)null, r1, r2.Then(r1), Xf.Tr((q3 - q30) * ax[0], (q3 - q30) * ax[1], (q3 - q30) * ax[2]).Then(r2).Then(r1) };
                    var choques = new List<string>();
                    foreach (var b in cuerpos.Where(c => c.Grupo > 0))
                    {
                        var bx = Caja(b.Box, T[b.Grupo]); if (!Toca(bx, gb)) continue;
                        Body2 k = null;
                        foreach (var g in grupo)
                        {
                            if (!Toca(bx, g.Box)) continue;
                            if (k == null) { k = (Body2)b.B.Copy(); k.ApplyTransform(T[b.Grupo].ToMath()); }
                            double v = Inter(k, g.B);
                            if (v > 0.05) choques.Add(string.Format("{0} <-> {1} {2:0.0} mm3", g.Nombre, b.Nombre, v));
                        }
                    }
                    if (choques.Count == 0) continue;
                    conChoque++;
                    Console.WriteLine(string.Format("  J1 {0,5:0}  J2 {1,4:0}  q3 {2,3:0}: {3}", j1, el, q3, string.Join("; ", choques)));
                }
        Console.WriteLine(string.Format("barrido: {0} poses (J1 {1}..{2}, J2 {3}, q3 {4}), {5} con choques, {6:0} s", poses, J1s.First(), J1s.Last(),
            string.Join("/", J2s), string.Join("/", Q3s), conChoque, (DateTime.Now - t0).TotalSeconds));
        foreach (var t in abiertas) SW.App.CloseDoc(t);
        if (abri) SW.App.CloseDoc(doc.GetTitle());
    }
}
