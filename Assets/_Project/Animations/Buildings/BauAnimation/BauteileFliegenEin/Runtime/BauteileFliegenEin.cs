using System;
using System.Collections.Generic;
using UnityEngine;
using Weissenhorn.BuildAssemble;

/// <summary>
/// Ein-Zeilen-Aufruf für „Bauteile fliegen ein“:
///
///     BauteileFliegenEin.Abspielen(gebaeude);
///
/// - Animiert wird nur, wenn am Gebäude-Prefab die Komponente „Mit Bauanimation“ hängt. Alles andere erscheint sofort.
/// - Liegt keine „BauAnimation“ in der Szene, wird automatisch eine angelegt (dann ohne Staub und Ton).
/// - Ist das Gebäude nur EIN Mesh, wird es zur Laufzeit automatisch in Teile zerlegt
///   (lose Teile aus Blender, sonst in Höhen-Schichten). Nach der Animation steht wieder das Original da.
/// - Für Builds am FBX im Import-Fenster „Read/Write“ anhaken, sonst kann Unity das Mesh nicht zerlegen.
/// </summary>
public static class BauteileFliegenEin
{
    /// <summary>Höchstens so viele Teile entstehen beim automatischen Zerlegen.</summary>
    public static int maxTeile = 8;

    /// <summary>Hat ein Gebäude schon so viele eigene Teile, wird nichts zerlegt.</summary>
    const int MinEigeneTeile = 3;

    class Stueck
    {
        public Mesh mesh;
        public Vector3 mitte;
    }

    // Jedes Mesh wird nur einmal zerlegt, danach wiederverwendet.
    static readonly Dictionary<Mesh, List<Stueck>> cache = new Dictionary<Mesh, List<Stueck>>();

    public static void Abspielen(GameObject gebaeude, Action fertig = null)
    {
        // Animiert werden nur Gebäude, an deren Prefab die Komponente „Mit Bauanimation“ hängt
        if (gebaeude == null || gebaeude.activeInHierarchy == false || gebaeude.GetComponentInChildren<MitBauanimation>(true) == null)
        {
            if (fertig != null) fertig();
            return;
        }

        BuildAssembler animation = BuildAssembler.Main;
        if (animation == null)
        {
            animation = new GameObject("BauAnimation (automatisch)").AddComponent<BuildAssembler>();
        }

        // Läuft schon eine Animation an diesem Gebäude, erst sauber beenden (räumt alte Teile weg)
        animation.Complete(gebaeude);

        Action aufraeumen = Zerlegen(gebaeude);

        animation.Play(gebaeude, () =>
        {
            if (aufraeumen != null) aufraeumen();
            if (fertig != null) fertig();
        });
    }

    // ------------------------------------------------------------------ Zerlegen

