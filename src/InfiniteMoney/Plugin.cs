using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace InfiniteMoney
{
    [BepInAutoPlugin]
    public partial class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log { get; private set; } = null!;
        public Harmony harmony = null!;

        private void Awake()
        {
            Log = Logger;
            Log.LogInfo($"Plugin {Name} is loaded!");

            harmony = new Harmony(Id);
            harmony.PatchAll();
        }
    }

    [HarmonyPatch]
    public static class InfiniteMoneyPatches
    {
        [HarmonyPostfix]
        [HarmonyPatch(typeof(ShiftManager), nameof(ShiftManager.OnUpdateSimulation))]
        public static void giveMoney(ShiftManager __instance)
        {
            if (__instance.authority)
            {
                var money = __instance.Network_syncMoney;
                var amount = 999999999 - money;
                if (amount > 0)
                {
                    __instance.ServerAddMoney(amount);
                }
            }
        }
    }
}
