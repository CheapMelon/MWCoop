using MWCoop.Net;
using UnityEngine;

namespace MWCoop
{
    // Le composant unique du mod : boucle d'image, interface.
    public class Core : MonoBehaviour
    {
        public static Core I;
        float nextBeat, dumpAt = -1;
        bool dumpEnabled;

        void Awake()
        {
            I = this;
            useGUILayout = false;   // (aucun GUILayout : pas de passage Layout dans OnGUI, une passe de moins par evenement -- revue du 14/10)
            Config.Load();
            dumpEnabled = Config.GetInt("Test", "Vidage", 0) != 0 || Config.Get("Test", "VidageCibles", "").Length > 0;
            Log.Info("game: " + Game.Name);
            Log.Info("Core ready, profile '" + System.Environment.GetEnvironmentVariable("MWCOOP_PROFIL") + "'");
            ThirdPartyMods();
            Log.Info("saves: " + Application.persistentDataPath);
            Application.runInBackground = true;   // (hote en Alt-Tab : plus de paquets pendant 15 s -> delai depasse chez les invites ; relecture du 15/10)
            SaveTransfer.CopyPlayerOptions();
            Session.Start();
            // ([Test] VoitureExterne=<dossier> : voiture d'un autre mod declaree au demarrage comme le ferait ce mod -- CoopApi.AddCar, cle =
            // nom du dossier, definition.txt dedans ; essais caches sans MSCLoader)
            string ve = Config.Get("Test", "VoitureExterne", "");
            if (ve.Length > 0)
            {
                try { CoopApi.AddCar(System.IO.Path.GetFileName(ve.TrimEnd('\\', '/')), ve, System.IO.File.ReadAllText(System.IO.Path.Combine(ve, "definition.txt"))); }
                catch (System.Exception e) { Log.Warn("essai : voiture externe " + ve + " : " + e.Message); }
            }
            CoopApi.AddRememberedForExport();   // (export des places, sans MSCLoader : les voitures des autres mods d'apres leur note)
        }

        // Mods tiers vus au demarrage (dossier #67, 12/11 : WreckMP, un autre mod multijoueur, charge par doorstop chez les deux joueurs, dossier
        // « sans mods ») : cible de doorstop_config.ini a cote du jeu, et DLL de mods multijoueur connus dans mysummercar_Data\Managed (ou
        // mywintercar_Data). Une ligne au journal, rien d'autre.
        static void ThirdPartyMods()
        {
            try
            {
                string data = Application.dataPath, root = System.IO.Path.GetDirectoryName(data);
                var found = new System.Collections.Generic.List<string>();
                string ini = System.IO.Path.Combine(root, "doorstop_config.ini");
                if (System.IO.File.Exists(ini))
                    foreach (string l in System.IO.File.ReadAllLines(ini))
                    {
                        string t = l.Trim();
                        if ((t.StartsWith("targetAssembly") || t.StartsWith("target_assembly")) && t.IndexOf('=') > 0)
                        {
                            string v = t.Substring(t.IndexOf('=') + 1).Trim();
                            if (v.Length > 0 && !found.Contains("doorstop -> " + v)) found.Add("doorstop -> " + v);
                        }
                    }
                string managed = System.IO.Path.Combine(data, "Managed");
                if (System.IO.Directory.Exists(managed))
                    foreach (string f in System.IO.Directory.GetFiles(managed, "*.dll"))
                    {
                        string n = System.IO.Path.GetFileName(f);
                        if (n.StartsWith("WreckMP", System.StringComparison.OrdinalIgnoreCase) || n.IndexOf("Multiplayer", System.StringComparison.OrdinalIgnoreCase) >= 0
                            || n.StartsWith("MSCMP", System.StringComparison.OrdinalIgnoreCase) || n.StartsWith("BeerMP", System.StringComparison.OrdinalIgnoreCase))
                            found.Add(n);
                    }
                Log.Info("third-party mods at startup: " + (found.Count > 0 ? string.Join(", ", found.ToArray()) + (found.Exists(x => x.IndexOf("WreckMP", System.StringComparison.OrdinalIgnoreCase) >= 0) ? " -- WreckMP: another multiplayer mod, disable with MWCoop" : "") : "none (no doorstop or known multiplayer mod)"));
            }
            catch (System.Exception e) { Log.Warn("third-party mods at startup: " + e.Message); }
        }

        void FixedUpdate()
        {
            Perf.FixedStart();
            Perf.Begin();
            try { NanGuard.Fixed(); Suski.FixedUpdate(); }
            catch (System.Exception e) { if (Time.frameCount % 600 == 0) Log.Warn("NaN guard: " + e.Message); }
            try { VehicleSync.RevLimiterFixed(); VehicleSync.FixedUpdate(); }
            catch (System.Exception e) { if (Time.frameCount % 600 == 0) Log.Warn("cars (physics): " + e.Message); }
            Perf.End("(physics)");
            Perf.FixedEnd();
        }

