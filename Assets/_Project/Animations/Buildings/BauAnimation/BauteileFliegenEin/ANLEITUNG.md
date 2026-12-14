# „Bauteile fliegen ein“ – Schritt-für-Schritt-Anleitung

Mauern, Dach, Tür & Co. fallen nacheinander von oben an ihren Platz, jedes mit Plopp und Staub. Zum Schluss hüpft das Haus und funkelt.

- **Teil A** zeigt, wie du das fertige Paket in ein anderes Projekt übernimmst. Es gibt kein Spezial-Menü, nur ganz normale Unity-Handgriffe.
- **Teil B** erklärt, wie man das Ganze ohne KI selbst von Hand bauen würde. So verstehst du jedes Teil und kannst es später ändern.

**Voraussetzung:** Unity 2022.3 oder neuer, URP (wie im Weißenhorn-Projekt).

---

# Teil A – Fertiges Paket übernehmen

## Was im Paket steckt

```
WH_BauteileFliegenEin/
├─ Prefabs/BauAnimation.prefab        ← das Einzige, was in die Szene muss
├─ Effekte/                           ← Staubwolke + Funkeln (Partikel-Prefabs)
│   └─ Texturen und Materialien/
├─ Einstellungen/                     ← Standard, Klein, Groß
├─ Beispiel/Beispielszene.unity       ← zum Ausprobieren
├─ Runtime/                           ← die Skripte
├─ Editor/                            ← Inspector-Hilfe für das Gebäude-Profil
└─ ANLEITUNG.md
```

## Schritt 1 – Paket importieren
1. Die Datei **`BauteileFliegenEin.unitypackage`** liegt im Ordner des Testprojekts, also in `SeriousGame Testing\`, direkt neben dem Ordner `Assets`.
2. Das Zielprojekt in Unity öffnen.
3. Die Datei einfach **in das Project-Fenster ziehen**. Alternativ: *Assets → Import Package → Custom Package…*
4. Im Import-Fenster ist alles angehakt → **Import**.
5. Kurz warten, bis Unity kompiliert hat. In der **Console** dürfen keine roten Fehler stehen.

## Schritt 2 – Ausprobieren
1. Im Project-Fenster **`WH_BauteileFliegenEin/Beispiel/Beispielszene`** doppelklicken.
2. **Play** drücken. Die drei Häuser bauen sich nacheinander auf.
3. Oben links gibt es die Knöpfe **Alle bauen**, **Nächstes bauen** und **Sofort fertig**.

> Sind Staub und Funkeln **rosa Quadrate**, passt die Render-Pipeline nicht. Dann die drei Materialien in `Effekte/Texturen und Materialien` anklicken und oben im Inspector als Shader **Universal Render Pipeline → Particles → Unlit** wählen.

## Schritt 3 – In die eigene Szene
1. Die Spielszene öffnen.
2. **`Prefabs/BauAnimation`** aus dem Project-Fenster in die **Hierarchy** ziehen.
3. Fertig. Das Kamera-Wackeln hängt sich beim Start automatisch an die Main Camera.

## Schritt 4 – Gebäude vorbereiten
Damit Teile einfliegen können, muss ein Gebäude **aus mehreren Objekten** bestehen:

```
Weberhaus            ← Prefab-Wurzel
 └ Weberhaus_FBX     ← FBX-Hülle (wird automatisch übersprungen)
    ├ Sockel
    ├ Mauern
    ├ Tür
    ├ Dach
    └ Kamin
```

Regeln:
- **Jedes Bauteil ist ein eigenes Objekt.** In Blender beim Export nicht zusammenfügen. 4 bis 12 Teile wirken am besten.
- **Pivot ungefähr in der Mitte** jedes Teils.
- **Kein „Static“-Häkchen** (Batching Static) am Gebäude, sonst kann sich nichts bewegen.
- Ein Gebäude aus nur einem Mesh geht auch. Dann fällt es als Ganzes.

Ohne weitere Einstellungen gilt: **Alle Kinder fliegen von unten nach oben ein.**

## Schritt 5 – Im Bau-Code aufrufen
Dort, wo euer Spiel nach „Bauen bestätigen“ das Gebäude setzt:

```csharp
using Weissenhorn.BuildAssemble;

