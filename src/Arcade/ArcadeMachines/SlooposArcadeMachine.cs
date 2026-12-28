using System;
using System.Reflection;
using System.Runtime.Versioning;

namespace DuckGame.SlooposContentMod
{
    [EditorGroup("Special|Arcade", EditorItemType.Arcade)]
    public class SlooposArcadeMachine : ImportMachine
    {
        private ChallengeGroup _data;
        
        public SlooposArcadeMachine(float xpos, float ypos, ChallengeGroup c, int index)
        : base(xpos, ypos)
        {
            this._contextMenuFilter.Remove("lit");
            
            this.respect._tooltip = "How much Chancy needs to like you before this machine unlocks.";
            this.requirement._tooltip = "How many challenges must be completed before this machine unlocks.";
            this.name._tooltip = "What's this collection of challenges called?";

            this.challenge01 = GetPath("levels/challenges/test challenge.lev");
            this.challenge02 = GetPath("levels/challenges/test challenge.lev");
            this.challenge03 = GetPath("levels/challenges/test challenge.lev");
            
            this._data = new ChallengeGroup();
            this._data.name = "TMNT";
            this._data.trophiesRequired = 0;
            this._data.challenges.Add(this.challenge01.value);
            this._data.challenges.Add(this.challenge02.value);
            this._data.challenges.Add(this.challenge03.value);
        }
    }
}