        void LateUpdate()
        {
            Perf.Begin();
            // (Mute: also after all game scripts -- My Summer Car sets volume during frame, noticed by JD 19/10)
            if ((muted > 0 || MapExport.Active) && AudioListener.volume != 0f)
            {
                if (!muteLogged) { muteLogged = true; Log.Info("mute: volume reset to " + AudioListener.volume.ToString("F2") + " by game, cut every frame"); }
                AudioListener.volume = 0f;
            }
            LateUpdateBody();
            try { Session.Flush(); } catch (System.Exception e) { if (Time.frameCount % 600 == 0) Log.Warn("send: " + e.Message); }
            Perf.End("(poses)");
            Autotest.LateMeasure();
            Perf.Frame();
        }

        void LateUpdateBody()
        {
            if (Game.Msc)
            {
                try { CarVisuals.LateUpdate(); HandTools.LateUpdate(); Kauppa.LateKartturi(); Kauppa.LateCarnet(); PlayerSync.LateUpdate(); Npcs.LateUpdate(); VehicleSync.LateUpdate(); Studio.LateUpdate(); }
                catch (System.Exception e) { if (Time.frameCount % 600 == 0) Log.Warn("poses: " + e.Message); }
                try { Machines.LateUpdate(); }
                catch (System.Exception e) { if (Time.frameCount % 600 == 0) Log.Warn("machines (poses): " + e.Message); }
                try { Lights.LateUpdate(); }
                catch (System.Exception e) { if (Time.frameCount % 600 == 0) Log.Warn("lights: " + e.Message); }
                return;
            }
            try
            {
                Perf.MarkStart();
                CarVisuals.LateUpdate(); Perf.Mark("[poses steering]");
                Autotest.PedalTest();
                HandTools.LateUpdate(); Perf.Mark("[poses tools]");
                Kauppa.LateKartturi();
                Kauppa.LateCarnet();
                PlayerSync.LateUpdate(); Perf.Mark("[poses avatars]");
                Machines.LateUpdate(); Perf.Mark("[poses machines]");
                Npcs.LateUpdate(); Perf.Mark("[poses NPCs]");
                VehicleSync.LateUpdate(); Perf.Mark("[poses cars]");
            }
            catch (System.Exception e) { if (Time.frameCount % 600 == 0) Log.Warn("poses: " + e.Message); }
            try { AssembleIcon.LateUpdate(); }
            catch (System.Exception e) { if (Time.frameCount % 600 == 0) Log.Warn("assembly icon: " + e.Message); }
            try { Lights.LateUpdate(); }
            catch (System.Exception e) { if (Time.frameCount % 600 == 0) Log.Warn("lights: " + e.Message); }
            try { Studio.LateUpdate(); }
            catch (System.Exception e) { if (Time.frameCount % 600 == 0) Log.Warn("outfits (poses): " + e.Message); }
        }

        // [Test] Muet=1 : instances de test sans son (JD, 19/10) -- remis a chaque image, le jeu regle aussi le volume
        static int muted = -1;
        static bool muteLogged;
        void Update()
        {
            Perf.UpdateStart();
            if (muted < 0) muted = Config.GetInt("Test", "Muet", 0);
            if (muted != 0 && AudioListener.volume != 0f) AudioListener.volume = 0f;
            if (Time.realtimeSinceStartup >= nextBeat)
            {
                nextBeat = Time.realtimeSinceStartup + 10f;
                Log.Info("frames " + Time.frameCount + ", time " + Time.time.ToString("F1")
                         + ", level " + Game.LevelName + ", " + Session.Status
                         + (Session.T != null ? ", recv " + Session.T.BytesIn / 1024 + " Ko, sent " + Session.T.BytesOut / 1024 + " Ko" + (Session.T.RelResent > 0 ? ", reliable " + Session.T.RelSent + " with " + Session.T.RelResent + " retries" : "") : "")
                         // Player needs (thirst/hunger death logged):
                         + (PlayerSync.InGame ? ", thirst " + Game.GlobalFloat("PlayerThirst").ToString("F0") + " hunger " + Game.GlobalFloat("PlayerHunger").ToString("F0")
                            + " fatigue " + Game.GlobalFloat("PlayerFatigue").ToString("F0") + " bladder " + Game.GlobalFloat("PlayerUrine").ToString("F0") : ""));
            }
            if (dumpAt > 0 && Time.realtimeSinceStartup >= dumpAt)
            {
                dumpAt = -1;
                try
                {
                    string targets = Config.Get("Test", "VidageCibles", "");
                    if (targets.Length > 0 && Game.LevelName == "GAME") Log.Info("targets: " + Recon.DumpTargets(targets) + ", parts: " + Parts.DumpIds());
                    int vid = Config.GetInt("Test", "Vidage", 0);
                    if (vid == 1) Recon.DumpLevel("auto", Game.LevelName != "GAME");
                    if (vid == 2) Recon.DumpLevel("full", true);
                    Log.Info("globals: " + Recon.DumpGlobals());
                    Log.Info("characters: " + Recon.DumpCharacters());
                    if (Game.LevelName == "GAME") Log.Info("looks: " + Recon.DumpLooks());
                    Log.Info("clips: " + Recon.DumpClips());
                }
                catch (System.Exception e) { Log.Error("dump: " + e); }
            }
            foreach (Mod m in Active) Step(m.Name, m.Run);
        }

