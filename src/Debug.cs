namespace DuckGame.SlooposContentMod
{
    public class Debug : Thing
    {
        private readonly InputProfile _inputProfile = InputProfile.Get("SinglePlayer");
        
        public override void Update()
        {
            if (_inputProfile != null)
            {
                if (_inputProfile.Pressed("K"))
                {
                    DuckGame.Debug.DrawLine(new Vec2(0,0), new Vec2(1000, 1000), new Color(255, 255, 255), 10);
                }
            }
        }
    }
}