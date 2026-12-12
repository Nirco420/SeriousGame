using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Weissenhorn.BuildAssemble
{
    /// <summary>
    /// Bauanimation „Bauteile fliegen ein“ für beliebige Gebäude.
    /// Einmal pro Szene: das Prefab „Prefabs/BauAnimation“ in die Szene ziehen.
    /// Aufruf aus dem eigenen Bau-Code:
    ///
    ///     BuildAssembler.Main.Play(neuesGebaeude, bodenPunkt, () => produktion.Starten());
    ///
    /// Mauern, Dach, Tür usw. fallen nacheinander von oben an ihren Platz, jedes mit Plopp und Staub.
    /// Zum Schluss hüpft das ganze Haus und funkelt. Mehrere Gebäude können gleichzeitig gebaut werden.
    /// </summary>
    [AddComponentMenu("Bauteile fliegen ein/Bau-Animation (BuildAssembler)")]
    public class BuildAssembler : MonoBehaviour
    {
        /// <summary>Der zuletzt aktivierte BuildAssembler, für den bequemen Aufruf.</summary>
        public static BuildAssembler Main { get; private set; }

        [Tooltip("Standard-Einstellungen. Leer = eingebaute Werte.")]
        [SerializeField] BuildAssembleSettings defaultSettings;

        [Header("Effekte (optional)")]
        [Tooltip("Staubwolke bei jeder Landung.")]
        [SerializeField] ParticleSystem dustPrefab;
        [Tooltip("Funkeln zum Schluss.")]
        [SerializeField] ParticleSystem sparklePrefab;
        [Tooltip("Für welche Breite (m) die Effekt-Prefabs gebaut sind; sie werden passend skaliert.")]
        [SerializeField] float effectReferenceSize = 2f;

        [Header("Kamera (optional)")]
        [SerializeField] BuildAssembleShake cameraShake;
        [Tooltip("Ist kein Shake zugewiesen, an der Main Camera danach suchen.")]
        [SerializeField] bool findShakeOnMainCamera = true;
        [Tooltip("Hat die Main Camera noch keinen, beim Start automatisch einen hinzufügen.")]
        [SerializeField] bool addShakeToMainCamera = true;

        [Header("Ton (optional)")]
        [SerializeField] AudioSource audioSource;
        [Tooltip("Pro Bauteil, z. B. Hammerschlag. Tonhöhe steigt mit jedem Teil.")]
        [SerializeField] AudioClip partClip;
        [SerializeField] AudioClip finishClip;
        [SerializeField, Range(0f, 1f)] float volume = 0.8f;

        [Header("Verhalten")]
        [Tooltip("Collider des Gebäudes während der Animation abschalten (verhindert Klicks auf halbe Häuser).")]
        [SerializeField] bool disableCollidersWhileBuilding = true;
        [Tooltip("Läuft auch bei Pause (Time.timeScale = 0) weiter.")]
        [SerializeField] bool useUnscaledTime = false;

        [Header("Events")]
        public UnityEvent<GameObject> onStarted = new UnityEvent<GameObject>();
        [Tooltip("Ein Bauteil ist gelandet (Gebäude, Nummer des Teils).")]
        public UnityEvent<GameObject, int> onPartLanded = new UnityEvent<GameObject, int>();
        [Tooltip("Alle Teile sind da, das Haus hüpft (guter Moment für Sound oder Gulden-Abzug).")]
        public UnityEvent<GameObject> onImpact = new UnityEvent<GameObject>();
        public UnityEvent<GameObject> onFinished = new UnityEvent<GameObject>();
        [Tooltip("Für eigene Kamerasysteme (z. B. Cinemachine Impulse): Stärke 0..1.")]
        public UnityEvent<float> onShake = new UnityEvent<float>();

        class PartState
        {
            public Transform t;
            public Vector3 pos, scale;
            public Quaternion rot;
            public Vector3 startOffset;
            public Quaternion startRot;
            public float start;
            public bool landed, dust;
        }

        class Job
        {
            public GameObject building;
            public List<PartState> parts;
            public Coroutine routine;
            public Action onDone;
            public Vector3 rootPos, rootScale;
            public bool rootCaptured;
            public List<Collider> disabledColliders = new List<Collider>();
        }

        readonly Dictionary<GameObject, Job> jobs = new Dictionary<GameObject, Job>();
        BuildAssembleSettings builtInDefaults;

        public BuildAssembleSettings DefaultSettings
        {
            get => defaultSettings;
            set => defaultSettings = value;
        }

        // ------------------------------------------------------------------

        void OnEnable() => Main = this;

        void OnDisable()
        {
            CompleteAll();
            if (Main == this) Main = null;
        }

        void Start()
        {
            if (cameraShake == null && findShakeOnMainCamera && Camera.main != null)
            {
                cameraShake = Camera.main.GetComponentInParent<BuildAssembleShake>();
                if (cameraShake == null && addShakeToMainCamera)
                    cameraShake = Camera.main.gameObject.AddComponent<BuildAssembleShake>();
            }
        }

        /// <summary>Gebäude auf den Bodenpunkt stellen und zusammenbauen.</summary>
        public void Play(GameObject building, Vector3 groundPoint, Action onDone = null)
        {
            if (building == null) return;
            Complete(building);
            Bounds b = BuildAssemblePartFinder.WorldBounds(building.transform);
            Transform root = building.transform;
            float bottomOffset = root.position.y - b.min.y;
            root.position = new Vector3(groundPoint.x, groundPoint.y + bottomOffset, groundPoint.z);
            Play(building, onDone);
        }

        /// <summary>Gebäude dort zusammenbauen, wo es gerade steht.</summary>
        public void Play(GameObject building, Action onDone = null)
        {
            if (building == null) return;
            Complete(building);
            var job = new Job { building = building, onDone = onDone };
            jobs[building] = job;
            job.routine = StartCoroutine(Run(job));
        }

        public bool IsBuilding(GameObject building) => building != null && jobs.ContainsKey(building);
        public int ActiveCount => jobs.Count;

        /// <summary>Animation sofort beenden: Gebäude steht fertig da, Events und onDone werden ausgelöst.</summary>
        public void Complete(GameObject building)
        {
            if (building == null || !jobs.TryGetValue(building, out Job job)) return;
            if (job.routine != null) StopCoroutine(job.routine);
            Finish(job);
        }

        public void CompleteAll()
        {
            foreach (Job job in new List<Job>(jobs.Values))
            {
                if (job.routine != null) StopCoroutine(job.routine);
                Finish(job);
            }
        }

        // ------------------------------------------------------------------

        float Delta => useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;

        BuildAssembleSettings SettingsFor(GameObject building)
        {
            var profile = building.GetComponent<BuildAssembleProfile>();
            if (profile != null && profile.settings != null) return profile.settings;
            if (defaultSettings != null) return defaultSettings;
            if (builtInDefaults == null) builtInDefaults = BuildAssembleSettings.CreateDefault();
            return builtInDefaults;
        }

        IEnumerator Run(Job job)
        {
            GameObject building = job.building;
            Transform root = building.transform;
            BuildAssembleSettings s = SettingsFor(building);
            Bounds full = BuildAssemblePartFinder.WorldBounds(root);
            float footprint = Mathf.Max(full.size.x, full.size.z);

            List<BuildAssemblePartFinder.FoundPart> found = BuildAssemblePartFinder.Find(root);
            if (found.Count == 0)
            {
                Debug.LogWarning($"[Bauteile fliegen ein] „{building.name}“ hat keine sichtbaren Teile.", building);
                Finish(job);
                yield break;
            }
            WarnStaticBatching(building);

            if (disableCollidersWhileBuilding)
                foreach (Collider c in building.GetComponentsInChildren<Collider>())
                    if (c.enabled) { c.enabled = false; job.disabledColliders.Add(c); }

            // Zeitplan: Gruppen nacheinander, lange Gebäude automatisch schneller
            int groups = found[found.Count - 1].group + 1;
            float stagger = groups > 1
                ? Mathf.Clamp((s.maxAssembleTime - s.partDuration) / (groups - 1), 0.02f, s.stagger)
                : 0f;
            float sizeFactor = s.scaleWithBuildingSize ? Mathf.Clamp(full.size.y / Mathf.Max(0.1f, s.referenceHeight), 0.6f, 3f) : 1f;

            job.parts = new List<PartState>(found.Count);
            float end = 0f;
            foreach (var f in found)
            {
                var ps = MakePart(f, s, stagger, sizeFactor);
                job.parts.Add(ps);
                ps.t.localScale = Vector3.zero;
                end = Mathf.Max(end, ps.start + s.partDuration + s.partSettle);
            }

            onStarted.Invoke(building);

            int landed = 0;
            float time = 0f;
            while (time < end)
            {
                if (building == null) { jobs.Remove(job.building); yield break; }
                time += Delta;
                foreach (PartState part in job.parts)
                {
                    if (part.t == null) continue;
                    float local = time - part.start;
                    if (local < 0f) continue;

                    if (local < s.partDuration)
                    {
                        float p = local / s.partDuration;
                        float e = p * p * p;                         // beschleunigt fallen
                        float appear = Mathf.Clamp01(p / 0.25f);
                        float stretch = 1f + 0.15f * e;
                        part.t.localPosition = part.pos + part.startOffset * (1f - e);
                        part.t.localRotation = Quaternion.Slerp(part.startRot, part.rot, OutCubic(p));
                        part.t.localScale = Vector3.Scale(part.scale,
                            new Vector3(appear / Mathf.Sqrt(stretch), appear * stretch, appear / Mathf.Sqrt(stretch)));
                    }
                    else
                    {
                        if (!part.landed)
                        {
                            part.landed = true;
                            Landed(building, part, landed++, s);
                        }
                        float p = Mathf.Clamp01((local - s.partDuration) / Mathf.Max(0.01f, s.partSettle));
                        float sq = s.partSquash * DampedWave(p, 1.2f);
                        part.t.localPosition = part.pos;
                        part.t.localRotation = part.rot;
                        part.t.localScale = Vector3.Scale(part.scale, new Vector3(1f + sq * 0.5f, 1f - sq, 1f + sq * 0.5f));
                    }
                }
                yield return null;
            }
            RestoreParts(job);

            // Schluss: das ganze Haus hüpft einmal
            if (audioSource != null) audioSource.pitch = 1f;
            if (audioSource != null && finishClip != null) audioSource.PlayOneShot(finishClip, volume);
            if (s.sparkle) SpawnEffect(sparklePrefab, full.center, footprint, 1f);
            Shake(s.finalTrauma, s.finalFovKick);
            onImpact.Invoke(building);

            job.rootPos = root.localPosition;   // lokal: bleibt richtig, auch wenn sich das Elternobjekt (z. B. Segment) dreht
            job.rootScale = root.localScale;
            job.rootCaptured = true;
            float t = 0f;
            while (t < s.finalDuration)
            {
                if (building == null) { jobs.Remove(job.building); yield break; }
                t += Delta;
                float p = Mathf.Clamp01(t / s.finalDuration);
                float hop = Mathf.Sin(Mathf.Min(p / 0.5f, 1f) * Mathf.PI) * s.finalHop;
                float sq = p < 0.5f ? 0f : s.finalSquash * DampedWave((p - 0.5f) / 0.5f, 1f);
                root.localPosition = job.rootPos;
                root.position += Vector3.up * hop;
                root.localScale = Vector3.Scale(job.rootScale, new Vector3(1f + sq * 0.5f, 1f - sq, 1f + sq * 0.5f));
                yield return null;
            }
            job.routine = null;
            Finish(job);
        }

        PartState MakePart(BuildAssemblePartFinder.FoundPart f, BuildAssembleSettings s, float stagger, float sizeFactor)
        {
            Transform t = f.transform;
            BuildAssemblePart m = f.marker;
            float height = s.dropHeight * sizeFactor * (m != null ? m.heightMultiplier : 1f);

            Vector3 scatter = new Vector3(UnityEngine.Random.Range(-1f, 1f), 0f, UnityEngine.Random.Range(-1f, 1f)) * s.sideScatter;
            Vector3 worldOffset;
            var dir = m != null ? m.direction : BuildAssemblePart.FlyDirection.VonOben;
            if (dir == BuildAssemblePart.FlyDirection.VonDerSeite)
            {
                Vector2 side = UnityEngine.Random.insideUnitCircle.normalized;
                worldOffset = new Vector3(side.x, 0f, side.y) * height * 0.9f + Vector3.up * height * 0.5f;
            }
            else if (dir == BuildAssemblePart.FlyDirection.EigeneRichtung && m.customDirection.sqrMagnitude > 0.0001f)
                worldOffset = m.customDirection.normalized * height;
            else
                worldOffset = Vector3.up * height + scatter;

            Transform space = t.parent;
            Vector3 localOffset = space != null ? space.InverseTransformVector(worldOffset) : worldOffset;
            bool tilt = m == null || m.tilt;
            float tiltDeg = tilt ? s.startTilt : 0f;

            return new PartState
            {
                t = t,
                pos = t.localPosition,
                rot = t.localRotation,
                scale = t.localScale,
                startOffset = localOffset,
                startRot = t.localRotation * Quaternion.Euler(
                    UnityEngine.Random.Range(-tiltDeg, tiltDeg), UnityEngine.Random.Range(-tiltDeg, tiltDeg), UnityEngine.Random.Range(-tiltDeg, tiltDeg)),
                start = f.group * stagger + (m != null ? Mathf.Max(0f, m.extraDelay) : 0f),
                dust = m == null || m.dust
            };
        }

        void Landed(GameObject building, PartState part, int index, BuildAssembleSettings s)
        {
            if (part.dust)
            {
                // Bauteil ist hier noch gestaucht/an seinem Platz: Größe aus den Grenzen bei Normalgröße
                part.t.localScale = part.scale;
                Bounds b = BuildAssemblePartFinder.WorldBounds(part.t);
                Vector3 at = new Vector3(b.center.x, b.min.y, b.center.z);
                SpawnEffect(dustPrefab, at, Mathf.Max(b.size.x, b.size.z), s.partDustScale);
            }
            Shake(s.partTrauma, 0f);
            if (audioSource != null && partClip != null)
            {
                audioSource.pitch = 1f + index * s.pitchStep;
                audioSource.PlayOneShot(partClip, volume);
            }
            onPartLanded.Invoke(building, index);
        }

        void RestoreParts(Job job)
        {
            if (job.parts == null) return;
            foreach (PartState p in job.parts)
            {
                if (p.t == null) continue;
                p.t.localPosition = p.pos;
                p.t.localRotation = p.rot;
                p.t.localScale = p.scale;
            }
        }

        void Finish(Job job)
        {
            jobs.Remove(job.building);
            RestoreParts(job);
            if (job.building != null && job.rootCaptured)
            {
                job.building.transform.localPosition = job.rootPos;
                job.building.transform.localScale = job.rootScale;
            }
            foreach (Collider c in job.disabledColliders) if (c != null) c.enabled = true;
            job.disabledColliders.Clear();
            if (audioSource != null) audioSource.pitch = 1f;
            if (job.building != null) onFinished.Invoke(job.building);
            job.onDone?.Invoke();
        }

        // ------------------------------------------------------------------ Helfer

        void SpawnEffect(ParticleSystem prefab, Vector3 position, float size, float factor)
        {
            if (prefab == null) return;
            ParticleSystem ps = Instantiate(prefab, position, Quaternion.identity);
            float scale = Mathf.Max(0.1f, size / Mathf.Max(0.01f, effectReferenceSize)) * factor;
            ps.transform.localScale = Vector3.one * scale;
            ps.Play(true);
            Destroy(ps.gameObject, 4f);
        }

        void Shake(float trauma, float fovKick)
        {
            if (trauma <= 0f) return;
            if (cameraShake != null)
            {
                cameraShake.AddTrauma(trauma);
                if (fovKick > 0f) cameraShake.Kick(fovKick);
            }
            onShake.Invoke(trauma);
        }

        static bool warnedStatic;

        static void WarnStaticBatching(GameObject building)
        {
            if (warnedStatic) return;
            foreach (Renderer r in building.GetComponentsInChildren<Renderer>())
            {
                if (!r.isPartOfStaticBatch) continue;
                warnedStatic = true;
                Debug.LogWarning($"[Bauteile fliegen ein] „{building.name}“ ist statisch gebatcht und kann sich nicht bewegen. " +
                                 "Am Prefab das Häkchen „Static“ (Batching Static) entfernen.", building);
                return;
            }
        }

        static float OutCubic(float t)
        {
            float u = 1f - t;
            return 1f - u * u * u;
        }

        static float DampedWave(float p, float bounces) =>
            (1f - p) * (1f - p) * Mathf.Cos(p * Mathf.PI * 2f * bounces);
    }
}
