with open(r'E:\Workspace\Projects\Games\My Winter Car\MWCoop\launcher\gfx.inc', 'r', encoding='utf-8') as f:
    content = f.read()

# Find the exact line
line_to_remove = '        } else if (!strcmp(k, "interface")) SetSegRow(g, it, row, { T(L"Ancienne", L"Old"), T(L"Nouvelle", L"New") }, g_newUi ? 1 : 0, UI_SET_INTERFACE, g_lobby == LB_NONE && !g_busy);   // (fenetre.inc)\n'

if line_to_remove in content:
    content = content.replace(line_to_remove, '')
    print('Removed successfully')
else:
    print('Not found')

with open(r'E:\Workspace\Projects\Games\My Winter Car\MWCoop\launcher\gfx.inc', 'w', encoding='utf-8') as f:
    f.write(content)
print('Done')