GameObject haus = Instantiate(gebaeudePrefab, bauPosition, bauRotation);

BuildAssembler.Main.Play(haus, bodenPunkt, () =>
{
    // wird aufgerufen, wenn das Haus fertig dasteht
    haus.GetComponent<Produktion>().Starten();
});
```

- `bodenPunkt` = der Punkt auf dem Boden, auf den das Haus gestellt wird.
- `BuildAssembler.Main.Complete(haus);` macht ein Gebäude sofort fertig, z. B. beim Speichern.
- **Nutzt euer Projekt eigene `.asmdef`-Dateien?** Dann dort unter *Assembly Definition References* auf **`Weissenhorn.BuildAssemble`** verweisen. Ohne eigene asmdefs ist nichts zu tun.

## Schritt 6 – (Optional) Feintunen, alles per Inspector

**Einzelnes Gebäude:** Am Gebäude-Prefab *Add Component* → Suche **„Gebäude-Profil“**.
- **Source:** *Automatisch* (Standard) · *MarkierteTeile* · *Liste* (genau diese Teile in dieser Reihenfolge)
- **Ignore:** Objekte, die nie animiert werden (Schild, Rauch …)
- **Settings:** z. B. `Einstellungen/Bauteile_Gross` für Kirche und Rathaus
- Der Inspector zeigt darunter **live die erkannte Reihenfolge** und warnt bei Problemen (Static, LOD, Animator).

**Einzelnes Teil:** am Teil *Add Component* → **„Bauteil“**.
- **Order:** kleine Zahl zuerst, **gleiche Zahl = fliegen zusammen**
- **Extra Delay:** dieses Teil kommt später (Kamin, Wetterfahne)
- **Direction:** von oben, von der Seite oder eigene Richtung
- **Always Visible:** nicht animieren (Fundament)

**Tempo und Wucht:** Ein Asset in `Einstellungen/` anklicken und die Werte ändern. Das wirkt sofort, auch im Play Mode. Eine eigene Variante bekommst du per Rechtsklick im Project-Fenster → *Create → Bauteile fliegen ein → Einstellungen*.

**Sound:** Am Objekt `BauAnimation` bei **Part Clip** einen Hammerschlag eintragen (die Tonhöhe steigt mit jedem Teil) und bei **Finish Clip** einen Abschluss-Sound.

**Events:** Am Objekt `BauAnimation` stehen `onStarted`, `onPartLanded`, `onImpact`, `onFinished` und `onShake`. Wie bei einem Button lassen sich dort im Inspector eigene Funktionen anhängen.

## Fehlerbehebung
| Problem | Lösung |
|---|---|
| Rosa Partikel | Shader der Partikel-Materialien auf *URP → Particles → Unlit* stellen (Schritt 2) |
| Ganzes Haus fällt als ein Stück | Das Modell besteht nur aus einem Mesh, siehe Schritt 4 |
| Haus ist sofort da, nichts bewegt sich | „Static“-Häkchen am Gebäude entfernen. Prüfen, ob ein Animator die Teile bewegt |
| LOD-Stufen fliegen einzeln | Gebäude-Profil → Source auf *Liste*, nur die echten Teile eintragen |
| `BuildAssembler.Main` ist null | Prefab `BauAnimation` ist nicht in der Szene oder deaktiviert |
| Klasse im eigenen Code unbekannt | asmdef-Verweis fehlt (Schritt 5) |
| Haus schwebt oder steckt im Boden | Als `bodenPunkt` den Bodenpunkt übergeben, nicht die Mitte des Hauses |
| Läuft bei Pause nicht weiter | An `BauAnimation` **Use Unscaled Time** anhaken |

---

