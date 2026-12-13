namespace DuckGame.SlooposContentMod {
    // Allow item to appear in the level editor.
    [EditorGroup("ExampleMod|guns")]
    public class RocketPistol : Pistol {
        // xval and yval are passed to the base class.
        public RocketPistol(float xval, float yval) : base(xval, yval) {
            _editorName = "Rocket Pistol";
            // We only need to change the ammo type, everything else is inherited from the base constructor.
            _ammoType = (AmmoType) new ATMissile();
        }
    }
}