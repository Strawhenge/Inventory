using Strawhenge.Common.Logging;
using System;
using System.Collections.Generic;
using UnityEngine;
using ILogger = Strawhenge.Common.Logging.ILogger;

namespace Strawhenge.Inventory.Unity.Tests
{
    /// <summary>
    /// Records what is logged, without writing to the Unity console.
    /// </summary>
    class FakeLogger : ILogger
    {
        readonly List<(LogType type, string message)> _logs = new();

        public IReadOnlyList<(LogType type, string message)> Logs => _logs;

        public bool IsEnabled(LogLevel level) => true;

        public void LogInformation(string message) => _logs.Add((LogType.Log, message));

        public void LogWarning(string message) => _logs.Add((LogType.Warning, message));

        public void LogError(string message) => _logs.Add((LogType.Error, message));

        public void LogException(Exception exception) => _logs.Add((LogType.Exception, exception.ToString()));
    }
}