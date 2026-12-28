using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;

namespace DuckGame.SlooposContentMod
{
    public static class Logger
    {
        private static string _rootDir;
        private static string _log = "SlooposContentMod.log";
        private static readonly string _logMessage = "{0} {1} {2}: {3}\n";

        static Logger()
        {
            _rootDir = SlooposContentMod._rootDir;
            _log = Path.Combine(_rootDir, _log);
        }

        public static void Log(string message, string callerName = null, LogType logType = LogType.INFO)
        {
            File.AppendAllText(_log, Format(_logMessage, DateTime.Now.ToString(), logType.ToString(), callerName, message));
        }

        private static string Format(string message, params string[] args)
        {
            return String.Format(message, args);
        }

        public static string CallerInfo(string callerName, string methodName)
        {
            return callerName + "." + methodName + "()";
        }
        
        public enum LogType
        {
            INFO,
            WARNING,
            ERROR
        }
    }
}