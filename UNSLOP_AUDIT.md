# Unslop Audit: MWCoop Launcher UI

## Product
A co-op launcher for My Winter Car / My Summer Car that lets players host/join lobbies, manage characters/cars, sync mods/content, and configure game settings.

## Character
**calm, exact, a little warm** — The launcher is a tool that gets out of the way. It should feel precise and reliable (exact), peaceful to use for long sessions (calm), with a touch of the games' seasonal warmth (a little warm).

## World
**Garage / workshop at dusk** — Tools, materials, subtle lighting. The neutrals tint toward warm graphite (old UI) or cool slate (new Soft UI dark). The accent comes from the game: ice blue for MWC, sunset orange for MSC.

## Moments
1. **Lobby card** — Live player list with ping, the one place where color and motion mean something (green=good, amber=warn, red=bad).
2. **Character preview** — The 3D model render (or illustrated fallback) showing the player's outfit/face/helmet/car — this is the "rendered object" that carries craft.

## Signature
**A live status dot** — Used consistently for: lobby connection health, mod sync state, game running indicator. One small animated dot, not badges or pills.

---

## Audit by Pass

### 1. Spacing (4px grid)
**Old UI (uikit.inc:20-35)** — ✅ Good foundation:
- `SPACE_1=4, SPACE_2=8, SPACE_3=12, SPACE_4=16, SPACE_5=20, SPACE_6=24, SPACE_8=32, SPACE_10=40, SPACE_12=48, SPACE_16=64`
- Component sizes: `BTN_H_SM=28, BTN_H_MD=36, BTN_H_LG=44, BTN_H_XL=52` — all multiples of 4
- `INPUT_H_SM=32, INPUT_H_MD=40, INPUT_H_LG=48` — multiples of 4
- `ICON_SM=14, ICON_MD=18, ICON_LG=22, ICON_XL=28` — mostly multiples of 4 (14, 18, 22 are 2px off)

**Issues:**
- `ICON_SM=14, ICON_MD=18, ICON_LG=22` — should be 16, 20, 24 for strict 4px grid
- `RADIUS_1=4, RADIUS_2=8, RADIUS_3=12, RADIUS_4=16, RADIUS_5=20, RADIUS_6=24` — ✅ good
- Many hardcoded values in ui.inc (e.g., `RectF(28, 130, 208, 30)`, `RectF(268, 16, ...)`) — not using spacing tokens

**New UI (soft.inc:30)** — ✅ `kSoftRCard=22, kSoftRCtl=14` — 22 is not a multiple of 4, 14 is not. Should be 20/24 and 12/16.

### 2. Color
**Old UI** — Multiple themes (Aurora, Garage, Summer, custom accent) with gradient backgrounds, glows, colored shadows. Violates "quiet chrome, one accent."

**New UI (soft.inc:16-25)** — ✅ Excellent token system:
- Light: `bg=#E4E9F0, bgIn=#D9E0E9, ink=#24303D, muted=#566273, faint=#7A8696, shD=#B8C2CF, shL=#FFF, line=#24303D(10%), ok=#1F8A5B, warn=#A35F00, bad=#C0352B, acc=#3E8BD8`
- Dark: `bg=#1D2129, bgIn=#171A21, ink=#E7EBF1, muted=#A6B0BE, faint=#808B9A, shD=#12151A, shL=#2A303B, line=#E7EBF1(9%), ok=#5FD39A, warn=#F2B45B, bad=#FF8A80, acc=#5BA4EE`
- Game-specific accents: MWC blue, MSC orange — ✅ derived from world
- Semantic colors (ok/warn/bad) toned down — ✅

**Issues:**
- Old UI still uses `kAcc`, `kInk`, `kGrey`, `kRed`, `kOk`, `kWarn`, `kDiscordBlue` — multiple color systems coexist
- Rainbow RGB star in credits (ui.inc:473-495) — "gradient text, colored glows" violation
- Aurora theme has animated gradient background — "hue gradients on surfaces" violation

### 3. Icons
**Old UI (uikit.inc:142-376)** — Custom line icons drawn with GDI+ paths — ✅ consistent style, one stroke weight (1.9px), 24px base box
- No emoji in interface — ✅
- Icon set is comprehensive (40+ icons)

**Issues:**
- `IC_SPARK` used for "Nouveautés" — sparkle is a slop tell
- `IC_STAR` for credits with RGB rainbow animation — decorative filler
- Some icons have fills (IC_STEAM, IC_DISCORD) — not pure line icons

**New UI** — Reuses same icon system — ✅

### 4. Copy
**Old UI (ui.inc)** — Mixed quality:
- ✅ Functional labels: "Accueil", "Salon", "Sauvegardes", "Personnage", "Voiture"
- ❌ Greeting headline: "Bonjour, [Name]!" / "Good morning, [Name]!" (ui.inc:453-458) — "Welcome back" pattern
- ❌ Exclamation marks: "Prêt pour un hiver à plusieurs !" (ui.inc:525)
- ❌ Hype: "Tes amis doivent choisir le même chemin que toi" (dramatic)
- ❌ "Nouveautés" with sparkle icon — "New ✨" badge pattern
- ❌ "NOUV." / "NEW" pill on Notes tab — badge violation

**New UI** — Similar copy since pages share logic.

### 5. Type
**Old UI** — Uses Nunito (variable + static weights) — ✅ real font choice
- Sizes: hardcoded throughout (26, 14.5, 13.5, 12.5, 11, 10.5) — not using `TEXT_XS..TEXT_4XL` tokens consistently
- Weights: Bold for headlines, Regular for body — ✅ 400/700 but 700 is too heavy per unslop (max 600)
- Uppercase tracked labels: "PSEUDO", "ADRESSE DE L'HÔTE", "CODE" — ❌ "NAVIGATION" / "PAID THIS MONTH" pattern
- Negative tracking on small text — not observed

