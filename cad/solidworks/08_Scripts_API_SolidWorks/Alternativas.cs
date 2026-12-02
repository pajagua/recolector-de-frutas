using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swmotionstudy;   // compilar con -r:SolidWorks.Interop.swmotionstudy.dll

// Alternativas.exe <root solidworks> [piezasC|piezasD|subC|subD|asmC|asmD|estudioC|estudioD ...]   (v7.14, 2026-11-17)
// Dos prismáticos J3 solos, sobre la variante A (un tubo 30x30x2 L440, NEMA 17 vertical en el cubo de E2, x = -58):
//   C · cremallera y piñón: piñón m1 de 18 dientes (D18 primitivo) en el eje del NEMA, en el lugar de la polea GT2;
//       cremallera impresa en 2 tramos de 58 dientes (182.2 mm, entran en la Ender) atornillada arriba del tubo.
//       E2-C = copia de CB-301 con una ranura para que la cremallera salga por el frente con el tubo.
//   D · cable con tambor: tambor D16 x 13 en el eje del NEMA, polea acanalada D16 en la cola (lugar de la polea loca),
//       cable D1 con los dos extremos en la pinza del tapón CB-403 (mismo recorrido que la correa de la v7A). E2 sin cambios.
// Todo en coordenadas de E2 (eje del prismático = X, y hacia arriba del brazo, eje J2 = Z en x = -80), J3 retraído (q3 = 0).
class Alternativas
{
    static string R;
    const string DIR = "14_Prismatico_Alternativas", COM = "05_Comerciales", H = "03_Hombro_E2_J2", J = "04_Prismatico_E3_J3";
    static string P(string sub, string f) { return Path.Combine(R, sub, f); }
    static double[] V(params double[] v) { return v; }

    const double Stroke = 340, XFront = 13, XFlIn = 15, XFlOut = 25;
    const double XMotor = -58, YFace = 47, XIdler = -442, YIdler = 21;
    // cremallera / piñón (módulo 1, ángulo de presión 20°)
    const double Mod = 1, ZPin = 18, RPas = 9, Juego = 0.1;
    const double ZPrim = -(RPas + Juego);              // línea primitiva de la cremallera
    const int DientesTramo = 58; static double LTramo = DientesTramo * Math.PI * Mod;
    const double XCrem0 = -410;                         // atrás de la cremallera con q3 = 0
    const double YPin0 = 19;                            // cara de abajo del piñón (dientes 19..27, cubo 27..35)
    // tambor / cable
    const double RTam = 6.5, YTam0 = 16, RCable = 0.5, YCable = 23.5;   // núcleo D13: el cable (centro r 7) corre en z 6.5..7.5, dentro de la ranura de la pinza (z 6..7.8)
    static double RCab { get { return RTam + RCable; } }

    static ModelDoc2 M; static AssemblyDoc A;

    static void Main(string[] a)
    {
        R = a[0]; SW.Connect();
        Directory.CreateDirectory(Path.Combine(R, DIR));
        foreach (var k in a.Skip(1))
        {
            if (k == "cerrar")   // cierra los documentos nuevos sin guardar (sin ruta) que dejó una corrida que falló
                foreach (string t in ((object[])SW.App.GetDocuments() ?? new object[0]).Cast<ModelDoc2>().Where(d => string.IsNullOrEmpty(d.GetPathName())).Select(d => d.GetTitle()).ToList())
                { Console.WriteLine("cierro " + t); SW.App.CloseDoc(t); }
            if (k == "infoC" || k == "infoD")
            {
                var m = SW.Open(P(DIR, k == "infoC" ? "CB-450C_Prismatico_Cremallera_Solo.SLDASM" : "CB-450D_Prismatico_Cable_Solo.SLDASM"));
                foreach (var c in Comps(m)) Console.WriteLine(c.Name2 + "  " + Xf.FromComp(c));
                SW.App.CloseDoc(m.GetTitle());
            }
            if (k.StartsWith("info:"))   // componentes y transformaciones de un ensamblaje: info:<ruta relativa>
            {
                bool ya = SW.App.GetOpenDocumentByName(Q(k.Substring(5))) != null;
                var m = SW.Open(Q(k.Substring(5)));
                foreach (var c in Comps(m)) Console.WriteLine(c.Name2 + "  " + Xf.FromComp(c));
                if (!ya) SW.App.CloseDoc(m.GetTitle());
            }
            if (k == "copiarC") CopiarRobotC();
            if (k == "armarC") ArmarRobotC();
            if (k == "infoCam") InfoCam();
            if (k == "camC") CamarasC();
            if (k.StartsWith("caras:"))   // caras planas de una pieza con normal +z o -z: caras:<ruta relativa>
            {
                var m = SW.Open(Q(k.Substring(6)));
                foreach (Body2 b in (object[])((PartDoc)m).GetBodies2((int)swBodyType_e.swSolidBody, true))
                    foreach (Face2 f in (object[])b.GetFaces())
                    {
                        if (!((Surface)f.GetSurface()).IsPlane()) continue;
                        double[] n = (double[])f.Normal; if (Math.Abs(Math.Abs(n[2]) - 1) > 1e-6) continue;
                        double[] bx = (double[])f.GetBox(); double ar = f.GetArea() * 1e6; if (ar < 50) continue;
                        Console.WriteLine("  n " + n[2].ToString("+0;-0") + " z " + (bx[2] * 1000).ToString("0.0") + "  x " + (bx[0] * 1000).ToString("0") + ".." + (bx[3] * 1000).ToString("0") + "  y " + (bx[1] * 1000).ToString("0") + ".." + (bx[4] * 1000).ToString("0") + "  " + ar.ToString("0") + " mm2");
                    }
                SW.App.CloseDoc(m.GetTitle());
            }
            if (k == "finJ2") FinalJ2();
            if (k == "tuboImp") TuboImpreso();
            if (k == "partirE2") PartirE2();
            if (k == "placasE2") PlacasE2();
            if (k == "pruebaCubo") PruebaCubo();
            if (k == "verPrueba") VerPrueba();
            if (k == "asmPrueba")   // ensamblaje temporal guardado en el scratch solo con la pieza de prueba, para cortarla con Slice.exe
            {
                NuevoAsm(); Add(P(DIR, "CB-301C3P_Prueba_Mecanismo_Cremallera.SLDPRT"), new Xf(), true);
                int e = 0, w = 0; M.Extension.SaveAs3(a[a.Length - 1], 0, (int)swSaveAsOptions_e.swSaveAsOptions_Silent, null, null, ref e, ref w);
                SW.App.CloseDoc(M.GetTitle());
                var d = (ModelDoc2)SW.App.GetOpenDocumentByName(P(DIR, "CB-301C3P_Prueba_Mecanismo_Cremallera.SLDPRT")); if (d != null) SW.App.CloseDoc(d.GetTitle());
                return;
            }
            if (k == "pruebaPinon") PruebaPinon();
            if (k == "verPinon") VerPinon();
            if (k == "pruebaHombro") PruebaHombro();
            if (k == "verHombro") VerHombro();
            if (k.StartsWith("asmPiezas:"))   // ensamblaje temporal guardado (para Slice.exe) con piezas de DIR en su lugar: asmPiezas:<pieza>,<pieza> <salida>
            {
                NuevoAsm(); foreach (var n in k.Substring(10).Split(',')) Add(P(DIR, n + ".SLDPRT"), new Xf(), true);
                int e = 0, w = 0; M.Extension.SaveAs3(a[a.Length - 1], 0, (int)swSaveAsOptions_e.swSaveAsOptions_Silent, null, null, ref e, ref w);
                SW.App.CloseDoc(M.GetTitle());
                foreach (var n in k.Substring(10).Split(',')) { var d = (ModelDoc2)SW.App.GetOpenDocumentByName(P(DIR, n + ".SLDPRT")); if (d != null) SW.App.CloseDoc(d.GetTitle()); }
                return;
            }
            if (k == "asmBanco")   // ensamblaje temporal guardado en el scratch solo con el banco de prueba del piñón, para cortarlo con Slice.exe
            {
                NuevoAsm(); Add(P(DIR, Banco + ".SLDPRT"), new Xf(), true);
                int e = 0, w = 0; M.Extension.SaveAs3(a[a.Length - 1], 0, (int)swSaveAsOptions_e.swSaveAsOptions_Silent, null, null, ref e, ref w);
                SW.App.CloseDoc(M.GetTitle());
                var d = (ModelDoc2)SW.App.GetOpenDocumentByName(P(DIR, Banco + ".SLDPRT")); if (d != null) SW.App.CloseDoc(d.GetTitle());
                return;
            }
            if (k == "bujeJ2") Buje311();
            if (k == "unionJ2") UnionJ2();
            if (k == "arreglarBuje") ArreglarBuje(H300C);
            if (k == "piezasT") PiezasT();
            if (k == "asmT") AsmT();
            if (k == "verT") VerT("T");
            if (k == "verC2") VerT("C");
            if (k == "fotosV723") FotosV723();
            if (k == "fotoPiezas") FotoPiezas();
            if (k == "probarAvellanado") ProbarAvellanado();
            if (k == "verTuboImp") VerTuboImpreso();
            if (k == "piezasC") { E2C(); Cremallera(); Pinon(); }
            if (k == "piezasD") { Tambor(); PoleaAcanalada(); Cable(); }
            if (k == "poleaD") PoleaAcanalada();
            if (k == "subC") SubE3("C");
            if (k == "subD") SubE3("D");
            if (k == "asmC") Asm("C");
            if (k == "asmD") Asm("D");
            if (k == "verC") Ver("C");
            if (k == "verD") Ver("D");
            if (k == "estudioC") Estudio("C");
            if (k == "estudioD") Estudio("D");
        }
    }

    // ================= robot completo con la cremallera (CB-000C) =================
    const string TOP_A = "CB-000A_CitriBot_v7A_Correa.SLDASM", TOP_C = "CB-000C_CitriBot_v7C_Cremallera.SLDASM";
    static string H300 = Path.Combine(H, "CB-300_Hombro_E2_J2.SLDASM"), P400 = Path.Combine(J, "CB-400_Prismatico_E3_J3.SLDASM"),
                  B100 = Path.Combine("01_Base_J0", "CB-100_Base_J0.SLDASM"), C150 = Path.Combine("01_Base_J0", "CB-150_Modulo_Camaras.SLDASM"),
                  E2A = Path.Combine(H, "CB-301_Eslabon_E2_mod5840.SLDPRT");
    static string H300C = Path.Combine(DIR, "CB-300C_Hombro_E2_Cremallera.SLDASM"), P400C = Path.Combine(DIR, "CB-400C_Prismatico_E3_Cremallera.SLDASM"),
                  B100C = Path.Combine(DIR, "CB-100C_Base_J0_Camaras_Atras.SLDASM"), C150C = Path.Combine(DIR, "CB-150C_Modulo_Camaras_Atras.SLDASM"),
                  E2C_ = Path.Combine(DIR, "CB-301C_Eslabon_E2_Cremallera.SLDPRT");
    static string Q(string rel) { return Path.Combine(R, rel); }
    static void Copiar(string src, string dst)
    {
        if (File.Exists(Q(dst))) throw new Exception("ya existe " + dst);
        File.Copy(Q(src), Q(dst)); File.SetAttributes(Q(dst), FileAttributes.Normal); Console.WriteLine("copiado " + src + " -> " + dst);
    }
    static void Ref(string asm, string oldRef, string newRef)
    {
        bool ok = SW.App.ReplaceReferencedDocument(Q(asm), Q(oldRef), Q(newRef));
        Console.WriteLine((ok ? "ref ok   " : "REF FALLO ") + Path.GetFileName(asm) + ": " + Path.GetFileName(oldRef) + " -> " + Path.GetFileName(newRef));
        if (!ok) throw new Exception("fallo ReplaceReferencedDocument");
    }
    // copias de CB-000A y sus subconjuntos que cambian; los documentos tienen que estar cerrados
    static void CopiarRobotC()
    {
        // las copias son archivos nuevos: no pueden estar abiertas. Los originales solo se leen (pueden estar abiertos por el usuario).
        Copiar(TOP_A, TOP_C); Copiar(H300, H300C); Copiar(P400, P400C); Copiar(B100, B100C); Copiar(C150, C150C);
        Ref(H300C, E2A, E2C_);
        Ref(B100C, C150, C150C);
        Ref(TOP_C, H300, H300C); Ref(TOP_C, P400, P400C); Ref(TOP_C, B100, B100C);
    }
    // CB-300C: sin poleas ni correa, con el piñón; CB-400C: con los 2 tramos de cremallera
    static void ArmarRobotC()
    {
        var m = SW.Open(Q(H300C)); M = m; A = (AssemblyDoc)m; Activar(m);
        foreach (var c in Comps(m).Where(c => c.Name2.StartsWith("CB-432C")).ToList()) { m.ClearSelection2(true); c.Select4(false, null, false); m.EditDelete(); Console.WriteLine("  saco " + c.Name2); }
        {
            foreach (var c in Comps(m).Where(c => c.Name2.StartsWith("HW_Polea_GT2_20T") || c.Name2.StartsWith("HW_Polea_Loca_GT2") || c.Name2.StartsWith("CB-514")).ToList())
            { Console.WriteLine("  saco " + c.Name2); m.ClearSelection2(true); c.Select4(false, null, false); m.EditDelete(); }
            // CB-300 no está en el marco de E2: el piñón va respecto de CB-301C
            var xe2 = Xf.FromComp(Comps(m).First(c => c.Name2.StartsWith("CB-301")));
            Add(P(DIR, "CB-432C_Pinon_m1_18d.SLDPRT"), Xf.Tr(XMotor, YPin0, 0).Then(xe2), true);
            Desc("Hombro E2 de la alternativa C (cremallera y pinon): CB-300 con E2-C (CB-301C) y el pinon m1 18T en el NEMA, sin poleas ni correa. Coordenadas de E2.");
            Guardar(m);
        }
        Console.WriteLine("  E2: " + Comps(m).First(c => c.Name2.StartsWith("CB-301")).GetPathName());
        SW.App.CloseDoc(m.GetTitle());
        m = SW.Open(Q(P400C)); M = m; A = (AssemblyDoc)m; Activar(m);
        foreach (var c in Comps(m).Where(c => c.Name2.StartsWith("CB-431C")).ToList()) { m.ClearSelection2(true); c.Select4(false, null, false); m.EditDelete(); Console.WriteLine("  saco " + c.Name2); }
        {
            var xt = Xf.FromComp(Comps(m).First(c => c.Name2.StartsWith("CB-401")));   // el tubo está modelado en el marco de E2
            Add(P(DIR, "CB-431C_Cremallera_m1_58d.SLDPRT"), xt, true);
            Add(P(DIR, "CB-431C_Cremallera_m1_58d.SLDPRT"), Xf.Tr(LTramo, 0, 0).Then(xt), true);
            Desc("Prismatico E3 de la alternativa C: tubo 30x30x2 L440 + brida + tapon + 2 tramos de cremallera m1 + herramienta. Coordenadas de E2, J3 retraido.");
            Guardar(m);
        }
        SW.App.CloseDoc(m.GetTitle());
    }
    // cajas de los componentes del módulo de cámaras (marco árbol) y de lo que hay en el tablero
    static void InfoCam()
    {
        foreach (var f in new[] { C150, B100 })
        {
            var m = SW.Open(Q(f)); ((AssemblyDoc)m).ResolveAllLightWeightComponents(false);
            Console.WriteLine("== " + f);
            foreach (var c in Comps(m))
            {
                var b = (double[])c.GetBox(false, false);
                if (b != null) Console.WriteLine("  " + c.Name2.PadRight(46) + " " + SW.Box(b));
                if (c.Name2.StartsWith("CB-150")) Console.WriteLine("     xf " + Xf.FromComp(c));
            }
            SW.App.CloseDoc(m.GetTitle());
        }
    }

