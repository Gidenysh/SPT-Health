using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using HealthEnhancer.Utils;
using System.Reflection;
using UnityEngine;

namespace HealthEnhancer
{
    [BepInPlugin("com.yourname.healthenhancer", "Health Enhancer", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static ConfigEntry<bool> ModEnabled { get; private set; }
        public static ConfigEntry<bool> EnableRegen { get; private set; }
        public static ConfigEntry<float> RegenTargetPercent { get; private set; }
        public static ConfigEntry<float> RegenAmountPerTick { get; private set; }
        public static ConfigEntry<float> RegenTickInterval { get; private set; }
        public static ConfigEntry<bool> AutoFixFractures { get; private set; }
        public static ConfigEntry<bool> AutoRestoreLimbs { get; private set; }
        public static ConfigEntry<bool> ProtectHeadAndChest { get; private set; }
        public static ConfigEntry<KeyboardShortcut> ToggleModKey { get; private set; }

        private void Awake()
        {
            ModLogger.Log = Logger;

            ModEnabled = Config.Bind("General", "Enable Mod", true, "Master switch");
            EnableRegen = Config.Bind("Regeneration", "Enable Health Regen", false, "Gradually restore health");
            RegenTargetPercent = Config.Bind("Regeneration", "Target Health %", 100f, new ConfigDescription("0-100", new AcceptableValueRange<float>(0f, 100f)));
            RegenAmountPerTick = Config.Bind("Regeneration", "Heal Amount Per Tick", 2f, new ConfigDescription("HP per tick", new AcceptableValueRange<float>(0.1f, 50f)));
            RegenTickInterval = Config.Bind("Regeneration", "Tick Interval (seconds)", 2f, new ConfigDescription("Seconds", new AcceptableValueRange<float>(0.5f, 30f)));
            AutoFixFractures = Config.Bind("Fractures", "Auto-Fix Fractures", false, "Remove fracture effects instantly");
            AutoRestoreLimbs = Config.Bind("Fractures", "Restore Blacked Limbs", false, "Restore destroyed body parts");
            ProtectHeadAndChest = Config.Bind("Fractures", "Protect Head/Chest", true, "Skip critical parts");
            ToggleModKey = Config.Bind("Controls", "Toggle Mod Key", new KeyboardShortcut(KeyCode.F10, KeyCode.LeftControl), "Toggle in raid");

            var harmony = new Harmony("com.yourname.healthenhancer");
            harmony.PatchAll(Assembly.GetExecutingAssembly());

            // Создаём менеджер для регенерации
            GameObject go = new GameObject("HealthEnhancerManager");
            DontDestroyOnLoad(go);
            go.AddComponent<HealthEnhancerManager>();

            ModLogger.Info($"[HealthEnhancer] Loaded! Press {ToggleModKey.Value} to toggle.");
        }
    }
}