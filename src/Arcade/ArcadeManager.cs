using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace DuckGame.SlooposContentMod
{
    public class ArcadeManager
    {
        private static string _basePath;
        private static string _typeName;
        
        public ArcadeManager(string basePath)
        {
            _basePath = basePath;
            _typeName = GetType().Name;
            Logger.Log("Initialized", Logger.CallerInfo(_typeName, MethodBase.GetCurrentMethod().Name));
        }

        [HarmonyPatch(typeof(TitleScreen), "Update")]
        public static class UpdateTitleScreenPatch
        {
            private static void Postfix(TitleScreen __instance, ref bool ____enterArcade)
            {
                if (____enterArcade)
                {
                    Logger.Log("Changing level to custom arcade", Logger.CallerInfo(_typeName, MethodBase.GetCurrentMethod().Name));
                    if ((double)Graphics.fade < 0.009999999776482582)
                    {
                        Level.current.Clear();
                        Level.current = new ArcadeLevel(_basePath + "../levels/Sloopos Arcade.lev");
                    }
                }
            }
        }
    }
}