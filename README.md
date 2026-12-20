<div align="center">

![Spockify – Dein Sound. Dein Moment.](docs/images/spockify-banner.svg)

# Spockify

**Dein Sound. Dein Moment. Dein Windows-Player.**

Musik entdecken, persönliche Playlists gestalten und Internetradio genießen – in einer nativen Desktop-App mit violettem Charakter.

**Windows x64** · **WinUI 3** · **C# / .NET 11** · **Deutsch & English** · **MIT-Lizenz**

[Über Spockify](#über-spockify) · [Einblicke](#einblicke) · [Funktionen](#funktionen) · [Loslegen](#loslegen) · [Entwicklung](#entwicklung)

</div>

## Über Spockify

Manchmal braucht es nur den richtigen Song, damit aus einem gewöhnlichen Augenblick etwas Besonderes wird. **Spockify** bringt Musiksuche, Playlists und Internetradio an einen gemeinsamen Ort – direkt auf deinen Windows-Desktop.

Ob konzentriertes Arbeiten, ein entspannter Abend oder der Soundtrack fürs Wochenende: Suche nach Musik über die YouTube-Music-Anbindung, stelle deine eigenen Playlists zusammen oder entdecke Radiosender aus unterschiedlichen Ländern und Genres. Ein durchgängiger Player hält die Wiedergabe im Blick, während du weiterstöberst.

Die mit **WinUI 3** entwickelte Oberfläche verbindet abgerundete Bereiche, transparente Hintergründe und violette Akzente. Helles Design, dunkles Design oder die Systemeinstellung: Spockify passt sich deinem Desktop an.

## Einblicke

![Illustrierte Spockify-Ansicht mit Bibliothek, Playlist und Player](docs/images/spockify-overview.svg)

> **Illustration, kein Screenshot:** Die Grafik veranschaulicht den Aufbau der App. Musiktitel, Künstlernamen und Playlists darin sind frei erfunden; die tatsächliche Oberfläche kann abweichen.

![Die drei Bereiche Musiksuche, Playlists und Internetradio](docs/images/spockify-features.svg)

## Funktionen

| Bereich | Das steckt drin |
| :--- | :--- |
| **Musik entdecken** | Musiksuche über die YouTube-Music-Anbindung mit nachladbaren Ergebnissen. |
| **Eigene Playlists** | Playlists erstellen, bearbeiten und löschen; mit Namen, Beschreibung und Cover gestalten. |
| **Ordnung nach deinem Geschmack** | Songs zu Playlists hinzufügen, Einträge sortieren und Playlists per Drag-and-drop umordnen. |
| **Internetradio** | Sender über Radio Browser suchen, nach Land, Sprache und Tags filtern und als Favoriten speichern. |
| **Wiedergabe** | Play/Pause, vorheriger und nächster Titel, Zufallswiedergabe, Wiederholung und Lautstärkeregelung. |
| **Audioausgabe** | Verfügbare Audio-Ausgabegeräte direkt in der App auswählen. |
| **Windows-Integration** | Wiedergabesteuerung über die Taskleiste. |
| **Persönlicher Musikmix** | Startseitenauswahl anhand von Hörstatistiken und ausgewählten Musik-Tags. |
| **Lokale Datenhaltung** | Playlists, Senderfavoriten und Hörstatistiken in SQLite; zusätzlicher Cache für Musikdaten. |
| **Dein Look, deine Sprache** | Helles, dunkles und systemgesteuertes Design sowie deutsche und englische Oberfläche. |
| **Ein kleines Extra** | Ein zuschaltbarer Dance Mode bringt Bewegung in die Oberfläche. |

## Loslegen

### Voraussetzungen

- **Windows x64.** Das Projekt deklariert Windows 10 Version 1809 als technische Mindestversion; die tatsächliche Unterstützung hängt zusätzlich von den eingesetzten .NET- und Windows-App-SDK-Versionen ab.
- **Internetverbindung** für Musiksuche, Online-Wiedergabe, Radio und die Aktualisierung externer Hilfsprogramme.
- Für die aktuelle, **frameworkabhängige Veröffentlichung**: die passende **.NET-11-Runtime** und gegebenenfalls die vom Windows App SDK benötigte Laufzeit auf dem Zielgerät. Die Veröffentlichung bringt .NET derzeit nicht selbst mit.

### Erster Start

1. Starte `Spockify.exe` aus dem vollständigen Veröffentlichungsordner. Kopiere nicht nur die EXE, sondern behalte auch die zugehörigen Dateien und Unterordner.
2. Suche über das Suchfeld nach Musik oder öffne den Radiobereich.
3. Erstelle eigene Playlists und füge passende Titel hinzu.
4. Wähle in den Einstellungen Sprache, Design und deine bevorzugten Musik-Tags.

Spockify bindet **yt-dlp** und **Node.js** über Provider ein. In den Einstellungen lässt sich die Aktualisierung dieser Hilfsprogramme steuern und manuell anstoßen. Ein Browserprofil für Cookies kann dort bei Bedarf ebenfalls hinterlegt werden. Teile keine Cookies oder privaten Profildaten in Issues oder Screenshots.

> **Hinweis zu Online-Diensten:** Suchergebnisse und Wiedergabe hängen von der Erreichbarkeit und den Bedingungen der jeweiligen Anbieter ab. Der Cache ist kein Versprechen vollständiger Offline-Nutzung.

## Entwicklung

### Werkzeugkasten

| Baustein | Technologie |
| :--- | :--- |
| Desktop-Oberfläche | WinUI 3 / Windows App SDK |
| Sprache & Plattform | C# mit Preview-Sprachfeatures / .NET 11 |
| Anwendungsstruktur | MVVM mit CommunityToolkit.Mvvm, Dependency Injection und Hosting |
| Audiowiedergabe | LibVLCSharp / LibVLC |
| Datenbank | Entity Framework Core / SQLite |
| Bildverarbeitung | SkiaSharp im Projekt `Spockify.Image` |
| Musik & Radio | `escsoft.ytmusic`, yt-dlp-/Node.js-Provider und RadioBrowserApi |

### Lokal bauen

Benötigt werden eine Visual-Studio-Version mit Unterstützung für **.NET 11**, die **WinUI-/Windows-App-SDK-Entwicklungswerkzeuge** und das zum Zielframework passende **Windows SDK 10.0.26100.0**. Die konkreten Paketversionen stehen in den Projektdateien.

1. Repository lokal bereitstellen und `Spockify.slnx` in Visual Studio öffnen.
2. **x64** als Plattform auswählen und die NuGet-Pakete wiederherstellen lassen.
3. **Spockify** als Startprojekt festlegen und die App starten.

Alternativ im Repository-Stamm mit PowerShell bauen:

```powershell
dotnet build .\Spockify\Spockify.csproj -c Debug -p:Platform=x64
```

### Veröffentlichen

Das vorhandene Profil `win-x64` erzeugt eine frameworkabhängige Ordnerveröffentlichung für Windows x64:

```powershell
dotnet publish .\Spockify\Spockify.csproj -c Release -p:Platform=x64 -p:PublishProfile=win-x64
```

Die Ausgabe liegt laut aktuellem Profil unter:

```text
Spockify\bin\win-x64\publish\win-x64\
```

In Visual Studio steht dasselbe Profil unter **Veröffentlichen → win-x64** bereit. **Trimming ist deaktiviert**, da die aktuelle frameworkabhängige Bereitstellung keine Assembly-Größenoptimierung unterstützt.

### Projektaufbau

```text
Spockify.slnx
Spockify\                 Windows-App und Einstiegspunkt
  Controls\               Player, Lautstärke, Cover und Seitenleiste
  Views\                  Startseite, Suche, Playlists, Radio und Einstellungen
  ViewModels\             Präsentationslogik und Commands
  Services\               Navigation, Playlists, Radio, Cache und Statistiken
  Models\                 Einstellungen und Datenbankmodelle
  Strings\                Deutsche und englische Ressourcen
Spockify.Image\           Bildverarbeitung
docs\images\              Grafiken für diese README
```

## Mitmachen

Ideen, nachvollziehbare Fehlerberichte und gezielte Pull Requests sind willkommen. Beschreibe bei einem Fehler bitte die Schritte zum Reproduzieren, deine Windows-Version und das tatsächliche sowie erwartete Verhalten. Screenshots und relevante Fehlermeldungen helfen – bitte ohne persönliche Daten oder Zugangsinformationen.

## Lizenz & Hinweise

Spockify steht unter der [MIT-Lizenz](LICENSE.txt). Für eingebundene Bibliotheken, Laufzeiten und Hilfsprogramme gelten zusätzlich deren jeweilige Lizenzen.

Spockify ist kein offizieller Client von Spotify, YouTube oder YouTube Music. Die genannten Marken gehören ihren jeweiligen Inhabern. Nutze Inhalte nur im Rahmen der geltenden Rechte und Nutzungsbedingungen der jeweiligen Dienste.

---

<div align="center">

**Weniger wechseln. Mehr hören.**

Spockify · Entwickelt von Daniel Schimmelpfennig

</div>
