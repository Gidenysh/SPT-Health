using EFT.HealthSystem;
using HealthEnhancer.Utils;
using HarmonyLib;
using System;
using System.Linq;

namespace HealthEnhancer.Patches
{
    [HarmonyPatch]
    public static class ActiveHealthControllerPatches
    {
        // Патчим ManualUpdate, так как Update нет в ActiveHealthController
        [HarmonyPatch(typeof(ActiveHealthController), nameof(ActiveHealthController.ManualUpdate))]
        [HarmonyPostfix]
        private static void OnManualUpdate(ActiveHealthController __instance, float deltaTime)
        {
            if (!Plugin.ModEnabled.Value) return;

            // Проверка на локального игрока через поле Player в ActiveHealthController
            if (__instance.Player == null || !__instance.Player.IsYourPlayer) return;
            if (!__instance.IsAlive) return;

            // 1. Лечение переломов
            if (Plugin.AutoFixFractures.Value)
            {
                RemoveFractures(__instance);
            }

            // 2. Восстановление уничтоженных конечностей
            if (Plugin.AutoRestoreLimbs.Value)
            {
                RestoreLimbs(__instance);
            }
        }

        private static void RemoveFractures(ActiveHealthController ahc)
        {
            var protectCritical = Plugin.ProtectHeadAndChest.Value;

            // Получаем список всех эффектов (IReadOnlyList_0 из базового класса GClass3009)
            // Так как Fracture - protected класс, мы ищем по имени типа
            var effects = ahc.IReadOnlyList_0;
            for (int i = effects.Count - 1; i >= 0; i--)
            {
                var effect = effects[i];
                if (effect == null || !effect.Existing) continue;

                if (protectCritical && (effect.BodyPart == EBodyPart.Head || effect.BodyPart == EBodyPart.Chest)) continue;

                // Проверяем имя типа эффекта
                if (effect.Type.Name == "Fracture")
                {
                    effect.ForceRemove();
                    ModLogger.Debug($"[Fracture] Removed fracture from {effect.BodyPart}");
                }
            }
        }

        private static void RestoreLimbs(ActiveHealthController ahc)
        {
            var protectCritical = Plugin.ProtectHeadAndChest.Value;

            foreach (EBodyPart part in Enum.GetValues(typeof(EBodyPart)))
            {
                if (protectCritical && (part == EBodyPart.Head || part == EBodyPart.Chest)) continue;
                if (part == EBodyPart.Common) continue;

                // Пытаемся восстановить часть тела. 
                // FullRestoreBodyPart возвращает true, если часть была уничтожена и восстановлена.
                // Мы вызываем её постоянно для эффекта "бессмертия конечностей".
                ahc.FullRestoreBodyPart(part);
            }
        }
    }
}