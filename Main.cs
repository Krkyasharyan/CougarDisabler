using Il2CppTLD.AI;

[assembly: MelonInfo(typeof(CougarDisabler.Main), "CougarDisabler", "1.0.0", "Canary")]
[assembly: MelonGame("Hinterland", "TheLongDark")]

namespace CougarDisabler
{
    public class Main : MelonMod
    {
        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("Cougar Disabler is active - cougars will be removed and disabled");
        }

        public override void OnSceneWasInitialized(int buildIndex, string sceneName)
        {
            // Skip menu scenes
            if (sceneName.ToLowerInvariant().Contains("menu") ||
                sceneName.Contains("_SANDBOX") ||
                sceneName.Contains("_DLC") ||
                sceneName.Contains("Boot"))
            {
                return;
            }

            // Destroy all existing cougars in the scene
            DestroyCougars();
        }

        private void DestroyCougars()
        {
            // Safety check: don't destroy during struggles or when game is suspended
            if (GameManager.m_IsPaused || GameManager.s_IsGameplaySuspended)
            {
                return;
            }

            PlayerStruggle struggle = GameManager.m_PlayerStruggle;
            if (struggle != null && struggle.InStruggle())
            {
                // Don't destroy cougar during active struggle - will crash/break game
                LoggerInstance.Warning("Cougar struggle in progress, skipping destruction for now");
                return;
            }

            int destroyed = 0;

            // Find all BaseAi components and destroy cougars
            var allAi = GameObject.FindObjectsOfType<BaseAi>();
            foreach (var ai in allAi)
            {
                if (ai != null && ai.m_AiSubType == AiSubType.Cougar)
                {
                    LoggerInstance.Msg($"Destroying cougar at {ai.transform.position}");
                    GameObject.Destroy(ai.gameObject);
                    destroyed++;
                }
            }

            if (destroyed > 0)
            {
                LoggerInstance.Msg($"Destroyed {destroyed} cougar(s) in scene");
            }
        }
    }
}
