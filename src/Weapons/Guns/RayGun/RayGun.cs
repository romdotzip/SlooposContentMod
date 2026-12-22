namespace DuckGame.SlooposContentMod {
    using System;
    
    [EditorGroup("Guns|Sloopo's Content Mod")]
    public class RayGun : Gun
    {
        private SpriteMap _sprite;
        private string _basePath = "guns/raygun/";
        private string _fireSoundPath;

        public RayGun(float xval, float yval) : base(xval, yval)
        {
            this._editorName = "Ray Gun";
            this._bio = "Where's this thing keep 160 rounds?";
            this.editorTooltip = "An icon. Can't get much better than aimin' straight down and shootin'.";
            
            this._sprite = new SpriteMap(GetPath("guns/raygun/raygun"), 32, 32);
            this._sprite.AddAnimation("idle", .03f, true, 0, 1, 3, 4, 5, 6);
            this._sprite.AddAnimation("fire", .25f, false, 7, 8, 9, 10);
            this._sprite.AddAnimation("empty", .09f, true, 0, 1, 2);
            this._sprite.SetAnimation("idle");
            this.graphic = _sprite;
            this.center = new Vec2(18f, 16f);
            this.collisionOffset = new Vec2(-8f, -5f);
            this.collisionSize = new Vec2(17f, 7f);
            
            this._fireSoundPath = GetPath(_basePath + "raygun-shoot-short-quieter.mp3");
            this._fireSound = _fireSoundPath;
            //this._clickSound = GetPath(basePath + "raygun-reload.mp3");
            
            this.ammo = 20;
            this._ammoType = new ATRayGun();
            this._barrelOffsetTL = new Vec2(27f, 13f);
           
            this.physicsMaterial = PhysicsMaterial.Metal;
            this._fireRumble = RumbleIntensity.Heavy;
            this._kickForce = 4.5f;
        }
        
        public override void Update()
        {
            if (this._sprite.currentAnimation == "fire" && this._sprite.finished)
                this._sprite.SetAnimation("idle");
            base.Update();
        }

        public override void OnPressAction()
        {
            if (this.ammo > 0)
            {
                this._sprite.SetAnimation("fire");
            }
            else
                this._sprite.SetAnimation("empty");
            this.Fire();
        }
        
    }
}