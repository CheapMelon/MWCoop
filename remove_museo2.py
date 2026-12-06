with open(r'E:\Workspace\Projects\Games\My Winter Car\MWCoop\launcher\wikidata.inc', 'r', encoding='utf-8') as f:
    content = f.read()

# Remove the Museo article definition
old_museo = 'static const WikiBlock kW_Museo[] = {\n    { WB_P, L"Le musée de la Corse (Korsikan museo) est à l\'ouest du village d\'Ässäkylä. Entrée libre : les portes coulissantes s\'ouvrent devant chaque joueur.",\n            L"The Museum of Corsica (Korsikan museo) stands on the west side of the village of Ässäkylä. Free entry: the sliding doors open for every player." },\n    { WB_H, L"À voir", L"What to see", 0 },\n    { WB_B, L"Le hall : la Corse en relief sous vitrine, les bustes de Napoléon et de Pascal Paoli, et de grands tableaux du XIXe siècle.", L"The hall: Corsica in relief under glass, busts of Napoleon and Pasquale Paoli, and large 19th-century paintings." },\n    { WB_B, L"La salle « La Corse » (à droite en entrant) : histoire, villes et villages, vieilles cartes postales, la carte génoise.", L"The \"Corsica\" room (on the right as you enter): history, towns and villages, old postcards, the Genoese map." },\n    { WB_B, L"La salle « Sport automobile » (à gauche) : le Tour de Corse et les grandes voitures de rallye, jusqu\'en 1999.", L"The \"Motorsport\" room (on the left): the Tour de Corse and the great rally cars, up to 1999." },\n    { WB_TIP, L"Chaque œuvre a sa plaque en français et en anglais. Les auteurs et licences des images et des modèles 3D sont dans les crédits (Guide > onglet Crédits).", L"Every piece has its plaque in French and English. The authors and licences of the pictures and 3D models are in the credits (Guide > Credits tab)." },\n};'

if old_museo in content:
    content = content.replace(old_museo, '')
    print('Removed kW_Museo')
else:
    print('kW_Museo not found exactly')

with open(r'E:\Workspace\Projects\Games\My Winter Car\MWCoop\launcher\wikidata.inc', 'w', encoding='utf-8') as f:
    f.write(content)
print('Done')