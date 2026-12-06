using UnityEngine;

namespace MWCoop
{
    // Langue des textes du mod en jeu : celle du lanceur, qui l'ecrit dans [Coop] Langue=fr|en|ru a chaque lancement ;
    // sans elle, celle de Windows (francais, russe, sinon anglais). [Test] Langue la force pour les essais (captures).
    // Russe (13/10) : traduction de l'anglais (LangRu.cs, generee), l'anglais si un texte n'y est pas.
    public static class Lang
    {
        static int lang = -1;   // 0 anglais, 1 francais, 2 russe

        static int Code
        {
            get
            {
                if (lang < 0)
                {
                    string l = Config.Get("Test", "Langue", "");
                    if (l.Length == 0) l = Config.Get("Coop", "Langue", "");
                    l = l.ToLowerInvariant();
                    lang = l == "fr" ? 1 : l == "en" ? 0 : l == "ru" ? 2
                         : Application.systemLanguage == SystemLanguage.French ? 1 : Application.systemLanguage == SystemLanguage.Russian ? 2 : 0;
                    Log.Info("interface : textes en " + (lang == 1 ? "francais" : lang == 2 ? "russe (" + LangRu.Table.Count + " traductions)" : "anglais"));
                }
                return lang;
            }
        }

        public static bool Fr { get { return Code == 1; } }
        public static bool Ru { get { return Code == 2; } }
        public static bool En { get { return !Fr; } }

        public static string T(string f, string e) { return Product(Code == 0 ? e : Code == 1 ? f : R(e)); }

        // Nom du mod affiche : « MSCoop » sur My Summer Car (retour de Vaydon, 19/10), sauf dans un chemin ou un nom de fichier
        // (\MWCoop, MWCoop.dll, MWCoop\, MWCoop-...).
        public static string Name { get { return Game.Msc ? "MSCoop" : "MWCoop"; } }
        static string Product(string s)
        {
            if (!Game.Msc || s == null || s.IndexOf("MWCoop", System.StringComparison.Ordinal) < 0) return s;
            var b = new System.Text.StringBuilder(s);
            for (int p = s.IndexOf("MWCoop", System.StringComparison.Ordinal); p >= 0; p = s.IndexOf("MWCoop", p + 6, System.StringComparison.Ordinal))
            {
                char before = p > 0 ? s[p - 1] : ' ', after = p + 6 < s.Length ? s[p + 6] : ' ';
                if ("\\/%".IndexOf(before) >= 0 || "\\/.-_".IndexOf(after) >= 0) continue;
                b[p + 1] = 'S';
            }
            return b.ToString();
        }

        // Texte anglais -> russe en russe (l'anglais s'il n'est pas traduit) ; tel quel dans les autres langues.
        public static string R(string e)
        {
            string r;
            return Code == 2 && e != null && LangRu.Table.TryGetValue(e, out r) ? r : e;
        }

        // Textes ecrits par le jeu avec sa police (GUIinteraction, GUIsubtitle) : sans cyrillique, l'anglais en russe.
        public static string TG(string f, string e) { return Code == 0 ? e : f; }

        // Tableau de textes (onglets...) : l'anglais, le francais ou sa traduction (gardee).
        static readonly System.Collections.Generic.Dictionary<string[], string[]> ruArrays = new System.Collections.Generic.Dictionary<string[], string[]>();
        public static string[] A(string[] e, string[] f)
        {
            if (Code == 0) return e;
            if (Code == 1) return f;
            string[] r;
            if (!ruArrays.TryGetValue(e, out r)) { r = new string[e.Length]; for (int i = 0; i < e.Length; i++) r[i] = R(e[i]); ruArrays[e] = r; }
            return r;
        }

        // Etat de la session (Session.Status, ecrit en anglais et lu par d'autres modules) pour l'affichage.
        public static string Status(string s)
        {
            if (Code == 0 || string.IsNullOrEmpty(s)) return s;
            if (s == "solo") return R("solo");
            if (s == "Solo Coop") return R(s);
            if (s.StartsWith("host, port ")) return R("host, port ") + s.Substring(11);
            if (s == "Steam host") return R("Steam host");
            if (s == "waiting for a Steam invite") return R("waiting for a Steam invite");
            if (s.StartsWith("connecting to ")) return R("connecting to ") + s.Substring(12);
            if (s.StartsWith("connected to ")) return R("connected to ") + s.Substring(11);
            if (s.StartsWith("disconnected (")) return R("disconnected (") + s.Substring(12).Replace("retrying", "nouvel essai");
            if (s.StartsWith("refused: ")) return R("refused: ") + s.Substring(9);
            if (s.StartsWith("no answer from ")) return R("no answer from ") + s.Substring(16);
            if (s.StartsWith("error: ")) return R("error: ") + s.Substring(9);
            return s;
        }

        public static string Players(int n) { return n + (Code == 0 ? (n > 1 ? " players" : " player") : Code == 1 ? (n > 1 ? " joueurs" : " joueur") : " " + RuPlural(n, "игрок", "игрока", "игроков")); }

        // Pluriel russe : 1 игрок, 2-4 игрока, 5+ игроков (11-14 : игроков).
        public static string RuPlural(int n, string one, string few, string many)
        {
            int a = System.Math.Abs(n) % 100, b = a % 10;
            return a >= 11 && a <= 14 ? many : b == 1 ? one : b >= 2 && b <= 4 ? few : many;
        }
    }
}
