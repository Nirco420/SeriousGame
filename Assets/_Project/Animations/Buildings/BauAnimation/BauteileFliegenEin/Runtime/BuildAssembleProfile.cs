using UnityEngine;

namespace Weissenhorn.BuildAssemble
{
    /// <summary>
    /// Optional, kommt auf das Gebäude-Prefab (Wurzel). Legt fest, welche Objekte als Bauteile
    /// einfliegen, und kann eigene Einstellungen für genau dieses Gebäude setzen.
    /// Ohne Profil: alle direkten Kinder mit Renderer sind Bauteile.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Bauteile fliegen ein/Gebäude-Profil")]
    public class BuildAssembleProfile : MonoBehaviour
    {
        public enum PartSource
        {
            [Tooltip("Direkte Kinder mit Renderer, von unten nach oben.")] Automatisch,
            [Tooltip("Alle Objekte mit der Komponente „Bauteil“.")] MarkierteTeile,
            [Tooltip("Genau die Objekte aus der Liste, in dieser Reihenfolge.")] Liste
        }

        public PartSource source = PartSource.Automatisch;
        [Tooltip("Nur bei „Liste“: Bauteile in Flug-Reihenfolge.")]
        public Transform[] parts = new Transform[0];
        [Tooltip("Diese Objekte (samt Kindern) werden nie animiert, z. B. Schilder, Effekte, Rauch.")]
        public Transform[] ignore = new Transform[0];
        [Tooltip("Nur bei „Automatisch“: Hat das Gebäude nur eine Hülle (z. B. die FBX-Wurzel), deren Kinder als Teile nehmen.")]
        public bool unwrapSingleChild = true;
        [Tooltip("Eigene Einstellungen nur für dieses Gebäude. Leer = Standard des BuildAssembler.")]
        public BuildAssembleSettings settings;
    }
}
