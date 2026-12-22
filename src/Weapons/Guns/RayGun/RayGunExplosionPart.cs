namespace DuckGame.SlooposContentMod
{
    public class RayGunExplosionPart : ExplosionPart
    {
        private bool _created;
        private readonly SpriteMap _sprite;
        private float _wait;
        
        public RayGunExplosionPart(float xpos, float ypos, bool doWait = true)
            : base(xpos, ypos)
        {
            this._sprite = new SpriteMap(GetPath("guns/raygun/raygun-explosion"), 32, 32);
            switch (Rando.ChooseInt(0, 1, 2))
            {
                case 0:
                    this._sprite.AddAnimation("explode", 1f, false, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13);
                    break;
                case 1:
                    this._sprite.AddAnimation("explode", 1.2f, false, 0, 1, 2, 3, 4, 5, 5, 6, 7, 8, 9, 10, 11, 12, 13);
                    break;
                case 2:
                    this._sprite.AddAnimation("explode", 0.9f, false, 1, 2, 3, 4, 5, 7, 6, 8, 9, 10, 11, 12, 13);
                    break;
            }
            this._sprite.SetAnimation("explode");
            this.graphic = (Sprite) this._sprite;
            this._sprite.speed = 0.4f + Rando.Float(0.2f);
            this.xscale = 0.5f + Rando.Float(0.5f);
            this.yscale = this.xscale;
            this.center = new Vec2(16f, 16f);
            this._wait = Rando.Float(1f);
            this.depth = (Depth) 1f;
            this.vSpeed = Rando.Float(-0.2f, -0.4f);
            if (doWait)
                return;
            this._wait = 0.0f;
        }
        
        public override void Update()
        {
            if (!this._created)
                this._created = true;
            if ((double) this._wait <= 0.0)
                this.y += this.vSpeed;
            if (!this._sprite.finished)
                return;
            Level.Remove((Thing) this);
        }
    }
}