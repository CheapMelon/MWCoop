with open(r'E:\Workspace\Projects\Games\My Winter Car\MWCoop\src\MWCoop\Sync\KauppaEpicerie.cs', 'r', encoding='utf-8') as f:
    content = f.read()

old = '''            L("en rayon : sac de couchage " + SleepingBagPrice + " mk");
        }

        // ---------------------------------------------------------------- boutique
        // sacs de couchage : gondole basse du fond, tablette du bas, des deux cotes
        static void BagOffer()
        {
            if (!Ajouts.Bags) { L("sacs de couchage coupes (lanceur : ajouts COOP) : pas en rayon"); return; }
            Mesh m; Material mat;
            if (!SleepingBags.DisplayModel(out m, out mat)) { L("sacs de couchage : modele indisponible, rien en rayon"); return; }
            float y = GondolaTop(1.0f, 2, 0);
            foreach (float face in new[] { 1f, -1f })
            {
                float zMid = face > 0 ? -1.2f : -1.45f;
                var offer = new Offer { Item = "makuupussi", Price = SleepingBagPrice, Fr = "SAC DE COUCHAGE", En = "SLEEPING BAG" };
                foreach (float x in new[] { -0.45f, 0.05f, 0.55f })
                {
                    var g = new GameObject("osuus_myynnissa_makuupussi");
                    offer.Shown.Add(g);
                    g.transform.SetParent(root.transform, false);
                    g.AddComponent<MeshFilter>().sharedMesh = m;
                    g.AddComponent<MeshRenderer>().sharedMaterial = mat;
                    Bounds b = m.bounds;
                    if (b.size.z > b.size.x) g.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
                    Bounds lb = LocalBounds(g);
                    float sc = Mathf.Min(1f, 0.45f / Mathf.Max(0.01f, lb.size.x));   // (rouleau plus large qu'une place : reduit)
                    g.transform.localScale *= sc;
                    lb = LocalBounds(g);
                    g.transform.localPosition = new Vector3(x - lb.center.x, y - lb.min.y + 0.002f, zMid - lb.center.z);
                }
                OfferCol(offer, new Vector3(0.05f, y + 0.17f, zMid), new Vector3(1.5f, 0.34f, 0.24f));
                Plane("hintalappu", new Vector3(0.05f, y - 0.002f, face > 0 ? -1.068f : -1.582f), 0.12f, 0.06f, face > 0 ? Vector3.forward : Vector3.back);
            }
            L("en rayon : sac de couchage " + SleepingBagPrice + " mk");
        }

        // alcool : bieres sur deux planches, eau-de-vie en haut (etagere du mur droit, face vers -x)'''

new = '''            L("en rayon : sac de couchage " + SleepingBagPrice + " mk");
        }

        // alcool : bieres sur deux planches, eau-de-vie en haut (etagere du mur droit, face vers -x)'''

if old in content:
    content = content.replace(old, new)
    print('Replaced successfully')
else:
    print('Not found')
    idx = content.find('// ---------------------------------------------------------------- boutique')
    if idx >= 0:
        print(f'Found at {idx}')
        print(repr(content[idx:idx+200]))
    else:
        print('Not found at all')

with open(r'E:\Workspace\Projects\Games\My Winter Car\MWCoop\src\MWCoop\Sync\KauppaEpicerie.cs', 'w', encoding='utf-8') as f:
    f.write(content)