namespace DuckGame.SlooposContentMod
{
    public class ATRayGun : AmmoType
    {
        public ATRayGun()
        {
            this.accuracy = 1f;
            this.range = 250f;
            this.penetration = 0f;
            this.combustable = true;
            this.bulletThickness = 1f;
            this.barrelAngleDegrees = 0f;
            
            this.bulletType = typeof (RayGunBullet);
        }
    }
}