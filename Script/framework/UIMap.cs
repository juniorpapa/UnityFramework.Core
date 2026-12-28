using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using UnityFramework.Core.Script;

namespace UnityFramework
{
    public class UIMap : IGameScript
    {
        public string scriptName { get; } = "Option";
        public bool isMonoBehaviour { get; } = false;

        public readonly object r_lock_ = new object();
        public Dictionary<string, GameObject> canvas = new Dictionary<string, GameObject>();
        public EventSystem eventSystem;
        public InputSystemUIInputModule inputSystem;
        public void NewEventSystem()
        {
            GameObject _g = GameObject.Find("GAMEENV");
            var _e = _g.GetComponent<EventSystem>();
            var _i = _g.GetComponent<InputSystemUIInputModule>();
            if (_g == null)
            {
                return;
            }
            if (_e != null)
            {
                UnityEngine.GameObject.Destroy(_e);
            }
            if (_i != null)
            {
                UnityEngine.GameObject.Destroy( _i);
            }
            eventSystem = _g.AddComponent<EventSystem>();
            inputSystem = _g.AddComponent<InputSystemUIInputModule>();
            return;
        }
        public void SetEventSystem(EventSystem _eventSystem, InputSystemUIInputModule _inputSystem)
        {
            eventSystem = _eventSystem;
            inputSystem = _inputSystem;
        }

        public void RefreshAllCanvas()
        {

        }
        public void Destroy()
        {

        }
    }
    namespace UI
    {
        public interface ICanvasScript : IGameScript
        {
            public GameObject canvas { get; set; }

            public void Initialize(object[] _parameter);
            public void RefreshAllComponent();
            public void Destroy();

            public T AddUIObject<T>(string _name, object[] _parameter, UnityEngine.Transform _parentsTranslate, bool hide = false) where T : UIComponentBase;
            public UIComponentBase AddUIStructureGroup(UIStructureGroup _group, Transform _parent, bool _hide = false);
        }
        public class CanvasScript : MonoBehaviour, ICanvasScript
        {
            public string scriptName { get; } = "CanvasScript";
            public bool isMonoBehaviour { get; } = true;

            public readonly object r_lock = new object();
            public GameObject canvas { get; set; }

            public void Initialize(object[] _parameter)
            {

            }
            public void RefreshAllComponent()
            {

            }
            public void Destroy()
            {

            }

            public T AddUIObject<T>(string _name, object[] _parameter, UnityEngine.Transform _parentsTranslate, bool hide = false) where T : UIComponentBase
            {
                var _o = new GameObject(_name);
                var _c = _o.AddComponent<T>();
                _c.transform.SetParent(_parentsTranslate);
                _c.Initialize(_parameter);
                if (!hide) _c.displayComponent?.Invoke(_c);
                return _c;
            }
            public UIComponentBase AddUIStructureGroup(UIStructureGroup _group, Transform _parent, bool _hide = false)
            {
                if (_group == null || _group.creatComponent == null) return null;
                UIComponentBase _c = _group.creatComponent.Invoke();
                if (_c == null) return null;
                _c.gameObject.name = _group.name;
                if (_parent != null)
                    _c.transform.SetParent(_parent, false);
                if (_group.displayComponent != null)
                    _c.displayComponent += _group.displayComponent;
                if (_group.hideComponent != null)
                    _c.hideComponent += _group.hideComponent;
                _c.Initialize(_group.parameter);
                if (_group.childs != null && _group.childs.Count > 0)
                    foreach (var _child in _group.childs)
                        AddUIStructureGroup(_child, _c.transform, _hide);
                if (_hide)
                    _c.hideComponent?.Invoke(_c);
                else
                    _c.displayComponent?.Invoke(_c);
                return _c;
            }
        }
        public static class DefaultUIComponentBaseParameter
        {
            public static UIComponent state = UIComponent.notInitialized;
            public static object[] autoLayoutParameter = new object[] { };
            public static Vector2 size;
            public static Action<UIComponentBase> displayComponent = (_c) =>
            {
                _c.gameObject.SetActive(true);
            };
            public static Action<UIComponentBase> hideComponent = (_c) =>
            {
                _c.gameObject.SetActive(false);
            };
        }
        public enum UIComponent
        {
            error,
            normal,
            notAssigned,
            notInitialized
        }
        public abstract class UIComponentBase : MonoBehaviour
        {
            public UIComponent state = DefaultUIComponentBaseParameter.state;
            public object[] autoLayoutParameter = DefaultUIComponentBaseParameter.autoLayoutParameter;
            public Vector2 size = DefaultUIComponentBaseParameter.size;
            public Action<UIComponentBase> displayComponent = DefaultUIComponentBaseParameter.displayComponent;
            public Action<UIComponentBase> hideComponent = DefaultUIComponentBaseParameter.hideComponent;
            public CanvasScript GetCanvasScript()
            {
                Transform t = transform;
                while (t != null)
                {
                    var _cs = t.GetComponent<CanvasScript>();
                    if (_cs != null) return _cs;
                    t = t.parent;
                }
                return null;
            }
            public abstract void Initialize(object[] _parameter); // 0 => V3 local pos, 1 => V2 size
            public abstract void Refresh();
            public abstract void Destroy();
        }
        public class UIStructureGroup
        {
            public Action<UIComponentBase> displayComponent;
            public Action<UIComponentBase> hideComponent;
            public Func<UIComponentBase> creatComponent;
            public object[] parameter;
            public string name;
            public List<UIStructureGroup> childs;
        }
        public class TestText : UIComponentBase
        {
            public string text;
            public Font font;
            public Text textComponent;

            public override void Initialize(object[] _parameter)
            {
                if (_parameter == null || _parameter.Length < 4
                    || !(_parameter[0] is Vector3)
                    || !(_parameter[1] is Vector2)
                    || !(_parameter[2] is string)
                    || !(_parameter[3] is Font))
                {
                    state = UIComponent.notAssigned;
                    return;
                }
                textComponent = GetComponent<Text>();
                if (textComponent == null)
                    textComponent = gameObject.AddComponent<Text>();
                text = (string)_parameter[2];
                font = (Font)_parameter[3];
                RectTransform _rt = GetComponent<RectTransform>();
                if (_rt == null)
                    _rt = gameObject.AddComponent<RectTransform>();
                _rt.anchoredPosition = (Vector3)_parameter[0];
                _rt.sizeDelta = (Vector2)_parameter[1];
                size = _rt.sizeDelta;
                displayComponent = (_c) =>
                {
                    _c.gameObject.SetActive(true);
                };
                hideComponent = (_c) =>
                {
                    _c.gameObject.SetActive(false);
                };
                Refresh();
                state = UIComponent.normal;
            }
            public override void Refresh()
            {
                if (textComponent == null) return;
                textComponent.font = font;
                textComponent.text = text;
                textComponent.fontSize = 24;
                textComponent.color = Color.black;
                textComponent.alignment = TextAnchor.MiddleCenter;
            }
            public override void Destroy()
            {
                Destroy(gameObject);
            }
        }
        public static class DefaultWindowParameter
        {
            public static int? layer = null;
            public static bool focus = false;
            public static Vector2 size = new Vector2(600, 400);
            public static bool canChangeSize = false;
            public static bool display = true;
            public static bool displayScrollbar = false;
            public static RectTransform[] autoLayoutIgnore;
        }
    }
}
