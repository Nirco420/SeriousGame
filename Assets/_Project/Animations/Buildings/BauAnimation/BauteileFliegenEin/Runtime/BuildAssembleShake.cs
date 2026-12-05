using UnityEngine;

namespace Weissenhorn.BuildAssemble
{
    /// <summary>
    /// Kamera-Wackeln mit „Trauma“: AddTrauma(0..1) aufrufen, das Wackeln klingt von selbst ab.
    /// Verträgt sich mit Kamera-Skripten (z. B. Karussell-Drehung): Bewegt ein anderes Skript die
    /// Kamera, wird das als neue Grundposition übernommen.
    /// Auf die Kamera legen (oder auf ihr Eltern-Objekt). Optional: Wer schon ein eigenes Kamera-Wackeln
    /// hat (z. B. Cinemachine), lässt das weg und nutzt das Event „onShake“ am BuildAssembler.
    /// </summary>
    [DefaultExecutionOrder(10000)]
    [AddComponentMenu("Bauteile fliegen ein/Kamera-Wackeln")]
    public class BuildAssembleShake : MonoBehaviour
    {
        [Tooltip("Größter Versatz bei vollem Trauma (m).")]
        [SerializeField] float maxOffset = 0.18f;
        [Tooltip("Größte Drehung um die Blickachse (Grad).")]
        [SerializeField] float maxRoll = 1.6f;
        [SerializeField] float frequency = 24f;
        [Tooltip("Abbau pro Sekunde.")]
        [SerializeField] float decay = 1.8f;
        // Für Barrierefreiheit global abschaltbar, z. B. über die Optionen.
        public static bool Enabled = true;

        [Tooltip("Dauer des Zoom-Rucks (Sekunden).")]
        [SerializeField] float kickDuration = 0.22f;

        float trauma;
        float seed;
        bool applied;
        Vector3 basePos, appliedPos;
        Quaternion baseRot, appliedRot;

        Camera cam;
        float kickAmount;
        float kickTime = -1f;
        float baseFov, appliedFov;   // bei orthografischer Kamera: orthographicSize
        bool fovApplied;

        public float Trauma => trauma;

        void Awake()
        {
            seed = Random.value * 100f;
            cam = GetComponentInChildren<Camera>();
        }

        public void AddTrauma(float amount)
        {
            if (!Enabled) return;
            trauma = Mathf.Clamp01(trauma + amount);
        }

        /// <summary>Kurzer Zoom-Ruck: Sichtfeld wird um „degrees“ enger und federt zurück.</summary>
        public void Kick(float degrees)
        {
            if (!Enabled || cam == null || degrees <= 0f) return;
            kickAmount = degrees;
            kickTime = 0f;
        }

        float Zoom
        {
            get => cam.orthographic ? cam.orthographicSize : cam.fieldOfView;
            set { if (cam.orthographic) cam.orthographicSize = value; else cam.fieldOfView = value; }
        }

        void UpdateKick()
        {
            if (cam == null) return;
            bool untouched = fovApplied && Mathf.Approximately(Zoom, appliedFov);
            if (!untouched) baseFov = Zoom;

            if (kickTime < 0f)
            {
                if (fovApplied) { Zoom = baseFov; fovApplied = false; }
                return;
            }

            kickTime += Time.unscaledDeltaTime;
            float p = kickTime / Mathf.Max(0.01f, kickDuration);
            if (p >= 1f)
            {
                kickTime = -1f;
                Zoom = baseFov;
                fovApplied = false;
                return;
            }
            // schnell rein, weich und mit leichtem Überschwingen zurück
            float k;
            if (p < 0.15f)
            {
                k = Mathf.Sin(p / 0.15f * Mathf.PI * 0.5f);
            }
            else
            {
                float q = (p - 0.15f) / 0.85f;
                k = (1f - q) * (1f - q) * Mathf.Cos(q * Mathf.PI * 1.5f);
            }
            // orthografisch: „Grad“ als Prozent der Größe
            appliedFov = cam.orthographic ? baseFov * (1f - kickAmount * 0.01f * k) : baseFov - kickAmount * k;
            Zoom = appliedFov;
            fovApplied = true;
        }

        void LateUpdate()
        {
            UpdateKick();

            // Hat jemand anderes die Kamera seit unserem letzten Schreiben bewegt? Dann neue Basis.
            bool untouched = applied && transform.localPosition == appliedPos && transform.localRotation == appliedRot;
            if (!untouched)
            {
                basePos = transform.localPosition;
                baseRot = transform.localRotation;
            }

            if (trauma <= 0f)
            {
                if (applied)
                {
                    transform.SetLocalPositionAndRotation(basePos, baseRot);
                    applied = false;
                }
                return;
            }

            trauma = Mathf.Max(0f, trauma - decay * Time.unscaledDeltaTime);
            float s = trauma * trauma;
            float t = Time.unscaledTime * frequency;

            Vector3 offset = new Vector3(
                Mathf.PerlinNoise(seed, t) * 2f - 1f,
                Mathf.PerlinNoise(seed + 13.7f, t) * 2f - 1f,
                0f) * (maxOffset * s);
            float roll = (Mathf.PerlinNoise(seed + 29.1f, t) * 2f - 1f) * maxRoll * s;

            appliedPos = basePos + baseRot * offset;
            appliedRot = baseRot * Quaternion.Euler(0f, 0f, roll);
            transform.SetLocalPositionAndRotation(appliedPos, appliedRot);
            applied = true;
        }

        void OnDisable()
        {
            if (applied)
            {
                transform.SetLocalPositionAndRotation(basePos, baseRot);
                applied = false;
            }
            trauma = 0f;
            if (fovApplied && cam != null) Zoom = baseFov;
            fovApplied = false;
            kickTime = -1f;
        }
    }
}
