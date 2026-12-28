
namespace DuckGame.SlooposContentMod {
    [EditorGroup("Guns|Sloopo's Content Mod")]
    public class AcidGat : Gun
    {
        private SpriteMap _sprite;
        private string _basePath = "guns/acidgat/";
        private string _fireSoundPath;
        
        private float _waitTimeBetweenShots = 1f;
        private float _shotsFired = 0;

        public AcidGat(float xval, float yval) : base(xval, yval)
        {
            this._editorName = "Acid Gat";
            this._bio = "I like what I see... keep it up, box.";
            this.editorTooltip = "High round efficiency, acid, and monkeys all in one--the greatest BlunderWeapon(TM) there is.";
            
            this._sprite = new SpriteMap(GetPath(_basePath + "acidgat"), 32, 32);
            if (Rando.Int(0, 100) < 50)
                this._sprite.AddAnimation("idle", .09f, true, 8, 9, 10, 11, 12, 13, 14, 15, 16);
            else
                this._sprite.AddAnimation("idle", .09f, true, 
                    18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35);
            
            this._sprite.AddAnimation("fire", .25f, false, 0, 1, 2, 3, 4, 5, 6, 7);
            this._sprite.AddAnimation("empty", .09f, true, 36, 36);
            this._sprite.SetAnimation("idle");
            this.graphic = _sprite;
            this.center = new Vec2(14f, 19f);
            this.collisionOffset = new Vec2(-11f, -4f);
            this.collisionSize = new Vec2(27f, 7f);
            
            this._fireSoundPath = GetPath(_basePath + "acidgat-shoot.mp3");
            this._fireSound = _fireSoundPath;
            //this._clickSound = GetPath(basePath + "raygun-reload.mp3");
            
            this.ammo = 12;
            this._ammoType = new ATAcidGat(GetPath(_basePath));
            this._barrelOffsetTL = new Vec2(30f, 17f);
           
            this.physicsMaterial = PhysicsMaterial.Metal;
            this._fireRumble = RumbleIntensity.Heavy;
            this._kickForce = 3.6f;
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
            FireMultiple();
        }

        private void FireMultiple()
        {
            if (_shotsFired < 3)
                _waitTimeBetweenShots -= .2f;
            this.Fire();
        }
    }
}