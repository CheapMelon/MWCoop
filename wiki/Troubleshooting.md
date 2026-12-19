# Troubleshooting

## MWCoop Doesn't Load (no pill in game)

1. Settings > Launcher > Troubleshooting: **"Remove compatibility modes"** must be on (default). Cause #1: it worked, then stopped.
2. Check the game at the bottom of the launcher: is it your usual install? Otherwise **"Change folder"**.
3. Restart: after a Copy failure, the launcher switches to Folder by itself.
4. Settings > Launcher > Troubleshooting > **"Repair MWCoop"**: rewrites launch copy and `version.dll`.
5. Settings > Launcher > Game > Game start: try Game folder, then Steam.

## Lobby Refuses / Can't Join

- **"Different version"**: everyone updates, restart `MWCoop.exe`.
- **Lobby full**: host's max (8 default, 16 max), host included.
- **"Wrong code"**: private lobby, ask host (1-click copy).
- **Steam**: "No friend lobby": get invited, check you're both on STEAM network.

## Lobby Works But Not the Game (IP / VPN)

Lobby uses TCP, game uses UDP. Guest **"UDP blocked"** = in lobby but not in game.

- Host: forward port in **UDP** (not just TCP) on router, or use a VPN.
- Host: accept the firewall permission the launcher offers.
- Easiest: everyone use **STEAM network**.

## Mods Don't Load

- Mods tab: MSCLoader installed and **"Load MSCLoader"** on?
- Try the other MSCLoader (OFFICIAL or MWCOOP).
- **REINSTALL** (game closed): mods and settings kept.
- Guest: did you accept the file list? "See the files" in the lobby reopens it.

## Antivirus / False Alarms

- Windows Defender > Protection history > allow `version.dll`, add game folder as exclusion.
- Other antivirus (Avast, Norton…): same in its quarantine / exclusions.

## Send a Full Report

Logs > Debug mode, start game, close it, create zip, send on Discord (#bug-reports).

> Even without game log, zip has `launcher.log`: send it anyway.

## Linux and Steam Deck (Proton)

- Steam launch option with `WINEDLLOVERRIDES` (see below). Without = Proton uses its `version.dll`.
- Game = Game folder (not Steam). MWCoop's MSCLoader needs links: use official MSCLoader instead.
- No Windows firewall. To host by IP: UDP+TCP port open on Linux. By Steam: nothing to do.
- Ray tracing: off under Proton. Cassette videos: `.mp4` (H.264) safest.
> **Always start MWCoop through Steam (launch option).** Opened separately (Wine, Lutris, protontricks) = other prefix = sees neither your game nor Steam.

**Steam launch option:**
```bash
WINEDLLOVERRIDES="version,winhttp=n,b" bash -c 'exec "${@/mywintercar.exe/MWCoop.exe}"' -- %command%
```

## Common Error Messages

| Error | Cause | Fix |
|-------|-------|-----|
| "Version different" | Host/guest version mismatch | Everyone updates, restart MWCoop.exe |
| "UDP blocked" | UDP port not forwarded | Forward port 7870 UDP on router, or use VPN |
| "No friend lobby" | Not invited via Steam | Get invited, check STEAM network |
| "Wrong code" | Private lobby, wrong code | Ask host for code (1-click copy) |
| "Lobby full" | Max players reached | Host increases max (2-16) |
| Mod doesn't load | MSCLoader not installed / wrong version | Install MSCLoader, try other version (Official/MWCoop) |