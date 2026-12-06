with open(r'E:\Workspace\Projects\Games\My Winter Car\MWCoop\launcher\wikidata.inc', 'r', encoding='utf-8') as f:
    lines = f.readlines()

new_lines = []
skip = False
for line in lines:
    if 'static const WikiBlock kW_Interface[] = {' in line:
        skip = True
        continue
    if skip:
        if '};' in line and 'static const WikiBlock' not in line:
            skip = False
            continue
        continue
    new_lines.append(line)

with open(r'E:\Workspace\Projects\Games\My Winter Car\MWCoop\launcher\wikidata.inc', 'w', encoding='utf-8') as f:
    f.writelines(new_lines)
print('Removed kW_Interface block')