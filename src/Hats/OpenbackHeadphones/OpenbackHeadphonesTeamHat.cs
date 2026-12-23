using System;
using HarmonyLib;

namespace DuckGame.SlooposContentMod
{
    public class OpenbackHeadphonesTeamHat : TeamHat
    {
        private Sprite _unequippedSprite; 
        
        public OpenbackHeadphonesTeamHat(float xpos, float ypos, Team team, Profile profile)
            : base(xpos, ypos, team, profile)
        {
            _editorName = "Open-back Headphones";
            editorTooltip = "There might be some sound leakage.";
            
            center = new Vec2(16f, 20f);
            collisionOffset = new Vec2(-7f, -6f);
            collisionSize = new Vec2(14f, 12f);
            
            string hatPath = GetPath("hats/openbackheadphones/Open-back Headphones");
            string pickupHatPath = GetPath("hats/openbackheadphones/Open-back Headphones-pickup");
            _sprite = new SpriteMap(hatPath, 32, 32);
            _pickupSprite = new SpriteMap(pickupHatPath, 32, 32);
            _unequippedSprite = _pickupSprite;
        }

        public override void Update()
        {
            base.Update();
            pickupSprite = _unequippedSprite;
        }
        
        [HarmonyPatch(typeof(HatSelector), "ConfirmTeamSelection")]
        public static class ConfirmTeamSelectionPatch
        {
            private static void Postfix(HatSelector __instance)
            {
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