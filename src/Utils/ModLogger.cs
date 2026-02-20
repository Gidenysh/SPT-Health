using BepInEx.Logging;

namespace HealthEnhancer.Utils
{
    public static class ModLogger
    {
        public static ManualLogSource Log { get; set; }

        public static void Info(string msg) => Log?.LogInfo(msg);
        public static void Warning(string msg) => Log?.LogWarning(msg);
        public static void Error(string msg, System.Exception ex = null) 
        {
            if (ex != null) Log?.LogError($"{msg}\n{ex}");
            else Log?.LogError(msg);
        }
        public static void Debug(string msg) => Log?.LogDebug(msg);
    }
}