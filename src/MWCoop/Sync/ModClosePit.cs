using System;
using System.Reflection;
using MWCoop.Net;
using UnityEngine;

namespace MWCoop
{
    // Compatibilite du mod « ClosePit » (R4mm3n) : ajoute un trou de visite avec plaque et bouton dans le garage.
    // En coop : l'etat (ouvert/ferme) et le bouton sont synchronises ; l'hote fait foi.
    // Le mod doit etre installe separement (MSCLoader).
    public static class ModClosePit
    {
        static Assembly modAsm;
        static Type closePitType;
        static object closePitInstance;
        static FieldInfo floorField, stateField, buttonAnimActiveField, buttField, motorSourceField, sfxSourceField;
        static PropertyInfo clipMotorOpenProp, clipMotorCloseProp, clipClonkProp;
        static MethodInfo startMotorMethod, stopMotorMethod, startButtonAnimMethod;
        static float nextLook, nextSync;
        static int lastState = -1;
        static Vector3 lastFloorPos;
        static bool known, announced;
        static readonly Vector3 floorOpenPos = new Vector3(-16.53f, -0.59f, 3.06f);
        static readonly Vector3 floorClosePos = new Vector3(-16.53f, -0.59f, -1.95f);

        static Assembly ModAssembly()
        {
            if (modAsm == null)
            {
                if (Time.realtimeSinceStartup < nextLook) return null;
                nextLook = Time.realtimeSinceStartup + 30f;
                foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
                {
                    Type t = null;
                    try { t = a.GetType("ClosePit.ClosePit", false); } catch { }
                    if (t != null) { modAsm = a; closePitType = t; break; }
                }
            }
            return modAsm;
        }

        static object GetInstance()
        {
            if (closePitInstance != null) return closePitInstance;
            if (closePitType == null) return null;
            // L'instance est un singleton statique dans le mod (ClosePit.Instance ou similaire)
            try
            {
                FieldInfo instanceField = closePitType.GetField("Instance", BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic);
                if (instanceField != null)
                {
                    closePitInstance = instanceField.GetValue(null);
                    return closePitInstance;
                }
            }
            catch { }
            // Fallback : chercher dans les objets de la scene
            try
            {
                foreach (UnityEngine.Object o in Resources.FindObjectsOfTypeAll(closePitType))
                {
                    var m = o as MonoBehaviour;
                    if (m != null && m.hideFlags == HideFlags.None) { closePitInstance = m; break; }
                }
            }
            catch { }
            return closePitInstance;
        }

