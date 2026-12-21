using System;

namespace DuckGame.SlooposContentMod
{
    [Obsolete("Class is obsolete as its not currently in use. May be used in the future.")]
    public class RayGunBeam : Thing
    {
        
        private readonly Tex2D _beamTexture;
        private float _alpha = 2f;
        private readonly float _thickness = 1f;

        private readonly Vec2 _target;
        
        public RayGunBeam(Vec2 pos, Vec2 target)
            : base(pos.x, pos.y)
        {
            _beamTexture = Content.Load<Tex2D>(GetPath("raygunbeam-small"));
            _target = target;
        }

        public override void Update()
        {
            _alpha = Maths.CountDown(_alpha, 0.1f);
            if (_alpha >= 0.0)
                return;
            Level.Remove(this);
        }
        
        public override void Draw()
        {
            DuckGame.Graphics.DrawTexturedLine(
                this._beamTexture, 
                this.position, 
                this._target, 
                Color.White * _alpha, 
                this._thickness, 
                0.6f
            );
        }
    }
}