    // ================= cámaras fuera del barrido de la cola (CB-150C) =================
    // La cola de E2 (377 mm detrás de J2, plano del brazo a 83 mm de J1, E2 de ±50) barre un círculo de ≈ 400 mm de radio
    // alrededor de J1 y todo el tablero (esquinas a 250 mm) queda adentro. El mástil va afuera, a 431 mm de J1, atrás y del lado +y
    // (opuesto al plano del brazo cuando apunta al árbol), sobre un brazo de tubo 20x20x1.5 apoyado en el tablero.
    // Marco árbol (el de CB-150): origen en J1 sobre el tablero, x hacia el árbol, y a lo largo del riel, z arriba.
    const double MX = -415, MY = 115, DZ = 16;                     // eje del mástil; el mástil sube 16 mm (apoya en el codo, no en el tablero)
    const double YAWN = -8.18, PITCHN = 31.43;                      // al centro de la esfera (385, 0, 270): rumbo como aim.py, cabeceo +4.65° (corrección medida en el montaje viejo)
    const double FX1 = -80, FY1 = 130, YAW1 = -15.62, PITCH1 = 43.82, HM = 638;
    static double Rad(double d) { return d * Math.PI / 180; }
    static Xf Mast(double fx, double fy, double yaw) { double c = Math.Cos(Rad(yaw)), s = Math.Sin(Rad(yaw)); return Xf.Rows(V(c, s, 0), V(-s, c, 0), V(0, 0, 1), V(fx, fy, 0)); }
    static Xf Bar(double fx, double fy, double yaw, double pitch) { double c = Math.Cos(Rad(pitch)), s = Math.Sin(Rad(pitch)); return Xf.Rows(V(c, 0, -s), V(0, 1, 0), V(s, 0, c), V(0, 0, HM + 15)).Then(Mast(fx, fy, yaw)); }
    const double XBar0 = MX - 12, XBar1 = -60;
    static void BrazoMastil()
    {
        string dst = P(DIR, "CB-163C_Brazo_Mastil_20x20x1.5_L367.SLDPRT");
        PB.NewPart();
        PB.Sketch('R'); PB.Rect(0, MY - 10, 20, MY + 10); PB.Rect(1.5, MY - 8.5, 18.5, MY + 8.5); PB.Extrude(XBar0, XBar1 - XBar0, false, "Tubo_20x20x1.5");
        PB.Sketch('F'); foreach (double x in new[] { -80.0, -140.0 }) PB.Circle(x, MY, 5.3); PB.Extrude(-1, 22, true, "Agujeros_M5_al_tablero");
        PB.Sketch('T'); PB.Circle(MX + 10, 10, 4.4); PB.Extrude(MY - 12, 24, true, "Agujero_M4_codo");
        PB.PartColor(0.78, 0.8, 0.83);
        PB.Prop("Descripcion", "Brazo del mastil de las camaras (alternativa C): tubo de aluminio 20x20x1.5 de 367 mm, apoyado en el tablero, saca el mastil 265 mm detras del borde");
        PB.Prop("Material", "Aluminio 20x20x1.5 (mismo tubo que el mastil CB-152)");
        PB.Prop("Notas", "Marco arbol: x " + XBar0 + ".." + XBar1 + ", y " + (MY - 10) + ".." + (MY + 10) + ", z 0..20. 2 x M5 pasantes al tablero en x -80 y -140 (agujerear el tablero al montar), M4 al codo CB-165C.");
        PB.Report("Brazo mastil"); PB.Save(dst); SW.App.CloseDoc(PB.M.GetTitle());
    }
    static void CodoMastil()
    {
        string dst = P(DIR, "CB-165C_Codo_Mastil.SLDPRT");
        PB.NewPart();
        PB.Sketch('F'); PB.Rect(MX - 22, MY - 22, MX + 22, MY + 22); PB.Extrude(-6, 62, false, "Bloque_44x44x62");
        PB.Sketch('R'); PB.Rect(-0.2, MY - 10.2, 20.2, MY + 10.2); PB.Extrude(MX - 12, 35, true, "Encastre_brazo_20.4");
        // encastre del mástil girado el rumbo de las cámaras (el cabezal no gira respecto del tubo)
        double c = Math.Cos(Rad(YAWN)), s = Math.Sin(Rad(YAWN)), h = 10.2;
        var q = new List<double>();
        foreach (var uv in new[] { V(-h, -h), V(h, -h), V(h, h), V(-h, h) }) { q.Add(MX + uv[0] * c - uv[1] * s); q.Add(MY + uv[0] * s + uv[1] * c); }
        PB.Sketch('F'); PB.Poly(q.ToArray()); PB.Extrude(DZ + 6, 35, true, "Encastre_mastil_20.4");
        PB.Sketch('T'); PB.Circle(MX + 10, 10, 4.4); PB.Extrude(MY - 23, 46, true, "Agujero_M4_brazo");
        PB.Sketch('T'); PB.Circle(MX, 42, 4.4); PB.Extrude(MY - 23, 46, true, "Agujero_M4_mastil");
        PB.PartColor(0.95, 0.55, 0.1);
        PB.Prop("Descripcion", "Codo del mastil de las camaras (alternativa C): une el brazo CB-163C con el mastil CB-152, girado " + YAWN + " grados hacia la esfera");
        PB.Prop("Material", "PETG, 40 % de relleno, 4 paredes");
        PB.Prop("Notas", "Marco arbol, eje del mastil en (" + MX + ", " + MY + "). Encastres 20.4: brazo de x " + (MX - 12) + " a " + (MX + 22) + ", mastil desde z " + (DZ + 6) + ". 2 x M4x50 pasantes con tuerca.");
        PB.Report("Codo"); PB.Save(dst); SW.App.CloseDoc(PB.M.GetTitle());
    }
    static void CamarasC()
    {
        BrazoMastil(); CodoMastil();
        var m = SW.Open(Q(C150C)); M = m; A = (AssemblyDoc)m; Activar(m); A.ResolveAllLightWeightComponents(false);
        if (Comps(m).Any(c => c.Name2.StartsWith("CB-165C"))) { Console.WriteLine("CB-150C ya tiene el codo"); SW.App.CloseDoc(m.GetTitle()); return; }
        var mast = Mast(FX1, FY1, YAW1).Inv().Then(Mast(MX, MY, YAWN)).Then(Xf.Tr(0, 0, DZ));
        var bar = Bar(FX1, FY1, YAW1, PITCH1).Inv().Then(Bar(MX, MY, YAWN, PITCHN)).Then(Xf.Tr(0, 0, DZ));
        foreach (var c in Comps(m).ToList())
        {
            if (c.Name2.StartsWith("CB-151")) { m.ClearSelection2(true); c.Select4(false, null, false); m.EditDelete(); Console.WriteLine("  saco " + c.Name2); continue; }
            bool fijo = c.Name2.StartsWith("CB-152") || c.Name2.StartsWith("CB-153");
            c.Transform2 = Xf.FromComp(c).Then(fijo ? mast : bar).ToMath();
            Console.WriteLine("  " + c.Name2 + (fijo ? " mastil" : " cabezal"));
        }
        Add(P(DIR, "CB-163C_Brazo_Mastil_20x20x1.5_L367.SLDPRT"), new Xf(), true);
        Add(P(DIR, "CB-165C_Codo_Mastil.SLDPRT"), new Xf(), true);
        m.EditRebuild3();
        Desc("Modulo de camaras estereo para la alternativa C (cola de 377 mm): mastil fuera del barrido de la cola, a 431 mm de J1 (x " + MX + ", y " + MY +
             "), en el codo CB-165C al final del brazo CB-163C. Rumbo " + YAWN + ", " + PITCHN + " grados hacia abajo, al centro de la esfera. Marco arbol.");
        Guardar(m);
        foreach (var c in Comps(m)) { var b = (double[])c.GetBox(false, false); if (b != null) Console.WriteLine("  " + c.Name2.PadRight(46) + " " + SW.Box(b)); }
        SW.App.CloseDoc(m.GetTitle());
        // tornillos del pie viejo en CB-100C (cerca de (-80, 130) en el marco árbol)
        m = SW.Open(Q(B100C)); M = m; A = (AssemblyDoc)m; Activar(m);
        var arbol = Xf.FromComp(Comps(m).First(c => c.Name2.StartsWith("CB-150"))).Inv();
        foreach (var c in Comps(m).Where(c => c.Name2.StartsWith("HW_")))
        {
            var t = arbol.Apply(Xf.FromComp(c).T);
            if (Math.Abs(t[0] - FX1) < 45 && Math.Abs(t[1] - FY1) < 45) Console.WriteLine("  cerca del pie viejo: " + c.Name2 + " (" + t[0].ToString("0") + ", " + t[1].ToString("0") + ", " + t[2].ToString("0") + ")");
        }
        SW.App.CloseDoc(m.GetTitle());
    }

    // ================= final de carrera de J2 (v7.15): switch en una oreja de la tapa CB-303, lo aprieta el brazo del imán CB-232 =================
    // Marco de E2 (las dos variantes: eje J2 = z en (-80, 0), cara del cubo en z 35, tapa CB-303 en coordenadas de E2).
    // El brazo de CB-232 (fijo a la torre) pasa por afuera de la tapa en z 46.5 … 52, 23.6 mm de ancho, a -91.7° del mundo (1.7° de la vertical).
    // En el marco de E2 está a -91.7 - J2; con J2 = +45 apunta a -136.7° y su borde del lado de la cola queda a 10.8 mm del eje J2 (medido con Slice).
    // El switch se pone con la palanca hacia ese borde: opera (13.1 sobre la base) justo en J2 = +45 y la punta libre toca ≈ 4° antes.
    const double J2Home = 45, AngBrazo = -91.7, NBorde = 10.8, S0 = 18, ZSw = 49.25, ZCubo = 35;
    static Xf SwitchJ2()
    {
        double a = Rad(AngBrazo - J2Home), dx = Math.Cos(a), dy = Math.Sin(a);
        double[] n = { dy, -dx };                                   // perpendicular hacia la cola (lado del switch)
        double nb = NBorde + 13.1;                                  // base del switch (Y = 0); la palanca opera en Y = 13.1
        double px = -80 + S0 * dx + nb * n[0], py = S0 * dy + nb * n[1];
        return Xf.Rows(V(dx, dy, 0), V(-n[0], -n[1], 0), V(0, 0, 1), V(px, py, ZSw));
    }
    static void FinalJ2()
    {
        var sw = SwitchJ2();
        // 1) oreja en la tapa CB-303
        var m = SW.Open(Q(Path.Combine(H, "CB-303_Tapa_E2_Soporte_AS5600.SLDPRT"))); m.Visible = true; Activar(m); PB.Use(m);
        if (((PartDoc)m).FeatureByName("CB_v715_Oreja_final_J2") == null)
        {
            PB.Report("CB-303 antes");
            var q = new List<double>();
            foreach (var xy in new[] { V(-1.5, -3), V(21.3, -3), V(21.3, 9.5), V(-1.5, 9.5) }) { var p = sw.Apply(V(xy[0], xy[1], 0)); q.Add(p[0]); q.Add(p[1]); }
            double zTop = ZSw - 3.2;
            PB.Sketch('F'); PB.Poly(q.ToArray()); PB.Extrude(ZCubo, zTop - ZCubo, false, "CB_v715_Oreja_final_J2");
            PB.Sketch('F'); foreach (var hx in new[] { 5.15, 14.65 }) { var p = sw.Apply(V(hx, 2.9, 0)); PB.Circle(p[0], p[1], 1.7); }
            PB.Extrude(zTop - 9, 9.5, true, "CB_v715_Pilotos_M2_final_J2");
            PB.Report("CB-303 despues");
            PB.Prop("Notas", "v7.15: oreja con el final de carrera de J2 (CB-516, 2 x M2x12 autorroscantes). Lo aprieta el brazo del iman CB-232 con J2 = +45 (home arriba).");
            Guardar(m);
        }
        SW.App.CloseDoc(m.GetTitle());
        // 2) switch en los dos hombros
        foreach (var h in new[] { Path.Combine("11_v7B_Prismatico_Telescopico", "CB-300B_Hombro_E2_v7B.SLDASM"), H300C })
        {
            m = SW.Open(Q(h)); M = m; A = (AssemblyDoc)m; Activar(m);
            var e2 = Comps(m).First(c => c.Name2.StartsWith("CB-301"));
            var tapa = Comps(m).First(c => c.Name2.StartsWith("CB-303"));
            Console.WriteLine("  tapa respecto de E2: " + Xf.FromComp(tapa).Then(Xf.FromComp(e2).Inv()));
            var xsw = sw.Then(Xf.FromComp(e2));
            if (!Comps(m).Any(c => c.Name2.StartsWith("CB-516") && Math.Abs(Xf.FromComp(c).T[0] - xsw.T[0]) < 0.5 && Math.Abs(Xf.FromComp(c).T[1] - xsw.T[1]) < 0.5))
            {
                var c = Add(P(COM, Path.Combine("Electronica", "CB-516_Microswitch_Palanca_19.8x6.4.SLDPRT")), xsw, true);
                Console.WriteLine("  switch de J2 en " + Path.GetFileName(h) + ": " + c.Name2);
                Guardar(m);
            }
            SW.App.CloseDoc(m.GetTitle());
        }
    }

    // ================= tubo de E3 impreso (v7.17) =================
    // Reemplaza al tubo de aluminio CB-401 sin tocar nada más: mismo 30 x 30 por fuera (desliza en el canal 31 x 31 de E2-C),
    // mismos encastres de la brida CB-402 y del tapón CB-403 (26 x 26 x 22 en cada punta) y mismos agujeros de los pasadores.
    // Paredes de 4 mm (pesa casi lo mismo que el de aluminio de 2 mm). Va en 2 tramos que entran en diagonal en la cama de la
    // Ender 3 V2, unidos con una espiga hueca de 20 mm (epoxi + 2 pasadores Ø3). La cremallera tramo 2 cruza la unión.
    // Debajo de cada agujero de la cremallera, un resalte Ø9 dentro del tubo con piloto Ø2.5 para M3 autorroscante.
    const double TXr = -425, TXf = 15, TXj = -195, TEsp = 20, TPared = 4;
    static double[] AgujerosCremallera()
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
    static void TuboImpreso()
    {
        double h = 15, hi = 15 - TPared, hs = 13;   // exterior, interior, encastre de la brida y del tapón (26)
        // ---- tramo trasero: x -425 … -195 + espiga hasta -175 (250 mm: entra en diagonal con 20 mm de margen)
        PB.NewPart();
        PB.Sketch('R'); PB.Rect(-h, -h, h, h); PB.Extrude(TXr, TXj - TXr, false, "Tubo_30x30_pared4");
        PB.Sketch('R'); PB.Rect(-hs, -hs, hs, hs); PB.Extrude(TXr, 22, true, "Encastre_tapon_CB-403_26x22");
        PB.Sketch('R'); PB.Rect(-hi, -hi, hi, hi); PB.Extrude(TXr + 22, (TXj - 5) - (TXr + 22), true, "Hueco_22x22");
        PB.Sketch('R'); PB.Rect(-hi + 0.2, -hi + 0.2, hi - 0.2, hi - 0.2); PB.Extrude(TXj, TEsp, false, "Espiga_21.6x20");
        PB.Sketch('R'); PB.Rect(-hi + 2.7, -hi + 2.7, hi - 2.7, hi - 2.7); PB.Extrude(TXj, TEsp, true, "Espiga_hueca");
        Resaltes(TXr, TXj);
        PB.Sketch('T'); PB.Circle(TXr + 10, 0, 3.2); PB.Extrude(-16, 32, true, "Agujero_pasador_tapon");
        PB.Sketch('F'); foreach (var dx in new[] { 6.0, 14.0 }) PB.Circle(TXj + dx, 0, 3.2); PB.Extrude(-16, 32, true, "Agujeros_tornillos_union_M3");
        PB.PartColor(0.95, 0.55, 0.1);
        PB.Prop("Descripcion", "Tubo de E3 impreso (diseno con cremallera), tramo trasero: reemplaza al tubo de aluminio CB-401");
        PB.Prop("Material", "PETG, paredes macizas (10 perimetros de 0.4), resaltes al 100 %");
        PB.Prop("Notas", "Coordenadas de E2, J3 retraido: x -425 .. -195 + espiga de 20 hasta -175. Imprimir acostado, la cara de la cremallera (y +15) sobre la cama, en diagonal. Union con el tramo delantero: 2 tornillos M3 x 30 avellanados + tuerca (z), sin pegamento.");
        PB.Report("Tubo impreso trasero"); PB.Save(P(DIR, "CB-401P1_Tubo_E3_Impreso_Trasero.SLDPRT")); SW.App.CloseDoc(PB.M.GetTitle());
        // ---- tramo delantero: x -195 … 15 (210 mm)
        PB.NewPart();
        PB.Sketch('R'); PB.Rect(-h, -h, h, h); PB.Extrude(TXj, TXf - TXj, false, "Tubo_30x30_pared4");
        PB.Sketch('R'); PB.Rect(-hi, -hi, hi, hi); PB.Extrude(TXj, (TXf - 22) - TXj, true, "Hueco_22x22");
        PB.Sketch('R'); PB.Rect(-hs, -hs, hs, hs); PB.Extrude(TXf - 22, 22, true, "Encastre_brida_CB-402_26x22");
        Resaltes(TXj + TEsp, TXf);
        PB.Sketch('T'); PB.Circle(TXf - 10, 0, 3.2); PB.Extrude(-16, 32, true, "Agujero_pasador_brida");
        PB.Sketch('F'); foreach (var dx in new[] { 6.0, 14.0 }) PB.Circle(TXj + dx, 0, 3.2); PB.Extrude(-16, 32, true, "Agujeros_tornillos_union_M3");
        // M3 x 30 avellanado de lado a lado: cabeza al ras en +z (cono de 90°), tuerca hundida en -z (hexágono 5.7 x 2.6): nada sobresale del 30 x 30
        PB.Sketch('F'); foreach (var dx in new[] { 6.0, 14.0 }) PB.Circle(TXj + dx, 0, 6.6); PB.ExtrudeDraft(15.01, -1.8, true, "Avellanados_M3", 45, false);
        PB.Sketch('F'); foreach (var dx in new[] { 6.0, 14.0 }) PB.Hex(TXj + dx, 0, 5.7); PB.Extrude(-15.01, 2.61, true, "Alojamientos_tuercas_M3");
        PB.PartColor(0.95, 0.55, 0.1);
        PB.Prop("Descripcion", "Tubo de E3 impreso (diseno con cremallera), tramo delantero: reemplaza al tubo de aluminio CB-401");
        PB.Prop("Material", "PETG, paredes macizas (10 perimetros de 0.4), resaltes al 100 %");
        PB.Prop("Notas", "Coordenadas de E2, J3 retraido: x -195 .. 15. Recibe la espiga del tramo trasero (20 mm, 2 x M3 x 30 avellanados de +z a -z con tuerca hundida, al ras) y el tapon de la brida CB-402 (22 mm). Imprimir acostado, la cara de la cremallera sobre la cama.");
        PB.Report("Tubo impreso delantero"); PB.Save(P(DIR, "CB-401P2_Tubo_E3_Impreso_Delantero.SLDPRT")); SW.App.CloseDoc(PB.M.GetTitle());
    }
    // prueba del avellanado con desmoldeo en una pieza nueva (no se guarda): volumen del cono
    static void ProbarAvellanado()
    {
        PB.NewPart();
        PB.Sketch('F'); PB.Rect(-10, -10, 10, 10); PB.Extrude(-15, 30, false, "Bloque");
        double v0 = PB.Volume();
        PB.Sketch('F'); PB.Circle(0, 0, 3.2); PB.Extrude(-16, 32, true, "Agujero");
        double v1 = PB.Volume();
        PB.Sketch('F'); PB.Circle(0, 0, 6.6); PB.ExtrudeDraft(15.01, -1.8, true, "Avellanado", 45, false);
        double v2 = PB.Volume();
        Console.WriteLine("  agujero " + (v0 - v1).ToString("0.0") + " mm3, avellanado " + (v1 - v2).ToString("0.0") + " mm3 (cono de 6.6 a 3.0: 18.5 esperado; si da ~85 el desmoldeo va al reves)");
        SW.App.QuitDoc(PB.M.GetTitle());
    }

