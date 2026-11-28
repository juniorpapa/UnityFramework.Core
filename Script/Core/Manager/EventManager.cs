using System;
using System.Collections.Generic;
using UnityFramework_Core.Script;

namespace UnityFramework_Core
{
    public interface IEventManager
    {
        public bool CreateEvent(string _name, out EventManager.Event _event);
        public bool GetEvent(string _name, out EventManager.Event _event);
        public bool RemoveEvent(string _name);
        public bool InvokeEvent(string _name, object _object = null);
        public bool AddMonitor(string _eventName, Action<object> _action);
        public bool RemoveMonitor(string _eventName, Action<object> _action);
    }
    public class EventManager : IEventManager, IGameScript
    {
        public class Event
        {
            public Action<object> action;
            public bool whenRemoveCall { get; private set; }
            public Int64 createTick { get; private set; }
            public object createObject { get; private set; }
            public Event(Action<object> _action, bool _whenRemoveCall, Int64 _createTick, object _createObject)
            {
                action = _action;
                whenRemoveCall = _whenRemoveCall;
                createTick = _createTick;
                createObject = _createObject;
            }
        }
        public string scriptName { get; set; } = "EventManager";
        public bool isMonoBehaviour { get; set; } = false;

        public readonly object r_eventLock = new object();
        private Dictionary<string, Event> _events_ = new Dictionary<string, Event>();

        public Dictionary<string, Event> GetAllEvent()
        {
            lock (r_eventLock)
            {
                return new Dictionary<string, Event>(_events_);
            }
        }
        public bool RemoveAllEvent()
        {
            Event[] _snapshot;
            lock (r_eventLock)
            {
                _snapshot = new Event[_events_.Count];
                _events_.Values.CopyTo(_snapshot, 0);
                _events_.Clear();
            }

            try
            {
                for (int _index = 0; _index < _snapshot.Length; _index++)
                {
                    if (_snapshot[_index].whenRemoveCall) _snapshot[_index].action?.Invoke(null);
                }
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool CreateEvent(string _name, out Event _event)
        {
            lock (r_eventLock)
            {
                if (_events_.ContainsKey(_name))
                {
                    _event = null;
                    return false;
                }
                _event = new Event(null, false, 0, this);
                _events_.Add(_name, _event);
                return true;
            }
        }
        public bool GetEvent(string _name, out Event _event)
        {
            lock (r_eventLock)
            {
                if (_events_.TryGetValue(_name, out var _e))
                {
                    _event = _e;
                    return true;
                }
                _event = null;
                return false;
            }
        }
        public bool RemoveEvent(string _name)
        {
            Action<object> _toCall = null;
            lock (r_eventLock)
            {
                if (!_events_.TryGetValue(_name, out var _e))
                {
                    return false;
                }
                _events_.Remove(_name);
                if (_e != null && _e.whenRemoveCall) _toCall = _e.action;
            }
            _toCall?.Invoke(null);
            return true;
        }
        public bool InvokeEvent(string _name, object _object = null)
        {
            Action<object> _snapshot;
            lock (r_eventLock)
            {
                if (!_events_.TryGetValue(_name, out var _e))
                {
                    return false;
                }
                _snapshot = _e.action;
            }
            _snapshot?.Invoke(_object);
            return true;
        }

        public bool AddMonitor(string _eventName, Action<object> _action)
        {
            lock (r_eventLock)
            {
                if (!_events_.TryGetValue(_eventName, out var _e))
                {
                    return false;
                }
                _e.action += _action;
                return true;
            }
        }
        public bool RemoveMonitor(string _eventName, Action<object> _action)
        {
            lock (r_eventLock)
            {
                if (!_events_.TryGetValue(_eventName, out var _e))
                {
                    return false;
                }
                _e.action -= _action;
                return true;
            }
        }
    }
}