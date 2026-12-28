using System;
using System.Collections.Generic;
using UnityEngine;
using UnityFramework.Core.Script;
using SimpleJSON;

namespace UnityFramework
{
    public static class DefaultSetting
    {
        public static string optionJson = "{\"openOptionKey\" : 27,\"openOptionKeyState\" : 0}";
    }
    [Serializable]
    public class Setting
    {
        public string optionJson;
        public Setting()
        {
            optionJson = DefaultSetting.optionJson;
        }
        public Setting(object _)
        {
            optionJson = "";
        }
    }
    public class Option : MonoBehaviour, IGameScript
    {
        // TEST //

        //private void OnGUI()
        //{
        //    GUI.color = Color.wheat;
        //    GUI.backgroundColor = Color.red;
        //    GUILayout.Button("TEXT");
        //}
        private void Start()
        {
            menus = new List<OptionMenu>() { new OptionMenu() { UIComponents = new List<OptionMenu.UIComponent>() { new OptionMenu.Text() { pos = OptionMenu.Pos.Horizontal, text = "Hello world", size = new Vector2(100, 100) } } } };
        }

        // TEST //

        public string scriptName { get; } = "Option";
        public bool isMonoBehaviour { get; } = true;

        public Core.Environment environment;
        public string hotFixPath = "";
        public string settingName = "";
        public Setting setting;
        public IOptionUI optionUI;
        public List<OptionMenu> menus;
        public bool displayOPtionMenu { get; private set; } = false;
        
        public void Initialize()
        {
            if (environment == null) return;
            GameLog _gl = null;
            if (environment.scripts.TryGetValue("GameLog", out var _v)) _gl = (_v is GameLog) ? (GameLog)_v : null;
            if (_gl != null) _gl.AddLogs("option start initialize.");
            if (settingName != "")
            {
                if (environment.scripts.TryGetValue("Storage", out var _v1))
                {
                    if (_v1 is Storage)
                    {
                        var _storage = (Storage)_v1;
                        if (_storage.getString != null)
                        {
                            var _r = _storage.getString?.Invoke(settingName);
                            if (_r == "" || _r == string.Empty)
                                setting = new Setting();
                            else
                                try
                                {
                                    setting = JsonUtility.FromJson<Setting>(_r);
                                    if (_gl != null) _gl.AddLogs("option initialized");
                                }
                                catch
                                {
                                    setting = new Setting();
                                    if (_gl != null) _gl.AddLogs("option initialize failed:cant convert json.");
                                }
                            ResetOptionUI();
                            loadSetting?.Invoke(this);
                            return;
                        }
                        if (_gl != null) _gl.AddLogs("option initialize failed:storage.getString is nullus.");
                        return;
                    }
                    if (_gl != null) _gl.AddLogs("option initialize failed:Wrong Storage.");
                    return;
                }
                if (_gl != null) _gl.AddLogs("option initialize failed:environment.scripts not exist Storage.");
                return;
            }
            if (_gl != null) _gl.AddLogs("option initialize failed:settingName is nullus.");
            return;
        }
        public void OpenOption()
        {
            displayOPtionMenu = true;
        }
        public void CloseOption()
        {
            displayOPtionMenu = false;
        }
        private void ResetOptionUI()
        {
            if (optionUI != null)
            {
                optionUI.Delete();
                optionUI = null;
            }
            resetOptionUI?.Invoke(this);
        }
        public Action<Option> loadSetting = (_o) =>
        {
            Action<Option> _bls = (_o) =>
            {
                var _json = JSON.Parse(_o.setting.optionJson);
                var _k = ((OldKeyInput)_o.environment.scripts["OldKeyInput"]);
                _k.keys["changeOptionDisplay"] = new KeyEvent() { getKeys = new object[][] { new object[] { (KeyCode)_json["openOptionKey"].AsInt, (KeyEvent.keyState)_json["openOptionKeyState"].AsInt } } };
                _k.Create();
                _o.environment.eventManager.AddMonitor("changeOptionDisplay", (_) => { if (_o.displayOPtionMenu) _o.CloseOption(); else _o.OpenOption(); });
            };
            try
            {
                _bls?.Invoke(_o);
            }
            catch
            {
                _o.loadDefaultSetting?.Invoke(_o);
                _bls?.Invoke(_o);
            }

        };
        public Action<Option> loadDefaultSetting = (_o) =>
        {
            _o.setting.optionJson = DefaultSetting.optionJson;
        };
        public Action<Option> resetOptionUI = (_o) =>
        {
            _o.optionUI = _o.gameObject.AddComponent<OptionUI>();
            _o.optionUI.Initialize(_o);
        };
        public interface IOptionUI : IGameScript
        {
            public void Initialize(Option _o);
            public void Delete();
        }
        public class OptionUI : MonoBehaviour, IOptionUI
        {
            public string scriptName { get; } = "OptionUI";
            public bool isMonoBehaviour { get; } = true;

