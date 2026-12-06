with open(r'E:\Workspace\Projects\Games\My Winter Car\MWCoop\launcher\gfx.inc', 'r', encoding='utf-8') as f:
    lines = f.readlines()

# Find and remove the interface line
new_lines = []
for line in lines:
    if '        } else if (!strcmp(k, "interface")) SetSegRow(g, it, row, { T(L"Ancienne", L"Old"), T(L"Nouvelle", L"New") }, g_newUi ? 1 : 0, UI_SET_INTERFACE, g_lobby == LB_NONE && !g_busy);   // (fenetre.inc)' in line:
        print('Found and removing line:', line.strip())
        continue
    new_lines.append(line)

with open(r'E:\Workspace\Projects\Games\My Winter Car\MWCoop\launcher\gfx.inc', 'w', encoding='utf-8') as f:
    f.writelines(new_lines)
print('Done')