    /// <summary>
    /// Ist das Gebäude im Grunde ein einziges Mesh, wird dieses ausgeblendet und durch Teil-Objekte ersetzt.
    /// Gibt das Aufräumen zurück (oder null, wenn nichts zu tun war).
    /// </summary>
    static Action Zerlegen(GameObject gebaeude)
    {
        List<BuildAssemblePartFinder.FoundPart> gefunden = BuildAssemblePartFinder.Find(gebaeude.transform);

        MeshRenderer haupt = null;
        MeshFilter hauptFilter = null;
        float groesste = -1f;

        foreach (MeshRenderer r in gebaeude.GetComponentsInChildren<MeshRenderer>())
        {
            if (r.enabled == false) continue;
            MeshFilter f = r.GetComponent<MeshFilter>();
            if (f == null || f.sharedMesh == null) continue;
            Vector3 s = r.bounds.size;
            float v = s.x * s.y * s.z;
            if (v > groesste)
            {
                groesste = v;
                haupt = r;
                hauptFilter = f;
            }
        }

        if (haupt == null) return null;

        // Welches gefundene Bauteil enthält das Haupt-Mesh?
        int hauptTeil = -1;
        for (int i = 0; i < gefunden.Count; i++)
        {
            if (haupt.transform == gefunden[i].transform || haupt.transform.IsChildOf(gefunden[i].transform))
            {
                hauptTeil = i;
                break;
            }
        }
        if (hauptTeil < 0) return null;

        // Zerlegen nur, wenn dieses Bauteil nur aus dem einen Mesh besteht
        // und es entweder kaum andere Teile gibt oder das Mesh fast das ganze Gebäude ist.
        int renderer = 0;
        foreach (Renderer r in gefunden[hauptTeil].transform.GetComponentsInChildren<Renderer>())
        {
            if (!(r is ParticleSystemRenderer) && !(r is TrailRenderer) && !(r is LineRenderer)) renderer++;
        }
        if (renderer != 1) return null;

        Vector3 ganz = BuildAssemblePartFinder.WorldBounds(gebaeude.transform).size;
        float anteil = groesste / Mathf.Max(1e-6f, ganz.x * ganz.y * ganz.z);
        if (gefunden.Count >= MinEigeneTeile && anteil < 0.7f) return null;

        Mesh original = hauptFilter.sharedMesh;
        if (original.isReadable == false && Application.isEditor == false)
        {
            Debug.LogWarning($"[Bauteile fliegen ein] „{original.name}“ kann nicht zerlegt werden: am FBX „Read/Write“ anhaken.", gebaeude);
            return null;
        }

        List<Stueck> stuecke;
        if (cache.TryGetValue(original, out stuecke) == false)
        {
            Vector3 oben = haupt.transform.InverseTransformDirection(Vector3.up).normalized;
            stuecke = MeshZerlegen(original, oben);
            cache[original] = stuecke;
        }

        if (stuecke == null || stuecke.Count < 2) return null;

        // Teil-Objekte anlegen (liegen im selben Raum wie das Original-Mesh)
        Material[] materialien = haupt.sharedMaterials;
        var teile = new List<GameObject>();
        var transforms = new Transform[stuecke.Count];
        for (int i = 0; i < stuecke.Count; i++)
        {
            var go = new GameObject("Bauteil " + (i + 1));
            go.layer = haupt.gameObject.layer;
            go.transform.SetParent(haupt.transform, false);
            go.transform.localPosition = stuecke[i].mitte;
            go.AddComponent<MeshFilter>().sharedMesh = stuecke[i].mesh;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterials = materialien;
            mr.shadowCastingMode = haupt.shadowCastingMode;
            mr.receiveShadows = haupt.receiveShadows;
            teile.Add(go);
            transforms[i] = go.transform;
        }
        haupt.enabled = false;

        // Die übrigen Bauteile des Gebäudes fliegen weiterhin mit; alle von unten nach oben sortiert
        var liste = new List<Transform>(transforms);
        for (int i = 0; i < gefunden.Count; i++)
        {
            if (i != hauptTeil) liste.Add(gefunden[i].transform);
        }
        liste.Sort((a, b) => BuildAssemblePartFinder.WorldBounds(a).min.y.CompareTo(BuildAssemblePartFinder.WorldBounds(b).min.y));

        // Profil: genau diese Teile in dieser Reihenfolge (vorhandenes Profil wird danach wiederhergestellt)
        BuildAssembleProfile profil = gebaeude.GetComponent<BuildAssembleProfile>();
        bool profilNeu = profil == null;
        if (profilNeu) profil = gebaeude.AddComponent<BuildAssembleProfile>();
        BuildAssembleProfile.PartSource alteQuelle = profil.source;
        Transform[] alteTeile = profil.parts;
        profil.source = BuildAssembleProfile.PartSource.Liste;
        profil.parts = liste.ToArray();

        return () =>
        {
            foreach (GameObject go in teile)
            {
                if (go != null) UnityEngine.Object.Destroy(go);
            }
            if (haupt != null) haupt.enabled = true;
            if (profil != null)
            {
                if (profilNeu)
                {
                    UnityEngine.Object.Destroy(profil);
                }
                else
                {
                    profil.source = alteQuelle;
                    profil.parts = alteTeile;
                }
            }
        };
    }

    class Insel
    {
        public List<int> dreiecke = new List<int>();   // Index des ersten Eckpunkts im Dreieck-Array, pro Submesh codiert
        public Bounds grenzen;
        public bool hatGrenzen;

        public void Erweitern(Vector3 p)
        {
            if (hatGrenzen) grenzen.Encapsulate(p);
            else { grenzen = new Bounds(p, Vector3.zero); hatGrenzen = true; }
        }

