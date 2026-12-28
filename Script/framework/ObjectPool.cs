using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityFramework
{
    public interface IObjectpool : Core.Script.IGameScript
    {
        public bool AddPool(Type _type, int _max, Action<GameObject> _reset, Func<GameObject> _factory, Action<ReusableGameObject> _fill, Action<GameObject> _free, bool _autoExpand = false);
        public bool RemovePool(Type _type);
        public ReusableGameObject GetPool(Type _type);
        public void SetPool(Type _type, ReusableGameObject _newPoolSetting);
        public bool ExistPool(Type _type);
        public GameObject GetGameObject(Type _type);
        public bool ReturnGameObject(GameObject _gameObject, Type _type);
    }
    public class ObjectPool : MonoBehaviour, IObjectpool
    {
        public string scriptName { get; } = "ObjectPool";
        public bool isMonoBehaviour { get; } = true;

        public readonly object r_poolsLock = new object();
        public Dictionary<Type, ReusableGameObject> pools = new Dictionary<Type, ReusableGameObject>();

        public bool AddPool(Type _type, int _max, Action<GameObject> _reset, Func<GameObject> _factory, Action<ReusableGameObject> _fill, Action<GameObject> _free, bool _autoExpand = false)
        {
            ReusableGameObject _r = new ReusableGameObject()
            {
                autoExpand = _autoExpand,
                max = _max,
                reset = _reset,
                factory = _factory
            };
            if (_fill != null) _r.fill = _fill;
            if (_free != null) _r.free = _free;

            _r.fill?.Invoke(_r);
            lock (r_poolsLock)
            {
                if (pools.ContainsKey(_type)) return false;
                pools[_type] = _r;
            }
            
            return true;
        }
        public bool RemovePool(Type _type)
        {
            ReusableGameObject _r;
            lock (r_poolsLock)
            {
                if (!pools.TryGetValue(_type, out _r)) return false;
                pools.Remove(_type);
            }

            GameObject[] _toFree;
            lock (_r.r_listLock)
            {
                _toFree = new GameObject[_r.pool.Count];
                _r.pool.CopyTo(_toFree);
                _r.pool.Clear();
            }

            try
            {
                for (int _index = 0; _index < _toFree.Length; _index++)
                {
                    if (_toFree[_index] == null) continue;
                    _r.free?.Invoke(_toFree[_index]);
                }
            }
            catch
            {
                return false;
            }
            return true;
        }
        public ReusableGameObject GetPool(Type _type)
        {
            lock (r_poolsLock)
            {
                pools.TryGetValue(_type, out var _r);
                return _r;
            }
        }
        public void SetPool(Type _type, ReusableGameObject _newPoolSetting)
        {
            lock (r_poolsLock)
            {
                pools[_type] = _newPoolSetting;
            }
        }
        public bool ExistPool(Type _type)
        {
            lock (r_poolsLock)
            {
                return pools.ContainsKey(_type);
            }
        }
        public GameObject GetGameObject(Type _type)
        {
            ReusableGameObject _r;
            lock (r_poolsLock)
            {
                if (!pools.TryGetValue(_type, out _r)) return null;
            }

            lock (_r.r_listLock)
            {
                for (int _index = 0; _index < _r.pool.Count; _index++)
                {
                    if (_r.pool[_index] == null) continue;
                    var _g = _r.pool[_index];
                    _r.pool[_index] = null;
                    return _g;
                }
            }

            if (!_r.autoExpand) return null;

            var _g1 = _r.factory?.Invoke();
            if (_g1 == null) return null;

            lock (_r.r_listLock)
            {
                _r.pool.Add(null);
            }
            return _g1;
        }
        public bool ReturnGameObject(GameObject _gameObject, Type _type)
        {
            if (_gameObject == null) return false;

            ReusableGameObject _r;
            lock (r_poolsLock)
            {
                if (!pools.TryGetValue(_type, out _r)) return false;
            }

            lock (_r.r_listLock)
            {
                for (int _index = 0; _index < _r.pool.Count; _index++)
                {
                    if (_r.pool[_index] != null) continue;
                    _r.pool[_index] = _gameObject;
                    return true;
                }
            }

            _r.free?.Invoke(_gameObject);
            return false;
        }
    }
    public class ReusableGameObject
    {
        public readonly object r_listLock = new object();
        public List<GameObject> pool = new List<GameObject>();
        public bool autoExpand;
        public int max;
        public Action<GameObject> reset;
        public Func<GameObject> factory;
        public Action<ReusableGameObject> fill = (_r) =>
        {
            if (_r.factory == null) return;
            lock (_r.r_listLock)
            {
                while (_r.pool.Count < _r.max)
                {
                    _r.pool.Add(_r.factory());
                }
            }
        };
        public Action<GameObject> free = (_g) =>
        {
            UnityEngine.Object.Destroy(_g);
        };
    }
}