using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace DuckGame.SlooposContentMod
{
    public class MusicManager
    {
        private readonly string _basePath;
        private static string _typeName;
        private static bool _musicIsEnabled;
        private static Dictionary<string, string> _songList;
        private static int _chanceOfMusicPlaying = 100;

        public MusicManager(string path)
        {
            _basePath = path;
            _typeName = GetType().Name;
            _musicIsEnabled = true;
            _songList = new Dictionary<string, string>();
            
            LoadMusic();
        }

        private void LoadMusic()
        {
            _songList.Add("character_select", _basePath + "character_select_v1.ogg");
            foreach (string s in _songList.Keys)
            {
                Logger.Log("Added " + s + " to song list", GetType().Name + "." + MethodBase.GetCurrentMethod().Name);
            }
        }

        public void SetMusicEnabled(bool enabled)
        {
            _musicIsEnabled = enabled;
        }

        // Add all mod songs to the list of total songs
        //      so that they can be selected in the random track function
        [HarmonyPatch(typeof(Music), "Initialize")]
        public static class InitializeMusicClassPatch
        {
            private static void Postfix(ref string[] ____songList)
            {
                /*List<string> _tempSongList = new List<string>();
                _tempSongList = Content.GetFiles("Content/Music/InGame").ToList();
                foreach (string s in _songList.Values)
                {
                    _tempSongList.Add(s);
                }
                ____songList = _tempSongList.ToArray();*/
                foreach (string s in _songList.Values)
                {
                    ____songList.AddItem(s);
                }
            }
        }
        
        [HarmonyPatch(typeof(TeamSelect2), "Initialize")]
        public static class InitializeTeamSelectPatch
        {
            private static void Postfix()
            {
                Logger.Log("Successfully patched", Logger.CallerInfo(_typeName, MethodBase.GetCurrentMethod().Name));
                if (_musicIsEnabled)
                {
                    if (Rando.Int(0, 100) < _chanceOfMusicPlaying)
                        Music.Play(_songList["character_select"]);
                }
            }
        }
        
        
    }
}