        // Modules de la boucle, dans l'ordre ; delegues crees une fois (un par module et par image sinon : allocations).
        struct Mod { public readonly string Name; public readonly System.Action Run; public Mod(string n, System.Action r) { Name = n; Run = r; } }
        static readonly Mod[] mods =
        {
            new Mod("session", Session.Update),
            new Mod("api", CoopApi.Update),
            new Mod("in-game save", Game.Update),
            new Mod("wallet", WalletPanel.Update),
            new Mod("cheats", Cheats.Update),
            new Mod("punches", Pvp.Update),
            new Mod("cheat panel", CheatPanel.Update),
            new Mod("map", MapRender.Update),
            new Mod("map panel", MapPanel.Update),
            new Mod("vaz panel", VazPanel.Update),
            new Mod("markers", Markers.Update),
            new Mod("mods (compat)", ModSecondMachtwagen.Update),
            new Mod("mods (300D)", ModMachtwagen300D.Update),
            new Mod("voice", Voice.Update),
            new Mod("custom face", CustomFace.Update),
            new Mod("music (menu)", Contenu.MenuUpdate),
            new Mod("menu", Menu.Update),
            new Mod("mscloader", MscMods.Update),
            new Mod("launcher", MWCoop.Net.Admin.Update),
            new Mod("players", PlayerSync.Update),
            new Mod("world", World.Update),
            new Mod("radio", Radio.Update),
            new Mod("particles", Particles.Update),
            new Mod("sauna", Sauna.Update),
            new Mod("copy sounds", CopySounds.Update),
            new Mod("interactions", Interactions.Update),
            new Mod("cars", VehicleSync.Update),
            new Mod("parts", Parts.Update),
            new Mod("objects", Props.Update),
            new Mod("seats", Sieges.Update),
            new Mod("money", Wallet.Update),
            new Mod("shop", Shop.Update),
            new Mod("paint", Paint.Update),
            new Mod("settings", Settings.Update),
            new Mod("fluids", Fluids.Update),
            new Mod("save", SaveTransfer.Update),
            new Mod("consumables", Consume.Update),
            new Mod("objects (state)", ItemFsms.Update),
            new Mod("voices", Voices.Update),
            new Mod("doors", CarDoors.Update),
            new Mod("dashboards", CarVisuals.Update),
            new Mod("passengers", Seats.Update),
            new Mod("respawn", Respawn.Update),
            new Mod("audit", Audit.Update),
            new Mod("portes automatiques", NearDoors.Update),
            new Mod("machines", Machines.Update),
            new Mod("givre", Frost.Update),
            new Mod("remorquage", Tow.Update),
            new Mod("appels", Calls.Update),
            new Mod("vetements", Wear.Update),
            new Mod("cuisine", Cooking.Update),
            new Mod("feux", Fires.Update),
            new Mod("atelier", Garage.Update),
            new Mod("maison", Home.Update),
            new Mod("gestes", Gestures.Update),
            new Mod("outils en main", HandTools.Update),
            new Mod("tas de bois des remorques", LogPiles.Update),
            new Mod("sacs de couchage", SleepingBags.Update),
            new Mod("sommeil", Sleepers.Update),
            new Mod("lit des parents", ParentsBed.Update),
            new Mod("difficulte", Difficulty.Update),
            new Mod("armoire", Wardrobe.Update),
            new Mod("ajouts (hote)", Ajouts.Update),
            new Mod("boutique", Kauppa.Update),
            new Mod("mods (Cheatbox++)", ModCheatbox.Update),
            new Mod("fendeuse (attelage)", CutterHitch.Update),
            new Mod("fuites et vapeur", CarLeaks.Update),
            new Mod("porte du garage", GarageDoor.Update),
            new Mod("vue (troisieme personne)", ThirdPerson.Update),
            new Mod("camera drone", DroneCam.Update),
            new Mod("ray tracing", RayTracing.Update),
            new Mod("kupla", Kupla.Update),   // (27/10 : optimisation, seulement si [Coop] KuplaRendu=1 -- Active)
            new Mod("compteur d'images", Kupla.CounterUpdate),   // (27/10 : seulement si [Coop] KuplaCompteur=1 -- Active)
            new Mod("boissons", Drinks.Update),
            new Mod("rayons", Stock.Update),
            new Mod("PNJ", Npcs.Update),
            new Mod("suski", Suski.Update),
            new Mod("ordinateur partage", PcShare.Update),
            new Mod("voitures garees", Parked.Update),
            new Mod("monde (automates)", WorldFsms.Update),
            new Mod("trafic", Traffic.Update),
            new Mod("courses", Races.Update),
            new Mod("vaz-2108", Vaz.Update),
            new Mod("portes poussees", PushDoors.Update),
            new Mod("molettes", Knobs.Update),
            new Mod("evenements", Events.Update),
            new Mod("defrichage", Clearing.Update),
            new Mod("sauvegarde du jeu", SaveHook.Update),
            new Mod("partie chez l'invite", GuestSlot.Update),
            new Mod("phares", LightsGuard.Update),
            new Mod("cablage", WiringGuard.Update),
            new Mod("capots du pack", PackHoods.Update),
            new Mod("fils", WiringMsc.Update),   // (MSC : bornes electriques de la SATSUMA)
            new Mod("mecanique (MSC)", MecaMsc.Update),   // (MSC, 27/10 : casses du moteur chez celui qui mene seulement, Damaged partage)
            new Mod("luge de Teimo", TeimoSled.Update),
            new Mod("graphismes", Gfx.Update),
            new Mod("rallye", Rally.Update),
            new Mod("couleur", CarColor.Update),
            new Mod("peinture", CustomPaint.Update),
            new Mod("carburant", FuelPrices.Update),
            new Mod("telephone", PhoneKeys.Update),
            new Mod("plats", Plats.Update),
            new Mod("vitrines", Vitrines.Update),
            new Mod("porte-buches", WoodCarriers.Update),
            new Mod("hud", NewHud.Update),
            new Mod("sortie", ExitGuard.Update),
            new Mod("chocs", CarHits.Update),
            new Mod("closepit", ModClosePit.Update),
            new Mod("vitres", WindowCranks.Update),
            new Mod("ram1500", ModRam1500.Update),
            new Mod("jonne", ModJonne.Update),
            new Mod("chariot", ModTowCart.Update),
            new Mod("chandelles", ModJackStands.Update),
            new Mod("tenues", Studio.Update),
            new Mod("quetes", Jobs.Update),
            new Mod("rallye (MSC)", RallyMsc.Update),
            new Mod("dragsters (MSC)", DragMsc.Update),   // (24/10 : temps des pilotes humains sur la feuille RESULTS de la piste)
            new Mod("rallye avec sa voiture (MSC)", RallyMscVaz.Update),   // (24/10 : VAZ et addons au rallye de My Summer Car)   // (22/10 : temps des pilotes humains au classement du rallye de My Summer Car)
            new Mod("trace", Trace.Update),
            new Mod("deroule", Flow.Update),
            new Mod("ecran d'attente", WaitScreen.Update),
            new Mod("autotest", Autotest.Update),
            new Mod("export carte", MapExport.Update),   // (editeur de carte : [Lancement] ExportCarte)
            new Mod("export places", SeatExport.Update),   // (outil des places de JD : [Test] ExportPlaces)
            new Mod("cartes", MapPacks.Update),          // (cartes de l'editeur : <MWCoop>\cartes\*.mwcmap)
        };

