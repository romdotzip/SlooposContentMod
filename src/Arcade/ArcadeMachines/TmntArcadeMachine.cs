using System.Runtime.Versioning;

namespace DuckGame.SlooposContentMod
{
    [EditorGroup("Details|Arcade|TMNT")]
    public class TmntArcadeMachine : ArcadeMachine
    {
        public TmntArcadeMachine(float xpos, float ypos, ChallengeGroup c, int index)
        : base(xpos, ypos, c, index)
        {
            this._sprite = new SpriteMap(GetPath("arcade/arcade-tmnt"), 29, 36);
            this._graphic =  this._sprite;
            this.respect._tooltip = "How much Chancy needs to like you before this machine unlocks.";
            this.requirement._tooltip = "How many challenges must be completed before this machine unlocks.";
            this.name._tooltip = "What's this collection of challenges called?";
        }
    }
}