        static void CacheFields()
        {
            if (closePitType == null) return;
            if (floorField == null) floorField = closePitType.GetField("floor", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (stateField == null) stateField = closePitType.GetField("state", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (buttonAnimActiveField == null) buttonAnimActiveField = closePitType.GetField("buttonAnimActive", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (buttField == null) buttField = closePitType.GetField("butt", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (motorSourceField == null) motorSourceField = closePitType.GetField("motorSource", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (sfxSourceField == null) sfxSourceField = closePitType.GetField("sfxSource", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (startMotorMethod == null) startMotorMethod = closePitType.GetMethod("StartMotor", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (stopMotorMethod == null) stopMotorMethod = closePitType.GetMethod("StopMotor", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (startButtonAnimMethod == null) startButtonAnimMethod = closePitType.GetMethod("StartButtonAnim", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        }

        static T GetField<T>(object obj, FieldInfo f) { return f != null ? (T)f.GetValue(obj) : default; }
        static void SetField(object obj, FieldInfo f, object v) { if (f != null) f.SetValue(obj, v); }

        public static bool Enabled { get { return ModAssembly() != null && GetInstance() != null; } }

        public static void OnLevelLoaded()
        {
            nextLook = 0f; lastState = -1; lastFloorPos = Vector3.zero; known = false; announced = false;
        }

        public static void Update()
        {
            if (ModAssembly() == null) return;
            if (Time.realtimeSinceStartup < nextLook) return;
            object inst = GetInstance();
            if (inst == null) return;

            CacheFields();
            if (floorField == null || stateField == null) return;

            GameObject floor = GetField<GameObject>(inst, floorField);
            int state = GetField<int>(inst, stateField);
            if (floor == null) return;

            // Detect local state change (guest clicked button)
            if (!known)
            {
                known = true;
                lastState = state;
                lastFloorPos = floor.transform.position;
                if (Session.IsHost) AnnounceState(state, floor.transform.position);
            }
            else if (state != lastState || Vector3.Distance(floor.transform.position, lastFloorPos) > 0.01f)
            {
                lastState = state;
                lastFloorPos = floor.transform.position;
                if (Session.IsHost)
                {
                    AnnounceState(state, floor.transform.position);
                }
                else if (Session.Active && state != 0)
                {
                    // Guest clicked button: send click to host
                    SendClickToHost();
                }
            }

            if (Session.IsHost && Time.realtimeSinceStartup >= nextSync)
            {
                nextSync = Time.realtimeSinceStartup + 10f;
                AnnounceState(state, floor.transform.position);
            }
        }

        static void SendClickToHost()
        {
            if (!Session.Active || Session.IsHost) return;
            Session.SendToHost(new NetWriter(Msg.Job).U8(Session.LocalId).Str("@cpit_click"), true);
        }

        static void AnnounceState(int state, Vector3 pos)
        {
            if (!Session.Active || Session.RemoteCount == 0) return;
            Session.SendAll(new NetWriter(Msg.Job).U8(Session.LocalId).Str("@cpit").U8((byte)state).Vec(pos), true);
        }

        // Host receives guest click, determines new state, applies and broadcasts
        public static void OnClickFromGuest(int who)
        {
            if (!Session.IsHost) return;
            object inst = GetInstance();
            if (inst == null) return;
            CacheFields();
            GameObject floor = GetField<GameObject>(inst, floorField);
            if (floor == null) return;

            int currentState = GetField<int>(inst, stateField);
            if (currentState != 0) return; // Already moving

            // Determine new state based on floor position
            float distToOpen = Vector3.Distance(floor.transform.position, floorOpenPos);
            float distToClose = Vector3.Distance(floor.transform.position, floorClosePos);
            int newState = distToOpen < distToClose ? 1 : 2; // 1=close, 2=open

            // Apply locally on host
            SetField(inst, stateField, newState);
            lastState = newState;
            lastFloorPos = newState == 1 ? floorClosePos : floorOpenPos;

            // Trigger motor and button animation
            if (startMotorMethod != null && startButtonAnimMethod != null)
            {
                bool opening = newState == 2;
                try { startMotorMethod.Invoke(inst, new object[] { opening }); } catch { }
                try { startButtonAnimMethod.Invoke(inst, null); } catch { }
            }

            // Broadcast to all
            AnnounceState(newState, lastFloorPos);
        }

        // Guest receives host broadcast
        public static void OnRemote(int who, int state, Vector3 pos)
        {
            if (Session.IsHost) return;
            object inst = GetInstance();
            if (inst == null) return;
            CacheFields();
            GameObject floor = GetField<GameObject>(inst, floorField);
            if (floor == null) return;

            SetField(inst, stateField, state);
            floor.transform.position = pos;
            lastState = state;
            lastFloorPos = pos;

            // Declencher l'animation du bouton et le moteur comme le ferait le clic local
            if (startMotorMethod != null && startButtonAnimMethod != null)
            {
                bool opening = state == 2; // state 2 = opening
                try { startMotorMethod.Invoke(inst, new object[] { opening }); } catch { }
                try { startButtonAnimMethod.Invoke(inst, null); } catch { }
            }
        }

        public static void OnRemote(int who, byte[] data)
        {
            // Pour compatibilite future
        }
    }
}