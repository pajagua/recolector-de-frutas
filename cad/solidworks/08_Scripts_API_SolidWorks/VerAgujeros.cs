using System;
using System.Linq;
using System.Collections.Generic;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

// VerAgujeros.exe <diametro> <pieza.SLDPRT>[@dx] ... : ejes de las caras cilíndricas de ese diámetro (±0.05) en cada pieza,
// corridos dx en x (para el 2º tramo de cremallera). Solo lee; cierra lo que abre.
class VerAgujeros
{
    static void Main(string[] a)
    {
        SW.Connect();
        double d = double.Parse(a[0], System.Globalization.CultureInfo.InvariantCulture);
        foreach (var arg in a.Skip(1))
        {
            var partes = arg.Split('@'); string p = partes[0];
            double dx = partes.Length > 1 ? double.Parse(partes[1], System.Globalization.CultureInfo.InvariantCulture) : 0;
            var m = (ModelDoc2)SW.App.GetOpenDocumentByName(p); bool abri = false;
            if (m == null)
            {
                int e = 0, w = 0; SW.App.DocumentVisible(false, (int)swDocumentTypes_e.swDocPART);
                try { m = (ModelDoc2)SW.App.OpenDoc6(p, (int)swDocumentTypes_e.swDocPART, (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref e, ref w); }
                finally { SW.App.DocumentVisible(true, (int)swDocumentTypes_e.swDocPART); }
                abri = true;
            }
            var ejes = new List<string>();
            foreach (Body2 b in (object[])((PartDoc)m).GetBodies2((int)swBodyType_e.swSolidBody, true))
                foreach (Face2 f in (object[])b.GetFaces())
                {
                    var s = (Surface)f.GetSurface(); if (!s.IsCylinder()) continue;
                    var c = (double[])s.CylinderParams;   // x y z, eje, radio (m)
                    if (Math.Abs(c[6] * 2000 - d) > 0.05) continue;
                    string t = string.Format("x {0,8:0.00}  y {1,6:0.00}  z {2,6:0.00}  eje ({3:0},{4:0},{5:0})", c[0] * 1000 + dx, c[1] * 1000, c[2] * 1000, c[3], c[4], c[5]);
                    // el punto del eje puede estar en cualquier altura: se informa x y z (el eje va en y)
                    string k = string.Format("{0:0.00}|{1:0.00}", c[0] * 1000 + dx, c[2] * 1000);
                    if (!ejes.Contains(k)) { ejes.Add(k); Console.WriteLine("  " + System.IO.Path.GetFileNameWithoutExtension(p) + (dx != 0 ? " (+" + dx.ToString("0.000") + ")" : "") + ": " + t); }
                }
            if (abri) SW.App.CloseDoc(m.GetTitle());
        }
    }
}
