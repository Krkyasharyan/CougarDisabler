using Il2CppTLD.AI;

namespace CougarDisabler.Patches
{
    internal class CougarPatches
    {
        /// <summary>
        /// Prevents CougarManager from starting/enabling
        /// </summary>
        [HarmonyPatch(typeof(CougarManager), "Start")]
        public class DisableCougarManagerStart
        {
            public static bool Prefix(CougarManager __instance)
            {
                // Disable the cougar manager completely
                __instance.IsEnabled = false;
                CougarManager.s_EnableInNewGame = false;
                Melon<Main>.Logger.Msg("Cougar system disabled via Start() patch");
                return false; // Skip original method
            }
        }

        /// <summary>
        /// Prevents threat level from increasing (which triggers cougar spawns)
        /// This is the main method that vanilla uses to manage cougar spawning
        /// </summary>
        [HarmonyPatch(typeof(CougarManager), "MaybeIncreaseThreatLevel")]
        public class DisableThreatLevelIncrease
        {
            public static bool Prefix()
            {
                return false; // Skip - never increase threat
            }
        }
    }
}