**New UI (soft.inc:674-676)** — ✅ "Nunito 700 / 400 · étiquettes en capitales" — acknowledges uppercase labels as deliberate but they violate unslop

### 6. Layout
**Old UI** — Fixed 1280×800 card, centered. Left rail 232px, main 1000px. Page content in fixed card — ❌ "Never shrink an app into a narrow centered column"

**New UI (coque.inc:55-78)** — ✅ Free window, responsive:
- Rail: 248px expanded, 92px collapsed (animated)
- Page column scales with window, min 1000 card units, grows in wide windows
- Header 64px, status bar 40px — ✅ app proportions
- Breakpoints: <1100 narrow, <1000 rail auto-collapses — ✅

### 7. Details
**Old UI** — Glass cards with blur, highlight gradient, hairline border — "glossy blobs" adjacent
- Nested radii: `RADIUS_5=20` for cards, inner elements use `RADIUS_3=12` or `RADIUS_4=16` — 20-16=4 ✅ minimum
- But: `RADIUS_FULL=9999` used for pills — ❌ "Not everything is a pill"

**New UI** — Raised/inset cards (neumorphism):
- `kSoftRCard=22`, `kSoftRCtl=14` — radii not on 4px grid
- Chips/pills use `height/2` radius — ✅ consistent
- Progress bars, sliders, toggles all use consistent radii

### 8. Visuals
**Old UI** — Aurora/garage/summer themes with animated gradients, snowfall, fireflies, shooting stars — ❌ "decorative filler", "glowing grids", "floating elements"
- Scene is the main visual — but it's decorative, not product-derived

**New UI** — Clean background, raised cards — ✅ "quiet chrome"
- No generated images yet — ✅ "dashboards almost never need generated images"
- Character preview (when implemented) would be the "rendered object" moment

### 9. Motion
**Old UI** — Continuous animations: snowfall, aurora, fireflies, shooting stars, pulsing update button — ❌ "animate-pulse on things that are not live", "breathing glows", "floating elements"

**New UI (soft.inc:78-117)** — ✅ Purposeful animations only:
- `kSoftTPress=140, kSoftTUi=220, kSoftTPage=280` — defined durations
- `SE_OUT (0.22,1,0.36,1)`, `SE_MOVE (0.25,1,0.5,1)` — one easing curve
- Interruptible, reduced-motion respect — ✅
- Page transitions (slide + fade), theme circle, rail collapse, segment cursor — all explanatory

**Issues:**
- `SoftBlink` for cursor, skeleton, toasts — polling invalidation at fixed intervals — ❌ "cadenced invalidation" but could be optimized
- RGB star in credits still animates continuously — ❌

---

## Direction Decision (5 lines)

| Aspect | Decision |
|--------|----------|
| **Product** | Co-op launcher for MWC/MSC: host/join lobbies, manage look, sync mods, configure game |
| **Character** | calm, exact, a little warm |
| **World** | Garage at dusk — warm graphite / cool slate neutrals, game accent (ice blue / sunset orange) |
| **Moments** | 1. Lobby card (live players, ping) 2. Character preview (3D/illustrated render) |
| **Signature** | Live status dot — connection, sync, running state |

---

## Priority Fixes

### High (Slop blockers)
1. **Remove greeting headline** — Replace "Bonjour, Name!" with page title "Accueil" or context "Octobre 2026"
2. **Remove exclamation marks** from all interface text
3. **Remove "NOUV./NEW" pill** on Notes tab — use a quiet live dot instead
4. **Remove RGB star** from credits — replace with static line icon
5. **Fix icon sizes** to 4px grid: 16, 20, 24 instead of 14, 18, 22
6. **Fix radii** to 4px grid: `kSoftRCard=20` or `24`, `kSoftRCtl=12` or `16`
7. **Remove uppercase tracked labels** — "PSEUDO" → "Pseudo", "ADRESSE DE L'HÔTE" → "Adresse de l'hôte"
8. **Replace pulsing update button** with static accent + quiet pulse only on hover
9. **Remove continuous background animations** (snow, aurora, fireflies) in old UI — keep only purposeful motion

### Medium (Polish)
10. **Unify color systems** — Migrate old UI to Soft tokens (TH() → g_soft)
11. **Use spacing tokens everywhere** — Replace hardcoded 28, 26, 44, etc. with SPACE_* constants
12. **Use type scale tokens** — Replace hardcoded 26, 14.5, 13.5 with TEXT_XL, TEXT_MD, TEXT_BASE
13. **Character preview moment** — Ensure the 3D/illustrated render is the hero on Home page
14. **Live status dot** — Implement consistent dot for lobby, mods, game running

### Low (Nice to have)
15. **Story video** — Document the unslop transformation for the launcher
16. **RTL/CJK support** — Check references/rtl.md and cjk.md for Arabic/Russian support

---

## Files to Modify

### Old UI (if keeping)
- `launcher/uikit.inc` — Fix icon sizes, radii, spacing tokens
- `launcher/ui.inc` — Remove greeting, exclamations, pills, uppercase labels, hardcoded values
- `launcher/fenetre.inc` — Remove background animations (or make optional)

### New UI (primary focus)
- `launcher/soft.inc` — Fix radii to 4px grid, verify all tokens
- `launcher/coque.inc` — Ensure spacing tokens used, quiet header/rail
- `launcher/fenetre.inc` — New window already clean

### Shared
- `launcher/launcher.cpp` — Entry point, may need token initialization