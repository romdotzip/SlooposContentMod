using System.Collections.Generic;

namespace DuckGame.SlooposContentMod
{
    using System;
    public class RayGunBullet : Bullet
    {
      private readonly Tex2D _beem;
      private readonly float _thickness;
      private readonly float _explosionSize = 10f;
      private float _travelTime;
      private bool _gravityAffected;
      private int _totalSteps;

      private int _drawCount = 0;
      private Vec2 _initialDrawStart;

      public RayGunBullet(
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
        this._thickness = type.bulletThickness;
        this._beem = Content.Load<Tex2D>(GetPath("guns/raygun/raygunbeam"));
        this.gravityAffected = false;
        this.alpha = 1f;
        this._angle = -1f;
        this._bulletSpeed = 40f;
      }
      
      protected override void OnHit(bool destroyed)
      {
        if (!destroyed)
          return;
        RayGunExplosionPart rayGunExplosionPart = new RayGunExplosionPart(this.x, this.y);
        Level.Add(rayGunExplosionPart);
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
      
      public override void Draw()
      {
        if (this._tracer || (double) this._bulletDistance <= 0.10000000149011612)
          return;
        if (_drawCount == 0)
          _initialDrawStart = drawStart;
        _drawCount++;
        float length = (this.drawStart - this.drawEnd).length;
        float val = 0.0f;
        float num1 = 10f;
        float num3 = 8f;
        while (true)
        {
          bool flag = false;
          if (val + num3 > length)
          {
            num3 = length - Maths.Clamp(val, 0.0f, 99f);
            flag = true;
          }
          
          DuckGame.Graphics.DrawTexturedLine(
            this._beem,
            this._initialDrawStart,
            this.drawEnd,
            Color.White * this.alpha,
            this._thickness,
            0.6f
          );
          
          if (!flag)
            val += 2f;
          else 
            break;
        }
      }
  }
}