        // Chaque module, chronometre : un passage de plus de 30 ms (a-coup visible) est note, 1 fois / 10 s par module.
        static readonly System.Diagnostics.Stopwatch watch = new System.Diagnostics.Stopwatch();
        static readonly System.Collections.Generic.Dictionary<string, float> slowLogged = new System.Collections.Generic.Dictionary<string, float>();

        // [Test] SautModules=a,b,... : ces modules ne tournent plus apres 60 s de jeu ("*" : tous sauf session, joueurs, deroule, autotest) -- mesures.
        static System.Collections.Generic.HashSet<string> skip;
        static bool skipAll;
        static void Step(string what, System.Action a)
        {
            if (skip == null)
            {
                skip = new System.Collections.Generic.HashSet<string>();
                foreach (string s in Config.Get("Test", "SautModules", "").Split(',')) if (s.Trim().Length > 0) skip.Add(s.Trim());
                skipAll = skip.Contains("*");
                string tm = Config.Get("Test", "LeverModule", "").Trim();
                throwModule = tm.Length > 0 ? tm : null;
            }
            if (skip.Count > 0 && PlayerSync.InGame && Time.timeSinceLevelLoad > 60f && (skip.Contains(what) || skipAll && what != "session" && what != "joueurs" && what != "deroule" && what != "autotest")) return;
            long mem = Perf.MemNow();
            watch.Reset(); watch.Start();
            try
            {
                if (throwModule != null && what == throwModule) TestThrow();
                a();
            }
            catch (System.Exception e) { StepError(what, e); }
            watch.Stop();
            Perf.Add(what, watch.Elapsed.TotalMilliseconds);
            Perf.AddAlloc(what, mem);
            if (watch.ElapsedMilliseconds > 30)
            {
                float last;
                if (!slowLogged.TryGetValue(what, out last) || Time.realtimeSinceStartup - last > 10f)
                {
                    slowLogged[what] = Time.realtimeSinceStartup;
                    Log.Warn("lent : " + what + " " + watch.ElapsedMilliseconds + " ms");
                }
            }
        }

