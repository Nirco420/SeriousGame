using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Weissenhorn.BuildAssemble.EditorTools
{
    /// <summary>
    /// Inspector für das Gebäude-Profil: zeigt die erkannten Bauteile in Flug-Reihenfolge,
    /// Warnungen und Knöpfe zum schnellen Einrichten.
    /// </summary>
    [CustomEditor(typeof(BuildAssembleProfile))]
    public class BuildAssembleProfileEditor : UnityEditor.Editor
    {
        bool showParts = true;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var profile = (BuildAssembleProfile)target;
            var report = BuildAssembleValidator.Check(profile.gameObject);

            EditorGUILayout.Space(8);
            foreach (string e in report.errors) EditorGUILayout.HelpBox(e, MessageType.Error);
            foreach (string w in report.warnings) EditorGUILayout.HelpBox(w, MessageType.Warning);
            foreach (string i in report.infos) EditorGUILayout.HelpBox(i, MessageType.Info);

            showParts = EditorGUILayout.Foldout(showParts, $"Erkannte Bauteile ({report.parts.Count}) – Flug-Reihenfolge", true);
            if (showParts)
            {
                EditorGUI.indentLevel++;
                foreach (var p in report.parts)
                {
                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.LabelField($"{p.group + 1}.", GUILayout.Width(44));
                    EditorGUILayout.ObjectField(p.transform, typeof(Transform), true);
                    if (p.marker != null) EditorGUILayout.LabelField("Bauteil", EditorStyles.miniLabel, GUILayout.Width(44));
                    EditorGUILayout.EndHorizontal();
                }
                EditorGUI.indentLevel--;
            }

            EditorGUILayout.Space(6);
            bool isAsset = EditorUtility.IsPersistent(profile);

            if (GUILayout.Button("Liste aus erkannten Teilen füllen (Modus „Liste“)"))
            {
                Undo.RecordObject(profile, "Bauteile-Liste füllen");
                var list = new List<Transform>();
                foreach (var p in report.parts) list.Add(p.transform);
                profile.parts = list.ToArray();
                profile.source = BuildAssembleProfile.PartSource.Liste;
                EditorUtility.SetDirty(profile);
            }

            using (new EditorGUI.DisabledScope(isAsset))
            {
                if (GUILayout.Button("Erkannte Teile als „Bauteil“ markieren (Modus „Markierte Teile“)"))
                {
                    foreach (var p in report.parts)
                        if (p.transform != profile.transform && p.transform.GetComponent<BuildAssemblePart>() == null)
                            Undo.AddComponent<BuildAssemblePart>(p.transform.gameObject);
                    Undo.RecordObject(profile, "Bauteile markieren");
                    profile.source = BuildAssembleProfile.PartSource.MarkierteTeile;
                    EditorUtility.SetDirty(profile);
                }
            }
            if (isAsset)
                EditorGUILayout.HelpBox("Zum Markieren einzelner Teile das Prefab öffnen (Doppelklick).", MessageType.None);

            if (Application.isPlaying && BuildAssembler.Main != null && !isAsset)
            {
                EditorGUILayout.Space(6);
                if (GUILayout.Button("▶ Jetzt bauen (Play Mode)", GUILayout.Height(28)))
                    BuildAssembler.Main.Play(profile.gameObject);
            }
        }
    }
}
