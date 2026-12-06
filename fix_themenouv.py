with open(r'E:\Workspace\Projects\Games\My Winter Car\MWCoop\launcher\gfx.inc', 'r', encoding='utf-8') as f:
    lines = f.readlines()

new_lines = []
for line in lines:
    if 'themenouv' in line and ('SetSegRow' in line or 'UI_SET_THEMENOUV' in line):
        print('Removing line:', line.strip())
        continue
    new_lines.append(line)

with open(r'E:\Workspace\Projects\Games\My Winter Car\MWCoop\launcher\gfx.inc', 'w', encoding='utf-8') as f:
    f.writelines(new_lines)
print('Done')