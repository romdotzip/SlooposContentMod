using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace DuckGame.SlooposContentMod
{
    public class ArcadeManager
    {
        private string _basePath;
        private static string _typeName;
        
        public ArcadeManager(string basePath)
        {
            _typeName = GetType().Name;
            Logger.Log("Initialized", Logger.CallerInfo(_typeName, MethodBase.GetCurrentMethod().Name));
            _basePath = basePath;
        }

        [HarmonyPatch(typeof(ArcadeLevel), "Initialize")]
        public static class InitializeArcadePatch
        {
            private static void Postfix(Arcade __instance, ref List<ArcadeMachine> ____challenges)
            {
                Logger.Log("Successfully patched ArcadeLevel initialization", Logger.CallerInfo(_typeName, MethodBase.GetCurrentMethod().Name));
                /*
                Vec2 vec2_6 = new Vec2(565f, 85f);
                ArcadeMachine arcadeMachine6 = new TmntArcadeMachine(vec2_6.x, vec2_6.y, new ChallengeGroup()
                {
                    name = "TMNT",
                    challenges = {
                        "challenge/ball01",
                        "challenge/glass01ouya",
                        "challenge/grapple04"
                    },
                    trophiesRequired = 9
                }, 8);
                arcadeMachine6.lightColor = 1;
                Level.Add(arcadeMachine6);
                ____challenges.Add(arcadeMachine6);*/
            }
        }

        [HarmonyPatch(typeof(Arcade), "Update")]
        public static class UpdateArcadePatch
        {
            private static void Postfix(Arcade __instance, ref List<ArcadeMachine> ____challenges)
            {
                Logger.Log("Testing arcade patching", Logger.CallerInfo(_typeName, MethodBase.GetCurrentMethod().Name));
            }
        }
    }
}