        public float Groesse
        {
            get
            {
                Vector3 s = grenzen.size;
                return s.x * s.y * s.z + (s.x + s.y + s.z) * 0.0001f;
            }
        }
    }

    static List<Stueck> MeshZerlegen(Mesh mesh, Vector3 oben)
    {
        Vector3[] pos = mesh.vertices;
        int subCount = mesh.subMeshCount;
        var tris = new int[subCount][];
        for (int s = 0; s < subCount; s++) tris[s] = mesh.GetTriangles(s);

        // 1) Eckpunkte an gleicher Stelle verschweißen (Unity trennt sie an Kanten/UV-Nähten)
        float eps = Mathf.Max(1e-6f, mesh.bounds.size.magnitude * 1e-5f);
        var eltern = new int[pos.Length];
        var anStelle = new Dictionary<Vector3Int, int>();
        for (int i = 0; i < pos.Length; i++)
        {
            Vector3 p = pos[i];
            var key = new Vector3Int(Mathf.RoundToInt(p.x / eps), Mathf.RoundToInt(p.y / eps), Mathf.RoundToInt(p.z / eps));
            int erster;
            if (anStelle.TryGetValue(key, out erster)) eltern[i] = erster;
            else { anStelle[key] = i; eltern[i] = i; }
        }

        // 2) Zusammenhängende Dreiecke finden (lose Teile)
        for (int s = 0; s < subCount; s++)
        {
            int[] t = tris[s];
            for (int i = 0; i < t.Length; i += 3)
            {
                Vereinen(eltern, t[i], t[i + 1]);
                Vereinen(eltern, t[i], t[i + 2]);
            }
        }

        var inselVon = new Dictionary<int, Insel>();
        var inseln = new List<Insel>();
        for (int s = 0; s < subCount; s++)
        {
            int[] t = tris[s];
            for (int i = 0; i < t.Length; i += 3)
            {
                int wurzel = Finden(eltern, t[i]);
                Insel insel;
                if (inselVon.TryGetValue(wurzel, out insel) == false)
                {
                    insel = new Insel();
                    inselVon[wurzel] = insel;
                    inseln.Add(insel);
                }
                insel.dreiecke.Add(s * 100000000 + i);
                insel.Erweitern(pos[t[i]]);
                insel.Erweitern(pos[t[i + 1]]);
                insel.Erweitern(pos[t[i + 2]]);
            }
        }

        // 3) Zu wenige lose Teile → in Höhen-Schichten schneiden
        if (inseln.Count < MinEigeneTeile)
        {
            inseln = NachHoeheSchneiden(pos, tris, oben, Mathf.Clamp(maxTeile / 2 + 1, 3, 5));
        }

        // 4) Zu viele Teile → kleinstes Teil mit dem nächstgelegenen verschmelzen
        while (inseln.Count > maxTeile)
        {
            int klein = 0;
            for (int i = 1; i < inseln.Count; i++)
                if (inseln[i].Groesse < inseln[klein].Groesse) klein = i;

            int naechste = -1;
            float best = float.MaxValue;
            for (int i = 0; i < inseln.Count; i++)
            {
                if (i == klein) continue;
                float d = (inseln[i].grenzen.center - inseln[klein].grenzen.center).sqrMagnitude;
                if (d < best) { best = d; naechste = i; }
            }

            inseln[naechste].dreiecke.AddRange(inseln[klein].dreiecke);
            inseln[naechste].grenzen.Encapsulate(inseln[klein].grenzen);
            inseln.RemoveAt(klein);
        }

        // 5) Von unten nach oben sortieren
        inseln.Sort((a, b) => Unterkante(a.grenzen, oben).CompareTo(Unterkante(b.grenzen, oben)));

        var ergebnis = new List<Stueck>();
        foreach (Insel insel in inseln)
        {
            ergebnis.Add(TeilMeshBauen(mesh, pos, tris, insel));
        }
        return ergebnis;
    }