    // ================= E2-C en 3 piezas atornilladas (v7.18) =================
    // Cortes en la cola lisa (sección y -26 … 37, z -28 … 27.5, paredes laterales macizas de 12 mm): x -303 y x -150.
    // Piezas: trasera -457 … -303 (154 mm), media -303 … -150 (153 mm), cubo -150 … 13 (163 mm, con el cubo del hombro y el asiento del NEMA).
    // En cada corte 4 x M3 x 40 a lo largo de E2, en (y, z) = (-21, ±21.5) y (29, ±21.5): cabeza en un bolsillo de la pieza de atrás
    // y tuerca en un bolsillo de la de adelante, abiertos abajo (y -26) o arriba (y 37). Rebaje de 1 mm del canal en la unión (16.2 por lado).
    static readonly double[] CortesE2 = { -303, -150 };
    static readonly double[][] TornE2 = { V(-21, -21.5), V(-21, 21.5), V(29, -21.5), V(29, 21.5) };
    static void PartirE2() { PlacasE2(); }

    // ================= v7.19: uniones de E2-C con placas laterales =================
    // La v7.18 tenía M3 x 40 a lo largo de E2 con la cabeza en un bolsillo de 7 mm: no se podían meter ni apretar. Ahora cada corte
    // (x -303 y -150) lleva una placa de 4 mm en cada costado (z ±27.5 … ±31.5), con 4 x M3 x 12 avellanados perpendiculares,
    // en (c ± 15, y -18) y (c ± 15, y 27). La tuerca va en una ranura de la pared lateral (z ±19.8 … ±22.6) que se abre abajo (y -27.5)
    // o arriba (y 36). Todo se mete y se aprieta desde afuera. Las placas son la misma pieza CB-308C (4 copias, la de -z girada 180°).
    static readonly double[] XsPlaca = { -15, 15 };
    static readonly double[] YsPlaca = { -18, 27 };
    const double PlacaMedio = 22, ZCara = 27.5, EspPlaca = 4;
    static void Placa()
    {
        PB.NewPart();
        PB.Sketch('F'); PB.Rect(-PlacaMedio, -27.5, PlacaMedio, 36); PB.Extrude(0, EspPlaca, false, "Placa_44x63.5x4");
        PB.Sketch('F'); foreach (var x in XsPlaca) foreach (var y in YsPlaca) PB.Circle(x, y, 3.4); PB.Extrude(-1, EspPlaca + 2, true, "Agujeros_M3");
        PB.Sketch('F'); foreach (var x in XsPlaca) foreach (var y in YsPlaca) PB.Circle(x, y, 6.6); PB.ExtrudeDraft(EspPlaca + 0.01, -1.8, true, "Avellanados_M3", 45, false);
        PB.PartColor(0.95, 0.55, 0.1);
        PB.Prop("Descripcion", "Placa de union de E2-C impreso (diseno con cremallera): 4 por robot, una a cada lado de cada corte (x -303 y -150)");
        PB.Prop("Material", "PETG, 100 % de relleno; imprimir plana con los avellanados arriba");
        PB.Prop("Notas", "Coordenadas locales: x en el largo de E2 (0 = corte), y como E2, z hacia afuera (0 = cara de E2). 4 x M3 x 12 avellanados + tuerca M3 en la ranura de la pared de E2.");
        PB.Report("Placa"); PB.Save(P(DIR, "CB-308C_Placa_Union_E2.SLDPRT")); SW.App.CloseDoc(PB.M.GetTitle());
    }
    static Xf PlacaXf(double c, double lado)   // lado +1: cara +z; -1: cara -z (la misma pieza girada 180° alrededor de y)
    {
        return lado > 0 ? Xf.Tr(c, 0, ZCara) : Xf.Rows(V(-1, 0, 0), V(0, 1, 0), V(0, 0, -1), V(c, 0, -ZCara));
    }
    static void PlacasE2()
    {
        Placa();
        var m = SW.Open(Q(E2C_)); m.Visible = true; Activar(m); PB.Use(m);
        PB.Report("E2-C antes");
        // 1) fuera la unión axial de la v7.18 (el rebaje del canal queda)
        foreach (var n in new[] { "CB_v718_Agujeros_union_E2", "CB_v718_Agujeros_union_E2_cubo", "CB_v718_Bolsillos_cabezas_trasera_media", "CB_v718_Bolsillos_tuercas_trasera_media",
                                   "CB_v718_Bolsillos_cabezas_media_cubo", "CB_v718_Bolsillos_tuercas_media_cubo" })
        {
            var f = (Feature)((PartDoc)m).FeatureByName(n); if (f == null) continue;
            m.ClearSelection2(true); f.Select2(false, 0); m.Extension.DeleteSelection2((int)swDeleteSelectionOptions_e.swDelete_Absorbed);
            Console.WriteLine("  borrado " + n);
        }
        m.ForceRebuild3(false); PB.Use(m);
        // 2) agujeros y ranuras de las tuercas en las paredes laterales
        if (((PartDoc)m).FeatureByName("CB_v719_Agujeros_placas_z+") == null)
        {
            foreach (var lado in new[] { 1.0, -1.0 })
            {
                string sg = lado > 0 ? "z+" : "z-";
                PB.Sketch('F'); foreach (var c in CortesE2) foreach (var x in XsPlaca) foreach (var y in YsPlaca) PB.Circle(c + x, y, 3.4);
                PB.Extrude(lado * (ZCara + 0.5), -lado * 11, true, "CB_v719_Agujeros_placas_" + sg);          // z ±28 … ±17
                double z1 = lado > 0 ? 19.8 : -22.6, z2 = lado > 0 ? 22.6 : -19.8;
                PB.Sketch('T'); foreach (var c in CortesE2) foreach (var x in XsPlaca) PB.Rect(c + x - 2.95, z1, c + x + 2.95, z2);
                PB.Extrude(27 - 3.4, 20, true, "CB_v719_Ranuras_tuercas_arriba_" + sg);                       // y 23.6 … 43.6 (abre en y 36)
                PB.Sketch('T'); foreach (var c in CortesE2) foreach (var x in XsPlaca) PB.Rect(c + x - 2.95, z1, c + x + 2.95, z2);
                PB.Extrude(-18 + 3.4, -20, true, "CB_v719_Ranuras_tuercas_abajo_" + sg);                      // y -14.6 … -34.6 (abre en y -27.5)
            }
            PB.Prop("Notas", "v7.19: se imprime en 3 piezas (CB-301C1 trasera, CB-301C2 media, CB-301C3 cubo) unidas con placas laterales CB-308C (4) y 16 x M3 x 12 avellanados + tuerca M3 en ranuras de las paredes, sin pegamento.");
        }
        PB.Report("E2-C despues");
        Guardar(m);
        var piezas = new[] {
            new { n = "CB-301C1_E2_Cremallera_Pieza_Trasera", x0 = -457.0, x1 = CortesE2[0] },
            new { n = "CB-301C2_E2_Cremallera_Pieza_Media", x0 = CortesE2[0], x1 = CortesE2[1] },
            new { n = "CB-301C3_E2_Cremallera_Pieza_Cubo", x0 = CortesE2[1], x1 = 13.0 } };
        foreach (var pz in piezas)
        {
            var feats = new List<Feature>();
            if (pz.x0 > -456) { PB.Sketch('R'); PB.Rect(-80, -80, 80, 80); feats.Add(PB.Extrude(-480, pz.x0 + 480, true, "Quitar_atras")); }
            if (pz.x1 < 12) { PB.Sketch('R'); PB.Rect(-80, -80, 80, 80); feats.Add(PB.Extrude(pz.x1, 40 - pz.x1, true, "Quitar_adelante")); }
            m.ForceRebuild3(false);
            PB.Report(pz.n);
            int e = 0, w = 0;
            bool ok = m.Extension.SaveAs3(P(DIR, pz.n + ".SLDPRT"), 0, (int)swSaveAsOptions_e.swSaveAsOptions_Silent | (int)swSaveAsOptions_e.swSaveAsOptions_Copy, null, null, ref e, ref w);
            Console.WriteLine((ok ? "  guardada copia " : "  FALLO copia ") + pz.n + " e=" + e);
            foreach (var f in feats) { m.ClearSelection2(true); f.Select2(false, 0); m.Extension.DeleteSelection2((int)swDeleteSelectionOptions_e.swDelete_Absorbed); }
            m.ForceRebuild3(false);
        }
        PB.Report("E2-C al final");
        if (m.GetSaveFlag()) Guardar(m);
        SW.App.CloseDoc(m.GetTitle());
    }

    // ================= v7.20: pieza de prueba del mecanismo (cubo aligerado) =================
    // Copia de CB-301C3 (cubo) sin lo que no hace falta para probar el prismático: lóbulos del eje J2 (lado de la torre), de la tapa del
    // AS5600 y de abajo. Queda la unión de dos cajas: el canal con sus paredes (x -150 … 13, y -22 … 36, z ±24) y el asiento del NEMA con
    // sus 4 insertos y el hueco del piñón (x -95 … -21, y 30 … 50, z ±33). Ventanas hexagonales con punta en x (se imprime parada sobre la
    // cara x = -150, sin soportes) en las paredes laterales, y una ventana de inspección del lado -z para ver el piñón y la cremallera.
    static double[] HexX(double xc, double yc, double hx, double hy)   // hexágono con puntas en ±x (lados a 45°: sin soportes con x vertical)
    {
        return V(xc - hx, yc, xc - hx + hy, yc - hy, xc + hx - hy, yc - hy, xc + hx, yc, xc + hx - hy, yc + hy, xc - hx + hy, yc + hy);
    }
    static void PruebaCubo()
    {
        var m = SW.Open(P(DIR, "CB-301C3_E2_Cremallera_Pieza_Cubo.SLDPRT")); m.Visible = true; Activar(m); PB.Use(m);
        PB.Report("Cubo");
        // ---- recorte: se quedan el canal con sus paredes (z ±24, y -22 … 36), el asiento del NEMA (x -95 … -21, y 30 … 50, z ±33)
        //      y el cubo de J2 (disco r 29 alrededor del eje J2 en (-80, 0), en todo el espesor: buje del 5840, cara contra el aro de
        //      la torre y asiento de la tapa del AS5600), para poder montar la pieza en el hombro y moverla con el 5840.
        const double RJ2 = 29, XJ2 = -80;
        double dx = Math.Sqrt(RJ2 * RJ2 - 22 * 22);
        // A) en todo z: abajo de y -22 (salvo el disco) y arriba de y 36 (salvo el asiento del NEMA)
        PB.Sketch('F');
        PB.Line(-160, -60, 20, -60); PB.Line(20, -60, 20, -22); PB.Line(20, -22, XJ2 + dx, -22);
        PB.Arc(XJ2, 0, XJ2 - dx, -22, XJ2 + dx, -22);
        PB.Line(XJ2 - dx, -22, -160, -22); PB.Line(-160, -22, -160, -60);
        PB.Rect(-160, 36, -95, 60); PB.Rect(-21, 36, 20, 60);
        PB.Extrude(-60, 120, true, "Prueba_quitar_arriba_abajo");
        // B) costados (|z| > 24), salvo el asiento del NEMA y el disco de J2
        PB.Sketch('F'); PB.Rect(-160, -60, 20, 60); PB.Rect(-95, 30, -21, 55); PB.Circle(XJ2, 0, 2 * RJ2); PB.Extrude(24, 40, true, "Prueba_quitar_lado_z+");
        PB.Sketch('F'); PB.Rect(-160, -60, 20, 60); PB.Rect(-95, 30, -21, 55); PB.Circle(XJ2, 0, 2 * RJ2); PB.Extrude(-24, -40, true, "Prueba_quitar_lado_z-");
        // C) el asiento del NEMA hasta z ±33
        PB.Sketch('F'); PB.Rect(-96, 30, -20, 56); PB.Extrude(33, 30, true, "Prueba_quitar_asiento_z+");
        PB.Sketch('F'); PB.Rect(-96, 30, -20, 56); PB.Extrude(-33, -30, true, "Prueba_quitar_asiento_z-");
        PB.Report("Cubo recortado");
        // ---- ventanas en las paredes laterales (atraviesan las dos paredes y el canal, en y -12 … 12; fuera del disco de J2)
        PB.Sketch('F');
        PB.Poly(HexX(-135, 0, 12, 12)); PB.Poly(HexX(-38, 0, 12, 12)); PB.Poly(HexX(-9, 0, 13, 12));
        PB.Extrude(-30, 60, true, "Prueba_ventanas_laterales");
        // ---- ventana de inspección del piñón y la cremallera (lado -z, solo la pared de al lado de la ranura: z -24 … -14)
        PB.Sketch('F'); PB.Poly(HexX(-58, 23, 18, 6)); PB.Extrude(-24.01, 10, true, "Prueba_ventana_inspeccion_pinon");
        PB.Report("Prueba del mecanismo");
        PB.PartColor(0.55, 0.75, 0.95);
        PB.Prop("Descripcion", "Pieza de prueba del mecanismo de cremallera: cubo de E2-C aligerado (con el cubo de J2 para montarlo en el 5840), con ventanas");
        PB.Prop("Notas", "Mismas medidas que CB-301C3 en el canal, la ranura de la cremallera, el asiento del NEMA (4 insertos M3 en x -83/-33, z +-25) y el hueco del pinon. Conserva el cubo de J2 (disco r 29: buje del 5840, cara contra la torre, asiento de la tapa del AS5600). No soporta carga de trabajo: para probar el montaje y mover J2 y J3 sin naranja. Imprimir parada sobre la cara x = -150, sin soportes.");
        int e = 0, w = 0;
        bool ok = m.Extension.SaveAs3(P(DIR, "CB-301C3P_Prueba_Mecanismo_Cremallera.SLDPRT"), 0, (int)swSaveAsOptions_e.swSaveAsOptions_Silent, null, null, ref e, ref w);
        Console.WriteLine((ok ? "guardada " : "FALLO ") + "CB-301C3P_Prueba_Mecanismo_Cremallera e=" + e);
        SW.App.CloseDoc(m.GetTitle());
    }
    // ensamblaje temporal (no se guarda): pieza de prueba + placa + NEMA + piñón + tubo impreso + cremalleras + brida + tapón; choques en q3 = 0, 170 y 340
    static void VerPrueba()
    {
        NuevoAsm();
        var pr = Add(P(DIR, "CB-301C3P_Prueba_Mecanismo_Cremallera.SLDPRT"), new Xf(), true);
        Add(P(H, "CB-306_Placa_Soporte_NEMA17_Prismatico.SLDPRT"), Xf.Tr(XMotor, YFace - 5, 0), true);
        Add(P(COM, "CB-505_Motor_NEMA17_Prismatico.SLDPRT"), Xf.Rows(V(0, -1, 0), V(1, 0, 0), V(0, 0, 1), V(XMotor, YFace - 491.5, 0)), true);
        Add(P(DIR, "CB-432C_Pinon_m1_18d.SLDPRT"), Xf.Tr(XMotor, YPin0, 0), true);
        var e3 = new List<Component2>();
        e3.Add(Add(P(DIR, "CB-401P1_Tubo_E3_Impreso_Trasero.SLDPRT"), new Xf(), false));
        e3.Add(Add(P(DIR, "CB-401P2_Tubo_E3_Impreso_Delantero.SLDPRT"), new Xf(), false));
        e3.Add(Add(P(J, "CB-402_Brida_E3_Herramienta.SLDPRT"), new Xf(), false));
        e3.Add(Add(P(J, "CB-403_Tapon_Trasero_Pinza_Correa.SLDPRT"), new Xf(), false));
        e3.Add(Add(P(DIR, "CB-431C_Cremallera_m1_58d.SLDPRT"), new Xf(), false));
        e3.Add(Add(P(DIR, "CB-431C_Cremallera_m1_58d.SLDPRT"), Xf.Tr(LTramo, 0, 0), false));
        var x0 = e3.Select(c => Xf.FromComp(c)).ToList();
        foreach (double q in new[] { 0.0, 170.0, 340.0 })
        {
            for (int i = 0; i < e3.Count; i++) e3[i].Transform2 = x0[i].Then(Xf.Tr(q, 0, 0)).ToMath();
            M.EditRebuild3();
            Console.WriteLine("  q3 = " + q); Choques();
        }
        // la placa del NEMA tiene que apoyar en la pieza (cara común) y sus 4 tornillos tienen que caer en material: distancia mínima
        Console.WriteLine("  caja de la pieza: " + SW.Box((double[])pr.GetBox(false, false)));
        int er = 0; SW.App.ActivateDoc3(M.GetTitle(), false, 0, ref er);
        M.ShowNamedView2("*Trimetric", -1); M.ViewZoomtofit2(); M.GraphicsRedraw2(); System.Threading.Thread.Sleep(800);
        int e = 0, w = 0; string img = Path.Combine(R, "06_Imagenes", "CB-301C3P_Prueba_Mecanismo_trimetric.png");
        Console.WriteLine((M.Extension.SaveAs3(img, 0, 1, null, null, ref e, ref w) ? "imagen " : "FALLO ") + img);
        SW.App.QuitDoc(M.GetTitle());
        foreach (var n in new[] { "CB-301C3P_Prueba_Mecanismo_Cremallera", "CB-401P1_Tubo_E3_Impreso_Trasero", "CB-401P2_Tubo_E3_Impreso_Delantero" })
        {
            var d = (ModelDoc2)SW.App.GetOpenDocumentByName(P(DIR, n + ".SLDPRT"));
            if (d != null && !d.GetSaveFlag()) SW.App.CloseDoc(d.GetTitle());
        }
    }

