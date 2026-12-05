with open(r'E:\Workspace\Projects\Games\My Winter Car\MWCoop\launcher\media.inc', 'r', encoding='utf-8') as f:
    content = f.read()

old = '''// Onglets de la page MEDIA (VHS / Bobines / Album), dessines par l'en-tete : zones UI_VHS_TAB (VHS), UI_BOB_TAB (Bobines,
static float MediaTabsW() { return PillW(L"VHS", 13) + 16 + 6 + PillW(T(L"Bobines", L"Reels"), 13) + 16 + 6 + PillW(T(L"Album", L"Album"), 13) + 16; }
static RectF MediaTabRect(int k)   // (bulle du tuto : onglet k)
{
    const std::wstring lab[3] = { L"VHS", T(L"Bobines", L"Reels"), T(L"Album", L"Album") };
    float x = g_mediaTabRight - MediaTabsW();
    for (int i = 0; i < k; i++) x += PillW(lab[i], 13) + 16 + 6;
    return RectF(x, 26, PillW(lab[k], 13) + 16, 36);
}
static void MediaTabsDraw(Graphics &g)
{
    const std::wstring labS[3] = { L"VHS", T(L"Bobines", L"Reels"), T(L"Album", L"Album") }; const wchar_t *lab[3] = { labS[0].c_str(), labS[1].c_str(), labS[2].c_str() };
    const int ids[3] = { UI_VHS_TAB, UI_BOB_TAB, UI_VHS_TAB + 1 };
    float x = g_mediaTabRight - MediaTabsW();
    for (int k = 0; k < 3; k++) {
        float w = PillW(lab[k], 13) + 16;
        RectF r(x, 26, w, 36);
        bool on = k == 2 ? g_tab == TAB_ALBUM : g_tab == TAB_VHS && g_mediaBob == (k == 1), hot = g_uiHot == ids[k];
        GraphicsPath p; RoundRect(p, r, r.Height / 2);
        SolidBrush b(on ? kAcc : hot ? TH(cardSel) : TH(btn2)); g.FillPath(&b, &p);
        if (!on) { Pen pen(TH(fieldBorder), 1); g.DrawPath(&pen, &p); }
        Text(g, lab[k], r, 13, FontStyleBold, on ? kOnAcc : kInk);
        HotZone(r, ids[k]);
        x += w + 6;
    }
}'''

new = '''// Onglets de la page MEDIA (Bobines / Album), dessines par l'en-tete : zones UI_BOB_TAB (Bobines, bobines.inc) et UI_VHS_TAB + 1 (Album).
static float MediaTabsW() { return PillW(T(L"Bobines", L"Reels"), 13) + 16 + 6 + PillW(T(L"Album", L"Album"), 13) + 16; }
static RectF MediaTabRect(int k)   // (bulle du tuto : onglet k)
{
    const std::wstring lab[2] = { T(L"Bobines", L"Reels"), T(L"Album", L"Album") };
    float x = g_mediaTabRight - MediaTabsW();
    for (int i = 0; i < k; i++) x += PillW(lab[i], 13) + 16 + 6;
    return RectF(x, 26, PillW(lab[k], 13) + 16, 36);
}
static void MediaTabsDraw(Graphics &g)
{
    const std::wstring labS[2] = { T(L"Bobines", L"Reels"), T(L"Album", L"Album") }; const wchar_t *lab[2] = { labS[0].c_str(), labS[1].c_str() };
    const int ids[2] = { UI_BOB_TAB, UI_VHS_TAB + 1 };
    float x = g_mediaTabRight - MediaTabsW();
    for (int k = 0; k < 2; k++) {
        float w = PillW(lab[k], 13) + 16;
        RectF r(x, 26, w, 36);
        bool on = k == 1 ? g_tab == TAB_ALBUM : g_tab == TAB_VHS && g_mediaBob, hot = g_uiHot == ids[k];
        GraphicsPath p; RoundRect(p, r, r.Height / 2);
        SolidBrush b(on ? kAcc : hot ? TH(cardSel) : TH(btn2)); g.FillPath(&b, &p);
        if (!on) { Pen pen(TH(fieldBorder), 1); g.DrawPath(&pen, &p); }
        Text(g, lab[k], r, 13, FontStyleBold, on ? kOnAcc : kInk);
        HotZone(r, ids[k]);
        x += w + 6;
    }
}'''

if old in content:
    content = content.replace(old, new)
    print("Replaced successfully")
else:
    print("Not found - trying to find the section")
    idx = content.find('// Onglets de la page MEDIA')
    if idx >= 0:
        print(f"Found at {idx}")
        print(content[idx:idx+200])
    else:
        print("Not found at all")

with open(r'E:\Workspace\Projects\Games\My Winter Car\MWCoop\launcher\media.inc', 'w', encoding='utf-8') as f:
    f.write(content)