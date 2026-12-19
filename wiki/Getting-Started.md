# Getting Started

## Installation

1. Download the latest version from [GitHub Releases](https://github.com/CheapMelon/MWCoop/releases) or the Discord.
2. Extract the whole ZIP (`MWCoop.exe`, `version.dll`, `MWCoop` folder) into the game folder, next to `mywintercar.exe` (or `mysummercar.exe`).
3. Run `MWCoop.exe`. On first launch, it detects the game and asks you to confirm the folder.

> **Steam Deck / Linux (Proton):** See [Troubleshooting → Linux & Steam Deck](Troubleshooting#linux--steam-deck).

## Choose Your Game (MWC or MSC)

In the top-left of the launcher, under the version number: **My Winter Car** or **My Summer Car**. Click to switch. The launcher restarts on the chosen game: its folder, its saves, its Steam friends.

> All players must be on the same game to play together. When joining a host on the other game, the launcher offers to switch.

## First Session

1. On the Home page: pick your nickname (Settings > Launcher > Identity).
2. Choose the network: **STEAM** (recommended) or **IP / VPN**.
3. Host or join a friend, then start the game.

## Steam Launch Option (for invites to work when MWCoop is closed)

**Windows:**
```
"<game folder>\MWCoop.exe" %command%
```
Example: `"D:\SteamLibrary\steamapps\common\My Winter Car\MWCoop.exe" %command%`

**Linux / Steam Deck (Proton):**
```bash
WINEDLLOVERRIDES="version,winhttp=n,b" bash -c 'exec "${@/mywintercar.exe/MWCoop.exe}"' -- %command%
```
Without this line, Proton uses its own `version.dll` and the mod won't load.

## Steam Invites

- **Host**: In the lobby, "Invite friends" > click INVITE on your online friends.
- **Guest**: Accept the invite in Steam. MWCoop opens directly in the lobby.
- Without invite (from Steam via "Join game"): launcher asks for session code if lobby is private.

## Switching Games

Click the game name in top-left (under version number). Launcher restarts on the chosen game: its folder, its saves, its Steam friends.