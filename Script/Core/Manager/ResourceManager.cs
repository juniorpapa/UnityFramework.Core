using System;
using System.Collections.Concurrent;
using UnityEngine;

namespace UnityFramework.Core
{
    public interface IResourceManager
    {
        public int replace { get; set; }
        public ConcurrentDictionary<string, GameResource> GetAllResouce();
        public bool DeleteAllResouce();
        public short GetResource(string _name, Action<object> _callback, out object _obj);
        public short GetResource(string _name, Action<object> _callback, bool _replace, out object _obj);
        public bool SaveResource(string _name, GameResource _r);
        public bool SetResource(string _name, GameResource _r);
        public bool DeleteResource(string _name);
    }
    public class ResourceManager : IResourceManager
    {
        private ConcurrentDictionary<string, GameResource> _gameResource_ = new ConcurrentDictionary<string, GameResource>();
        public readonly object r_resourceLock = new object();
        public int replace { get; set; } = 16;

        public ConcurrentDictionary<string, GameResource> GetAllResouce()
        {
            return new ConcurrentDictionary<string, GameResource>(_gameResource_);
        }
        public bool DeleteAllResouce()
        {
            lock (r_resourceLock)
            {
                try
                {
                    foreach (var _kvp in _gameResource_)
                    {
                        _kvp.Value.Delete();
                    }
                    _gameResource_.Clear();
                }
                catch
                {
                    return false;
                }
            }
            return true;
        }

        public short GetResource(string _name, Action<object> _callback, out object _obj)
        {
            _obj = null;
            if (!_gameResource_.TryGetValue(_name, out var _v))
            {
                return -1;
            }
            lock (_v.r_lock)
            {
                switch (_v.state)
                {
                    case 0:
                        if (_callback != null) _v.waitLoaded += _callback;
                        return _v.state;
                    case 1:
                        if (_callback != null) _v.waitLoaded += _callback;
                        return _v.state;
                    case 2:
                        _obj = _v.obj;
                        _v.holder++;
                        return _v.state;
                    case 3:
                        return _v.state;
                    default:
                        return _v.state;
                }
            }
        }
        public short GetResource(string _name, Action<object> _callback, bool _replace, out object _obj)
        {
            GameResource _v = null;
            _obj = null;
            for (int i = replace; i > 0; i--)
            {
                if (!_gameResource_.TryGetValue(_name, out _v))
                {
                    return -1;
                }
                if (_v.replace == "") break;
                _name = _v.replace;
            }
            if (_v == null) return -2;
            lock (_v.r_lock)
            {
                switch (_v.state)
                {
                    case 0:
                        if (_callback != null) _v.waitLoaded += _callback;
                        return _v.state;
                    case 1:
                        if (_callback != null) _v.waitLoaded += _callback;
                        return _v.state;
                    case 2:
                        _obj = _v.obj;
                        _v.holder++;
                        return _v.state;
                    case 3:
                        return _v.state;
                    default:
                        return _v.state;
                }
            }
        }
        public bool SaveResource(string _name, GameResource _r)
        {
            if (_gameResource_.TryAdd(_name, _r)) return true;
            return false;
        }
        public bool SetResource(string _name, GameResource _r)
        {
            if (!_gameResource_.TryGetValue(_name, out var _v))
            {
                return false;
            }
            return _gameResource_.TryUpdate(_name, _r, _v);
        }
        public bool DeleteResource(string _name)
        {
            GameResource _v;
            lock (r_resourceLock)
            {
                if (!_gameResource_.TryRemove(_name, out _v)) return false;
            }
            _v.Delete();
            return true;
        }
    }
    public abstract class GameResource
    {
        public readonly object r_lock = new object();
        public object obj;
        // state => 0 = NotLoaded, 1 = Loading, 2 = Loaded, 3 = failed
        public short state;
        public uint holder;
        public string replace;
        public Action<object> waitLoaded;
        public abstract void Loaded(object _obj);
        public abstract void Delete();
    }
    public class GameResource_Object : GameResource
    {
        public override void Loaded(object _obj)
        {
            Action<object> _toCall = null;
            lock (r_lock)
            {
                if (_obj == null)
                {
                    state = 3;
                    return;
                }
                state = 2;
                obj = _obj;
                _toCall = waitLoaded;
                waitLoaded = null;
            }
            _toCall?.Invoke(_obj);
        }
        public override void Delete()
        {
        }
    }
    public class GameResource_AssetBundle : GameResource
    {
        public override void Loaded(object _obj)
        {
            Action<object> _toCall = null;
            lock (r_lock)
            {
                if (_obj == null)
                {
                    state = 3;
                    return;
                }
                state = 2;
                obj = _obj;
                _toCall = waitLoaded;
                waitLoaded = null;
            }
            _toCall?.Invoke(_obj);
        }
        public override void Delete()
        {
            object _o;
            lock (r_lock) { _o = obj; }
            if (_o != null && _o is AssetBundle) (_o as AssetBundle).Unload(false);
        }
    }
    public class GameResource_UnityEngineObject : GameResource
    {
        public override void Loaded(object _obj)
        {
            Action<object> _toCall = null;
            lock (r_lock)
            {
                if (_obj == null)
                {
                    state = 3;
                    return;
                }
                state = 2;
                obj = _obj;
                _toCall = waitLoaded;
                waitLoaded = null;
            }
            _toCall?.Invoke(_obj);
        }
        public override void Delete()
        {
            object _o;
            lock (r_lock) { _o = obj; }
            if (_o != null) UnityEngine.Object.Destroy((_o as UnityEngine.Object));
        }
    }
}