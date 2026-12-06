with open(r'E:\Workspace\Projects\Games\My Winter Car\MWCoop\launcher\wikidata.inc', 'r', encoding='utf-8') as f:
    lines = f.readlines()

new_lines = []
skip = False
skip_keys = {'kW_Install', 'kW_Ideal', 'kW_Tour', 'kW_Start', 'kW_Settings', 'kW_Look'}
for line in lines:
    # Check if this line starts a block we want to remove
    if any(f'static const WikiBlock {key}[]' in line for key in skip_keys):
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
print('Removed old WikiBlock definitions')