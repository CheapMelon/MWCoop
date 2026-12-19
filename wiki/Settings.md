# Settings

## Saves: Profiles, Solo/Coop/Both, Backups

- One game per friend group: each host has their profiles (`MWCoop\profils\host-<name>`). Guest plays in `MWCoop\profils\invite` (copy of host's save). Your solo save never moves.
- Saves page: lists your games (Solo / Coop / Both). Import/Export (.zip file), Delete, Open folder.
- **Solo/Coop/Both flag**: Solo = only SOLO COOP. Coop = only HOST. Both = offered in both cases (default for existing/imported).
- Auto backups: `MWCoop\copies-saves` (before every launch, before every mod update).

## Launcher: Updates, Troubleshooting, Identity, Logs

- Launcher checks at start, then every 30 min. "Update" button under the logo. One click: downloads + installs in game folder, keeps settings, restarts itself.
- **Settings > Launcher > Version**: "Update automatically" (auto at start), "Test builds (nightly)" (before everyone, sometimes broken).
> **Close game and lobby before updating.** Host and guests = exact same version, or lobby refuses.
- **Troubleshooting** (Settings > Launcher > Troubleshooting): "Remove compatibility modes" (on by default) - Windows sometimes adds them after a crash, preventing MWCoop from loading. "Repair MWCoop": rewrites launch copy and `version.dll`.
- **Identity and language**: Nickname (shown in lobby, above your character, in chat). Launcher and game language (if game supports it).
- **Logging**: Logs > Debug mode: detailed logs. Creates a zip (`launcher.log` + `game.log`) to send on Discord (#bug-reports).

## Co-op: Host Defaults, Guest Settings, Network

- **When I host** (defaults for new lobbies): Default network (STEAM / IP). Port (7870). Max players (8). Starting money, cheats, run over, punches, Ventti, MWCoop Additions (All/Choose/None). Autosave (5/10/15/30 min, off by default).
- **On my side** (personal settings as guest): Voice: on/off. Others' images: see/ignore. Markers: see/ignore. Map: see/ignore. "Accept the host's content": avoids re-asking for CDs/images/settings (.dll files always ask). Trusted hosts (Steam, private lobby): manages "Always trust" list.
- **Network and launch**: Test my connection: checks port, firewall, Steam. Shows "UDP ✓" or "UDP blocked" in lobby. Windows Firewall: launcher offers to allow game (admin prompt) before hosting.

## Game: HUD, Keys, Graphics

- **HUD**: Style (Vanilla/Card/Rings/Strip), size, position, color, opacity, fade at rest, numbers/names, gauges shown. "Default" resets everything but style. Free position: chat open (T), drag HUD with mouse.
- **Keys**: All keys configurable (F10, T, M, V, N, F5, F8, F7, Esc, Tab, Enter, Space, Shift+Tab, F, F·R, /title, /import).
- **Graphics**: Quality, distances, ray tracing (in game, same as F10 > Graphics).

## Keys

All keys configurable (Settings > Keys): F10, T, M, V, N, F5, F8, F7, Esc, Tab, Enter, Space, Shift+Tab, F, F·R, /title, /import.

## Logging

Logs > Debug mode: detailed logs. Creates a zip (`launcher.log` + `game.log`) to send on Discord (#bug-reports).