        // Exception d'un module : bornee (audit MSC 02/11 : un module qui levait a chaque image ecrivait ~60 piles par seconde,
        // ecriture disque synchrone -- images perdues, journal de centaines de Mo, rapports du lanceur trop gros pour le site).
        // Les 3 premieres avec la pile ; ensuite au plus une ligne par module toutes les 10 s, avec le nombre d'exceptions
        // tues depuis (pile complete si l'exception differe de la precedente). [Test] ErreursBornees=0 : comme avant.
        class StepErr { public int Logged, Hidden; public float LastAt; public string Last; }
        static readonly System.Collections.Generic.Dictionary<string, StepErr> stepErrs = new System.Collections.Generic.Dictionary<string, StepErr>();
        static int boundErrors = -1;
        static void StepError(string what, System.Exception e)
        {
            if (boundErrors < 0) boundErrors = Config.GetInt("Test", "ErreursBornees", 1);
            if (boundErrors == 0) { Log.Error(what + " : " + e); return; }
            StepErr s;
            if (!stepErrs.TryGetValue(what, out s)) { s = new StepErr(); stepErrs[what] = s; }
            float now = Time.realtimeSinceStartup;
            string sig = e.GetType().Name + ": " + e.Message;
            if (s.Logged < 3) { s.Logged++; s.LastAt = now; s.Last = sig; Log.Error(what + " : " + e + (s.Logged == 3 ? " (suivantes : au plus une ligne / 10 s)" : "")); return; }
            if (now - s.LastAt < 10f) { s.Hidden++; return; }
            bool same = sig == s.Last;
            Log.Error(what + " : " + (same ? sig : e.ToString()) + " (" + s.Hidden + " autre(s) tue(s) en " + (now - s.LastAt).ToString("F0") + " s)");
            s.Logged++; s.Hidden = 0; s.LastAt = now; s.Last = sig;
        }

        // [Test] LeverModule=<nom du module> (« marqueurs »...) : ce module leve a chaque image de 40 a 70 s de jeu -- verifie que
        // le journal reste borne (StepError). Attendu : 3 lignes « ERREUR <module> : ...LeverModule... » avec la pile, puis une
        // ligne courte toutes les 10 s « (N autre(s) tue(s) en 10 s) », environ 6 lignes en tout au lieu de ~1800.
        static string throwModule;
        static void TestThrow()
        {
            if (!PlayerSync.InGame || Time.timeSinceLevelLoad < 40f || Time.timeSinceLevelLoad > 70f) return;
            throw new System.InvalidOperationException("essai [Test] LeverModule=" + throwModule);
        }
        public static string TestErreurs()
        {
            var sb = new System.Text.StringBuilder("erreurs des modules :");
            foreach (System.Collections.Generic.KeyValuePair<string, StepErr> kv in stepErrs)
                sb.Append(' ').Append(kv.Key).Append(" = ").Append(kv.Value.Logged).Append(" ecrite(s), ").Append(kv.Value.Hidden).Append(" tue(s) en attente ;");
            return sb.ToString();
        }

