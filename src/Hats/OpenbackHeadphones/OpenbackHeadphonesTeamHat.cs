using System;

namespace DuckGame.SlooposContentMod
{
    [Obsolete("Class is obsolete as its not currently in use. May be used in the future, but I honestly doubt it.")]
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
            _pickupSprite = _unequippedSprite;
        }
        
    }
}