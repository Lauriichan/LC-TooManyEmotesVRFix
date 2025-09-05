using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using TooManyEmotesVRFix.Patches;

namespace TooManyEmotesVRFix.Core
{
    public static class TooManyEmotesVRFixInfo
    {
        public const string GUID = "lauriichan.tmevrfix";
        public const string PrintName = "TooManyEmotesVRFix";
        public const string Version = "1.0.0";
    }

    [BepInPlugin(TooManyEmotesVRFixInfo.GUID, TooManyEmotesVRFixInfo.PrintName, TooManyEmotesVRFixInfo.Version)]
    [BepInDependency("io.daxcess.lcvr")]
    [BepInDependency("FlipMods.TooManyEmotes")]
    internal class TooManyEmotesVRFixPlugin : BaseUnityPlugin
    {
        public static ManualLogSource Log
        {
            get;
            private set;
        }
        private Harmony harmony;

        /*
         Startup
        */

        public void Awake()
        {
            Log = Logger;
            SetupPatches();
        }

        private void SetupPatches()
        {
            if (harmony != null)
            {
                return;
            }
            harmony = new Harmony(TooManyEmotesVRFixInfo.GUID);
            LVCR_Compat_Patches.Apply(harmony);
        }

        /*
         Shutdown
        */

        public void OnDestroy()
        {
            if (harmony != null)
            {
                harmony.UnpatchSelf();
                harmony = null;
            }
        }

    }
}