        void OnLevelWasLoaded(int level)
        {
            Game.LevelChanged();
            Log.Info("level loaded: " + level + " " + Game.LevelName);
            if (Game.Msc) { MscLevelLoaded(); return; }
            Replay.OnLevelLoaded();
            PlayerSync.OnLevelLoaded();
            World.OnLevelLoaded();
            Radio.OnLevelLoaded();
            Particles.OnLevelLoaded();
            Sauna.OnLevelLoaded();
            CopySounds.OnLevelLoaded();
            Interactions.OnLevelLoaded();
            VehicleSync.OnLevelLoaded();
            Parts.OnLevelLoaded();
            NanGuard.OnLevelLoaded();
            Props.OnLevelLoaded();
            Wallet.OnLevelLoaded();
            Sieges.OnLevelLoaded();
            Shop.OnLevelLoaded();
            Paint.OnLevelLoaded();
            Settings.OnLevelLoaded();
            Fluids.OnLevelLoaded();
            Consume.OnLevelLoaded();
            ItemFsms.OnLevelLoaded();
            Voices.OnLevelLoaded();
            CarDoors.OnLevelLoaded();
            CarVisuals.OnLevelLoaded();
            Seats.OnLevelLoaded();
            Voice.OnLevelLoaded();
            CustomFace.OnLevelLoaded();
            MapRender.OnLevelLoaded();
            ModSecondMachtwagen.OnLevelLoaded();
            ModMachtwagen300D.OnLevelLoaded();
            Respawn.OnLevelLoaded();
            Audit.OnLevelLoaded();
            NearDoors.OnLevelLoaded();
            Machines.OnLevelLoaded();
            Frost.OnLevelLoaded();
            Tow.OnLevelLoaded();
            Calls.OnLevelLoaded();
            Wear.OnLevelLoaded();
            Cooking.OnLevelLoaded();
            Fires.OnLevelLoaded();
            Garage.OnLevelLoaded();
            Home.OnLevelLoaded();
            Gestures.OnLevelLoaded();
            HandTools.OnLevelLoaded();
            LogPiles.OnLevelLoaded();
            SleepingBags.OnLevelLoaded();
            Sleepers.OnLevelLoaded();
            ParentsBed.OnLevelLoaded();
            Difficulty.OnLevelLoaded();
            Wardrobe.OnLevelLoaded();
            WorldFiles.OnLevelLoaded();
            Ajouts.OnLevelLoaded();
            Kauppa.OnLevelLoaded();
            ModCheatbox.OnLevelLoaded();
            ModJonne.OnLevelLoaded();
            ModTowCart.OnLevelLoaded();
            ModJackStands.OnLevelLoaded();
            CutterHitch.OnLevelLoaded();
            AssembleIcon.OnLevelLoaded();
            if (Kupla.On) Kupla.OnLevelLoaded();   // (27/10 : eteint = jamais appele)
            CarLeaks.OnLevelLoaded();
            GarageDoor.OnLevelLoaded();
            ThirdPerson.OnLevelLoaded();
            DroneCam.OnLevelLoaded();
            RayTracing.OnLevelLoaded();
            Drinks.OnLevelLoaded();
            Stock.OnLevelLoaded();
            Npcs.OnLevelLoaded();
            PcShare.OnLevelLoaded();
            Parked.OnLevelLoaded();
            WorldFsms.OnLevelLoaded();
            Traffic.OnLevelLoaded();
            Races.OnLevelLoaded();
            Vaz.OnLevelLoaded();
            PushDoors.OnLevelLoaded();
            Knobs.OnLevelLoaded();
            Events.OnLevelLoaded();
            Clearing.OnLevelLoaded();
            SaveHook.OnLevelLoaded();
            SaveStats.OnLevelLoaded();   // (partie.txt pour le lanceur)
            GuestSlot.OnLevelLoaded();
            LightsGuard.OnLevelLoaded();
            WiringGuard.OnLevelLoaded();
            PackHoods.OnLevelLoaded();
            MapPacks.OnLevelLoaded();
            TeimoSled.OnLevelLoaded();
            Gfx.OnLevelLoaded();
            Lights.OnLevelLoaded();
            Rally.OnLevelLoaded();
            CarColor.OnLevelLoaded();
            CustomPaint.OnLevelLoaded();
            FuelPrices.OnLevelLoaded();
            PhoneKeys.OnLevelLoaded();
            Plats.OnLevelLoaded();
            Vitrines.OnLevelLoaded();
            WoodCarriers.OnLevelLoaded();
            NewHud.OnLevelLoaded();
            CarHits.OnLevelLoaded();
            ModClosePit.OnLevelLoaded();
            WindowCranks.OnLevelLoaded();
            ModRam1500.OnLevelLoaded();
            Studio.OnLevelLoaded();
            Jobs.OnLevelLoaded();
            WaitScreen.OnLevelLoaded();
            if (dumpEnabled) dumpAt = Time.realtimeSinceStartup + (Game.LevelName == "GAME" ? Config.GetInt("Test", "VidageDelai", 25) : 5f);
        }

