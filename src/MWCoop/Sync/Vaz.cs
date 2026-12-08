using System.Collections.Generic;
using MWCoop.Net;
using UnityEngine;

namespace MWCoop
{
    // Vaz system completely disabled (addon cars removed)
    public static class Vaz
    {
        public const string Prefix = "MWCoop-VAZ-";
        public const int Count = 16;
        public const int V_ASK = 30, V_SET = 31, V_DENY = 32, V_CALL = 33, V_ROOF = 34, V_LIV = 35, V_STD = 36, V_QUETE = 37;

        public static string ColorName(int n) { return "?"; }
        public static Color ColorOf(int n) { return Color.white; }
        public static Color PaintFor(int n, int model) { return ColorOf(n); }

        public static int NumberOf(int playerId) { return 0; }
        public static int Mine { get { return 0; } }
        public static bool IsFree(int n) { return false; }
        public static int OwnerOf(int n) { return -1; }
        public static Transform CarOf(int playerId) { return null; }
        public static bool IsVaz(Transform carRoot) { return false; }
        public static string SeatKey(string carName) { return null; }
        public static int ModelOf(int playerId) { return 0; }
        public static string ModelName(int playerId) { return ""; }
        public static bool EvoAvailable { get { return false; } }
        public static int MineModel { get { return 0; } }
        public static string MineModelName { get { return ""; } }
        public static string LiveryOf(int playerId) { return ""; }
        public static bool Enabled { get { return false; } }
        public static int MeId { get { return 0; } }
        public static bool NearMine { get { return false; } }

        public static void OnLevelLoaded() { }
        public static void OnMessage(int kind, Peer from, NetReader r) { }
        public static void OnGameSave() { }
        public static void PlaceWorldCar(int owner, int number, int model, Vector3 pos, float yaw) { }
        public static bool HasWorldCar(int owner) { return false; }
        public static bool Request(int n, int place) { return false; }
        public static bool RequestAt(int carId, Vector3 position, float yaw) { return false; }
        public static bool RequestAt(int carId, Vector3 position, float yaw, int color) { return false; }
        public static void Release() { }
        public static void Call() { }
        public static void RoofToggle(int n, bool open) { }
        public static List<int> RentIds() { return new List<int>(); }
        public static void LateUpdate() { }
        public static void Test(string mode, float t) { }
        public static bool Upright() { return false; }
        public static int TestFlipOthers() { return 0; }
        public static int TestOtherUp() { return 0; }
    }
}