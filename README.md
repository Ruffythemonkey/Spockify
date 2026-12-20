<div align="center">

![Spockify – Your sound. Your moment.](docs/images/spockify-banner.svg)

# Spockify

**Your sound. Your moment. Your Windows player.**

Discover music, create personal playlists, and enjoy internet radio – all in a native desktop app with a distinctive violet touch.

**Windows x64** · **WinUI 3** · **C# / .NET 11** · **German & English** · **MIT License**

[About](#about-spockify) · [Preview](#preview) · [Features](#features) · [Getting started](#getting-started) · [Development](#development)

</div>

## About Spockify

Sometimes, the right song is all it takes to turn an ordinary moment into something special. **Spockify** brings music discovery, playlists, and internet radio together in one place – right on your Windows desktop.

Whether you are focusing on work, winding down for the evening, or finding your weekend soundtrack, you can search for music through the YouTube Music integration, build your own playlists, or explore radio stations across countries and genres. A persistent player keeps playback within reach while you browse.

Built with **WinUI 3**, the interface combines rounded panels, translucent backgrounds, and violet accents. Choose a light theme, a dark theme, or follow your system settings to make Spockify feel at home on your desktop.

## Preview

![Illustrated Spockify interface showing the library, a playlist, and playback controls](docs/images/spockify-overview.svg)

> **Illustration, not a screenshot:** This graphic shows the general layout of the app. All track titles, artist names, and playlists shown are fictional examples; the actual interface may differ.

![Three ways to enjoy Spockify: music discovery, personal playlists, and internet radio](docs/images/spockify-features.svg)

## Features

| Feature | What you can do |
| :--- | :--- |
| **Music discovery** | Search through the YouTube Music integration and load more results as you browse. |
| **Personal playlists** | Create, edit, and delete playlists, complete with a name, description, and cover image. |
| **Your music, organized** | Add songs to playlists, sort tracks, and reorder playlists with drag and drop. |
| **Internet radio** | Find stations through Radio Browser, filter by country, language, and tags, and save your favorites. |
| **Playback controls** | Play/pause, previous and next track, shuffle, repeat, and volume control. |
| **Audio output** | Select an available audio output device directly in the app. |
| **Windows integration** | Control playback from the Windows taskbar. |
| **A personal music mix** | Explore a home-page selection based on listening statistics and your chosen music tags. |
| **Local storage** | Keep playlists, favorite stations, and listening statistics in SQLite, with an additional cache for music data. |
| **Your look, your language** | Choose light, dark, or system themes and a German or English interface. |
| **A little extra** | Turn on Dance Mode to add some movement to the interface. |

## Getting started

### Requirements

- **Windows x64.** The project declares Windows 10 version 1809 as its technical minimum; actual compatibility also depends on the .NET and Windows App SDK versions in use.
- An **internet connection** for music searches, online playback, radio, and updates to external helper tools.
- For the current **framework-dependent deployment**, the matching **.NET 11 runtime** and, where required, the Windows App SDK runtime must be installed on the target device. The published app does not currently bundle .NET.

### First launch

1. Run `Spockify.exe` from the complete publish folder. Keep the accompanying files and subfolders – do not copy just the EXE.
2. Use the search box to find music, or open the radio section.
3. Create your own playlists and add tracks you enjoy.
4. Open Settings to choose your language, theme, and preferred music tags.

Spockify integrates **yt-dlp** and **Node.js** through providers. You can manage their update schedule and trigger updates manually in Settings. You can also specify a browser profile for cookies if needed. Never share cookies or private profile data in issues or screenshots.

> **Online services:** Search results and playback depend on the availability and terms of the respective providers. The cache does not guarantee full offline functionality.

## Development

### Tech stack

| Component | Technology |
| :--- | :--- |
| Desktop UI | WinUI 3 / Windows App SDK |
| Language & platform | C# with preview language features / .NET 11 |
| Application architecture | MVVM with CommunityToolkit.Mvvm, dependency injection, and hosting |
| Audio playback | LibVLCSharp / LibVLC |
| Database | Entity Framework Core / SQLite |
| Image processing | SkiaSharp in the `Spockify.Image` project |
| Music & radio | `escsoft.ytmusic`, yt-dlp/Node.js providers, and RadioBrowserApi |

### Build locally

You will need a version of Visual Studio that supports **.NET 11**, the **WinUI / Windows App SDK development tools**, and **Windows SDK 10.0.26100.0** to match the target framework. Refer to the project files for exact package versions.

1. Clone the repository and open `Spockify.slnx` in Visual Studio.
2. Select the **x64** platform and allow NuGet packages to restore.
3. Set **Spockify** as the startup project and launch the app.

Alternatively, build from the repository root using PowerShell:

```powershell
dotnet build .\Spockify\Spockify.csproj -c Debug -p:Platform=x64
```

### Publish

The included `win-x64` profile creates a framework-dependent folder deployment for Windows x64:

```powershell
dotnet publish .\Spockify\Spockify.csproj -c Release -p:Platform=x64 -p:PublishProfile=win-x64
```

The current profile writes the output to:

```text
Spockify\bin\win-x64\publish\win-x64\
```

In Visual Studio, the same profile is available under **Publish → win-x64**. **Trimming is disabled** because the current framework-dependent deployment does not support assembly trimming.

### Project structure

```text
Spockify.slnx
Spockify\                 Windows app and entry point
  Controls\               Player, volume, cover images, and sidebar
  Views\                  Home, search, playlists, radio, and settings
  ViewModels\             Presentation logic and commands
  Services\               Navigation, playlists, radio, caching, and statistics
  Models\                 Settings and database models
  Strings\                German and English resources
Spockify.Image\           Image processing
docs\images\              Graphics for this README
```

## Contributing

Ideas, reproducible bug reports, and focused pull requests are welcome. When reporting a bug, please include steps to reproduce it, your Windows version, and the expected and actual behavior. Screenshots and relevant error messages are helpful – just make sure to remove personal data and credentials.

## License & notices

Spockify is available under the [MIT License](LICENSE.txt). Bundled libraries, runtimes, and helper tools remain subject to their respective licenses.

Spockify is not an official client of Spotify, YouTube, or YouTube Music. All trademarks belong to their respective owners. Only use content in accordance with applicable rights and each service's terms of use.

---

<div align="center">

**Less switching. More listening.**

Spockify · Developed by Daniel Schimmelpfennig

</div>