        // My Summer Car : les modules generiques seulement (inventaire du 19/10, docs\MSC-inventaire.md) ; les autres
        // attendent leur table de noms pour ce jeu. Chacun a part : une erreur n'empeche pas les suivants.
        void MscLevelLoaded()
        {
            System.Action[] all = { Replay.OnLevelLoaded, PlayerSync.OnLevelLoaded, World.OnLevelLoaded, VehicleSync.OnLevelLoaded, CarDoors.OnLevelLoaded, CarVisuals.OnLevelLoaded, Seats.OnLevelLoaded,
                                    Voice.OnLevelLoaded, CustomFace.OnLevelLoaded, WorldFiles.OnLevelLoaded,
                                    ThirdPerson.OnLevelLoaded, DroneCam.OnLevelLoaded, SaveStats.OnLevelLoaded, Studio.OnLevelLoaded, WaitScreen.OnLevelLoaded,
                                    NewHud.OnLevelLoaded, MapRender.OnLevelLoaded, Respawn.OnLevelLoaded,
                                    CarColor.OnLevelLoaded, CustomPaint.OnLevelLoaded, Ajouts.OnLevelLoaded, Gfx.OnLevelLoaded,
                                    // (19/10 : trafic et PNJ, boulots, argent et magasins)
                                    CopySounds.OnLevelLoaded, Wallet.OnLevelLoaded, Shop.OnLevelLoaded, Stock.OnLevelLoaded, Drinks.OnLevelLoaded,
                                    FuelPrices.OnLevelLoaded, Npcs.OnLevelLoaded, Suski.OnLevelLoaded, PcShare.OnLevelLoaded, Traffic.OnLevelLoaded, LogPiles.OnLevelLoaded, Jobs.OnLevelLoaded,
                                    // (19/10 : mecanique -- pieces et vis (PartsMsc.cs), objets, peinture, reglages, liquides, atelier, remorquage)
                                    Parts.OnLevelLoaded, Props.OnLevelLoaded, Paint.OnLevelLoaded, Settings.OnLevelLoaded, Fluids.OnLevelLoaded,
                                    Consume.OnLevelLoaded, ItemFsms.OnLevelLoaded, Tow.OnLevelLoaded, Garage.OnLevelLoaded,
                                    Interactions.OnLevelLoaded, PushDoors.OnLevelLoaded,   // (portes de la maison, interrupteurs ; portes du garage poussees)
                                    LightsGuard.OnLevelLoaded, PackHoods.OnLevelLoaded, MapPacks.OnLevelLoaded,   // (19/10 soir : phares et capots du pack rallye)
                                    Fires.OnLevelLoaded,   // (20/10 : cheminees, poeles, grill -- bois, allumage, braises)
                                    WiringMsc.OnLevelLoaded,   // (20/10 : fils de la SATSUMA)
                                    MecaMsc.OnLevelLoaded,   // (27/10 : casses et Damaged de la SATSUMA)
                                    WindowCranks.OnLevelLoaded,   // (27/10 : vitres de la SATSUMA)
                                    Difficulty.OnLevelLoaded, Sleepers.OnLevelLoaded, ParentsBed.OnLevelLoaded,
                                    Radio.OnLevelLoaded,   // (22/10 : radio et lecteur CD partages)
                                    Voices.OnLevelLoaded, Particles.OnLevelLoaded, Sauna.OnLevelLoaded, NearDoors.OnLevelLoaded, CarHits.OnLevelLoaded,
                                    CarLeaks.OnLevelLoaded, Knobs.OnLevelLoaded, AssembleIcon.OnLevelLoaded,   // (22/10 : modules generiques)
                                    Gestures.OnLevelLoaded, HandTools.OnLevelLoaded, Cooking.OnLevelLoaded, Home.OnLevelLoaded, Events.OnLevelLoaded,
                                    WorldFsms.OnLevelLoaded, GuestSlot.OnLevelLoaded, Races.OnLevelLoaded, RallyMsc.OnLevelLoaded, WiringGuard.OnLevelLoaded, WoodCarriers.OnLevelLoaded,   // (22/10 : difficulte de depart -- manquait ici, jamais appliquee sur MSC en 1.8.8 ; ronflements)
                                    // (24/10 : boutique s21, coin video, musee, sacs de couchage, casques achetes ; terrain defriche ; sauvegarde de leurs objets)
                                    Wear.OnLevelLoaded, SleepingBags.OnLevelLoaded, Kauppa.OnLevelLoaded, Clearing.OnLevelLoaded, SaveHook.OnLevelLoaded,
                                    Vaz.OnLevelLoaded, RallyMscVaz.OnLevelLoaded, DragMsc.OnLevelLoaded, Lights.OnLevelLoaded,   // (24/10 : voitures VAZ et addons sur la Ruscko)
                                    // (audit MSC 02/11 : ventti du chalet et nasse -- Machines, rien d'autre de ses machines sur MSC ;
                                    // vitrines du magasin et du pub -- Vitrines, generique)
                                    Machines.OnLevelLoaded, Vitrines.OnLevelLoaded };
            foreach (System.Action a in all)
            {
                try { a(); } catch (System.Exception e) { Log.Error("MSC, chargement de " + a.Method.DeclaringType.Name + " : " + e); }
            }
            if (Kupla.On) { try { Kupla.OnLevelLoaded(); } catch (System.Exception e) { Log.Error("MSC, chargement de Kupla : " + e); } }   // (27/10 : eteint = jamais appele)
            if (dumpEnabled) dumpAt = Time.realtimeSinceStartup + (Game.LevelName == "GAME" ? Config.GetInt("Test", "VidageDelai", 25) : 5f);
        }
        static readonly System.Collections.Generic.HashSet<string> MscModules = new System.Collections.Generic.HashSet<string>
        {
            "session", "api", "in-game save", "punches", "markers", "voice", "custom face", "menu", "mscloader", "launcher",
            "players", "save", "view (third person)", "drone camera", "exit", "outfits", "trace", "replay", "wait screen", "map export", "seat export", "maps",
            "cars", "doors", "dashboards", "passengers", "sleep", "parents bed", "difficulty",
            "shared computer",
            "suski",
            "radio",
            "voices", "particles", "sauna", "auto doors", "collisions", "leaks and steam", "knobs",
            "gestures", "tools in hand", "cooking", "home", "events", "world (automata)", "game at guest",
            "races",
            "rally (MSC)", "rally with own car (MSC)", "dragsters (MSC)",
            "kupla", "frame counter",
            "world",
            "hud",
            "map", "map panel",
            "cheats", "cheat panel",
            "addons (host)",
            "shop", "sleeping bags", "clothes", "clearing", "game save",
            "graphics",
            "color", "paint",
            "respawn",
            "music (menu)",
            "traffic", "NPCs", "copy sounds", "quests", "trailer wood piles",
            "wallet", "money", "shop", "shelves", "drinks", "fuel",
            "parts", "objects", "objects (state)", "settings", "fluids", "consumables", "towing", "workshop",
            "interactions", "pushed doors",
            "wires",
            "mechanics (MSC)",
            "windows",
            "fires",
            "lights", "rally caps", "wiring", "log holders",
            "vaz-2108", "vaz panel",
            "machines", "display cases",
            "autotest",
        };
        static Mod[] active;
        static Mod[] Active
        {
            get
            {
                if (active == null)
                {
                    var l = new System.Collections.Generic.List<Mod>();
                    foreach (Mod m in mods) if ((!Game.Msc || MscModules.Contains(m.Name)) && (m.Name != "kupla" || Kupla.On) && (m.Name != "compteur d'images" || Kupla.Counter)) l.Add(m);
                    active = l.ToArray();
                }
                return active;
            }
        }

