using EFT;
using EFT.HealthSystem;
using HealthEnhancer.Utils;
using Comfort.Common;
using System;
using UnityEngine;

namespace HealthEnhancer
{
    public class HealthEnhancerManager : MonoBehaviour
    {
        private float _regenTimer = 0f;

        private void Update()
        {
            if (!Plugin.ModEnabled.Value) return;

            // Проверка клавиши включения/выключения
            if (Plugin.ToggleModKey.Value.IsDown())
            {
                Plugin.ModEnabled.Value = !Plugin.ModEnabled.Value;
                ModLogger.Info($"[Toggle] Mod is now {(Plugin.ModEnabled.Value ? "ENABLED" : "DISABLED")}");
            }

            // Логика регенерации (таймер)
            if (Plugin.EnableRegen.Value)
            {
                _regenTimer += Time.deltaTime;
                if (_regenTimer >= Plugin.RegenTickInterval.Value)
                {
                    _regenTimer = 0f;
                    ProcessRegeneration();
                }
            }
        }

        private void ProcessRegeneration()
        {
            // Находим локального игрока через GameWorld или Singleton, 
            // но проще найти через SceneManager или просто перебрать всех Player в сцене.
            // В SPT обычно есть Singleton<GameWorld>.Instance.LocalPlayer
            var player = Singleton<GameWorld>.Instance?.MainPlayer;

            if (player == null || !player.ActiveHealthController.IsAlive) return;

            var ahc = player.ActiveHealthController;
            var targetRatio = Plugin.RegenTargetPercent.Value / 100f;
            var healAmount = Plugin.RegenAmountPerTick.Value;
            var protectCritical = Plugin.ProtectHeadAndChest.Value;

            foreach (EBodyPart part in Enum.GetValues(typeof(EBodyPart)))
            {
                if (protectCritical && (part == EBodyPart.Head || part == EBodyPart.Chest)) continue;

                var partHealth = ahc.GetBodyPartHealth(part, false);
                if (partHealth.Current < partHealth.Maximum * targetRatio && partHealth.Current > 0)
                {
                    var actualHeal = Math.Min(healAmount, (partHealth.Maximum * targetRatio) - partHealth.Current);
                    // Используем DamageInfoStruct для лечения (положительное значение)
                    var damageInfo = new DamageInfoStruct { DamageType = EDamageType.Undefined };
                    // В ActiveHealthController.ChangeHealth знак минус означает урон, плюс - лечение
                    ahc.ChangeHealth(part, actualHeal, damageInfo);
                }
            }
        }
    }
}