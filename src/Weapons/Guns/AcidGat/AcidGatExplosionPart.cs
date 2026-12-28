namespace DuckGame.SlooposContentMod
{
    public class AcidGatExplosionPart : ExplosionPart
    {
        private bool _created;
        private readonly SpriteMap _sprite;
        private float _wait;
        
        public AcidGatExplosionPart(float xpos, float ypos, bool doWait = true)
            : base(xpos, ypos)
        {
            this._sprite = new SpriteMap(GetPath("guns/acidgat/acidgat-bullet"), 32, 32);
            this._sprite.AddAnimation("explode", 0.03f, false, 0, 0);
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
            RayGunExplosionPart rayGunExplosionPart = new RayGunExplosionPart(x, y);
            Level.Add(rayGunExplosionPart);
            Level.Remove((Thing) this);
        }
    }
}