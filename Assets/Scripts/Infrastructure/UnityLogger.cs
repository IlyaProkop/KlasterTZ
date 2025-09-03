using System;
using Domain.Infrastructure;
using UnityEngine;
using ILogger = Domain.Infrastructure.ILogger;

namespace Infrastructure.Logging
{
    public class UnityLogger : ILogger
    {
        private readonly string _prefix;
        public static bool Enabled = true;
        public static bool InfoEnabled = true;
        public static bool WarningEnabled = true;
        public static bool ErrorEnabled = true;
        public static bool DebugEnabled = true;
        
        public UnityLogger(string prefix = null)
        {
            _prefix = string.IsNullOrEmpty(prefix) ? string.Empty : $"[{prefix}] ";
        }
        
        public void Info(string message)
        {
            if (!Enabled || !InfoEnabled) return;
            UnityEngine.Debug.Log($"{_prefix}{message}");
        }

        public void Warning(string message)
        {
            if (!Enabled || !WarningEnabled) return;
            UnityEngine.Debug.LogWarning($"{_prefix}{message}");
        }

        public void Error(string message)
        {
            if (!Enabled || !ErrorEnabled) return;
            UnityEngine.Debug.LogError($"{_prefix}{message}");
        }
        
        public void Error(string message, Exception exception)
        {
            if (!Enabled || !ErrorEnabled) return;
            UnityEngine.Debug.LogError($"{_prefix}{message}\nException: {exception}");
        }
        
        public void Debug(string message)
        {
            #if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (!Enabled || !DebugEnabled) return;
            UnityEngine.Debug.Log($"{_prefix}[DEBUG] {message}");
            #endif
        }
    }
}


