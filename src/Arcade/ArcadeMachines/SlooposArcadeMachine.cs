using System;
using System.IO;
using System.Reflection;

namespace DuckGame.SlooposContentMod
{
    [EditorGroup("Special|Arcade", EditorItemType.Arcade)]
    public class SlooposArcadeMachine : ArcadeMachine
    {
        public EditorProperty<bool> Underlay_Style;
        public EditorProperty<string> SpriteName;
        
        public override void EditorPropertyChanged(object property)
        {
            string spritePath = Path.Combine(ArcadeManager._basePath, this.SpriteName);
            this._sprite = new SpriteMap(spritePath, 48, 48);
            this._graphic = _sprite;
            this.center = new Vec2((float) this._sprite.width / 2 - 1, (float) this._sprite.h / 2 + 6);
            this._underlayStyle = this.Underlay_Style.value;
            base.EditorPropertyChanged(property);
        }
        
        public SlooposArcadeMachine(float xpos, float ypos, ChallengeGroup c, int index)
        : base(xpos, ypos, c, index)
        {
            this.Underlay_Style = new EditorProperty<bool>(true, this);
            this.SpriteName = new EditorProperty<string>("", this);
            this.Underlay_Style._tooltip = "If disabled, the Arcade Machine art will be completely replaced by your custom style.";
            this.SpriteName._tooltip =
                "The sprite to display on this arcade machine, should be the name of the sprite in the content folder";
            
            this.respect._tooltip = "How much Chancy needs to like you before this machine unlocks.";
            this.requirement._tooltip = "How many challenges must be completed before this machine unlocks.";
            this.name._tooltip = "What's this collection of challenges called?";
        }
    }
}