    // ================= v7.21: banco de prueba del piñón y la cremallera con el NEMA =================
    // Tramo corto de CB-301C3 (cubo) solo con el asiento del NEMA: x -95 … -21 (el largo del asiento, así la pieza es prismática en x y se
    // imprime parada sin soportes), y 5 … tope del asiento, z ±24 (paredes del canal) y ±33 (asiento). El canal del tubo se llena de y 5 a 15
    // (piso): la cremallera suelta apoya el pie en y 15, donde estaría la cara de arriba del tubo, y corre por su ranura de siempre. Así el
    // piñón engrana a la misma distancia que en el brazo. Lleva la placa CB-306, el NEMA y el piñón como en el brazo; sin J2 ni tubo.
    const string Banco = "CB-309C_Banco_Prueba_Pinon_Cremallera";
    const double BXa = -95, BXb = -21, BPiso = 5;
    static void PruebaPinon()
    {
        var m = SW.Open(P(DIR, "CB-301C3_E2_Cremallera_Pieza_Cubo.SLDPRT")); m.Visible = true; Activar(m); PB.Use(m);
        PB.Report("Cubo");
        // largo: solo el asiento del NEMA
        PB.Sketch('R'); PB.Rect(-80, -80, 80, 80); PB.Extrude(-200, 200 + BXa, true, "Banco_quitar_atras");
        PB.Sketch('R'); PB.Rect(-80, -80, 80, 80); PB.Extrude(BXb, 60, true, "Banco_quitar_adelante");
        // abajo del piso
        PB.Sketch('T'); PB.Rect(-200, -80, 60, 80); PB.Extrude(BPiso, -80, true, "Banco_quitar_abajo");
        // costados: paredes del canal hasta z ±24 abajo del asiento (y < 30); el asiento hasta z ±33
        PB.Sketch('F'); PB.Rect(-200, -80, 60, 30); PB.Extrude(24, 40, true, "Banco_quitar_lado_z+");
        PB.Sketch('F'); PB.Rect(-200, -80, 60, 30); PB.Extrude(-24, -40, true, "Banco_quitar_lado_z-");
        PB.Sketch('F'); PB.Rect(-200, 30, 60, 80); PB.Extrude(33, 30, true, "Banco_quitar_asiento_z+");
        PB.Sketch('F'); PB.Rect(-200, 30, 60, 80); PB.Extrude(-33, -30, true, "Banco_quitar_asiento_z-");
        PB.Report("Cubo recortado");
        // piso: llena el canal del tubo de y 5 a 15 (la cara de arriba del tubo está en y 15)
        PB.Sketch('R'); PB.Rect(-16, BPiso, 16, 15); PB.Extrude(BXa, BXb - BXa, false, "Banco_piso_cremallera");
        // paredes del canal enteras (z ±15.5 … ±24, y 5 … 30): tapa el hueco r 20 alrededor del eje J2, que parado pedía soporte
        PB.Sketch('R'); PB.Rect(15.5, BPiso, 24, 30); PB.Rect(-24, BPiso, -15.5, 30); PB.Extrude(BXa, BXb - BXa, false, "Banco_paredes_llenas");
        // v7.22: para montarlo en el adaptador del hombro CB-310C. Rebaje r 20.3 en la pared +z (z 21 … 24) para la espiga de la tapa
        // CB-303 (llega a z 22), y 4 agujeros de 4.2 × 7 desde abajo para insertos M3 (los M3 × 20 vienen del adaptador)
        PB.Sketch('F'); PB.Circle(-80, 0, 40.6); PB.Extrude(ZEsp, 3.1, true, "Banco_rebaje_espiga_tapa");
        PB.Sketch('T'); foreach (var t in TornBanco) PB.Circle(t[0], t[1], 4.2); PB.Extrude(BPiso - 0.01, 7, true, "Banco_insertos_M3_adaptador");
        PB.Report("Banco de prueba");
        PB.PartColor(0.55, 0.75, 0.95);
        PB.Prop("Descripcion", "Banco de prueba del pinon y la cremallera con el NEMA 17 (diseno con cremallera): tramo del cubo de E2-C con el asiento del NEMA y la ranura de la cremallera, con piso en lugar del tubo");
        PB.Prop("Notas", "Mismas medidas que CB-301C3 en el asiento del NEMA (placa CB-306, 4 insertos M3 en x -83/-33, z +-25), el hueco del pinon y la ranura de la cremallera. La cremallera CB-431C va suelta, apoyada en el piso (y 15 = cara de arriba del tubo). Imprimir parada sobre una de las caras de los extremos, sin soportes.");
        int e = 0, w = 0;
        bool ok = m.Extension.SaveAs3(P(DIR, Banco + ".SLDPRT"), 0, (int)swSaveAsOptions_e.swSaveAsOptions_Silent, null, null, ref e, ref w);
        Console.WriteLine((ok ? "guardada " : "FALLO ") + Banco + " e=" + e);
        SW.App.CloseDoc(m.GetTitle());
    }
    // ensamblaje temporal (no se guarda): banco + placa + NEMA + piñón + una cremallera en 3 posiciones (corridas en pasos enteros, así el
    // diente queda en fase como en el brazo): el piñón cerca del final de la cremallera, en el medio y cerca del principio
    static void VerPinon()
    {
        NuevoAsm();
        var pr = Add(P(DIR, Banco + ".SLDPRT"), new Xf(), true);
        Add(P(H, "CB-306_Placa_Soporte_NEMA17_Prismatico.SLDPRT"), Xf.Tr(XMotor, YFace - 5, 0), true);
        Add(P(COM, "CB-505_Motor_NEMA17_Prismatico.SLDPRT"), Xf.Rows(V(0, -1, 0), V(1, 0, 0), V(0, 0, 1), V(XMotor, YFace - 491.5, 0)), true);
        Add(P(DIR, "CB-432C_Pinon_m1_18d.SLDPRT"), Xf.Tr(XMotor, YPin0, 0), true);
        var cr = Add(P(DIR, "CB-431C_Cremallera_m1_58d.SLDPRT"), new Xf(), false);
        var x0 = Xf.FromComp(cr);
        foreach (int k in new[] { 59, 83, 107 })
        {
            double s = k * Math.PI * Mod;
            cr.Transform2 = x0.Then(Xf.Tr(s, 0, 0)).ToMath(); M.EditRebuild3();
            Console.WriteLine("  cremallera corrida " + s.ToString("0.0") + " (x " + (XCrem0 + s).ToString("0.0") + " … " + (XCrem0 + LTramo + s).ToString("0.0") + ")"); Choques();
        }
        Console.WriteLine("  caja del banco: " + SW.Box((double[])pr.GetBox(false, false)));
        cr.Transform2 = x0.Then(Xf.Tr(83 * Math.PI * Mod, 0, 0)).ToMath(); M.EditRebuild3();
        int er = 0; SW.App.ActivateDoc3(M.GetTitle(), false, 0, ref er);
        M.ShowNamedView2("*Trimetric", -1); M.ViewZoomtofit2(); M.GraphicsRedraw2(); System.Threading.Thread.Sleep(800);
        int e = 0, w = 0; string img = Path.Combine(R, "06_Imagenes", Banco + "_trimetric.png");
        Console.WriteLine((M.Extension.SaveAs3(img, 0, 1, null, null, ref e, ref w) ? "imagen " : "FALLO ") + img);
        SW.App.QuitDoc(M.GetTitle());
        var d = (ModelDoc2)SW.App.GetOpenDocumentByName(P(DIR, Banco + ".SLDPRT"));
        if (d != null && !d.GetSaveFlag()) SW.App.CloseDoc(d.GetTitle());
    }

    // ================= v7.22: adaptador del hombro para el banco de prueba =================
    // El banco CB-309C + este adaptador = el cubo de prueba en 2 impresiones. Copia de CB-301C3 recortada al disco r 29 alrededor de J2
    // con todo lo del eje J2: buje del 5840 (agujero en D del CB-305, del lado de la torre, -z) y cara y ventana de la tapa CB-303 (+z).
    // Arriba de y 5, entre z ±24.2, queda el lugar del banco (0.2 de juego por lado); del lado -z solo sube el buje (y 10.5, chaflán de 45°).
    // El canal del tubo se llena (no hay tubo) y abajo de la espiga de la tapa la ventana termina en un cono de 45°: se imprime con la cara
    // de la tapa (z 35) en la cama, sin soportes. Se une al banco con 4 × M3 × 20 desde abajo, a insertos en el piso del banco.
    const string Hombro = "CB-310C_Adaptador_Hombro_Banco_Prueba";
    static readonly double[][] TornBanco = { V(-91, 6), V(-91, -6), V(-62, 6), V(-62, -6) };   // (x, z) de los M3 banco ↔ adaptador
    const double ZEsp = 21.0;                                                                   // la espiga de la tapa CB-303 llega a z 22
    static void PruebaHombro()
    {
        var m = SW.Open(P(DIR, "CB-301C3_E2_Cremallera_Pieza_Cubo.SLDPRT")); m.Visible = true; Activar(m); PB.Use(m);
        PB.Report("Cubo");
        const double RJ2 = 29, XJ2 = -80;
        // 1) rellenos (antes de recortar al disco): canal del tubo y ventana del AS5600 debajo de la espiga
        PB.Sketch('R'); PB.Rect(-16, -16, 16, BPiso); PB.Extrude(-115, 70, false, "Adaptador_relleno_canal");
        PB.Sketch('F'); PB.Circle(XJ2, 0, 41); PB.Extrude(15, ZEsp - 15, false, "Adaptador_relleno_ventana");
        // 2) disco r 29 alrededor de J2
        PB.Sketch('F'); PB.Rect(-200, -80, 60, 80); PB.Circle(XJ2, 0, 2 * RJ2); PB.Extrude(-70, 140, true, "Adaptador_quitar_fuera_disco");
        // 3) cono de 45° debajo de la espiga (sin techo plano al imprimir con z 35 en la cama)
        PB.Sketch('F'); PB.Circle(XJ2, 0, 40.6); PB.ExtrudeDraft(ZEsp + 0.01, -19, true, "Adaptador_cono_ventana", 45, false);
        // 4) lugar del banco: arriba de y 5 entre z ±24.2; del lado -z queda el buje hasta y 10.5 con chaflán de 45°
        PB.Sketch('R'); PB.Poly(V(24.2, BPiso, 24.2, 60, -70, 60, -70, 10.5, -29.7, 10.5, -24.2, BPiso)); PB.Extrude(-120, 80, true, "Adaptador_lugar_banco");
        PB.Report("Adaptador recortado");
        // 5) 4 × M3 × 20 desde abajo: paso Ø3.4 de y -10 a 5, cabeza en un agujero Ø6.5 abierto abajo
        PB.Sketch('T'); foreach (var t in TornBanco) PB.Circle(t[0], t[1], 3.4); PB.Extrude(BPiso + 1, -60, true, "Adaptador_agujeros_M3");
        PB.Sketch('T'); foreach (var t in TornBanco) PB.Circle(t[0], t[1], 6.5); PB.Extrude(-10, -50, true, "Adaptador_cabezas_M3");
        PB.Report("Adaptador del hombro");
        PB.PartColor(0.6, 0.85, 0.6);
        PB.Prop("Descripcion", "Adaptador del hombro para el banco de prueba CB-309C (diseno con cremallera): cubo de J2 de E2-C (buje del 5840, cara y ventana de la tapa CB-303) con el lugar del banco");
        PB.Prop("Notas", "Copia de CB-301C3 recortada al disco r 29 alrededor de J2 (-80, 0). El banco apoya en y 5 entre z +-24.2 y se atornilla con 4 x M3 x 20 desde abajo a insertos M3 en su piso, en (x, z) = (-91, +-6) y (-62, +-6). Canal del tubo lleno. Imprimir con la cara de la tapa (z 35) en la cama, sin soportes.");
        int e = 0, w = 0;
        bool ok = m.Extension.SaveAs3(P(DIR, Hombro + ".SLDPRT"), 0, (int)swSaveAsOptions_e.swSaveAsOptions_Silent, null, null, ref e, ref w);
        Console.WriteLine((ok ? "guardada " : "FALLO ") + Hombro + " e=" + e);
        SW.App.CloseDoc(m.GetTitle());
    }
    // ensamblaje temporal (no se guarda): adaptador + banco + buje, eje del 5840, tapa con el AS5600 y el switch de J2 + placa, NEMA, piñón y cremallera
    static void VerHombro()
    {
        NuevoAsm();
        var ad = Add(P(DIR, Hombro + ".SLDPRT"), new Xf(), true);
        var bn = Add(P(DIR, Banco + ".SLDPRT"), new Xf(), true);
        Add(P(H, "CB-305_Buje_D8_Hombro.SLDPRT"), new Xf(), true);
        Add(P(COM, "CB-506_Eje_Salida_5840_D8.SLDPRT"), new Xf(), true);
        Add(P(H, "CB-303_Tapa_E2_Soporte_AS5600.SLDPRT"), new Xf(), true);
        Add(P(COM, Path.Combine("Electronica", "CB-503_Modulo_AS5600.SLDPRT")), Xf.Rows(V(1, 0, 0), V(0, 0, 1), V(0, -1, 0), V(-91.192, -11.658, 39.417)), true);
        Add(P(COM, Path.Combine("Electronica", "CB-516_Microswitch_Palanca_19.8x6.4.SLDPRT")), Xf.Rows(V(-0.7278, -0.6859, 0), V(0.6857, -0.7277, 0), V(0, 0, 1), V(-109.485, 5.042, 49.246)), true);
        Add(P(H, "CB-306_Placa_Soporte_NEMA17_Prismatico.SLDPRT"), Xf.Tr(XMotor, YFace - 5, 0), true);
        Add(P(COM, "CB-505_Motor_NEMA17_Prismatico.SLDPRT"), Xf.Rows(V(0, -1, 0), V(1, 0, 0), V(0, 0, 1), V(XMotor, YFace - 491.5, 0)), true);
        Add(P(DIR, "CB-432C_Pinon_m1_18d.SLDPRT"), Xf.Tr(XMotor, YPin0, 0), true);
        var cr = Add(P(DIR, "CB-431C_Cremallera_m1_58d.SLDPRT"), Xf.Tr(83 * Math.PI * Mod, 0, 0), true);
        M.EditRebuild3();
        Choques();
        Console.WriteLine("  caja del adaptador: " + SW.Box((double[])ad.GetBox(false, false)));
        int er = 0; SW.App.ActivateDoc3(M.GetTitle(), false, 0, ref er);
        foreach (var v in new[] { "*Trimetric", "*Dimetric" })
        {
            M.ShowNamedView2(v, -1); M.ViewZoomtofit2(); M.GraphicsRedraw2(); System.Threading.Thread.Sleep(800);
            int e = 0, w = 0; string img = Path.Combine(R, "06_Imagenes", Hombro + "_" + v.Trim('*').ToLower() + ".png");
            Console.WriteLine((M.Extension.SaveAs3(img, 0, 1, null, null, ref e, ref w) ? "imagen " : "FALLO ") + img);
        }
        SW.App.QuitDoc(M.GetTitle());
        foreach (var n in new[] { Hombro, Banco })
        {
            var d = (ModelDoc2)SW.App.GetOpenDocumentByName(P(DIR, n + ".SLDPRT"));
            if (d != null && !d.GetSaveFlag()) SW.App.CloseDoc(d.GetTitle());
        }
    }

