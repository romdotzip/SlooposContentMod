using System.Collections.Generic;
using System.IO;
using System.Reflection;
using HarmonyLib;

namespace DuckGame.SlooposContentMod
{
    public class ArcadeManager : Manager
    {
        public ArcadeManager(string basePath) : base(basePath) {}
        
#if DEBUG
        [HarmonyPatch(typeof(ArcadeLevel), "Initialize")]
        public static class InitializeArcadeLevelPatch
        {
            private static void Postfix(ArcadeLevel __instance)
            {
                foreach (ArcadeMachine m in __instance._challenges)
                {
                    Logger.Log("Arcade machine: " + m.name,
                        Logger.CallerInfo(_typeName, MethodBase.GetCurrentMethod().Name));
                }
            }
        }
#endif

        [HarmonyPatch(typeof(TitleScreen), "Update")]
        public static class UpdateTitleScreenPatch
        {
            private static void Postfix(TitleScreen __instance, ref bool ____enterArcade)
            {
                if ((double)Graphics.fade < 0.009999999776482582)
                {
                    Logger.Log("Changing level to custom arcade", Logger.CallerInfo(_typeName, MethodBase.GetCurrentMethod().Name));
                    Level.current.Clear();
                    Level.current = new ArcadeLevel(Path.Combine(_basePath, "..", "levels", "Sloopos Arcade.lev"));
                }
            }
        }
    }
}