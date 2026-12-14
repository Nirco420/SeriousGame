using System.Collections;
using UnityEngine;

namespace Weissenhorn.BuildAssemble
{
    /// <summary>
    /// Nur zum Ausprobieren und Feintunen: spielt die Animation für die eingetragenen Gebäude ab,
    /// beim Start, auf Knopfdruck (Spielfenster oben links) oder im Rechtsklick-Menü der Komponente.
    /// Braucht kein Input-System. Im fertigen Spiel weglassen.
    /// </summary>
    [AddComponentMenu("Bauteile fliegen ein/Tester")]
    public class BuildAssembleTester : MonoBehaviour
    {
        [SerializeField] BuildAssembler assembler;
        [Tooltip("Gebäude in der Szene, die getestet werden.")]
        [SerializeField] GameObject[] buildings = new GameObject[0];
        [SerializeField] bool playOnStart = true;
        [Tooltip("Alle n Sekunden wiederholen (0 = aus).")]
        [SerializeField] float repeatEvery = 0f;
        [Tooltip("Mehrere Gebäude nacheinander starten (s).")]
        [SerializeField] float delayBetween = 0.6f;
        [SerializeField] bool showButtons = true;

        int current;

        BuildAssembler Assembler => assembler != null ? assembler : BuildAssembler.Main;

        IEnumerator Start()
        {
            if (playOnStart)
            {
                yield return null;
                PlayAll();
            }
            while (repeatEvery > 0f)
            {
                yield return new WaitForSeconds(repeatEvery);
                PlayAll();
            }
        }

        [ContextMenu("Alle Gebäude bauen")]
        public void PlayAll()
        {
            StopAllCoroutinesExceptLoop();
            StartCoroutine(PlaySequence());
        }

        [ContextMenu("Nächstes Gebäude bauen")]
        public void PlayNext()
        {
            if (buildings.Length == 0 || Assembler == null) return;
            current = (current + 1) % buildings.Length;
            if (buildings[current] != null) Assembler.Play(buildings[current]);
        }

        IEnumerator PlaySequence()
        {
            foreach (GameObject b in buildings)
            {
                if (b == null || Assembler == null) continue;
                Assembler.Play(b);
                yield return new WaitForSeconds(delayBetween);
            }
        }

        void StopAllCoroutinesExceptLoop()
        {
            if (Assembler != null) Assembler.CompleteAll();
        }

        void OnGUI()
        {
            if (!showButtons) return;
            float s = Mathf.Max(1f, Screen.height / 900f);
            var old = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
            GUILayout.BeginArea(new Rect(10, 10, 230, 200));
            GUILayout.Label("Bauteile fliegen ein – Test");
            if (GUILayout.Button("Alle bauen", GUILayout.Height(34))) PlayAll();
            if (GUILayout.Button("Nächstes bauen", GUILayout.Height(34))) PlayNext();
            if (Assembler != null && Assembler.ActiveCount > 0 && GUILayout.Button("Sofort fertig", GUILayout.Height(28)))
                Assembler.CompleteAll();
            GUILayout.EndArea();
            GUI.matrix = old;
        }
    }
}