    // imagen de las piezas separadas (ensamblaje temporal, no se guarda)
    static void FotoPiezas()
    {
        NuevoAsm();
        Add(P(DIR, "CB-301C1_E2_Cremallera_Pieza_Trasera.SLDPRT"), Xf.Tr(-60, 0, 0), true);
        Add(P(DIR, "CB-301C2_E2_Cremallera_Pieza_Media.SLDPRT"), Xf.Tr(-30, 0, 0), true);
        Add(P(DIR, "CB-301C3_E2_Cremallera_Pieza_Cubo.SLDPRT"), new Xf(), true);
        Add(P(DIR, "CB-401P1_Tubo_E3_Impreso_Trasero.SLDPRT"), Xf.Tr(-60, 0, 110), true);
        Add(P(DIR, "CB-401P2_Tubo_E3_Impreso_Delantero.SLDPRT"), Xf.Tr(-20, 0, 110), true);
        Add(P(DIR, "CB-308C_Placa_Union_E2.SLDPRT"), PlacaXf(CortesE2[0], 1).Then(Xf.Tr(-45, 0, 25)), true);
        Add(P(DIR, "CB-308C_Placa_Union_E2.SLDPRT"), PlacaXf(CortesE2[1], 1).Then(Xf.Tr(-15, 0, 25)), true);
        Add(P(DIR, "CB-308C_Placa_Union_E2.SLDPRT"), PlacaXf(CortesE2[0], -1).Then(Xf.Tr(-45, 0, -25)), true);
        Add(P(DIR, "CB-308C_Placa_Union_E2.SLDPRT"), PlacaXf(CortesE2[1], -1).Then(Xf.Tr(-15, 0, -25)), true);
        M.EditRebuild3(); int er = 0; SW.App.ActivateDoc3(M.GetTitle(), false, 0, ref er);
        foreach (var v in new[] { "*Trimetric", "*Isometric" })
        {
            M.ShowNamedView2(v, -1); M.ViewZoomtofit2(); M.GraphicsRedraw2(); System.Threading.Thread.Sleep(800);
            int e = 0, w = 0; string o = Path.Combine(R, "06_Imagenes", "CB-301C_piezas_impresas_" + v.Trim('*').ToLower() + ".png");
            Console.WriteLine((M.Extension.SaveAs3(o, 0, 1, null, null, ref e, ref w) ? "imagen " : "FALLO ") + o);
        }
        SW.App.QuitDoc(M.GetTitle());
        // Add() abre cada pieza aparte: cerrarlas para no dejarlas bloqueadas
        foreach (var n in new[] { "CB-301C1_E2_Cremallera_Pieza_Trasera", "CB-301C2_E2_Cremallera_Pieza_Media", "CB-301C3_E2_Cremallera_Pieza_Cubo",
                                   "CB-401P1_Tubo_E3_Impreso_Trasero", "CB-401P2_Tubo_E3_Impreso_Delantero", "CB-308C_Placa_Union_E2" })
        {
            var d = (ModelDoc2)SW.App.GetOpenDocumentByName(P(DIR, n + ".SLDPRT"));
            if (d != null && !d.GetSaveFlag()) SW.App.CloseDoc(d.GetTitle());
        }
    }

    // Ensamblaje temporal (no se guarda): CB-300C en el marco de E2 + tubo impreso, brida, tapón y cremalleras; choques en q3 = 0, 170 y 340
    static void VerTuboImpreso()
    {
        NuevoAsm();
        var h = Add(Q(H300C), new Xf(), false);
        M.EditRebuild3();
        var e2 = ((object[])h.GetChildren()).Cast<Component2>().First(c => c.Name2.Contains("CB-301C"));
        h.Transform2 = Xf.FromComp(e2).Inv().ToMath(); M.EditRebuild3();
        Console.WriteLine("  E2-C en el ensamblaje: " + Xf.FromComp(e2));
        var e3 = new List<Component2>();
        e3.Add(Add(P(DIR, "CB-401P1_Tubo_E3_Impreso_Trasero.SLDPRT"), new Xf(), false));
        e3.Add(Add(P(DIR, "CB-401P2_Tubo_E3_Impreso_Delantero.SLDPRT"), new Xf(), false));
        e3.Add(Add(P(J, "CB-402_Brida_E3_Herramienta.SLDPRT"), new Xf(), false));
        e3.Add(Add(P(J, "CB-403_Tapon_Trasero_Pinza_Correa.SLDPRT"), new Xf(), false));
        e3.Add(Add(P(DIR, "CB-431C_Cremallera_m1_58d.SLDPRT"), new Xf(), false));
        e3.Add(Add(P(DIR, "CB-431C_Cremallera_m1_58d.SLDPRT"), Xf.Tr(LTramo, 0, 0), false));
        if (File.Exists(P(DIR, "CB-308C_Placa_Union_E2.SLDPRT")))
            foreach (var c in CortesE2) foreach (var lado in new[] { 1.0, -1.0 }) Add(P(DIR, "CB-308C_Placa_Union_E2.SLDPRT"), PlacaXf(c, lado), true);
        var x0 = e3.Select(c => Xf.FromComp(c)).ToList();
        foreach (double q in new[] { 0.0, 170.0, 340.0 })
        {
            for (int i = 0; i < e3.Count; i++) e3[i].Transform2 = x0[i].Then(Xf.Tr(q, 0, 0)).ToMath();
            M.EditRebuild3();
            Console.WriteLine("  q3 = " + q); Choques();
        }
        SW.App.QuitDoc(M.GetTitle());
    }

    // ================= v7.23: unión del 5840 con E2 (buje a presión + M4) =================
    // Antes: el cubo de E2 tenía un cuello fino (D12.4 en D, pared de 1.6) con el buje CB-305 pegado adentro, y nada frenaba a E2 hacia afuera del eje.
    // Eje J2 = z en (x -80, y 0). Eje del 5840 (CB-506): D8 con el plano del lado +x a 3.0 del centro, de z -52 (cara del buje del motor) a -37 (punta).
    // Torre CB-210 (ya impresa, no se toca): aro D44/D56 de z -35 a -43.4, agujero D32 hasta -53.2 y asiento D18.3 del buje del motor.
    // Buje CB-311C: doble D de D17.6 (planos en y ±6.8: pasa por el asiento D18.3 junto con el motor), agujero en D a presión hasta la punta del eje,
    // tuerca M4 justo arriba de la punta (entra por una ranura lateral) y tapa con paso D4.5 hasta z -30. Piloto D2.5 para un prisionero M3 opcional
    // sobre el plano del eje (z -44), que solo se aprieta con el motor fuera de la torre.
    // E2: relleno D29 del cuello viejo (z -51.5 … -21), asiento doble D de D17.8 (planos ±6.9) hasta z -30, paso D4.5 hasta el canal y cajeado D8
    // para la cabeza de 1 M4 x 14 (apoya en z -22.3; se mete por la ventana del AS5600, antes de la tapa y del tubo).
    const double XEJ2 = -80, ZBujeAb = -50.8, ZBujeAr = -30, ZPuntaEje = -37, ZTuercaAr = -33.6, ZApoyoM4 = -22.3;
    const string Buje = "CB-311C_Buje_Eje_5840_E2";
    static string E2C3 = Path.Combine(DIR, "CB-301C3_E2_Cremallera_Pieza_Cubo.SLDPRT");
    static void DobleD(double ca, double cb, double d, double f)   // círculo de diámetro d con dos planos en b = cb ± f
    {
        double r = d / 2, h = Math.Sqrt(r * r - f * f);
        PB.Line(ca + h, cb + f, ca - h, cb + f); PB.Arc(ca, cb, ca - h, cb + f, ca - h, cb - f);
        PB.Line(ca - h, cb - f, ca + h, cb - f); PB.Arc(ca, cb, ca + h, cb - f, ca + h, cb + f);
    }
    static void HexX(double ca, double cb, double af)   // hexágono con puntas en ±a (planos en b = cb ± af/2)
    {
        double r = af / Math.Sqrt(3); var q = new double[12];
        for (int i = 0; i < 6; i++) { double t = i * Math.PI / 3; q[2 * i] = ca + r * Math.Cos(t); q[2 * i + 1] = cb + r * Math.Sin(t); }
        PB.Poly(q);
    }
    static void Buje311()
    {
        if (File.Exists(P(DIR, Buje + ".SLDPRT"))) { Console.WriteLine("ya existe " + Buje); return; }
        PB.NewPart();
        PB.Sketch('F'); DobleD(XEJ2, 0, 17.6, 6.8); PB.Extrude(ZBujeAb, ZBujeAr - ZBujeAb, false, "Buje_doble_D_17.6");
        PB.Sketch('F'); PB.DShape(XEJ2, 0, 8.05, 3.0); PB.Extrude(ZBujeAb - 0.5, ZPuntaEje - ZBujeAb + 0.5, true, "Agujero_D8_a_presion");
        PB.Sketch('F'); PB.Circle(XEJ2, 0, 8.6); PB.Extrude(ZBujeAb - 0.5, 2.5, true, "Entrada_D8.6");
        PB.Sketch('F'); HexX(XEJ2, 0, 7.2); PB.Extrude(ZPuntaEje - 0.1, ZTuercaAr - ZPuntaEje + 0.1, true, "Alojamiento_tuerca_M4");
        PB.Sketch('F'); PB.Rect(XEJ2 - 10, -3.65, XEJ2, 3.65); PB.Extrude(ZPuntaEje - 0.1, ZTuercaAr - ZPuntaEje + 0.1, true, "Ranura_tuerca_M4");
        PB.Sketch('F'); PB.Circle(XEJ2, 0, 4.5); PB.Extrude(ZTuercaAr - 0.1, ZBujeAr - ZTuercaAr + 0.6, true, "Paso_M4");
        PB.Sketch('R'); PB.Circle(-44, 0, 2.5); PB.Extrude(XEJ2 + 2.9, 6.5, true, "Piloto_prisionero_M3_opcional");
        PB.PartColor(0.2, 0.55, 0.9);
        PB.Prop("Descripcion", "Buje del eje del motor del hombro (5840) para E2 del diseno con cremallera: a presion en el eje D8; E2 se calza encima y se aprieta con 1 M4 x 14 a la tuerca del buje");
        PB.Prop("Material", "PETG, 100 % de relleno; imprimir parado con la tapa (la cara del agujero chico) sobre la cama");
        PB.Prop("Notas", "v7.23, coordenadas de E2 (eje J2 en x -80, y 0). Doble D de 17.6 (planos a 13.6): pasa por el asiento D18.3 de la torre junto con el motor. Agujero en D (D8.05, plano a 3.0 del centro, del lado +x) a presion hasta la punta del eje; tuerca M4 arriba de la punta (ranura lateral); piloto D2.5 opcional para un prisionero M3 sobre el plano del eje (z -44), solo con el motor fuera de la torre. Reemplaza a CB-305 en el diseno con cremallera.");
        PB.Report("Buje"); PB.Save(P(DIR, Buje + ".SLDPRT")); SW.App.CloseDoc(PB.M.GetTitle());
    }
    static void JuntaJ2(ModelDoc2 m)
    {
        if (((PartDoc)m).FeatureByName("CB_v723_Asiento_buje_doble_D") != null) { Console.WriteLine("  ya tiene la union nueva: " + m.GetTitle()); return; }
        PB.Use(m); PB.Report(m.GetTitle() + " antes");
        PB.Sketch('F'); PB.Circle(XEJ2, 0, 29); PB.Extrude(-51.5, 30.5, false, "CB_v723_Relleno_cuello_J2");
        PB.Sketch('F'); DobleD(XEJ2, 0, 17.8, 6.9); PB.Extrude(-53, 23, true, "CB_v723_Asiento_buje_doble_D");
        PB.Sketch('F'); PB.Circle(XEJ2, 0, 4.5); PB.Extrude(-30.5, 20.5, true, "CB_v723_Paso_M4");
        PB.Sketch('F'); PB.Circle(XEJ2, 0, 8); PB.Extrude(ZApoyoM4, -10 - ZApoyoM4, true, "CB_v723_Cajeado_cabeza_M4");
        PB.Report(m.GetTitle() + " despues");
    }
    static ModelDoc2 AbrirOculto(string rel)
    {
        int e = 0, w = 0, t = rel.ToUpper().EndsWith(".SLDASM") ? (int)swDocumentTypes_e.swDocASSEMBLY : (int)swDocumentTypes_e.swDocPART;
        SW.App.DocumentVisible(false, t);
        ModelDoc2 m;
        try { m = (ModelDoc2)SW.App.OpenDoc6(Q(rel), t, (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref e, ref w); }
        finally { SW.App.DocumentVisible(true, t); }
        if (m == null) throw new Exception("no abre " + rel + " e=" + e);
        Console.WriteLine("abierto sin ventana " + Path.GetFileName(rel) + " e=" + e + " w=" + w);
        return m;
    }
    static Component2 AddOculto(ModelDoc2 m, string path, Xf x)   // AddComponents3 funciona con el ensamblaje sin ventana (AddComponent5 no)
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
        Console.WriteLine("  + " + c.Name2);
        return c;
    }
    static void UnionJ2()
    {
        Buje311();
        foreach (var f in new[] { E2C_, E2C3 })
        {
            if (SW.App.GetOpenDocumentByName(Q(f)) != null) throw new Exception("esta abierto en SolidWorks: " + f);
            var m = SW.Open(Q(f)); m.Visible = true; Activar(m);
            JuntaJ2(m);
            PB.Prop("Union_J2", "v7.23: buje CB-311C a presion en el eje del 5840 (doble D de 17.6) y 1 M4 x 14 desde el canal a la tuerca del buje; reemplaza el cuello en D con CB-305.");
            Guardar(m); SW.App.CloseDoc(m.GetTitle());
        }
        // CB-300C: CB-305 -> CB-311C (las dos piezas en coordenadas de E2, fijas en la identidad)
        var a = AbrirOculto(H300C);
        foreach (var c in Comps(a).Where(c => c.Name2.StartsWith("CB-305")).ToList()) { a.ClearSelection2(true); c.Select4(false, null, false); a.Extension.DeleteSelection2(0); Console.WriteLine("  saco " + c.Name2); }
        // CB-300C no está en el marco de E2: el buje va con la transformación de CB-301C
        var xe2 = Xf.FromComp(Comps(a).First(c => c.Name2.StartsWith("CB-301")));
        var bj = Comps(a).FirstOrDefault(c => c.Name2.StartsWith("CB-311C"));
        if (bj == null) AddOculto(a, P(DIR, Buje + ".SLDPRT"), xe2); else bj.Transform2 = xe2.ToMath();
        Guardar(a); SW.App.CloseDoc(a.GetTitle());
    }
    static void ArreglarBuje(string asm)
    {
        var a = AbrirOculto(asm);
        var xe2 = Xf.FromComp(Comps(a).First(c => c.Name2.StartsWith("CB-301")));
        var bj = Comps(a).First(c => c.Name2.StartsWith("CB-311C"));
        bj.Transform2 = xe2.ToMath(); a.EditRebuild3();
        Console.WriteLine("  buje relativo a E2: " + Xf.FromComp(bj).Then(xe2.Inv()));
        Guardar(a); SW.App.CloseDoc(a.GetTitle());
    }

