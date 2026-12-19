# MWCoop Wiki

MWCoop is a co-op mod for **My Winter Car** and **My Summer Car** that lets you play with friends through Steam or LAN/VPN.

---

## 📖 Table of Contents

| Section | Description |
|---------|-------------|
| [Getting Started](getting-started) | Installation, first session, choosing your game |
| [Playing Together](playing-together) | Hosting, joining, lobby options, saves |
| [In-Game Features](in-game) | F10 menu, keys, HUD, voice, map, cheats |
| [Mods & Content Sharing](mods-sharing) | MSCLoader, mod sync, sent content |
| [Settings](settings) | Launcher, co-op, HUD, keys, logging |
| [Troubleshooting](troubleshooting) | Common issues, logs, Linux/Steam Deck |
| [For Mod Authors](modding) | Public API, parts shop, map places, cars |

---

## Getting Started

### Installation

1. Download the latest release from [GitHub Releases](https://github.com/CheapMelon/MWCoop/releases) or the Discord.
2. Extract the entire ZIP (`MWCoop.exe`, `version.dll`, `MWCoop` folder) into your game folder, next to `mywintercar.exe` (or `mysummercar.exe`).
3. Run `MWCoop.exe`. On first launch, it detects the game and asks you to confirm the folder.

> **Steam Deck / Linux (Proton):** See the [Linux & Steam Deck](#linux--steam-deck) section.

### Choose Your Game (MWC or MSC)

In the top-left of the launcher, under the version number: **My Winter Car** or **My Summer Car**. Click to switch. The launcher restarts on the chosen game: its folder, its saves, its Steam friends.

> All players must be on the same game to play together. When joining a host on the other game, the launcher offers to switch.

### First Session

1. On the Home page: pick your nickname (Settings > Launcher > Identity).
2. Choose the network: **STEAM** (recommended) or **IP / VPN**.
3. Host or join a friend, then start the game.

---

## Playing Together

### Hosting a Game

1. Choose the network: **STEAM** (easiest) or **IP / VPN**.
2. Click **HOST**.
3. Choose **Continue my game** (your current save) or **New game** (replaces your save, confirmation asked).

#### Steam Network
- No port, no address, no firewall to configure. Steam handles NAT relay.
- Invite your Steam friends from the lobby (**INVITE** button).

#### IP / VPN Network
- For local network or gaming VPN (Radmin VPN, ZeroTier, Hamachi, Tailscale…).
- Port **7870** default (Settings > Co-op > Network). Forward this port in **UDP AND TCP** on your router (if no VPN).
- Give your address (VPN IP or public) + the session code (if private) to your friends.

#### The Lobby: Code, Options, Start
- **Session code** banner at top: **Public** (anyone joins) or **Private** (6-char code). **COPY** puts code in clipboard, arrow generates a new one.
- **Options card > "The game" tab**: starting money, cheats, run over, punches, Ventti, MWCoop Additions (All/Choose/None), max players (2/4/8/12/16). These only apply to **THIS lobby**.
- **Options card > "Mine" tab**: your personal settings for this lobby (voice, others' images, markers, map).
- Right column: Game (save being played), Sent to guests (Choose), Game mods (Manage), **START THE GAME**.
- Lobby chat under players: handy to agree before starting.

### Joining a Friend

You play in **THE HOST'S world**. Your own save is **not touched**.

#### Through Steam
- Accept the Steam invite, OR **STEAM network > JOIN**.
- In the lobby, click **READY**. Game starts when host starts.

#### By IP / VPN
- **IP / VPN network** > enter host's address (address:port if port ≠ 7870) and session code (if private).
- **JOIN**, then **READY**.

#### In the Lobby (Guest)
- **Options card > "Host's"**: their choices, read-only. **"Mine"**: your settings (voice, images, markers, map).
- **"Host's files"** tracks mods, content, save arrival. **"Accept this host's content"** avoids re-asking for non-code files.

#### Game Already Started
- If the host has mods: you receive them first (progress on button), then you join.
- No mods: **"Join in game"** button > you go straight in.

> **"Version different"**: everyone updates, then restart `MWCoop.exe`.

### The Lobby: Max Players, Additions, Autosave, In-Game

- **Max players**: 2, 4, 8, 12 or 16 (host included). 8 default. Above 10: very good connection and host machine required.
- **MWCoop Additions** (buildings, village, etc.): Host decides for everyone in Options > "The game" > MWCoop Additions: All / Choose / None. As guest, your own additions settings are ignored (greyed, "Set by host").
- **Autosave**: Host can autosave every 5/10/15/30 min (off by default). Few seconds freeze for everyone at each save.
- **During the game**: Launcher open shows player list + ping. By IP, host can kick a player (double-click their row).
- **Shared marker**: middle-click (configurable) on what you look at, or right-click on M map. One per player, visible to all with distance.
- **M map**: your objectives in gold (septic, firewood, uncle, taxi, mailboxes). A job = whoever took it. Rally: stage routes + start time. Ice race: track + grid spot.

---

## In-Game Features

### Keys (configurable: Settings > Keys)

| Key | Action |
|-----|--------|
| **F10** | Co-op menu (players, chat, rally/ice race, appearance, HUD, graphics, sync) |
| **T** | Chat (write to others) |
| **M** | Map (live players, places, wheel=zoom, drag=move, C=self) |
| **V (hold)** | Proximity voice (Steam, fades with distance) |
| **N** | Wallet (give money to another player, MWC only) |
| **F5** | 3rd person view (on foot behind you, in vehicle behind car) |
| **F8** | Drone camera / photo mode (viewfinder, zoom, tilt; left click = photo in Pictures\CoopPictures) |
| **F7** | Cheat panel (if host allows). In chat: `/help` |
| **Esc** | Close co-op menu |
| **Tab / Q·E** | Switch tabs in F10 menu |
| **Enter** | Sit in passenger seat (near seat) |
| **Space** | Wake up when sleeping alone (time only moves when all sleep, MWC) |
| **Shift+Tab** | Steam overlay (invite friends in game) |
| **F (passenger, MWC)** | KARTTURI 2000 in hand = raise/lower |
| **F·R (camcorder, MWC)** | F = to eye (left click film/pause, F lower/end); set down: R = record/stop |
| **/title · /import (chat, tape in hand, MWC)** | Write title on spine, or put a video on it |

### HUD Styles (Settings > Game > HUD, or F10 > HUD in game)

| Style | Description |
|-------|-------------|
| **Vanilla** | Original game HUD, unchanged |
| **Card** | Frosted glass card in a corner. Day+money at top, one row per gauge, temperature on cold→hot scale (MWC) or one row per gauge (MSC) |
| **Rings** | Row of discreet rings at bottom. Nearly empty gauge = disappears. Alert gauge = shows its name |
| **Strip** | Thin pill centred at top. One chip per gauge |

**Customization** (once a style is chosen): Size 70–150%, Position (Auto or corner / top/bottom centre), Colour, Background opacity, Fade at rest, Numbers and names, Gauges shown (dirtiness hidden by game = addable). "Default" resets everything but the style.

**Free position** (Card, Rings, Strip): chat open (T), drag HUD with mouse, drop where you want. F10 > HUD or Position in HUD tab of Settings to return to fixed spot.

> In game, F10 > HUD: HUD changes right away around menu (faithful preview). Launcher open = live changes too.

### Co-op: Team and Alerts

- **Team panel**: other players small (thirst, hunger, fatigue), where they are (foot, car, sleeping), distance.
- **Alerts**: message at top when you/friend very hungry/thirsty, exhausted/freezing (MWC) or hungry/thirsty/exhausted (MSC). Works with Vanilla too.
- **Chat bubbles**: each message appears above player for a few seconds, readable to 60 m. On by default, turn off in F10 > HUD.

> A mod adding rows to game HUD (MSCLoader) is invisible with Card, Rings or Strip: go back to Vanilla to see it.

### What's Synced (and What Isn't)

**Shared (host's world):**
- Players: positions, moves, outfits, faces, voice, chat, markers, punches (if host allows)
- Cars: driver/passengers, doors, dash, windows, crashes, towing, fuel. Mechanics: parts, bolts, tuning, fluids, paint, leaks, steam
- MWC: CORRIS, MWC vehicles, parked cars, Fiad 131, addon cars
- MSC: SATSUMA, GIFU, KEKMET, HAYOSIKO, FERNDALE, RUSCKO, JONNEZ, FLATBED, boat, Fiad 131, addons
- World: host's time/weather, traffic, NPCs, doors, machines, radio, fires, sauna
- Items: what you move, drink, eat, cook, shelves, displays. Shops, jobs, calls
- Races: rally + ice race (MWC) / rally + dragsters (MSC) with times and trophies
- MWCoop additions (s21, cinema, museum, Ässäkylä…): host's choices, for everyone
- Host's mods and content (CDs, radio, images): sent to guests, OK asked for mods

**Each player keeps:**
- Your settings (graphics, HUD, keys, volume). Your solo save (guest = separate profile)
- Your money, crimes/jail, map objectives (MWC)

**Not synced:**
- Mod MWCoop doesn't support: what it adds only seen by those who have it, can create differences
- Something differs? **F10 > Sync > Resync world**: host resends whole state (once per 30 s). If it returns: Report a bug (bug icon top right).

---

## Mods & Sharing

### MSCLoader: Which One?

| Option | Description |
|--------|-------------|
| **OFFICIAL** | You installed MSCLoader yourself, mods work. Nothing changes. |
| **MWCOOP** | No MSCLoader, or mods won't load. Launcher downloads its version (~4 MB), installs separately, game folder untouched. |

### Separate Mods Folder (MWCOOP only)

- **Mods page > "Separate mods folder"** (off by default): different coop mods in `AppData\MWCoop`.
- **"Copy my mods"** copies solo mods to separate folder. Originals don't move.
- **Off**: back to solo folder. Nothing deleted.

### Other Buttons

- **"Load MSCLoader" off**: game starts without MSCLoader (nothing uninstalled).
- Click a mod's row > its options (apply next launch).

> **Close the game before installing or reinstalling MSCLoader.**

### Sharing Mods

**Principle:** Host sends chosen mods to guests. Guests receive them in a separate copy (`MWCoop\mods-received`), without touching their own mods.

**Host side:** Mods page > Mod / Version / Sent / On table. "Sent" chip = Yes/No per mod. "Send all" ticks all. "On" off: mod not loaded (DLL renamed `.dll.off`) and not sent. Back on = returns at next launch. Unsupported mod = marked "Not supported", never sent.

**Guest side:** Confirmation window **BEFORE** any download: exact `.dll` list (path, size, state: New / Changed / Identical). **A `.dll` is a program: it can do anything on your PC. Only accept if you trust this host.** Refuse (default): you play without host's mods. "See the files" in the lobby reopens the window. "Always trust this host": Steam host of private lobby only. Already-accepted DLLs = auto. New/changed = asks again. Never in public or by IP.

**Non-code content** (CDs, images, settings): Click **ACCEPT ALL** once. Remembered: "Accept the host's content" (Settings > Co-op > On my side) turns on, auto next times.

**Received mods:** Mods page > "Received from host" card (last lobby, size). "Clear received mods" = deletes, re-downloaded next lobby if host still sends.

**Join in progress:** Same confirmation question. Accepted: MWCoop installs its MSCLoader if missing, game waits for reception to finish.

> Mod sending = experimental. A mod not made for multiplayer can desync.
> Sent: mod DLL, its Assets, its settings. Mods' save data comes with host's save.

### Sent Content: CDs, Radio, Posters, Paint

**What can be sent:** CDs 1–3 (music + covers), the Radio, Posters (images on walls), Paint (car/objects).

> **Music:** Game only reads OGG files named `track1.ogg`, `track2.ogg`, `track3.ogg`… in a row in CD1, CD2, CD3 or Radio. MP3 or other name = ignored (orange tile).

**Host side:** Sent Content page > "My CDs" / "My Radio" / "My Posters" / "My Paint" tabs: tick what to send. "Send all" = ticks all.

**Guest side:** Same confirmation window as mods (but no code risk). "Accept the host's content" = auto next times.

---

## Settings

### Saves: Profiles, Solo/Coop/Both, Backups

- One game per friend group: each host has their profiles (`MWCoop\profils\host-<name>`). Guest plays in `MWCoop\profils\invite` (copy of host's save). Your solo save never moves.
- Saves page: lists your games (Solo / Coop / Both). Import/Export (.zip file), Delete, Open folder.
- **Solo/Coop/Both flag**: Solo = only SOLO COOP. Coop = only HOST. Both = offered in both cases (default for existing/imported).
- Auto backups: `MWCoop\copies-saves` (before every launch, before every mod update).

### Launcher: Updates, Troubleshooting, Identity, Logs

- Launcher checks at start, then every 30 min. "Update" button under the logo. One click: downloads + installs in game folder, keeps settings, restarts itself.
- **Settings > Launcher > Version**: "Update automatically" (auto at start), "Test builds (nightly)" (before everyone, sometimes broken).
> **Close game and lobby before updating.** Host and guests = exact same version, or lobby refuses.
- **Troubleshooting** (Settings > Launcher > Troubleshooting): "Remove compatibility modes" (on by default) - Windows sometimes adds them after a crash, preventing MWCoop from loading. "Repair MWCoop": rewrites launch copy and `version.dll`.
- **Identity and language**: Nickname (shown in lobby, above your character, in chat). Launcher and game language (if game supports it).
- **Logging**: Logs > Debug mode: detailed logs. Creates a zip (`launcher.log` + `game.log`) to send on Discord (#bug-reports).

### Co-op: Host Defaults, Guest Settings, Network

- **When I host** (defaults for new lobbies): Default network (STEAM / IP). Port (7870). Max players (8). Starting money, cheats, run over, punches, Ventti, MWCoop Additions (All/Choose/None). Autosave (5/10/15/30 min, off by default).
- **On my side** (personal settings as guest): Voice: on/off. Others' images: see/ignore. Markers: see/ignore. Map: see/ignore. "Accept the host's content": avoids re-asking for CDs/images/settings (.dll files always ask). Trusted hosts (Steam, private lobby): manages "Always trust" list.
- **Network and launch**: Test my connection: checks port, firewall, Steam. Shows "UDP ✓" or "UDP blocked" in lobby. Windows Firewall: launcher offers to allow game (admin prompt) before hosting.

---

## Troubleshooting

### MWCoop Doesn't Load (no pill in game)

1. Settings > Launcher > Troubleshooting: **"Remove compatibility modes"** must be on (default). Cause #1: it worked, then stopped.
2. Check the game at the bottom of the launcher: is it your usual install? Otherwise **"Change folder"**.
3. Restart: after a Copy failure, the launcher switches to Folder by itself.
4. Settings > Launcher > Troubleshooting > **"Repair MWCoop"**: rewrites launch copy and `version.dll`.
5. Settings > Launcher > Game > Game start: try Game folder, then Steam.

### Lobby Refuses / Can't Join

- **"Different version"**: everyone updates, restart `MWCoop.exe`.
- **Lobby full**: host's max (8 default, 16 max), host included.
- **"Wrong code"**: private lobby, ask host (1-click copy).
- **Steam**: "No friend lobby": get invited, check you're both on STEAM network.

### Lobby Works But Not the Game (IP / VPN)

Lobby uses TCP, game uses UDP. Guest **"UDP blocked"** = in lobby but not in game.

- Host: forward port in **UDP** (not just TCP) on router, or use a VPN.
- Host: accept the firewall permission the launcher offers.
- Easiest: everyone use **STEAM network**.

### Mods Don't Load

- Mods tab: MSCLoader installed and **"Load MSCLoader"** on?
- Try the other MSCLoader (OFFICIAL or MWCOOP).
- **REINSTALL** (game closed): mods and settings kept.
- Guest: did you accept the file list? "See the files" in the lobby reopens it.

### Antivirus / False Alarms

- Windows Defender > Protection history > allow `version.dll`, add game folder as exclusion.
- Other antivirus (Avast, Norton…): same in its quarantine / exclusions.

### Send a Full Report

Logs > Debug mode, start game, close it, create zip, send on Discord (#bug-reports).

> Even without game log, zip has `launcher.log`: send it anyway.

### Linux and Steam Deck (Proton)

- Steam launch option with `WINEDLLOVERRIDES` (see below). Without = Proton uses its `version.dll`.
- Game = Game folder (not Steam). MWCoop's MSCLoader needs links: use official MSCLoader instead.
- No Windows firewall. To host by IP: UDP+TCP port open on Linux. By Steam: nothing to do.
- Ray tracing: off under Proton. Cassette videos: `.mp4` (H.264) safest.
> **Always start MWCoop through Steam (launch option).** Opened separately (Wine, Lutris, protontricks) = other prefix = sees neither your game nor Steam.

**Steam launch option:**
```
WINEDLLOVERRIDES="version,winhttp=n,b" bash -c 'exec "${@/mywintercar.exe/MWCoop.exe}"' -- %command%
```

---

## For Mod Authors

### Public API: MWCoop.CoopApi

Available as soon as MWCoop mod loads: `Core.CoopApi.Instance` (may be null before full load). Subscribe to `OnApiReady` to know when ready.

```csharp
using MWCoop.CoopApi;
Core.CoopApi.OnApiReady += () => { /* your code */ };
```

#### Namespace and Init
```csharp
using MWCoop.CoopApi;
Core.CoopApi.OnApiReady += () => { /* your code */ };
```

#### Co-op State (read-only)

| Property | Description |
|----------|-------------|
| `bool IsInCoop` | True if active co-op session (host or guest) |
| `bool IsHost` | True if local player = host |
| `int PlayerCount` | Number of players (host included) |
| `PlayerInfo LocalPlayer` | Local player info (id, name, skin, car…) |
| `IReadOnlyList<PlayerInfo> AllPlayers` | All players (stable order: host first) |
| `LobbyInfo Lobby` | Lobby info (code, public/private, max players, Steam/IP) |

#### Events (subscribe)

| Event | Description |
|-------|-------------|
| `Action<PlayerInfo> OnPlayerJoined` | Player joins (lobby or game) |
| `Action<int> OnPlayerLeft` | Player leaves (their id) |
| `Action OnWorldResync` | Host resent whole state (Resync or join) |
| `Action<ChatMessage> OnChatMessage` | Chat message received |
| `Action<MarkerInfo> OnMarkerAdded` | Shared marker placed |
| `Action<int> OnMarkerRemoved` | Marker removed (its id) |

#### Send Data (mostly host only)

| Method | Description |
|--------|-------------|
| `void SendWorldState()` | Host resends whole state to all (like Resync) |
| `void SendChat(string message)` | Sends a chat message (host + guest) |
| `void PlaceMarker(Vector3 pos, string label)` | Places a shared marker |
| `void RemoveMarker(int markerId)` | Removes a marker by its id |

#### Minimal Example

```csharp
using MWCoop.CoopApi;
using UnityEngine;

public class MyMod : MonoBehaviour
{
    void Start()
    {
        if (Core.CoopApi.Instance != null) OnApiReady();
        else Core.CoopApi.OnApiReady += OnApiReady;
    }

    void OnApiReady()
    {
        if (Core.CoopApi.Instance.IsInCoop)
        {
            Debug.Log($"Coop active, {Core.CoopApi.Instance.PlayerCount} players");
            Core.CoopApi.Instance.OnPlayerJoined += p => Debug.Log($"{p.Name} joined");
        }
    }
}
```

---

### Mod Sync Protocol

When host ticks mods to send (Mods > Sent chip = Yes): MWCoop (1) lists DLLs, (2) computes SHA-256, (3) sends via lobby file channel (TCP), (4) guests receive in `MWCoop\mods-received\<sessionId>`, (5) at launch, MSCLoader loads these DLLs with priority over normal Mods folder.

**Sent list format (host → guest):** JSON array: `{ "path": "ModName.dll", "hash": "sha256...", "size": 12345, "configHash": "sha256..." }`. `configHash` = hash of mod's config file (if any), to detect settings changes.

**Guest side reception:** Confirmation window BEFORE download: exact `.dll` list (path, size, state New/Changed/Identical). Refuse (default): plays without these mods. "See the files" in lobby reopens window. Accept: parallel download, per-mod progress. DLLs in `MWCoop\mods-received\<sessionId>`. "Always trust this host" (Steam, private lobby): already-accepted DLLs = auto. New/changed = asks again.

**At game start:** MSCLoader (MWCoop's version if guest lacks official) loads from `MWCoop\mods-received\<sessionId>` with priority. Mods not sent by host = guest's Mods folder ones. Mods' save data (`.json`, `.dat` in mod folder) comes with host's save.

**Make a mod MWCoop-compatible:** Mod adding objects/vehicles to sync: contact team on Discord (#suggestions) with Nexus link. MWCoop can sync needed states (doors, engine, inventory…). Local-only mod (graphics, UI, cheats): already works in co-op without changes. Avoid: MOP (turns objects on/off far from player), Toiveradio Enhanced (each player gets own radio).

---

### Profiles and Saves Structure

Each player has: (1) their solo game save (unchanged), (2) an MWCoop guest profile (`MWCoop\profils\invite`) for games where they're a guest, (3) their host profiles (`MWCoop\profils\host-<name>`) for their own hosted games.

| Folder | Purpose |
|--------|---------|
| `MWCoop\profils\invite\` | Copy of host's save received in lobby. Guest plays there, solo save doesn't move. |
| `MWCoop\profils\host-<name>\` | Host's save for this friend group. Sent to guests at game start. |
| `MWCoop\copies-saves\` | Auto backup copies (before every launch, before every mod update). |
| `MWCoop\mods-received\<sessionId>\` | Mods received from host for this session (cleaned up on leave). |
| `MWCoop\maps\` | Compiled editor maps (`.mwcmap`), added to game map on load. |
| `MWCoop\content-received\` | CDs, radio, posters, paint received from host (folder per session). |

**Key save files:**
- `savegame.dat` — game save (Unity). MWCoop doesn't modify it, just copies/pastes.
- `mwcoop-save.json` — MWCoop metadata: day, money, hours played, last session (when, with whom, host/guest), Solo/Coop/Both flag.
- `meshsave.txt` — movable objects positions/rotations (car dents, placed items). Used for "Remove dents" and vehicle sync.
- `coop-state.json` — co-op state at save time: players, positions, shared inventories.

**Solo / Coop / Both flag:**
- Solo: only for SOLO COOP (starts game with this save, without creating co-op game).
- Coop: only for HOST (this save is played and sent to guests).
- Both: offered in both cases. Existing and imported saves = Both by default.

---

### Lobby Technical Details

Two transports: Steam (P2P via SteamNetworkingSockets) and IP/VPN (TCP lobby, UDP game, port 7870 default). Handles: session code (6 chars, Public/Private), player list, game options, file sending (mods, content, save).

**Session code:** 6 alphanumeric (A-Z, 0-9, no I/O/0/1). Generated by host, shown large in banner. Public: anyone with address (or Steam invite) enters without code. Private: code required. COPY = clipboard. Arrow = new code.

**Max players:** 2, 4, 8, 12, 16 (host included). 8 default. >10 = very good connection + host machine required.

**Game options (lobby Options card):**
- "The game" tab: starting money, cheats, run over, punches, Ventti, MWCoop Additions (All/Choose/None), max players. Start from Settings > Co-op > "When I host" but only apply to THIS lobby.
- "Mine" tab: voice, others' images, markers, map. Guest's personal settings for this lobby.

**File sending in the lobby:** Lobby TCP channel: files sent in parallel (mods, CDs, radio, images, save). Progress visible on guest's row ("MODS 45 %"). Guest READY while downloading = "ready after files": turns ready auto once all received. START impossible while any guest receiving. "Accept the host's content" (Settings > Co-op > On my side): avoids re-asking for non-code content (CDs, images, settings). .dll files always ask.

**UDP and firewall (IP only):** Lobby = TCP (reliable), game = UDP (fast, unreliable). Same port (7870 default). Without VPN: host must forward port in UDP AND TCP on router. "Test my connection" checks port, firewall, Steam. Guest "UDP blocked": enters lobby but not game. Fix: VPN or open UDP port.

**Steam Networking (P2P):** No port, no address, no firewall. Steam handles NAT relay. Steam invite: online friend -> INVITE. Accepted invite opens MWCoop directly (launch option configured). Steam launch option: `"<game folder>\MWCoop.exe" %command%`. Written to Proton's registry on Linux.

---

### Version History

| Version | MWCoop | Changes |
|---------|--------|---------|
| 1 | 0.43.0 | First version |
| 2 | 1.11.0 | Parts shop: `ShopAvailable`, `AddShopItem`, `RemoveShopItem` |
| 3 | 1.15.5 | Map places: `AddMapPlace`, `RemoveMapPlace` |
| 4 | msc-1.15.25 | F10 cars: `F10Cars`, `ShowF10Car` |
| 5 | msc-1.15.122 | Cars from other mods: `AddCar` |

---

## Links

- [GitHub Repository](https://github.com/CheapMelon/MWCoop)
- [Discord](https://discord.gg/mwcoop) — #bug-reports, #suggestions
- [Releases](https://github.com/CheapMelon/MWCoop/releases)