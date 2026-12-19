# Playing Together

## Hosting a Game

1. Choose the network: **STEAM** (easiest) or **IP / VPN**.
2. Click **HOST**.
3. Choose **Continue my game** (your current save) or **New game** (replaces your save, confirmation asked).

### Steam Network
- No port, no address, no firewall to configure. Steam handles NAT relay.
- Invite your Steam friends from the lobby (**INVITE** button).

### IP / VPN Network
- For local network or gaming VPN (Radmin VPN, ZeroTier, Hamachi, Tailscale…).
- Port **7870** default (Settings > Co-op > Network). Forward this port in **UDP AND TCP** on your router (if no VPN).
- Give your address (VPN IP or public) + the session code (if private) to your friends.

### The Lobby: Code, Options, Start

- **Session code** banner at top: **Public** (anyone joins) or **Private** (6-char code). **COPY** puts code in clipboard, arrow generates a new one.
- **Options card > "The game" tab**: starting money, cheats, run over, punches, Ventti, MWCoop Additions (All/Choose/None), max players (2/4/8/12/16). These only apply to **THIS lobby**.
- **Options card > "Mine" tab**: your personal settings for this lobby (voice, others' images, markers, map).
- Right column: Game (save being played), Sent to guests (Choose), Game mods (Manage), **START THE GAME**.
- Lobby chat under players: handy to agree before starting.

## Joining a Friend

You play in **THE HOST'S world**. Your own save is **not touched**.

### Through Steam
- Accept the Steam invite, OR **STEAM network > JOIN**.
- In the lobby, click **READY**. Game starts when host starts.

### By IP / VPN
- **IP / VPN network** > enter host's address (address:port if port ≠ 7870) and session code (if private).
- **JOIN**, then **READY**.

### In the Lobby (Guest)
- **Options card > "Host's"**: their choices, read-only. **"Mine"**: your settings (voice, images, markers, map).
- **"Host's files"** tracks mods, content, save arrival. **"Accept this host's content"** avoids re-asking for non-code files.

### Game Already Started
- If the host has mods: you receive them first (progress on button), then you join.
- No mods: **"Join in game"** button > you go straight in.

> **"Version different"**: everyone updates, then restart `MWCoop.exe`.

## The Lobby: Max Players, Additions, Autosave, In-Game

- **Max players**: 2, 4, 8, 12 or 16 (host included). 8 default. Above 10: very good connection and host machine required.
- **MWCoop Additions** (buildings, village, etc.): Host decides for everyone in Options > "The game" > MWCoop Additions: All / Choose / None. As guest, your own additions settings are ignored (greyed, "Set by host").
- **Autosave**: Host can autosave every 5/10/15/30 min (off by default). Few seconds freeze for everyone at each save.
- **During the game**: Launcher open shows player list + ping. By IP, host can kick a player (double-click their row).
- **Shared marker**: middle-click (configurable) on what you look at, or right-click on M map. One per player, visible to all with distance.
- **M map**: your objectives in gold (septic, firewood, uncle, taxi, mailboxes). A job = whoever took it. Rally: stage routes + start time. Ice race: track + grid spot.