    // ================= v7.23: diseño con cremallera para el tubo de aluminio de 31.75 x 31.75 x 1.5 (1 1/4") =================
    // La cara de arriba del tubo queda en y 15, como con el de 30: cremallera, piñón, NEMA, placa CB-306 e insertos no cambian.
    // El canal crece hacia abajo y a los costados (z ±16.375, y -17.25 … 15.5: 0.5 de juego por lado) y el tubo queda centrado en (y -0.875, z 0).
    // Brida CB-402T: la placa sigue centrada en el eje (la herramienta no se mueve) y el tapón de 28.5 (chaflanes de 1) se corre -0.875.
    // Tapón trasero CB-403T sin la pinza de la correa de la variante A. Las piezas de E2 se unen igual (placas CB-308C).
    const string DT = "15_Cremallera_Tubo_31.75";
    const double TLado = 31.75, TGrosor = 1.5, TYc = 15 - TLado / 2, TCz = TLado / 2 + 0.5, TCy0 = TYc - TLado / 2 - 0.5, TCy1 = 15.5, TTapon = TLado - 2 * TGrosor - 0.25;
    static string E2T = Path.Combine(DT, "CB-301T_Eslabon_E2_Tubo31.75.SLDPRT"), TuboC = Path.Combine(J, "CB-401_Tubo_E3_Aluminio_30x30x2.SLDPRT"),
                  BridaC = Path.Combine(J, "CB-402_Brida_E3_Herramienta.SLDPRT"), TaponC = Path.Combine(J, "CB-403_Tapon_Trasero_Pinza_Correa.SLDPRT"),
                  TuboT = Path.Combine(DT, "CB-401T_Tubo_E3_Aluminio_31.75x1.5.SLDPRT"), BridaT = Path.Combine(DT, "CB-402T_Brida_E3_Tubo31.75.SLDPRT"),
                  TaponT = Path.Combine(DT, "CB-403T_Tapon_Trasero_Tubo31.75.SLDPRT"),
                  H300T = Path.Combine(DT, "CB-300T_Hombro_E2_Tubo31.75.SLDASM"), P400T = Path.Combine(DT, "CB-400T_Prismatico_E3_Tubo31.75.SLDASM"),
                  TOP_T = "CB-000T_CitriBot_Cremallera_Tubo31.75.SLDASM";
    static void PerfilTapon()   // boceto 'R': cuadrado de TTapon con chaflanes de 1 (radio de adentro del tubo), centrado en (z 0, y TYc)
    {
        double s = TTapon / 2, c = 1, yc = TYc;
        PB.Poly(-s + c, yc - s, s - c, yc - s, s, yc - s + c, s, yc + s - c, s - c, yc + s, -s + c, yc + s, -s, yc + s - c, -s, yc - s + c);
    }
    static void Borrar(ModelDoc2 m, string n)
    {
        var f = (Feature)((PartDoc)m).FeatureByName(n); if (f == null) { Console.WriteLine("  (no esta " + n + ")"); return; }
        m.ClearSelection2(true); f.Select2(false, 0); m.Extension.DeleteSelection2((int)swDeleteSelectionOptions_e.swDelete_Absorbed);
        Console.WriteLine("  borrado " + n);
    }
    static void PiezasT()
    {
        Directory.CreateDirectory(Path.Combine(R, DT));
        // 1) E2 entero (copia de CB-301C, que ya tiene la unión nueva del 5840) con el canal del tubo de 31.75 y sus rebajes en las uniones
        Copiar(E2C_, E2T);
        var m = SW.Open(Q(E2T)); m.Visible = true; Activar(m); PB.Use(m); PB.Report("E2-T antes");
        PB.Sketch('R'); PB.Rect(-TCz, TCy0, TCz, TCy1); PB.Extrude(-452, 480, true, "CB_T_Canal_31.75");
        foreach (var c in CortesE2) { PB.Sketch('R'); PB.Rect(-TCz - 0.7, TCy0 - 0.7, TCz + 0.7, TCy1 + 0.7); PB.Extrude(c - 1, 2, true, "CB_T_Rebaje_canal_union_x" + (int)c); }
        PB.Prop("Descripcion", "Eslabon E2 del diseno con cremallera para el tubo de aluminio de 31.75 x 31.75 x 1.5 (1 1/4 pulgada)");
        PB.Prop("Notas", "v7.23: copia de CB-301C con el canal de 32.75 x 32.75 (z +-16.375, y -17.25 .. 15.5): la cara de arriba del tubo queda en y 15 como con el de 30, asi la cremallera, el pinon, el NEMA y la placa no cambian. Se imprime en 3 piezas (CB-301T1/T2/T3) unidas con las placas CB-308C.");
        PB.Report("E2-T despues"); Guardar(m);
        var piezas = new[] {
            new { n = "CB-301T1_E2_Tubo31.75_Pieza_Trasera", x0 = -457.0, x1 = CortesE2[0] },
            new { n = "CB-301T2_E2_Tubo31.75_Pieza_Media", x0 = CortesE2[0], x1 = CortesE2[1] },
            new { n = "CB-301T3_E2_Tubo31.75_Pieza_Cubo", x0 = CortesE2[1], x1 = 13.0 } };
        foreach (var pz in piezas)
        {
            var feats = new List<Feature>();
            if (pz.x0 > -456) { PB.Sketch('R'); PB.Rect(-80, -80, 80, 80); feats.Add(PB.Extrude(-480, pz.x0 + 480, true, "Quitar_atras")); }
            if (pz.x1 < 12) { PB.Sketch('R'); PB.Rect(-80, -80, 80, 80); feats.Add(PB.Extrude(pz.x1, 40 - pz.x1, true, "Quitar_adelante")); }
            m.ForceRebuild3(false);
            PB.Report(pz.n);
            int e = 0, w = 0;
            bool ok = m.Extension.SaveAs3(P(DT, pz.n + ".SLDPRT"), 0, (int)swSaveAsOptions_e.swSaveAsOptions_Silent | (int)swSaveAsOptions_e.swSaveAsOptions_Copy, null, null, ref e, ref w);
            Console.WriteLine((ok ? "  guardada copia " : "  FALLO copia ") + pz.n + " e=" + e);
            foreach (var f in feats) { m.ClearSelection2(true); f.Select2(false, 0); m.Extension.DeleteSelection2((int)swDeleteSelectionOptions_e.swDelete_Absorbed); }
            m.ForceRebuild3(false);
        }
        PB.Report("E2-T al final");
        if (m.GetSaveFlag()) Guardar(m);
        SW.App.CloseDoc(m.GetTitle());
        // 2) tubo de aluminio CB-401T: copia de CB-401 (conserva SR3) con el perfil nuevo
        Copiar(TuboC, TuboT);
        m = SW.Open(Q(TuboT)); m.Visible = true; Activar(m); PB.Use(m); PB.Report("Tubo antes");
        PB.Sketch('R'); PB.Rect(-TLado / 2, TYc - TLado / 2, TLado / 2, TYc + TLado / 2); PB.Extrude(-425, 440, false, "CB_T_Tubo_31.75");
        PB.Sketch('R'); PB.Rect(-TLado / 2 + TGrosor, TYc - TLado / 2 + TGrosor, TLado / 2 - TGrosor, TYc + TLado / 2 - TGrosor); PB.Extrude(-426, 442, true, "CB_T_Hueco_28.75");
        PB.Sketch('T'); PB.Circle(XFlIn - 10, 0, 3.2); PB.Circle(-415, 0, 3.2); PB.Extrude(-20, 40, true, "CB_T_Agujeros_pasadores_D3.2");
        PB.Prop("Descripcion", "Eslabon E3 (cremallera): tubo cuadrado de aluminio 31.75 x 31.75 x 1.5 (1 1/4 pulgada), largo 440 mm");
        PB.Prop("Notas", "v7.23, copia de CB-401: coordenadas de E2, J3 retraido, x -425 .. 15, centrado en y -0.875 (la cara de arriba en y 15, como el de 30). Desliza en el canal de 32.75 x 32.75 de CB-301T. 2 agujeros D3.2 de arriba hacia abajo a 10 mm de cada punta (pasadores de la brida y del tapon).");
        PB.Report("Tubo despues"); Guardar(m); SW.App.CloseDoc(m.GetTitle());
        // 3) brida CB-402T: la placa no cambia; tapón nuevo de 28.5 corrido -0.875
        Copiar(BridaC, BridaT);
        m = SW.Open(Q(BridaT)); m.Visible = true; Activar(m); Borrar(m, "Agujero_M3_tubo"); m.ForceRebuild3(false); PB.Use(m); PB.Report("Brida antes");
        PB.Sketch('R'); PerfilTapon(); PB.Extrude(XFlIn - 20, 20, false, "CB_T_Tapon_28.5_en_el_tubo");
        PB.Sketch('T'); PB.Circle(XFlIn - 10, 0, 3.2); PB.Extrude(-20, 40, true, "CB_T_Agujero_pasador_D3.2");
        PB.Prop("Descripcion", "Brida del extremo de E3 para la herramienta, con tapon para el tubo de 31.75 x 31.75 x 1.5");
        PB.Prop("Notas", "v7.23, copia de CB-402: la placa de 80 x 80 x 10 sigue centrada en el eje del prismatico (la herramienta no se mueve); el tapon de 28.5 x 20 (chaflanes de 1) va centrado en el tubo, 0.875 mas abajo. Pegado con epoxi + pasador D3 de arriba hacia abajo a 10 mm de la punta del tubo.");
        PB.Report("Brida despues"); Guardar(m); SW.App.CloseDoc(m.GetTitle());
        // 4) tapón trasero CB-403T, sin la pinza de la correa (de la variante A)
        Copiar(TaponC, TaponT);
        m = SW.Open(Q(TaponT)); m.Visible = true; Activar(m);
        foreach (var n in new[] { "Agujero_M3_tubo", "Ranura_correa_1.8", "Pinza_correa", "Tapa_30x30x5" }) Borrar(m, n);
        m.ForceRebuild3(false); PB.Use(m); PB.Report("Tapon antes");
        PB.Sketch('R'); PerfilTapon(); PB.Extrude(-425, 20, false, "CB_T_Tapon_28.5");
        PB.Sketch('R'); PB.Rect(-TLado / 2 + 0.1, TYc - TLado / 2 + 0.1, TLado / 2 - 0.1, TYc + TLado / 2 - 0.1); PB.Extrude(-430, 5, false, "CB_T_Tapa_31.55x5");
        PB.Sketch('T'); PB.Circle(-415, 0, 3.2); PB.Extrude(-20, 40, true, "CB_T_Agujero_pasador_D3.2");
        PB.Prop("Descripcion", "Tapon trasero del tubo de E3 de 31.75 x 31.75 x 1.5: aprieta el final de carrera de J3");
        PB.Prop("Notas", "v7.23, copia de CB-403 sin la pinza de la correa (venia de la variante A). Tapon de 28.5 x 20 (chaflanes de 1) y tapa de 31.55 x 5, centrados en el tubo (y -0.875). Pegado con epoxi + pasador D3 de arriba hacia abajo a 10 mm de la punta.");
        PB.Report("Tapon despues"); Guardar(m); SW.App.CloseDoc(m.GetTitle());
    }
    // CB-300T / CB-400T / CB-000T: copias de los de la cremallera con las piezas nuevas (los archivos tienen que estar cerrados)
    static void AsmT()
    {
        Copiar(H300C, H300T); Copiar(P400C, P400T); Copiar(TOP_C, TOP_T);
        Ref(H300T, E2C_, E2T);
        Ref(P400T, TuboC, TuboT); Ref(P400T, BridaC, BridaT); Ref(P400T, TaponC, TaponT);
        Ref(TOP_T, H300C, H300T); Ref(TOP_T, P400C, P400T);
        // la escuadra CB-307, el switch de J3 y sus 2 tornillos bajan 1.75 (el piso del canal pasa de y -15.5 a -17.25)
        var a = AbrirOculto(H300T); M = a; A = (AssemblyDoc)a;
        // CB-300C no está en el marco de E2: se mueve en coordenadas de E2 (relativo a CB-301T)
        var xe2 = Xf.FromComp(Comps(a).First(c => c.Name2.StartsWith("CB-301")));
        foreach (var c in Comps(a).Where(c => c.Name2.StartsWith("CB-307") || c.Name2.StartsWith("HW_M2x10") || (c.Name2.StartsWith("CB-516") && Xf.FromComp(c).Then(xe2.Inv()).T[0] < -400)).ToList())
        { c.Transform2 = Xf.FromComp(c).Then(xe2.Inv()).Then(Xf.Tr(0, TCy0 + 15.5, 0)).Then(xe2).ToMath(); Console.WriteLine("  bajo " + c.Name2 + ": " + Xf.FromComp(c).Then(xe2.Inv())); }
        Desc("Hombro E2 del diseno con cremallera para el tubo de 31.75 x 1.5: CB-300C con CB-301T; la escuadra y el switch de J3 van 1.75 mm mas abajo (piso del canal en y -17.25).");
        Guardar(a); SW.App.CloseDoc(a.GetTitle());
    }
    // Ensamblaje temporal (no se guarda) en el marco de E2: CB-300C o CB-300T + torre + 5840 (como en CB-000C) + tubo, brida, tapón, cremalleras y placas de unión;
    // choques con q3 = 0, 170 y 340
    static readonly Xf XTorre = Xf.Rows(V(0.05509, 0.998481, 0), V(0, 0, -1), V(-0.998481, 0.05509, 0), V(-177.067773, -185.10466, 138));
    static readonly Xf X5840 = Xf.Rows(V(0.998481, -0.05509, 0), V(0.05509, 0.998481, 0), V(0, 0, 1), V(-80, 0, -54.999961));
    static void VerT(string v)
    {
        bool t = v == "T";
        NuevoAsm();
        var h = Add(Q(t ? H300T : H300C), new Xf(), false);
        M.EditRebuild3();
        var e2 = ((object[])h.GetChildren()).Cast<Component2>().First(c => c.Name2.Contains("CB-301"));
        h.Transform2 = Xf.FromComp(e2).Inv().ToMath(); M.EditRebuild3();
        Console.WriteLine("  E2 en el ensamblaje: " + Xf.FromComp(e2) + "  " + e2.GetPathName());
        Add(P("02_Cintura_J1", "CB-210_Torre_Cintura_2M1D_mod.SLDPRT"), XTorre, true);
        Add(P(COM, "CB-502_Motor_Sinfin_5840-36ZY.SLDPRT"), X5840, true);
        var e3 = new List<Component2>();
        e3.Add(Add(Q(t ? TuboT : TuboC), new Xf(), false));
        e3.Add(Add(Q(t ? BridaT : BridaC), new Xf(), false));
        e3.Add(Add(Q(t ? TaponT : TaponC), new Xf(), false));
        e3.Add(Add(P(DIR, "CB-431C_Cremallera_m1_58d.SLDPRT"), new Xf(), false));
        e3.Add(Add(P(DIR, "CB-431C_Cremallera_m1_58d.SLDPRT"), Xf.Tr(LTramo, 0, 0), false));
        foreach (var c in CortesE2) foreach (var lado in new[] { 1.0, -1.0 }) Add(P(DIR, "CB-308C_Placa_Union_E2.SLDPRT"), PlacaXf(c, lado), true);
        var x0 = e3.Select(c => Xf.FromComp(c)).ToList();
        // q3 múltiplo del paso (pi): el piñón no gira en este ensamblaje, así los dientes quedan en fase como en q3 = 0
        foreach (double q in new[] { 0.0, 54 * Math.PI, 108 * Math.PI })
        {
            for (int i = 0; i < e3.Count; i++) e3[i].Transform2 = x0[i].Then(Xf.Tr(q, 0, 0)).ToMath();
            M.EditRebuild3();
            Console.WriteLine("  q3 = " + q.ToString("0.0")); Choques();
        }
        SW.App.QuitDoc(M.GetTitle());
        SW.CloseMine();
    }

    // Imágenes (ensamblajes temporales, no se guardan): piezas impresas del diseño de 31.75 y la unión nueva del 5840 en despiece
    static void FotosV723()
    {
        string img = Path.Combine(R, "06_Imagenes");
        NuevoAsm();
        Add(Q(Path.Combine(DT, "CB-301T1_E2_Tubo31.75_Pieza_Trasera.SLDPRT")), Xf.Tr(-60, 0, 0), true);
        Add(Q(Path.Combine(DT, "CB-301T2_E2_Tubo31.75_Pieza_Media.SLDPRT")), Xf.Tr(-30, 0, 0), true);
        Add(Q(Path.Combine(DT, "CB-301T3_E2_Tubo31.75_Pieza_Cubo.SLDPRT")), new Xf(), true);
        Add(Q(BridaT), Xf.Tr(45, 0, 0), true);
        Add(Q(TaponT), Xf.Tr(-100, 0, 0), true);
        Add(P(DIR, Buje + ".SLDPRT"), Xf.Tr(0, 0, -45), true);
        Add(P(DIR, "CB-308C_Placa_Union_E2.SLDPRT"), PlacaXf(CortesE2[0], 1).Then(Xf.Tr(-45, 0, 25)), true);
        Add(P(DIR, "CB-308C_Placa_Union_E2.SLDPRT"), PlacaXf(CortesE2[1], 1).Then(Xf.Tr(-15, 0, 25)), true);
        Add(P(DIR, "CB-308C_Placa_Union_E2.SLDPRT"), PlacaXf(CortesE2[0], -1).Then(Xf.Tr(-45, 0, -25)), true);
        Add(P(DIR, "CB-308C_Placa_Union_E2.SLDPRT"), PlacaXf(CortesE2[1], -1).Then(Xf.Tr(-15, 0, -25)), true);
        M.EditRebuild3(); Activar(M);
        Foto(M, Path.Combine(img, "CB-301T_piezas_impresas_trimetric.png"), "*Trimetric", null);
        SW.App.QuitDoc(M.GetTitle());
        // unión del 5840 vista desde la torre: todo girado 180° alrededor de x (el lado -z de E2 mira a la cámara), en despiece a lo largo de J2
        var gi = Xf.Rows(V(1, 0, 0), V(0, -1, 0), V(0, 0, -1), V(0, 0, 0));
        NuevoAsm();
        Add(Q(E2C3), gi, true);
        Add(P(DIR, Buje + ".SLDPRT"), Xf.Tr(0, 0, -35).Then(gi), true);
        Add(P(COM, "CB-506_Eje_Salida_5840_D8.SLDPRT"), Xf.Tr(0, 0, -65).Then(gi), true);
        Add(P(COM, "CB-502_Motor_Sinfin_5840-36ZY.SLDPRT"), X5840.Then(Xf.Tr(0, 0, -65)).Then(gi), true);
        M.EditRebuild3(); Activar(M);
        Foto(M, Path.Combine(img, "CB-311C_Union_5840_E2_trimetric.png"), "*Trimetric", null);
        Foto(M, Path.Combine(img, "CB-311C_Union_5840_E2_isometric.png"), "*Isometric", null);
        SW.App.QuitDoc(M.GetTitle());
        SW.CloseMine();
    }

