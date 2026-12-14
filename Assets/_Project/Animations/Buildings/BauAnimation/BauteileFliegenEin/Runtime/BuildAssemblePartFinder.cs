using System.Collections.Generic;
using UnityEngine;

namespace Weissenhorn.BuildAssemble
{
    /// <summary>
    /// Findet die Bauteile eines Gebäudes und ihre Reihenfolge. Wird von der Animation und vom
    /// Inspector (Vorschau der Reihenfolge) benutzt, damit beide garantiert dasselbe zeigen.
    /// </summary>
    public static class BuildAssemblePartFinder
    {
        public struct FoundPart
        {
            public Transform transform;
            /// <summary>Flug-Gruppe 0, 1, 2 … (gleiche Gruppe = fliegen zusammen).</summary>
            public int group;
            /// <summary>Optionale Einzel-Einstellungen (kann null sein).</summary>
            public BuildAssemblePart marker;
        }

        public static List<FoundPart> Find(Transform root, BuildAssembleProfile profile = null)
        {
            var result = new List<FoundPart>();
            if (root == null) return result;
            if (profile == null) profile = root.GetComponent<BuildAssembleProfile>();

            var ignore = new HashSet<Transform>();
            if (profile != null && profile.ignore != null)
                foreach (Transform t in profile.ignore) if (t != null) ignore.Add(t);

            var source = profile != null ? profile.source : BuildAssembleProfile.PartSource.Automatisch;
            var candidates = new List<Transform>();
            bool keepListOrder = false;

            switch (source)
            {
                case BuildAssembleProfile.PartSource.Liste:
                    keepListOrder = true;
                    if (profile.parts != null)
                        foreach (Transform t in profile.parts)
                            if (t != null && !IsIgnored(t, root, ignore) && !candidates.Contains(t)) candidates.Add(t);
                    break;

                case BuildAssembleProfile.PartSource.MarkierteTeile:
                    foreach (BuildAssemblePart m in root.GetComponentsInChildren<BuildAssemblePart>(true))
                    {
                        if (IsIgnored(m.transform, root, ignore)) continue;
                        // verschachtelte Markierungen: nur die äußerste zählt
                        bool nested = false;
                        for (Transform p = m.transform.parent; p != null && p != root.parent; p = p.parent)
                            if (p.GetComponent<BuildAssemblePart>() != null) { nested = true; break; }
                        if (!nested) candidates.Add(m.transform);
                    }
                    break;

                default:
                    AddRenderingChildren(root, root, ignore, candidates);
                    bool unwrap = profile == null || profile.unwrapSingleChild;
                    int guard = 0;
                    while (unwrap && candidates.Count == 1 && guard++ < 8)
                    {
                        var inner = new List<Transform>();
                        AddRenderingChildren(candidates[0], root, ignore, inner);
                        if (inner.Count < 2) break;
                        candidates = inner;
                    }
                    break;
            }

            // „Immer sichtbar“ raus
            candidates.RemoveAll(t =>
            {
                var m = t.GetComponent<BuildAssemblePart>();
                return m != null && m.alwaysVisible;
            });

            if (candidates.Count == 0)
            {
                if (source == BuildAssembleProfile.PartSource.Automatisch && HasRenderer(root))
                    result.Add(new FoundPart { transform = root, group = 0, marker = root.GetComponent<BuildAssemblePart>() });
                return result;
            }

            // Automatische Platzierung: von unten nach oben, dann von links nach rechts
            var autoRank = new Dictionary<Transform, int>();
            var sorted = new List<Transform>(candidates);
            if (!keepListOrder)
                sorted.Sort((a, b) => SortKey(a).CompareTo(SortKey(b)));
            for (int i = 0; i < sorted.Count; i++) autoRank[sorted[i]] = i;

            // Endgültige Nummer: eigene Nummer (Bauteil.order) oder automatische
            var entries = new List<(Transform t, int order, int tiebreak, BuildAssemblePart marker)>();
            foreach (Transform t in candidates)
            {
                var m = t.GetComponent<BuildAssemblePart>();
                int order = m != null && m.order >= 0 ? m.order : autoRank[t];
                entries.Add((t, order, autoRank[t], m));
            }
            entries.Sort((a, b) => a.order != b.order ? a.order.CompareTo(b.order) : a.tiebreak.CompareTo(b.tiebreak));

            int group = -1, lastOrder = int.MinValue;
            foreach (var e in entries)
            {
                if (e.order != lastOrder) { group++; lastOrder = e.order; }
                result.Add(new FoundPart { transform = e.t, group = group, marker = e.marker });
            }
            return result;
        }

        static void AddRenderingChildren(Transform parent, Transform root, HashSet<Transform> ignore, List<Transform> list)
        {
            foreach (Transform child in parent)
            {
                if (!child.gameObject.activeSelf || IsIgnored(child, root, ignore)) continue;
                if (HasRenderer(child)) list.Add(child);
            }
        }

        static bool HasRenderer(Transform t)
        {
            foreach (Renderer r in t.GetComponentsInChildren<Renderer>(false))
                if (!(r is ParticleSystemRenderer) && !(r is TrailRenderer) && !(r is LineRenderer)) return true;
            return false;
        }

        static bool IsIgnored(Transform t, Transform root, HashSet<Transform> ignore)
        {
            for (Transform p = t; p != null; p = p.parent)
            {
                if (ignore.Contains(p)) return true;
                if (p == root) break;
            }
            return false;
        }

        static float SortKey(Transform t)
        {
            Bounds b = WorldBounds(t);
            return b.min.y * 100f + b.center.x * 0.1f + b.center.z * 0.001f;
        }

        /// <summary>Weltgrenzen aller Renderer. Funktioniert auch im Editor an Prefabs ohne Szene.</summary>
        public static Bounds WorldBounds(Transform t)
        {
            bool has = false;
            Bounds result = new Bounds(t.position, Vector3.zero);
            foreach (Renderer r in t.GetComponentsInChildren<Renderer>(false))
            {
                if (r is ParticleSystemRenderer || r is TrailRenderer || r is LineRenderer) continue;
                Bounds b = r.bounds;
                if (b.size.sqrMagnitude < 1e-8f)
                {
                    // Prefab-Asset außerhalb der Szene: aus dem Mesh berechnen
                    var mf = r.GetComponent<MeshFilter>();
                    if (mf == null || mf.sharedMesh == null) continue;
                    b = TransformBounds(mf.sharedMesh.bounds, r.transform.localToWorldMatrix);
                }
                if (!has) { result = b; has = true; }
                else result.Encapsulate(b);
            }
            return result;
        }

        static Bounds TransformBounds(Bounds local, Matrix4x4 m)
        {
            Vector3 c = local.center, e = local.extents;
            var b = new Bounds(m.MultiplyPoint3x4(c + new Vector3(-e.x, -e.y, -e.z)), Vector3.zero);
            for (int i = 1; i < 8; i++)
            {
                var corner = new Vector3((i & 1) == 0 ? -e.x : e.x, (i & 2) == 0 ? -e.y : e.y, (i & 4) == 0 ? -e.z : e.z);
                b.Encapsulate(m.MultiplyPoint3x4(c + corner));
            }
            return b;
        }
    }
}