        void OnGUI()
        {
            Perf.Begin();
            try
            {
                if (DroneCam.Active) DroneCam.Draw();   // (drone : viseur seul, rien d'autre du mod sur la photo)
                else if (Kauppa.Viewfinder) Kauppa.DrawViewfinder();   // (camescope : son viseur seul)
                else { NewHud.Draw(); Hud.Draw(); Kauppa.DrawKameraHint(); if (Kupla.Counter) Kupla.DrawCounter(); }
                WaitScreen.Draw(); Menu.Draw(); WalletPanel.Draw(); CheatPanel.Draw(); RacePanel.Draw(); MapPanel.Draw(); Respawn.Draw(); Kauppa.DrawMontage(); Kauppa.DrawVuokra(); Kauppa.DrawKinoJako();
                if (Menu.CursorWanted) Style.DrawCursor(Menu.CursorPos());
            }
            catch (System.Exception e) { Style.Alpha = 1f; Log.Error("hud : " + e); }
            Perf.End("(interface)");
        }

        void OnApplicationQuit()
        {
            Wallet.Store();   // (porte-monnaie de l'invite ecrit avant de partir : Update ne tourne plus ensuite -- relecture du 15/10)
            Session.Stop();
            // Le lanceur cherche cette ligne : absente a la fin du journal, le jeu s'est arrete brutalement (crash,
            // processus tue) et l'icone des journaux porte un "!" rouge.
            if (!closed) { closed = true; Log.Info("jeu ferme normalement"); }
            ExitGuard.Arm();   // (fin forcee si le processus ne se termine pas : Matilda, 18/10)
        }

        // (aussi a la destruction de ce module, qui ne survient qu'a la fermeture du jeu : au cas ou Unity sauterait
        // OnApplicationQuit selon la facon de quitter -- pas de fausse alerte d'arret brutal dans le lanceur)
        static bool closed;
        void OnDestroy()
        {
            if (!closed) { closed = true; Log.Info("game closed normally"); }
            ExitGuard.Arm();
        }
    }
}
