using HarmonyLib;
using EFT;
using HealthEnhancer.Utils;
using UnityEngine;

namespace HealthEnhancer.Patches
{
    [HarmonyPatch]
    public static class HealthPatches
    {
        // ✅ Патчим FixedUpdate вместо Update (вызывается каждый кадр физики)
        [HarmonyPatch(typeof(Player), nameof(Player.FixedUpdate))]
        [HarmonyPostfix]
        private static void OnPlayerFixedUpdate(Player __instance)
        {
            if (!__instance.IsYourPlayer) return;

            if (Plugin.ToggleModKey.Value.IsDown())
            {
                Plugin.ModEnabled.Value = !Plugin.ModEnabled.Value;
                ModLogger.Info($"[Toggle] Mod is now {(Plugin.ModEnabled.Value ? "ENABLED" : "DISABLED")}");
            }
        }

        // ✅ Альтернатива: патчим LateUpdate (вызывается после Update)
        // [HarmonyPatch(typeof(Player), nameof(Player.LateUpdate))]
        // [HarmonyPostfix]
        // private static void OnPlayerLateUpdate(Player __instance)
        // {
        //     if (!__instance.IsYourPlayer) return;
        //     if (Plugin.ToggleModKey.Value.IsDown())
        //     {
        //         Plugin.ModEnabled.Value = !Plugin.ModEnabled.Value;
        //         ModLogger.Info($"[Toggle] Mod is now {(Plugin.ModEnabled.Value ? "ENABLED" : "DISABLED")}");
        //     }
        // }
    }
}