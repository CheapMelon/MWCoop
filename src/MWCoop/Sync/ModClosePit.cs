using System;
using System.Reflection;
using UnityEngine;

namespace MWCoop
{
    // Compatibilite du mod « ClosePit » (R4mm3n) : ajoute un trou de visite avec plaque et bouton dans le garage.
    // En coop : non synchronise (chacun gere son trou localement).
    // Le mod doit etre installe separement (MSCLoader).
    public static class ModClosePit
    {
        static Assembly modAsm;
        static Type closePitType;
        static object closePitInstance;
        static FieldInfo instanceField;
        static float nextLook;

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
            try
            {
                if (instanceField == null)
                    instanceField = closePitType.GetField("Instance", BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic);
                if (instanceField != null)
                {
                    closePitInstance = instanceField.GetValue(null);
                    return closePitInstance;
                }
            }
            catch { }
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

        public static bool Enabled { get { return ModAssembly() != null && GetInstance() != null; } }

        public static void OnLevelLoaded()
        {
            nextLook = 0f;
        }
    }
}