using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityFramework.Core.Script
{
    public interface IGameLog : IGameScript
    {
        public void AddLogs(string _text);
        public List<string> GetLogs();
        public void Initialize();

        public Func<object> getTick { get; set; }
        public Func<object> getTime { get; set; }
        public List<string> logs { get; set; }
    }
    public class GameLog : IGameLog
    {
        public string scriptName { get; set; } = "GameLog";
        public bool isMonoBehaviour { get; set; } = false;

        public Func<object> getTick { get; set; }
        public Func<object> getTime { get; set; }
        public List<string> logs { get; set; }

        public void AddLogs(string _text)
        {
            logs.Add(getTick?.Invoke().ToString() + "-" + getTime?.Invoke().ToString() + "" + _text);
        }
        public List<string> GetLogs()
        {
            return new List<string>(logs);
        }
        public void Initialize()
        {
            logs = new List<string>();
        }
    }
}