    // ================= piezas C =================
    static void E2C()
    {
        string dst = P(DIR, "CB-301C_Eslabon_E2_Cremallera.SLDPRT");
        if (!File.Exists(dst)) { File.Copy(P(H, "CB-301_Eslabon_E2_mod5840.SLDPRT"), dst); File.SetAttributes(dst, FileAttributes.Normal); }
        var m = SW.Open(dst); PB.Use(m);
        if (((PartDoc)m).FeatureByName("CB_C_Ranura_cremallera") == null)
        {
            PB.Report("E2-C antes");
            // aleta y dientes de la cremallera: z -14.5 … -7.5, y 14.8 … 28.5, de x -415 hasta el frente
            PB.Sketch('R'); PB.Rect(-14.5, 14.8, -7.5, 28.5); PB.Extrude(-415, 430, true, "CB_C_Ranura_cremallera");
            // pie de la cremallera en el tramo delantero, donde E2 no tiene cavidad arriba del canal
            PB.Sketch('R'); PB.Rect(-14.5, 14.8, 6.5, 18); PB.Extrude(-62, 77, true, "CB_C_Ranura_pie_cremallera");
            PB.Report("E2-C despues");
            PB.Prop("Descripcion", "Eslabon E2 para el prismatico con cremallera y pinon (alternativa C): copia de CB-301 (v7A) con ranura para la cremallera");
            PB.Prop("Notas", "Ranura z -14.5..-7.5, y 14.8..28.5 desde x -415 hasta el frente, y ranura del pie z -14.5..6.5, y 14.8..18 desde x -62. Coordenadas de E2.");
            Guardar(m);
        }
        SW.App.CloseDoc(m.GetTitle());
    }
    static void Cremallera()
    {
        string dst = P(DIR, "CB-431C_Cremallera_m1_58d.SLDPRT");
        PB.NewPart();
        double p = Math.PI * Mod, t = Math.Tan(Math.PI / 9), ha = Mod, hf = 1.25 * Mod;
        double zTip = ZPrim + ha, zRoot = ZPrim - hf, x0 = XCrem0, x1 = XCrem0 + LTramo;
        // dientes (perfil recto exacto de cremallera) + aleta, extruidos en y 17.5 … 28
        var pts = new List<double>(); pts.AddRange(V(x0, -14)); pts.AddRange(V(x0, zRoot));
        for (int i = 0; i < DientesTramo; i++)
        {
            double xc = x0 + p / 2 + i * p, hr = p / 4 + hf * t, ht = p / 4 - ha * t;
            pts.AddRange(V(xc - hr, zRoot, xc - ht, zTip, xc + ht, zTip, xc + hr, zRoot));
        }
        pts.AddRange(V(x1, zRoot)); pts.AddRange(V(x1, -14));
        PB.Sketch('T'); PB.Poly(pts.ToArray()); PB.Extrude(17.5, 10.5, false, "Dientes_m1_58");
        // pie apoyado sobre el tubo: z -14 … 6, y 15 … 17.5
        PB.Sketch('R'); PB.Rect(-14, 15, 6, 17.5); PB.Extrude(x0, LTramo, false, "Pie_sobre_tubo");
        // 3 agujeros M3 avellanados en el pie (z = 2), para remaches o tornillos al tubo
        PB.Sketch('T'); foreach (double xx in new[] { x0 + 20, x0 + LTramo / 2, x1 - 20 }) PB.Circle(xx, 2, 3.4); PB.Extrude(14, 5, true, "Agujeros_M3");
        PB.Sketch('T'); foreach (double xx in new[] { x0 + 20, x0 + LTramo / 2, x1 - 20 }) PB.Circle(xx, 2, 6.4); PB.Extrude(16, 3, true, "Avellanado_cabezas");
        PB.PartColor(0.95, 0.55, 0.1);
        PB.Prop("Descripcion", "Cremallera modulo 1 (20 grados), tramo de 58 dientes (" + LTramo.ToString("0.0") + " mm): van 2 tramos seguidos arriba del tubo de E3 (alternativa C)");
        PB.Prop("Material", "PETG, 100 % de relleno, impresa de costado (dientes hacia arriba en la cama no: aleta vertical)");
        PB.Prop("Notas", "Coordenadas de E2 con J3 retraido: x " + x0 + ".." + x1.ToString("0.00") + ", linea primitiva en z " + ZPrim + ". El 2do tramo va " + LTramo.ToString("0.000") +
            " mm mas adelante (largo = numero entero de pasos: el diente sigue sin saltos). Al tubo con 3 remaches o tornillos M3 por tramo.");
        PB.Report("Cremallera"); PB.Save(dst); SW.App.CloseDoc(PB.M.GetTitle());
    }
    // piñón m1 de 18 dientes con perfil de evolvente (polilínea), eje local +Y, dientes y 0..8, cubo 8..16
    static void Pinon()
    {
        string dst = P(DIR, "CB-432C_Pinon_m1_18d.SLDPRT");
        PB.NewPart();
        double rp = RPas, rb = rp * Math.Cos(Math.PI / 9), ra = rp + Mod, rf = rp - 1.25 * Mod;
        Func<double, double> inv = r => { double al = Math.Acos(Math.Min(1, rb / r)); return Math.Tan(al) - al; };
        double medio = Math.PI / (2 * ZPin) + inv(rp);           // semiángulo del diente en el círculo base + evolvente
        // ángulo del primer diente (en el plano x,z de la pieza): que un diente apunte a la hendidura de la cremallera en x = -58
        double xg = XCrem0 + Math.PI * Mod * Math.Round((XMotor - XCrem0) / (Math.PI * Mod)) - XMotor;   // corrimiento al hueco más cercano
        double fi0 = Math.Atan2(ZPrim, xg);
        var pts = new List<double>();
        int nf = 8;
        for (int i = 0; i < ZPin; i++)
        {
            double c = fi0 + i * 2 * Math.PI / ZPin;
            var izq = new List<double[]>(); var der = new List<double[]>();
            // pie: del círculo de raíz al base en línea radial
            double r0 = Math.Max(rf, rb);
            for (int k = 0; k <= nf; k++)
            {
                double r = r0 + (ra - r0) * k / nf;
                double ps = medio - inv(r);
                izq.Add(V(r * Math.Cos(c - ps), r * Math.Sin(c - ps))); der.Add(V(r * Math.Cos(c + ps), r * Math.Sin(c + ps)));
            }
            double psr = medio - inv(r0);
            pts.AddRange(V(rf * Math.Cos(c - psr - 0.06), rf * Math.Sin(c - psr - 0.06)));
            foreach (var q in izq) pts.AddRange(q);
            der.Reverse(); foreach (var q in der) pts.AddRange(q);
            pts.AddRange(V(rf * Math.Cos(c + psr + 0.06), rf * Math.Sin(c + psr + 0.06)));
        }
        PB.Sketch('T'); PB.Poly(pts.ToArray()); PB.Extrude(0, 8, false, "Dientes_m1_18");
        PB.Sketch('T'); PB.Circle(0, 0, 12); PB.Extrude(8, 8, false, "Cubo_D12x8");
        PB.Sketch('T'); PB.Circle(0, 0, 5.1); PB.Extrude(-1, 18, true, "Agujero_D5");
        PB.PartColor(0.2, 0.55, 0.85);
        PB.Prop("Descripcion", "Pinon modulo 1, 18 dientes (D18 primitivo, 56.5 mm por vuelta), agujero D5 para el NEMA 17 (alternativa C)");
        PB.Prop("Material", "PETG o nailon, 100 % de relleno; o comprado (pinon m1 18T de aluminio)");
        PB.Prop("Notas", "Eje local +Y: dientes y 0..8, cubo D12 y 8..16 con prisionero M3 sobre el plano del eje. Perfil de evolvente aproximado con polilinea.");
        PB.Report("Pinon"); PB.Save(dst); SW.App.CloseDoc(PB.M.GetTitle());
    }

    // ================= piezas D =================
    static void Tambor()
    {
        string dst = P(DIR, "CB-441D_Tambor_D13x13.SLDPRT");
        PB.NewPart();
        PB.Sketch('T'); PB.Circle(0, 0, 21); PB.Extrude(0, 1, false, "Pestana_inferior_D21");
        PB.Sketch('T'); PB.Circle(0, 0, 2 * RTam); PB.Extrude(1, 13, false, "Nucleo_D13x13");
        PB.Sketch('T'); PB.Circle(0, 0, 21); PB.Extrude(14, 1, false, "Pestana_superior_D21");
        PB.Sketch('T'); PB.Circle(0, 0, 12); PB.Extrude(15, 6, false, "Cubo_D12x6");
        PB.Sketch('T'); PB.Circle(0, 0, 5.1); PB.Extrude(-1, 23, true, "Agujero_D5");
        PB.Sketch('T'); foreach (double s in new[] { -1.0, 1.0 }) PB.Circle(s * 4.5, 0, 1.6); PB.Extrude(0.5, 14, true, "Anclajes_cable_D1.6");
        PB.PartColor(0.2, 0.55, 0.85);
        PB.Prop("Descripcion", "Tambor D13 x 13 para el cable del prismatico (alternativa D): 44 mm por vuelta con cable D1, entra en el lugar de la polea GT2");
        PB.Prop("Material", "PETG o aluminio torneado, 100 %");
        PB.Prop("Notas", "Eje local +Y: pestanas D21 en y 0..1 y 14..15, nucleo y 1..14, cubo y 15..21 con prisionero M3. Los dos extremos del cable se atan en los agujeros D1.6 " +
            "y se enrollan en sentidos contrarios: 7.7 vueltas de recorrido + 2 de reserva por lado, paso 1 mm (12 de 13 mm de nucleo).");
        PB.Report("Tambor"); PB.Save(dst); SW.App.CloseDoc(PB.M.GetTitle());
    }
    static void PoleaAcanalada()
    {
        string dst = P(DIR, "CB-442D_Polea_Acanalada_D13.SLDPRT");
        PB.NewPart();
        PB.Sketch('T'); PB.Circle(0, 0, 18); PB.Extrude(0, 1, false, "Pestana_inferior_D18");
        PB.Sketch('T'); PB.Circle(0, 0, 2 * RTam); PB.Extrude(1, 7, false, "Garganta_D13");
        PB.Sketch('T'); PB.Circle(0, 0, 18); PB.Extrude(8, 1, false, "Pestana_superior_D18");
        PB.Sketch('T'); PB.Circle(0, 0, 5.1); PB.Extrude(-1, 11, true, "Agujero_D5");
        PB.PartColor(0.84, 0.85, 0.88);
        PB.Prop("Descripcion", "Polea acanalada D13 con rodamiento 625ZZ, eje M5 (alternativa D): reemplaza la polea loca GT2 en la cola de E2");
        PB.Prop("Notas", "Eje local +Y, ancho 9 mm, igual que HW_Polea_Loca_GT2_20T_D5 (mismo tornillo M5 de la cola). Pestanas D18: con D21 tocan la pared trasera de E2.");
        PB.Report("Polea acanalada"); PB.Save(dst); SW.App.CloseDoc(PB.M.GetTitle());
    }
    static void Cable()
    {
        string dst = P(DIR, "CB-443D_Cable_D1.SLDPRT");
        PB.NewPart();
        double r1 = RCab - RCable, r2 = RCab + RCable;
        PB.Sketch('T');
        foreach (double r in new[] { r2, r1 })
        { PB.Line(XIdler, -r, XMotor, -r); PB.Arc(XMotor, 0, XMotor, -r, XMotor, r); PB.Line(XMotor, r, XIdler, r); PB.Arc(XIdler, 0, XIdler, r, XIdler, -r); }
        PB.Extrude(YCable - RCable, 2 * RCable, false, "Cable_D1");
        PB.PartColor(0.1, 0.1, 0.12);
        double L = 2 * (XMotor - XIdler) + Math.PI * 2 * RCab;
        PB.Prop("Descripcion", "Cable D1 (Dyneema / acero 7x7) del prismatico (alternativa D): lazo de " + L.ToString("0") + " mm + vueltas en el tambor (~700 mm de cable)");
        PB.Prop("Notas", "Coordenadas de E2, J3 retraido. Dibujo simplificado (lazo cerrado, seccion cuadrada de 1 mm). Los dos extremos van a la pinza del tapon CB-403 con un terminal prensado.");
        PB.Report("Cable"); PB.Save(dst); SW.App.CloseDoc(PB.M.GetTitle());
    }

    // ================= tramo E3 (se mueve) =================
    static void SubE3(string v)
    {
        string dst = P(DIR, v == "C" ? "CB-420C_Tramo_E3_Cremallera.SLDASM" : "CB-420D_Tramo_E3_Cable.SLDASM");
        if (File.Exists(dst)) { Console.WriteLine("ya existe " + dst); return; }
        NuevoAsm();
        Add(P(J, "CB-401_Tubo_E3_Aluminio_30x30x2.SLDPRT"), new Xf(), true);
        Add(P(J, "CB-402_Brida_E3_Herramienta.SLDPRT"), new Xf(), true);
        Add(P(J, "CB-403_Tapon_Trasero_Pinza_Correa.SLDPRT"), new Xf(), true);
        if (v == "C") { Add(P(DIR, "CB-431C_Cremallera_m1_58d.SLDPRT"), new Xf(), true); Add(P(DIR, "CB-431C_Cremallera_m1_58d.SLDPRT"), Xf.Tr(LTramo, 0, 0), true); }
        Desc(v == "C" ? "Tramo E3 (alternativa C): tubo 30x30x2 L440 + brida + tapon + 2 tramos de cremallera m1. Coordenadas de E2, J3 retraido."
                      : "Tramo E3 (alternativa D): tubo 30x30x2 L440 + brida + tapon con la pinza de los extremos del cable. Coordenadas de E2, J3 retraido.");
        GuardarComo(dst);
    }

    // ================= ensamblaje solo del prismático =================
    static void Asm(string v)
    {
        string dst = P(DIR, v == "C" ? "CB-450C_Prismatico_Cremallera_Solo.SLDASM" : "CB-450D_Prismatico_Cable_Solo.SLDASM");
        if (File.Exists(dst)) throw new Exception("ya existe " + dst);
        NuevoAsm();
        var e2 = Add(v == "C" ? P(DIR, "CB-301C_Eslabon_E2_Cremallera.SLDPRT") : P(H, "CB-301_Eslabon_E2_mod5840.SLDPRT"), new Xf(), true);
        Add(P(H, "CB-306_Placa_Soporte_NEMA17_Prismatico.SLDPRT"), Xf.Tr(XMotor, YFace - 5, 0), true);
        Add(P(COM, "CB-505_Motor_NEMA17_Prismatico.SLDPRT"), Xf.Rows(V(0, -1, 0), V(1, 0, 0), V(0, 0, 1), V(XMotor, YFace - 491.5, 0)), true);
        Component2 rueda;
        if (v == "C") rueda = Add(P(DIR, "CB-432C_Pinon_m1_18d.SLDPRT"), Xf.Tr(XMotor, YPin0, 0), false);
        else
        {
            rueda = Add(P(DIR, "CB-441D_Tambor_D13x13.SLDPRT"), Xf.Tr(XMotor, YTam0, 0), false);
            Add(P(DIR, "CB-442D_Polea_Acanalada_D13.SLDPRT"), Xf.Tr(XIdler, YIdler, 0), true);
            Add(P(DIR, "CB-443D_Cable_D1.SLDPRT"), new Xf(), true);
        }
        var e3 = Add(P(DIR, v == "C" ? "CB-420C_Tramo_E3_Cremallera.SLDASM" : "CB-420D_Tramo_E3_Cable.SLDASM"), new Xf(), false);
        M.EditRebuild3();
        e2.SetMaterialPropertyValues2(new double[] { 0.92, 0.92, 0.94, 1, 1, 0.3, 0.3, 0.7, 0 }, (int)swInConfigurationOpts_e.swAllConfiguration, null);
        var br = Child(e3, "CB-402");
        var front = FindPlaneFace(e2, 0, 1, XFront, 1000, 9000, "frente de E2 x=13");
        Mate("E3_plano_medio", (int)swMateType_e.swMateCOINCIDENT, RefPlane(br, 2), RefPlane(e2, 2));
        Mate("E3_plano_eje", (int)swMateType_e.swMateCOINCIDENT, RefPlane(br, 1), RefPlane(e2, 1));
        Mate("E3_carrera_0-340", (int)swMateType_e.swMateDISTANCE, FindPlaneFace(br, 0, -1, XFlIn, 4000, 6500, "brida cara interior x=15"), front, XFlIn - XFront, XFlIn - XFront + Stroke, XFlIn - XFront);
        // la rueda (piñón o tambor) gira en el eje del motor y la arrastra el tramo E3
        var motor = ((object[])A.GetComponents(true)).Cast<Component2>().First(c => c.Name2.StartsWith("CB-505"));
        Mate("Rueda_eje_motor", (int)swMateType_e.swMateCONCENTRIC, FindCyl(rueda, 2.55, "agujero D5.1 de la rueda"), FindCyl(motor, 2.5, "eje D5 del NEMA"));
        double yR = v == "C" ? YPin0 : YTam0;
        var alt = Mate("Rueda_altura", (int)swMateType_e.swMateDISTANCE, RefPlane(rueda, 1), RefPlane(e2, 1), yR);
        M.EditRebuild3();
        if (Math.Abs(Xf.FromComp(rueda).T[1] - yR) > 0.05)
        {
            Console.WriteLine("  rueda en y " + Xf.FromComp(rueda).T[1].ToString("0.0") + ": invierto la relacion de altura");
            M.ClearSelection2(true); alt.Select2(false, 0); M.EditDelete();
            Mate("Rueda_altura", (int)swMateType_e.swMateDISTANCE, RefPlane(rueda, 1), RefPlane(e2, 1), yR, 0, 0, true);
            M.EditRebuild3();
        }
        Console.WriteLine("  rueda: " + Xf.FromComp(rueda));
        var tubo = Child(e3, "CB-401");
        var md = (RackPinionMateFeatureData)A.CreateMateData((int)swMateType_e.swMateRACKPINION);
        md.set_EntitiesToMate((int)swRackPinionMateEntityType_e.swRackPinionMateEntityType_Rack, FindLineX(tubo, 400, "arista del tubo"));
        md.set_EntitiesToMate((int)swRackPinionMateEntityType_e.swRackPinionMateEntityType_Pinion, FindCyl(rueda, 2.55, "agujero de la rueda"));
        md.DiameterType = (int)swRackPinionMateDistanceOptions_e.swPinionPitchDiameter;
        md.DiameterVal = (v == "C" ? 2 * RPas : 2 * RCab) / 1000;
        md.Reverse = v == "C";
        var rp = A.CreateMate(md);
        Console.WriteLine("relacion cremallera-pinon: " + (rp == null ? "FALLO" : "ok"));
        if (rp != null) { var last = Mates().Last(); last.Name = v == "C" ? "Pinon_cremallera_D18" : "Tambor_cable_D14"; }
        M.EditRebuild3();
        foreach (var mt in Mates()) { bool ww; Console.WriteLine("  " + mt.Name + " err=" + mt.GetErrorCode2(out ww)); }
        Desc(v == "C" ? "Prismatico J3 con cremallera y pinon (alternativa C) solo: E2-C (transparente) + NEMA 17 + pinon m1 18T + tramo E3 con 2 tramos de cremallera. Estudio Movimiento_cremallera (Play)."
                      : "Prismatico J3 con cable y tambor (alternativa D) solo: E2 (transparente) + NEMA 17 + tambor D16 + polea acanalada + cable D1 + tramo E3. Estudio Movimiento_cable (Play).");
        M.ShowNamedView2("*Trimetric", -1); M.ViewZoomtofit2();
        GuardarComo(dst);
    }

