using System;
using System.Reflection;
using System.Runtime.InteropServices;
using HarmonyLib;

namespace DuckGame.SlooposContentMod
{
    public class HatManager
    {
        private string _basePath;
        private static string _typeName;
        private static SpriteMap _openbackHeadphonesSprite;

        public HatManager(string basePath)
        {
            _basePath = basePath;
            _typeName = GetType().Name;
            _openbackHeadphonesSprite = new SpriteMap(_basePath + "openbackheadphones/Open-back Headphones-pickup", 32, 32);
            Logger.Log("Initialized", Logger.CallerInfo(_typeName, MethodBase.GetCurrentMethod().Name));
        }

        [HarmonyPatch(typeof(TeamHat), "Update")]
        public static class TeamHat_Update_Patch
        {
            private static void Postfix(TeamHat __instance)
            {
                if (__instance.team == Teams.GetTeam("Open-backs"))
                {
                    try
                    {
                        __instance.pickupSprite = _openbackHeadphonesSprite;
                    }
                    catch (Exception e)
                    {
                        Logger.Log("Failed to patch method: " + e.Message, Logger.CallerInfo(_typeName, MethodBase.GetCurrentMethod().Name));
                    }
                }
                
            }
        }
    }
}