namespace DuckGame.SlooposContentMod
{
    public class ATAcidGat : AmmoType
    {
        public ATAcidGat(string basePath)
        {
            this.accuracy = 0.85f;
            this.range = 2000f;
            this.penetration = 0f;
            this.combustable = true;
            this.bulletThickness = 1f;
            this.barrelAngleDegrees = 0f;
            
            this.bulletType = typeof (AcidGatBullet);
            
            this.sprite = new SpriteMap(basePath + "acidgat-bullet.png",
                32, 
                32
            );
            this.sprite.center = new Vec2(16, 16);

        }
    }
}