    // ================= estudio de movimiento + choques =================
    const double Duracion = 5;
    static void Estudio(string v)
    {
        string dst = P(DIR, v == "C" ? "CB-450C_Prismatico_Cremallera_Solo.SLDASM" : "CB-450D_Prismatico_Cable_Solo.SLDASM");
        var m = SW.Open(dst); M = m; A = (AssemblyDoc)m; Activar(m); A.ResolveAllLightWeightComponents(false);
        var cs = Comps(m);
        var e2 = cs.First(c => c.Name2.StartsWith("CB-301"));
        var e3 = cs.First(c => c.Name2.StartsWith("CB-420"));
        var br = Child(e3, "CB-402");
        var rueda = cs.First(c => c.Name2.StartsWith("CB-432") || c.Name2.StartsWith("CB-441"));
        double r = v == "C" ? RPas : RCab;
        var msm = (MotionStudyManager)m.Extension.GetMotionStudyManager();
        var nombres = (object[])msm.GetMotionStudyNames();
        MotionStudy ms = nombres != null && nombres.Length > 0 ? msm.GetMotionStudy(nombres[0].ToString()) : msm.CreateMotionStudy();
        ms.Activate(); ms.StudyType = (int)swMotionStudyType_e.swMotionStudyTypeAssembly; ms.SetDuration(Duracion);
        var d = (SimulationMotorFeatureData)ms.CreateDefinition((int)swFeatureNameID_e.swFmAEMLinearMotor);
        var cara = FindPlaneFace(br, 0, 1, XFlOut, 4000, 6800, "brida cara exterior x=25");
        d.Location = cara; d.DirectionReference = cara; d.ReverseDirection = false; d.RelativeComponent = e2;
        d.DistanceMotor(Stroke / 1000, 0, Duracion);
        Console.WriteLine("  motor: " + (ms.CreateFeature(d) == null ? "FALLO" : "ok"));
        Console.WriteLine("  calcular " + ms.Calculate()); ms.Stop();
        bool ok = true;
        foreach (double tt in new[] { 0.0, 0.1, 2.5, 4.99 })
        {
            ms.SetTime(tt); System.Threading.Thread.Sleep(2500); M.GraphicsRedraw2(); System.Threading.Thread.Sleep(500);
            double x = Xf.FromComp(e3).T[0];
            var rr = Xf.FromComp(rueda).R; double ang = Math.Atan2(-rr[2], rr[0]) * 180 / Math.PI;
            double esperado = (v == "C" ? -1 : 1) * x / r * 180 / Math.PI;
            esperado = ((esperado % 360) + 540) % 360 - 180;
            Console.WriteLine("  t = " + tt + " s: E3 x = " + x.ToString("0.0") + "  giro rueda " + ang.ToString("0.0") + " (esperado " + esperado.ToString("0.0") + ")");
            Choques();
            if (tt > 4) ok &= Math.Abs(x - Stroke) < 2;
        }
        ms.SetTime(0);
        if (!ok) { Console.WriteLine("NO llega a 340: queda sin guardar"); return; }
        ms.Name = v == "C" ? "Movimiento_cremallera" : "Movimiento_cable";
        ms.PlayMode = (int)swAnimationPlayMode_e.swAnimationPlayModeReciprocate;
        int e = 0, w = 0; M.ForceRebuild3(false);
        Console.WriteLine((M.Save3((int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref e, ref w) ? "guardado " : "NO GUARDADO ") + M.GetTitle());
        SW.App.CloseDoc(M.GetTitle());
    }
    // abre el ensamblaje, recorre el estudio existente (choques en 0, 170 y 340) y saca imágenes; cierra sin guardar
    static void Ver(string v)
    {
        string n = v == "C" ? "CB-450C_Prismatico_Cremallera_Solo" : "CB-450D_Prismatico_Cable_Solo";
        string img = Path.Combine(R, "06_Imagenes", n);
        var m = SW.Open(P(DIR, n + ".SLDASM")); M = m; A = (AssemblyDoc)m; Activar(m); A.ResolveAllLightWeightComponents(false);
        var cs = Comps(m);
        var e3 = cs.First(c => c.Name2.StartsWith("CB-420"));
        var motor = cs.First(c => c.Name2.StartsWith("CB-505")); var placa = cs.First(c => c.Name2.StartsWith("CB-306"));
        var rueda = cs.First(c => c.Name2.StartsWith("CB-432") || c.Name2.StartsWith("CB-441"));
        foreach (double q in new[] { 0.0, Stroke })
        {
            e3.Transform2 = Xf.Tr(q, 0, 0).ToMath(); m.EditRebuild3();
            var rr = Xf.FromComp(rueda).R;
            Console.WriteLine("  q3 = " + Xf.FromComp(e3).T[0].ToString("0.0") + "  giro rueda " + (Math.Atan2(-rr[2], rr[0]) * 180 / Math.PI).ToString("0.0"));
            string suf = q == 0 ? "" : "_extendido";
            Foto(m, img + suf + "_trimetric.png", "*Trimetric", null);
            Foto(m, img + suf + "_top.png", "*Top", null);
            motor.Visible = 0; placa.Visible = 0;
            Foto(m, img + suf + "_mecanismo.png", "*Trimetric", new[] { rueda });
            if (v == "D") Foto(m, img + suf + "_cola.png", "*Trimetric", new[] { cs.First(c => c.Name2.StartsWith("CB-442")) });
            motor.Visible = 1; placa.Visible = 1;
        }
        SW.App.CloseDoc(m.GetTitle());   // sin guardar
    }
    static void Foto(ModelDoc2 m, string outp, string vista, Component2[] zoom)
    {
        m.ShowNamedView2(vista, -1);
        m.ViewZoomtofit2();
        if (zoom != null) { m.ClearSelection2(true); foreach (var c in zoom) c.Select4(true, null, false); m.ViewZoomToSelection(); m.ClearSelection2(true); for (int i = 0; i < 2; i++) m.ViewZoomout(); }
        m.GraphicsRedraw2(); System.Threading.Thread.Sleep(500);
        int e = 0, w = 0;
        Console.WriteLine((m.Extension.SaveAs3(outp, 0, 1, null, null, ref e, ref w) ? "  imagen " : "  FALLO imagen ") + Path.GetFileName(outp));
    }
    static void Choques()
    {
        var idm = A.InterferenceDetectionManager;
        idm.TreatCoincidenceAsInterference = false; idm.TreatSubAssembliesAsComponents = false; idm.IncludeMultibodyPartInterferences = false;
        var ints = (object[])idm.GetInterferences();
        Console.WriteLine("    choques: " + (ints == null ? 0 : ints.Length));
        if (ints != null) foreach (IInterference it in ints)
            Console.WriteLine("      " + (it.Volume * 1e9).ToString("0.00") + " mm3  " + string.Join(" <-> ", ((object[])it.Components).Cast<Component2>().Select(c => c.Name2.Split('/').Last())));
        idm.Done();
    }

    // ================= ayudas (como Tele.cs) =================
    static void Activar(ModelDoc2 m) { int er = 0; SW.App.ActivateDoc3(m.GetTitle(), false, 0, ref er); }
    static Component2[] Comps(ModelDoc2 m) { return ((object[])((AssemblyDoc)m).GetComponents(true)).Cast<Component2>().ToArray(); }
    static void NuevoAsm()
    {
        string tpl = SW.App.GetUserPreferenceStringValue((int)swUserPreferenceStringValue_e.swDefaultTemplateAssembly);
        M = (ModelDoc2)SW.App.NewDocument(tpl, 0, 0, 0); A = (AssemblyDoc)M; SW.Created.Add(M.GetTitle());
    }
    static Component2 Add(string path, Xf x, bool fix)
    {
        int e = 0, w = 0;
        int type = path.ToUpper().EndsWith(".SLDASM") ? (int)swDocumentTypes_e.swDocASSEMBLY : (int)swDocumentTypes_e.swDocPART;
        SW.App.DocumentVisible(false, type);
        SW.App.OpenDoc6(path, type, (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref e, ref w);
        SW.App.DocumentVisible(true, type);
        var c = (Component2)A.AddComponent5(path, (int)swAddComponentConfigOptions_e.swAddComponentConfigOptions_CurrentSelectedConfig, "", false, "", 0, 0, 0);
        if (c == null) throw new Exception("AddComponent fallo " + path);
        c.Transform2 = x.ToMath();
        if (fix) { M.ClearSelection2(true); c.Select4(false, null, false); A.FixComponent(); M.ClearSelection2(true); }
        return c;
    }
    static void Desc(string d) { M.Extension.CustomPropertyManager[""].Add3("Descripcion", (int)swCustomInfoType_e.swCustomInfoText, d, 2); }
    static void Guardar(ModelDoc2 m)
    {
        int e = 0, w = 0; m.ForceRebuild3(false);
        Console.WriteLine((m.Save3((int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref e, ref w) ? "guardado " : "NO GUARDADO ") + Path.GetFileName(m.GetPathName()));
    }
    static void GuardarComo(string dst)
    {
        int e = 0, w = 0; M.ForceRebuild3(false);
        bool ok = M.Extension.SaveAs3(dst, 0, (int)swSaveAsOptions_e.swSaveAsOptions_Silent, null, null, ref e, ref w);
        Console.WriteLine((ok ? "guardado " : "NO GUARDADO ") + dst + " e=" + e);
        SW.App.CloseDoc(M.GetTitle());
    }
    static Component2 Child(Component2 parent, string fileStart)
    {
        foreach (Component2 c in (object[])parent.GetChildren())
            if (Path.GetFileName(c.GetPathName()).StartsWith(fileStart, StringComparison.OrdinalIgnoreCase)) return c;
        throw new Exception("no esta " + fileStart + " en " + parent.Name2);
    }
    static bool Near(double a, double b, double tol = 0.05) { return Math.Abs(a - b) < tol; }
    static Entity FindPlaneFace(Component2 comp, int axis, double sign, double at, double areaMin, double areaMax, string what)
    {
        var part = (PartDoc)comp.GetModelDoc2();
        foreach (Body2 b in (object[])part.GetBodies2((int)swBodyType_e.swSolidBody, true))
            foreach (Face2 f in (object[])b.GetFaces())
            {
                var s = (Surface)f.GetSurface(); if (!s.IsPlane()) continue;
                double[] n = (double[])f.Normal; if (Math.Abs(n[axis] - sign) > 1e-6) continue;
                double[] bx = (double[])f.GetBox();
                if (!Near(bx[axis] * 1000, at) || !Near(bx[axis + 3] * 1000, at)) continue;
                double ar = f.GetArea() * 1e6;
                if (ar < areaMin || ar > areaMax) { Console.WriteLine("  (cara descartada " + what + ": " + ar.ToString("0") + " mm2)"); continue; }
                Console.WriteLine("  cara ok: " + what + " (" + ar.ToString("0") + " mm2)");
                return (Entity)comp.GetCorrespondingEntity(f);
            }
        throw new Exception("cara no encontrada: " + what);
    }
    static Entity FindCyl(Component2 comp, double r, string what)
    {
        var part = (PartDoc)comp.GetModelDoc2();
        foreach (Body2 b in (object[])part.GetBodies2((int)swBodyType_e.swSolidBody, true))
            foreach (Face2 f in (object[])b.GetFaces())
            {
                var s = (Surface)f.GetSurface(); if (!s.IsCylinder()) continue;
                double[] cp = (double[])s.CylinderParams;
                if (!Near(cp[6] * 1000, r, 0.03)) continue;
                Console.WriteLine("  cilindro ok: " + what);
                return (Entity)comp.GetCorrespondingEntity(f);
            }
        throw new Exception("cilindro no encontrado: " + what);
    }
    static Entity FindLineX(Component2 comp, double minLen, string what)
    {
        var part = (PartDoc)comp.GetModelDoc2();
        foreach (Body2 b in (object[])part.GetBodies2((int)swBodyType_e.swSolidBody, true))
            foreach (Edge e in (object[])b.GetEdges())
            {
                var c = (Curve)e.GetCurve(); if (!c.IsLine()) continue;
                double[] lp = (double[])c.LineParams;
                if (Math.Abs(Math.Abs(lp[3]) - 1) > 1e-6) continue;
                double[] p0 = (double[])((Vertex)e.GetStartVertex()).GetPoint(), p1 = (double[])((Vertex)e.GetEndVertex()).GetPoint();
                if (Math.Abs(p1[0] - p0[0]) * 1000 < minLen) continue;
                Console.WriteLine("  arista ok: " + what);
                return (Entity)comp.GetCorrespondingEntity(e);
            }
        throw new Exception("arista no encontrada: " + what);
    }
    static Feature RefPlane(Component2 comp, int axis)
    {
        for (Feature f = (Feature)comp.FirstFeature(); f != null; f = (Feature)f.GetNextFeature())
            if (f.GetTypeName2() == "RefPlane")
            {
                var rp = (RefPlane)f.GetSpecificFeature2();
                double[] t = (double[])((MathTransform)rp.Transform).ArrayData;
                if (Math.Abs(Math.Abs(t[6 + axis]) - 1) < 1e-6) return f;
            }
        throw new Exception("sin plano normal a " + axis + " en " + comp.Name2);
    }
    static Feature Mate(string name, int type, object e1, object e2, double dist = 0, double dmax = 0, double dmin = 0, bool flip = false)
    {
        M.ClearSelection2(true);
        var sd = (SelectData)((SelectionMgr)M.SelectionManager).CreateSelectData(); sd.Mark = 1;
        bool s1 = e1 is Entity ? ((Entity)e1).Select4(true, sd) : ((Feature)e1).Select2(true, 1);
        bool s2 = e2 is Entity ? ((Entity)e2).Select4(true, sd) : ((Feature)e2).Select2(true, 1);
        int err;
        var mt = (Mate2)A.AddMate5(type, (int)swMateAlign_e.swMateAlignCLOSEST, flip, dist / 1000, dmax / 1000, dmin / 1000, 0, 0, 0, 0, 0, false, false, 0, out err);
        Console.WriteLine("relacion " + name + ": sel " + s1 + "/" + s2 + " err=" + err + (mt == null ? " FALLO" : ""));
        M.ClearSelection2(true);
        if (mt == null) return null;
        var last = Mates().LastOrDefault(); if (last != null) last.Name = name; return last;
    }
    static List<Feature> Mates()
    {
        var r = new List<Feature>();
        for (Feature f = (Feature)M.FirstFeature(); f != null; f = (Feature)f.GetNextFeature())
            if (f.GetTypeName2() == "MateGroup")
                for (Feature sf = (Feature)f.GetFirstSubFeature(); sf != null; sf = (Feature)sf.GetNextSubFeature()) r.Add(sf);
        return r;
    }
}
