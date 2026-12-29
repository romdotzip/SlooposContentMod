using System.Reflection;

namespace DuckGame.SlooposContentMod
{
    public class Manager
    {
        public static string _basePath;
        protected static string _typeName;
        
        protected Manager(string basePath)
        {
            _basePath = basePath;
            _typeName = GetType().Name;
            Logger.Log("Initialized with base path: " + _basePath, Logger.CallerInfo(_typeName, MethodBase.GetCurrentMethod().Name));
        }
    }
}