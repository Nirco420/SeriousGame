using UnityEngine;

namespace Weissenhorn.BuildAssemble
{
    /// <summary>
    /// Optional: markiert ein Bauteil und stellt es einzeln ein (Reihenfolge, Richtung, Staub …).
    /// Ohne diese Komponente funktioniert alles automatisch.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Bauteile fliegen ein/Bauteil")]
    public class BuildAssemblePart : MonoBehaviour
    {
        public enum FlyDirection { VonOben, VonDerSeite, EigeneRichtung }

        [Tooltip("Reihenfolge: kleine Zahl zuerst, gleiche Zahl = fliegen zusammen. -1 = automatisch nach Höhe (0, 1, 2 …).")]
        public int order = -1;
        [Tooltip("Zusätzliche Wartezeit nur für dieses Teil (s).")]
        public float extraDelay = 0f;
        [Tooltip("Flughöhe für dieses Teil × Faktor.")]
        [Min(0f)] public float heightMultiplier = 1f;
        public FlyDirection direction = FlyDirection.VonOben;
        [Tooltip("Nur bei „EigeneRichtung“: Richtung in Weltkoordinaten, AUS der das Teil kommt.")]
        public Vector3 customDirection = new Vector3(0f, 1f, -1f);
        public bool tilt = true;
        public bool dust = true;
        [Tooltip("Nicht animieren, ist von Anfang an da (z. B. Fundament, Bodenplatte).")]
        public bool alwaysVisible = false;
    }
}
