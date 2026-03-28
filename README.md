# Competitive Spire — STS2 Mod Scaffold

PvP race mode for Slay the Spire 2. Two players, one Spire, first to beat the Act 3 boss wins.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Godot 4.5.1 (.NET / Mono)](https://godotengine.org/download/) — needed if you want to bundle assets into a .pck later
- Slay the Spire 2 installed via Steam

## First-Time Setup

1. **Update the game path** in `CompetitiveSpire.csproj`:
   ```xml
   <Sts2Dir>C:\Program Files (x86)\Steam\steamapps\common\Slay the Spire 2</Sts2Dir>
   ```
   Change this to wherever Steam installed the game on your machine.

2. **Copy the game's DLL references** to the project root (so the compiler can see them):
   ```
   copy "C:\Program Files (x86)\Steam\steamapps\common\Slay the Spire 2\data_sts2_windows_x86_64\sts2.dll" .
   copy "C:\Program Files (x86)\Steam\steamapps\common\Slay the Spire 2\data_sts2_windows_x86_64\GodotSharp.dll" .
   ```
   > You only need to do this once (or after a major game update).

3. **Build the mod:**
   ```
   dotnet build
   ```
   The build will automatically copy `CompetitiveSpire.dll` and `mod_manifest.json`
   into the game's `mods\CompetitiveSpire\` folder.

4. **Launch the game**, go to the main menu → **Mods**, and enable **Competitive Spire**.

5. **Confirm it's working**: start a new run and check the game log for:
   ```
   [CompetitiveSpire] Run started — competitive hooks active!
   ```
   Log location: `%APPDATA%\SlayTheSpire2\steam\<SteamID>\2868840\`

## Project Structure

```
CompetitiveSpire/
├── CompetitiveSpire.csproj       # Build config + auto-copy to mods folder
├── mods/
│   └── CompetitiveSpire/
│       └── mod_manifest.json     # Mod metadata (id, version, dependencies)
└── src/
    ├── ModEntry.cs               # Mod entry point, Harmony init
    └── Patches/
        └── RunStartPatch.cs      # Harmony hook into RunManager.SetUpNewSinglePlayer
```

## Next Steps (once hooked in)

- [ ] Add a `RaceSession` class to track both players' floor progress
- [ ] Hook `RunManager` floor change events to broadcast progress
- [ ] Hook boss kill event to detect win condition
- [ ] Add a simple HUD overlay showing opponent's current floor
- [ ] Wire up Steam networking (Steamworks.NET) for peer-to-peer state sync
