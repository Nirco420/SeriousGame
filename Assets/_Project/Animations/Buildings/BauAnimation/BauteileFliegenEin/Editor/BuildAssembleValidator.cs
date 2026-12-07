using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Weissenhorn.BuildAssemble.EditorTools
{
    /// <summary>Prüft ein Gebäude, ob es für „Bauteile fliegen ein“ taugt, und erklärt Probleme.</summary>
    public static class BuildAssembleValidator
    {
        public struct Report
        {
            public List<BuildAssemblePartFinder.FoundPart> parts;
            public List<string> errors, warnings, infos;
            public bool Ok => errors.Count == 0;
        }

        public static Report Check(GameObject go)
        {
            var r = new Report
            {
                parts = BuildAssemblePartFinder.Find(go.transform),
                errors = new List<string>(),
                warnings = new List<string>(),
                infos = new List<string>()
            };

            if (r.parts.Count == 0)
                r.errors.Add("Keine sichtbaren Bauteile gefunden (kein MeshRenderer unter dem Gebäude, oder alles ignoriert).");
            else if (r.parts.Count == 1)
                r.infos.Add("Nur ein Bauteil: Das ganze Gebäude fällt als Ganzes. Für den vollen Effekt das Modell in Teile zerlegen (Mauern, Dach, Tür …) – siehe Anleitung Teil A, Schritt 4.");
            else
            {
                int groups = r.parts[r.parts.Count - 1].group + 1;
                r.infos.Add($"{r.parts.Count} Bauteile in {groups} Flug-Gruppen.");
            }
            if (r.parts.Count > 30)
                r.infos.Add("Sehr viele Teile: Kleinteile (Fenster, Balken) besser unter ein gemeinsames Objekt hängen oder per „Bauteil“-Nummer gruppieren.");

            if (go.GetComponentInChildren<LODGroup>(true) != null)
                r.warnings.Add("LOD Group gefunden: Im Modus „Automatisch“ würden die LOD-Stufen als Teile erkannt. Profil auf „Markierte Teile“ oder „Liste“ stellen und nur die echten Bauteile eintragen.");

            foreach (Transform t in go.GetComponentsInChildren<Transform>(true))
            {
                var flags = GameObjectUtility.GetStaticEditorFlags(t.gameObject);
                if ((flags & StaticEditorFlags.BatchingStatic) != 0)
                {
                    r.warnings.Add($"„{t.name}“ ist „Batching Static“: Statisch gebatchte Teile können sich nicht bewegen. Häkchen oben rechts im Inspector bei „Static“ → „Batching Static“ entfernen.");
                    break;
                }
            }

            foreach (Animator a in go.GetComponentsInChildren<Animator>(true))
                if (a.runtimeAnimatorController != null)
                {
                    r.warnings.Add($"Animator an „{a.name}“: Animiert er Position/Skalierung der Bauteile, überschreibt er die Bauanimation. Erst nach onFinished einschalten.");
                    break;
                }

            foreach (Rigidbody rb in go.GetComponentsInChildren<Rigidbody>(true))
                if (!rb.isKinematic)
                {
                    r.warnings.Add($"Rigidbody an „{rb.name}“ ist nicht kinematisch – die Physik würde gegen die Animation arbeiten.");
                    break;
                }

            foreach (var p in r.parts)
                if (p.transform == go.transform && r.parts.Count > 1)
                    r.warnings.Add("Die Gebäude-Wurzel ist selbst als Bauteil eingetragen – dann fliegen alle Teile doppelt.");

            return r;
        }

        public static string ToText(GameObject go, Report r)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"„{go.name}“: {(r.Ok ? (r.warnings.Count == 0 ? "OK" : "OK mit Hinweisen") : "Problem")}");
            foreach (string e in r.errors) sb.AppendLine("  ✖ " + e);
            foreach (string w in r.warnings) sb.AppendLine("  ⚠ " + w);
            foreach (string i in r.infos) sb.AppendLine("  • " + i);
            if (r.parts.Count > 1)
            {
                sb.Append("  Reihenfolge: ");
                int last = -1;
                foreach (var p in r.parts)
                {
                    sb.Append(p.group != last ? (last >= 0 ? "  →  " : "") : " + ");
                    sb.Append(p.transform.name);
                    last = p.group;
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}
