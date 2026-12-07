using UnityEngine;

namespace Weissenhorn.BuildAssemble
{
    /// <summary>
    /// Wie sich „Bauteile fliegen ein“ anfühlt: Höhe, Tempo, Aufprall, Schluss-Hüpfer.
    /// Als Asset anlegen (Rechtsklick → Create → Bauteile fliegen ein → Einstellungen).
    /// Ein Asset gilt als Standard am BuildAssembler; einzelne Gebäude können über ihr Profil
    /// ein anderes nutzen (z. B. „Groß“ für Kirche und Rathaus).
    /// </summary>
    [CreateAssetMenu(menuName = "Bauteile fliegen ein/Einstellungen", fileName = "Bauteile_Einstellungen")]
    public class BuildAssembleSettings : ScriptableObject
    {
        [Header("Flug")]
        [Tooltip("Aus dieser Höhe (m) fallen die Teile.")]
        public float dropHeight = 2.2f;
        [Tooltip("Höhe mit der Gebäudegröße mitwachsen lassen (größere Häuser → Teile kommen von weiter oben).")]
        public bool scaleWithBuildingSize = true;
        [Tooltip("Gebäudehöhe (m), für die dropHeight gedacht ist.")]
        public float referenceHeight = 2f;
        [Tooltip("Zufälliger seitlicher Versatz beim Start (m).")]
        public float sideScatter = 0.6f;
        [Tooltip("Zufällige Schräglage beim Start (Grad).")]
        public float startTilt = 35f;
        [Tooltip("Flugzeit eines Teils (s).")]
        public float partDuration = 0.32f;

        [Header("Reihenfolge")]
        [Tooltip("Abstand zwischen zwei Teilen (s).")]
        public float stagger = 0.14f;
        [Tooltip("Gebäude mit vielen Teilen werden automatisch schneller, damit das Zusammenbauen nie länger dauert (s).")]
        public float maxAssembleTime = 2.5f;

        [Header("Landung")]
        [Range(0f, 0.5f)] public float partSquash = 0.25f;
        [Tooltip("Nachfedern nach der Landung (s).")]
        public float partSettle = 0.22f;
        [Tooltip("Größe der Staubwolke pro Teil (1 = so breit wie das Teil).")]
        public float partDustScale = 0.45f;

        [Header("Schluss")]
        [Tooltip("Das ganze Haus hüpft einmal (m).")]
        public float finalHop = 0.25f;
        public float finalDuration = 0.4f;
        [Range(0f, 0.4f)] public float finalSquash = 0.15f;
        public bool sparkle = true;

        [Header("Kamera")]
        [Range(0f, 1f)] public float partTrauma = 0.12f;
        [Range(0f, 1f)] public float finalTrauma = 0.3f;
        [Tooltip("Kurzer Zoom-Ruck am Schluss (Grad Sichtfeld).")]
        public float finalFovKick = 2f;

        [Header("Ton")]
        [Tooltip("Tonhöhe steigt mit jedem Teil um diesen Wert.")]
        public float pitchStep = 0.06f;

        public static BuildAssembleSettings CreateDefault()
        {
            var s = CreateInstance<BuildAssembleSettings>();
            s.name = "Standard (eingebaut)";
            s.hideFlags = HideFlags.DontSave;
            return s;
        }
    }
}
