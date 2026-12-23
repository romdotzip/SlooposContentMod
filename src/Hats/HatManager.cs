using System.Reflection;
using HarmonyLib;

namespace DuckGame.SlooposContentMod
{
    public class HatManager
    {
        [HarmonyPatch(typeof(Duck), "InitProfile")]
        public static class Duck_InitProfile_Patch
        {
            private static void Postfix(Duck __instance)
            {
                Logger.Log("Replaced TeamHat with OpenbackHeadphonesTeamHat",
                    "HatManager.Duck_InitProfile()");
                
                if (__instance.profile.team == Teams.GetTeam("Open-backs"))
                {
                    Hat e = new OpenbackHeadphonesTeamHat(0.0f, 0.0f, __instance.team, __instance.profile);
                    if (RockScoreboard.initializingDucks)
                        e.IgnoreNetworkSync();
                    Level.Add(e);
                    __instance.Equip(e, false, true);
                }
            }
        }
        
        [HarmonyPatch(typeof(Duck), "ConvertDuck")]
        public static class Duck_ConvertDuck_Patch
        {
            private static void Postfix(Duck __instance, Duck to)
            {
                Logger.Log("Replaced TeamHat with OpenbackHeadphonesTeamHat",
                    "HatManager.Duck_ConvertDuck()");
                
                if (to.profile.team == Teams.GetTeam("Open-backs"))
                {
                    Equipment equipment = __instance.GetEquipment(typeof (TeamHat));
                    if (equipment != null)
                        __instance.Unequip(equipment);
                    if (to.profile.team.hasHat)
                    {
                        Hat e = new OpenbackHeadphonesTeamHat(0.0f, 0.0f, to.profile.team, to.profile);
                        Level.Add(e);
                        __instance.Equip(e, false);
                    }
                }
            }
        }
        
        [HarmonyPatch(typeof(HatSelector), "ConfirmTeamSelection")]
        public static class HatSelector_ConfirmTeamSelection_Patch
        {
            private static void Postfix(HatSelector __instance)
            {
                Logger.Log("Replaced TeamHat with OpenbackHeadphonesTeamHat",
                    "HatManager.Duck_ConfirmTeamSelection()");
                
                Team team = __instance.profile.team;
                ProfileBox2 box = __instance.box;
                if (team == Teams.GetTeam("Open-backs"))
                {
                    Hat equipment = box.duck.GetEquipment(typeof (Hat)) as Hat;
                    Hat hat = new OpenbackHeadphonesTeamHat(0.0f, 0.0f, team, box.duck.profile);
                    Level.Add(hat);
                    box.duck.Equip(hat, false);
                    box.duck.Fondle(hat);
                    if (__instance.hat != null)
                        Level.Remove(__instance.hat);
                    __instance.hat = hat;
                    if (equipment != null)
                    {
                        Level.Remove(equipment);
                        if (Network.isActive)
                            Send.Message(new NMUnequip(box.duck, equipment), NetMessagePriority.ReliableOrdered);
                    }
                    if (Network.isActive)
                        Send.Message(new NMEquip(box.duck, __instance.hat), NetMessagePriority.ReliableOrdered);
                }
            }
        }
    }
}