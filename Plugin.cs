using BepInEx.Configuration;
using System.IO;

namespace AutoCorpsePieces
{
    [BepInPlugin(PluginGuid, PluginName, PluginVer)]
    [HarmonyPatch]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "mrcoolguy.cloverpit.AutoCorpseDrawers";
        public const string PluginName = "Auto Corpse Drawers";
        public const string PluginVer = "1.0.0";

        internal static ManualLogSource Log;
        internal readonly static Harmony Harmony = new(PluginGuid);

        private void Awake()
        {
            Log = Logger;
        }


        private void OnEnable()
        {
            Harmony.PatchAll();
            LogInfo($"Loaded {PluginName}!");
        }

        private void OnDisable()
        {
            Harmony.UnpatchSelf();
            LogInfo($"Unloaded {PluginName}!");
        }

        private void Update()
        {
            // Runs every frame
        }


        [HarmonyPatch(typeof(PowerupScript), "InitializeAll")]
        public class InitializeAllPatch
        {
            [HarmonyPostfix]
            static void Postfix(bool placePowerups, bool isNewGame)
            {
                // only run this for new games, not when continuing runs
                if (!isNewGame) return;

                EnsureSkeletonPiecesInDrawers();
            }

            private static void EnsureSkeletonPiecesInDrawers()
            {
                PowerupScript.Identifier[] skeletonPieces = new PowerupScript.Identifier[]
                {
                PowerupScript.Identifier.Skeleton_Arm1,
                PowerupScript.Identifier.Skeleton_Leg1,
                PowerupScript.Identifier.Skeleton_Arm2,
                PowerupScript.Identifier.Skeleton_Leg2
                };

                for (int i = 0; i < 4 && i < skeletonPieces.Length; i++)
                {
                    if (PowerupScript.array_InDrawer[i] != null)
                    {
                        PowerupScript.ThrowAway(PowerupScript.array_InDrawer[i].identifier, true);
                    }
                }

                for (int i = 0; i < 4 && i < skeletonPieces.Length; i++)
                {
                    PowerupScript.PutInDrawer(skeletonPieces[i], true, i);
                }
            }
        }
    }
}