using HarmonyLib;

namespace DuckGame.SlooposContentMod
{
    public class MusicManager
    {
        private string _basePath;
        private static bool _musicIsEnabled;
        private static string[] _songsList;

        public MusicManager(string path)
        {
            _basePath = path;
            _musicIsEnabled = true;
            
            LoadMusic();
        }

        private void LoadMusic()
        {
            _songsList.AddToArray(_basePath + "/test.ogg");
        }

        public void SetMusicEnabled(bool enabled)
        {
            _musicIsEnabled = enabled;
        }

        [HarmonyPatch(typeof(Music), "Initialize")]
        public static class InitializeMusicClassPatch
        {
            private static void Postfix(ref string[] ____songList)
            {
                foreach (string s in _songsList)
                {
                    ____songList.AddToArray(s);
                }
            }
        }
        
        [HarmonyPatch(typeof(TeamSelect2), "Initialize")]
        public static class InitializeTeamSelectPatch
        {
            private static void Postfix()
            {
                Music.Play("C:\\Users\\Matthew\\Documents\\MODS\\SlooposContentMod\\content\\Music\\test.ogg");
                if (_musicIsEnabled)
                {
                    if (Rando.Int(0, 100) < 100)
                        // Character select
                        //Music.Play(_songsList[0]);
                        return;
                }
            }
        }
    }
}