            public int currentMenu = 0;
            public Option option;
            public Action<OptionUI> draw;
            public Color defaultColor = Color.white;
            public Color defaultBackgroundColor = Color.black;

            private void OnGUI()
            {
                if (!option.displayOPtionMenu) return;
                Draw();
            }
            public void Draw()
            {
                if (currentMenu < 0 || option == null || option.menus == null || option.menus.Count < currentMenu + 1) return;
                foreach (var _component in option.menus[currentMenu].UIComponents)
                {
                    GUI.color = defaultColor;
                    GUI.backgroundColor = defaultBackgroundColor;
                    Begin(_component);
                    if (_component is OptionMenu.Button)
                    {
                        if (((OptionMenu.Button)_component).color != null)
                            GUI.color = ((OptionMenu.Button)_component).color.Value;
                        if (((OptionMenu.Button)_component).backgroundColor != null)
                            GUI.backgroundColor = ((OptionMenu.Button)_component).backgroundColor.Value;
                        if (_component.pos == OptionMenu.Pos.nullus)
                        {
                            if (GUILayout.Button(((OptionMenu.Button)_component).text, GUILayout.Height(_component.size.y), GUILayout.Width(_component.size.x)))
                                ((OptionMenu.Button)_component).down?.Invoke(null);
                        }
                        else
                            if (GUI.Button(new Rect(_component.pos_V2.x, _component.pos_V2.y, _component.size.x, _component.size.y), ((OptionMenu.Button)_component).text))
                                ((OptionMenu.Button)_component).down?.Invoke(null);
                    }
                    else if (_component is OptionMenu.Texture)
                    {
                        if (_component.pos == OptionMenu.Pos.nullus)
                            GUILayout.Label(((OptionMenu.Texture)_component).texture, GUILayout.Height(_component.size.y), GUILayout.Width(_component.size.x));
                        else
                            GUI.Label(new Rect(_component.pos_V2.x, _component.pos_V2.y, _component.size.x, _component.size.y), ((OptionMenu.Texture)_component).texture);
                    }
                    else if (_component is OptionMenu.Text)
                    {
                        if (((OptionMenu.Text)_component).color != null)
                            GUI.color = ((OptionMenu.Text)_component).color.Value;
                        if (_component.pos == OptionMenu.Pos.nullus)
                            GUILayout.Label(((OptionMenu.Text)_component).text, GUILayout.Height(_component.size.y), GUILayout.Width(_component.size.x));
                        else
                            GUI.Label(new Rect(_component.pos_V2.x, _component.pos_V2.y, _component.size.x, _component.size.y), ((OptionMenu.Text)_component).text);
                    }
                    else
                    {
                        GUILayout.FlexibleSpace();
                    }
                    End(_component);
                }
                draw?.Invoke(this);
            }
            private void Begin(OptionMenu.UIComponent _uic)
            {
                switch (_uic.pos)
                {
                    case OptionMenu.Pos.nullus:
                        return;
                    case OptionMenu.Pos.Horizontal:
                        GUILayout.BeginHorizontal();
                        return;
                    case OptionMenu.Pos.Vertical:
                        GUILayout.BeginVertical();
                        return;
                }
            }
            private void End(OptionMenu.UIComponent _uic)
            {
                switch (_uic.pos)
                {
                    case OptionMenu.Pos.nullus:
                        return;
                    case OptionMenu.Pos.Horizontal:
                        GUILayout.EndHorizontal();
                        return;
                    case OptionMenu.Pos.Vertical:
                        GUILayout.EndVertical();
                        return;
                }
            }
            public void Initialize(Option _o)
            {
                option = _o;
            }
            public void Delete()
            {
                Destroy(this);
            }
        }
        public class OptionMenu
        {
            public string name;
            public List<UIComponent> UIComponents;

            public enum Pos
            {
                nullus,
                Horizontal,
                Vertical
            }
            public class UIComponent
            {
                public Pos pos;
                public Vector2 pos_V2;
                public Vector2 size;
            }
            public class Button : UIComponent
            {
                public string text;
                public Color? color;
                public Color? backgroundColor;
                public Action<Transform> down;
            }
            public class Texture : UIComponent
            {
                public UnityEngine.Texture texture;
            }
            public class Text : UIComponent
            {
                public string text;
                public Color? color;
                public UnityEngine.Texture texture;
            }
        }
    }
}
