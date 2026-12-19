# Mods & Content Sharing

## MSCLoader: Which One?

| Option | Description |
|--------|-------------|
| **OFFICIAL** | You installed MSCLoader yourself, mods work. Nothing changes. |
| **MWCOOP** | No MSCLoader, or mods won't load. Launcher downloads its version (~4 MB), installs separately, game folder untouched. |

## Separate Mods Folder (MWCOOP only)

- **Mods page > "Separate mods folder"** (off by default): different coop mods in `AppData\MWCoop`.
- **"Copy my mods"** copies solo mods to separate folder. Originals don't move.
- **Off**: back to solo folder. Nothing deleted.

## Other Buttons

- **"Load MSCLoader" off**: game starts without MSCLoader (nothing uninstalled).
- Click a mod's row > its options (apply next launch).

> **Close the game before installing or reinstalling MSCLoader.**

## Sharing Mods

**Principle:** Host sends chosen mods to guests. Guests receive them in a separate copy (`MWCoop\mods-received`), without touching their own mods.

### Host Side
- Mods page > Mod / Version / Sent / On table.
- "Sent" chip = Yes/No per mod. "Send all" ticks all.
- "On" off: mod not loaded (DLL renamed `.dll.off`) and not sent. Back on = returns at next launch.
- Unsupported mod = marked "Not supported", never sent.

### Guest Side
- Confirmation window **BEFORE** any download: exact `.dll` list (path, size, state: New / Changed / Identical).
> **A `.dll` is a program: it can do anything on your PC. Only accept if you trust this host.**
- Refuse (default): you play without host's mods. "See the files" in the lobby reopens the window.
- "Always trust this host": Steam host of private lobby only. Already-accepted DLLs = auto. New/changed = asks again. Never in public or by IP.

### Non-code Content (CDs, images, settings)
- Click **ACCEPT ALL** once. Remembered: "Accept the host's content" (Settings > Co-op > On my side) turns on, auto next times.

### Received Mods
- Mods page > "Received from host" card (last lobby, size).
- "Clear received mods" = deletes, re-downloaded next lobby if host still sends.

### Join in Progress
- Same confirmation question. Accepted: MWCoop installs its MSCLoader if missing, game waits for reception to finish.

> **Mod sending = experimental.** A mod not made for multiplayer can desync.
> Sent: mod DLL, its Assets, its settings. Mods' save data comes with host's save.

## Mod Sync Protocol

When host ticks mods to send (Mods > Sent chip = Yes): MWCoop (1) lists DLLs, (2) computes SHA-256, (3) sends via lobby file channel (TCP), (4) guests receive in `MWCoop\mods-received\<sessionId>`, (5) at launch, MSCLoader loads these DLLs with priority over normal Mods folder.

**Sent list format (host → guest):** JSON array: `{ "path": "ModName.dll", "hash": "sha256...", "size": 12345, "configHash": "sha256..." }`. `configHash` = hash of mod's config file (if any), to detect settings changes.

**Guest side reception:** Confirmation window BEFORE download: exact `.dll` list (path, size, state New/Changed/Identical). Refuse (default): plays without these mods. "See the files" in lobby reopens window. Accept: parallel download, per-mod progress. DLLs in `MWCoop\mods-received\<sessionId>`. "Always trust this host" (Steam, private lobby): already-accepted DLLs = auto. New/changed = asks again.

**At game start:** MSCLoader (MWCoop's version if guest lacks official) loads from `MWCoop\mods-received\<sessionId>` with priority. Mods not sent by host = guest's Mods folder ones. Mods' save data (`.json`, `.dat` in mod folder) comes with host's save.

**Make a mod MWCoop-compatible:** Mod adding objects/vehicles to sync: contact team on Discord (#suggestions) with Nexus link. MWCoop can sync needed states (doors, engine, inventory…). Local-only mod (graphics, UI, cheats): already works in co-op without changes. Avoid: MOP (turns objects on/off far from player), Toiveradio Enhanced (each player gets own radio).

## Sent Content: CDs, Radio, Posters, Paint

**What can be sent:** CDs 1–3 (music + covers), the Radio, Posters (images on walls), Paint (car/objects).

> **Music:** Game only reads OGG files named `track1.ogg`, `track2.ogg`, `track3.ogg`… in a row in CD1, CD2, CD3 or Radio. MP3 or other name = ignored (orange tile).

**Host side:** Sent Content page > "My CDs" / "My Radio" / "My Posters" / "My Paint" tabs: tick what to send. "Send all" = ticks all.

**Guest side:** Same confirmation window as mods (but no code risk). "Accept the host's content" = auto next times.