    static List<Insel> NachHoeheSchneiden(Vector3[] pos, int[][] tris, Vector3 oben, int schichten)
    {
        float min = float.MaxValue, max = float.MinValue;
        foreach (Vector3 p in pos)
        {
            float h = Vector3.Dot(p, oben);
            min = Mathf.Min(min, h);
            max = Mathf.Max(max, h);
        }

        var ergebnis = new List<Insel>();
        for (int i = 0; i < schichten; i++) ergebnis.Add(new Insel());

        for (int s = 0; s < tris.Length; s++)
        {
            int[] t = tris[s];
            for (int i = 0; i < t.Length; i += 3)
            {
                Vector3 mitte = (pos[t[i]] + pos[t[i + 1]] + pos[t[i + 2]]) / 3f;
                float rel = Mathf.InverseLerp(min, max, Vector3.Dot(mitte, oben));
                int schicht = Mathf.Min(schichten - 1, (int)(rel * schichten));
                Insel insel = ergebnis[schicht];
                insel.dreiecke.Add(s * 100000000 + i);
                insel.Erweitern(pos[t[i]]);
                insel.Erweitern(pos[t[i + 1]]);
                insel.Erweitern(pos[t[i + 2]]);
            }
        }

        ergebnis.RemoveAll(x => x.dreiecke.Count == 0);
        return ergebnis;
    }

    static Stueck TeilMeshBauen(Mesh quelle, Vector3[] pos, int[][] tris, Insel insel)
    {
        Vector3[] normalen = quelle.normals;
        Vector4[] tangenten = quelle.tangents;
        Vector2[] uv = quelle.uv;
        Vector2[] uv2 = quelle.uv2;
        Color[] farben = quelle.colors;

        Vector3 mitte = insel.grenzen.center;
        var neuIndex = new Dictionary<int, int>();
        var v = new List<Vector3>();
        var n = new List<Vector3>();
        var tg = new List<Vector4>();
        var u1 = new List<Vector2>();
        var u2 = new List<Vector2>();
        var c = new List<Color>();
        var subTris = new List<int>[tris.Length];
        for (int s = 0; s < tris.Length; s++) subTris[s] = new List<int>();

        foreach (int code in insel.dreiecke)
        {
            int s = code / 100000000;
            int i = code % 100000000;
            for (int k = 0; k < 3; k++)
            {
                int alt = tris[s][i + k];
                int neu;
                if (neuIndex.TryGetValue(alt, out neu) == false)
                {
                    neu = v.Count;
                    neuIndex[alt] = neu;
                    v.Add(pos[alt] - mitte);
                    if (normalen.Length == pos.Length) n.Add(normalen[alt]);
                    if (tangenten.Length == pos.Length) tg.Add(tangenten[alt]);
                    if (uv.Length == pos.Length) u1.Add(uv[alt]);
                    if (uv2.Length == pos.Length) u2.Add(uv2[alt]);
                    if (farben.Length == pos.Length) c.Add(farben[alt]);
                }
                subTris[s].Add(neu);
            }
        }

        var mesh = new Mesh();
        mesh.name = quelle.name + " (Bauteil)";
        if (v.Count > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(v);
        if (n.Count == v.Count) mesh.SetNormals(n);
        if (tg.Count == v.Count) mesh.SetTangents(tg);
        if (u1.Count == v.Count) mesh.SetUVs(0, u1);
        if (u2.Count == v.Count) mesh.SetUVs(1, u2);
        if (c.Count == v.Count) mesh.SetColors(c);
        mesh.subMeshCount = tris.Length;
        for (int s = 0; s < tris.Length; s++) mesh.SetTriangles(subTris[s], s);
        mesh.RecalculateBounds();
        if (n.Count != v.Count) mesh.RecalculateNormals();

        return new Stueck { mesh = mesh, mitte = mitte };
    }

    static float Unterkante(Bounds b, Vector3 oben)
    {
        // tiefster Eckpunkt der Box entlang „oben“
        Vector3 e = b.extents;
        return Vector3.Dot(b.center, oben) - (Mathf.Abs(oben.x) * e.x + Mathf.Abs(oben.y) * e.y + Mathf.Abs(oben.z) * e.z);
    }

    static int Finden(int[] eltern, int i)
    {
        while (eltern[i] != i)
        {
            eltern[i] = eltern[eltern[i]];
            i = eltern[i];
        }
        return i;
    }

    static void Vereinen(int[] eltern, int a, int b)
    {
        a = Finden(eltern, a);
        b = Finden(eltern, b);
        if (a != b) eltern[b] = a;
    }
}
