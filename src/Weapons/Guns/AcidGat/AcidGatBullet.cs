
namespace DuckGame.SlooposContentMod
{
    public class AcidGatBullet : Bullet
    {
      private readonly float _explosionSize = 10f;

      private int _drawCount = 0;
      private Vec2 _initialDrawStart;

      public AcidGatBullet(
        float xval,
        float yval,
        AmmoType type,
        float ang = -1f,
        Thing owner = null,
        bool rbound = false,
        float distance = -1f,
        bool tracer = false,
        bool network = false)
        : base(xval, yval, type, ang, owner, rbound, distance, tracer, network)
      {
        this.gravityAffected = false;
        this.alpha = 1f;
        this._angle = -1f;
        this._bulletSpeed = 40f;
      }
      
      protected override void OnHit(bool destroyed)
      {
        if (!destroyed)
          return;
        AcidGatExplosionPart acidGatExplosionPart = new AcidGatExplosionPart(this.x, this.y);
        Level.Add(acidGatExplosionPart);
        //SFX.Play(GetPath("guns/raygun/raygun-hit.mp3"), 1f, Rando.Float(-0.5f, -0.3f));
        if (!this.isLocal)
          return;
        Thing owner = this.owner;
        foreach (MaterialThing t in Level.CheckCircleAll<MaterialThing>(this.position, _explosionSize))
        {
          Thing.SuperFondle((Thing) t, DuckNetwork.localConnection);
          t.Destroy((DestroyType) new DTShot((Bullet) this));
        }
      }
    }
}