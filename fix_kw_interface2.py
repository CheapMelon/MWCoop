with open(r'E:\Workspace\Projects\Games\My Winter Car\MWCoop\launcher\wikidata.inc', 'r', encoding='utf-8') as f:
    lines = f.readlines()

new_lines = []
for line in lines:
    if 'kW_Interface' in line and 'WART(' in line:
        print('Removing line:', line.strip())
        continue
    new_lines.append(line)

with open(r'E:\Workspace\Projects\Games\My Winter Car\MWCoop\launcher\wikidata.inc', 'w', encoding='utf-8') as f:
    f.writelines(new_lines)
print('Done')