with open(r'E:\Workspace\Projects\Games\My Winter Car\MWCoop\launcher\gfx.inc', 'r', encoding='utf-8') as f:
    content = f.read()

old = '        } else if (!strcmp(k, "interface")) SetSegRow(g, it, row, { T(L"Ancienne", L"Old"), T(L"Nouvelle", L"New") }, g_newUi ? 1 : 0, UI_SET_INTERFACE, g_lobby == LB_NONE && !g_busy);   // (fenetre.inc)\n        } else if (!strcmp(k, "fenmemoire")) SetToggleRow(g, it, row, WinMemoryOn(), UI_SET_FENMEM);'

new = '        } else if (!strcmp(k, "fenmemoire")) SetToggleRow(g, it, row, WinMemoryOn(), UI_SET_FENMEM);'

if old in content:
    content = content.replace(old, new)
    print('Replaced successfully')
else:
    print('Not found - checking...')
    idx = content.find('} else if (!strcmp(k, "interface"))')
    if idx >= 0:
        print(f'Found at {idx}')
        print(repr(content[idx:idx+200]))
    else:
        print('Not found at all')

with open(r'E:\Workspace\Projects\Games\My Winter Car\MWCoop\launcher\gfx.inc', 'w', encoding='utf-8') as f:
    f.write(content)
print('Done')