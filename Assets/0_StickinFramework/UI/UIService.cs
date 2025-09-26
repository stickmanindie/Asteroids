using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace stickin.ui
{
    public class UIService : MonoBehaviour
    {
        #region Serialized Fields
        [Header("Parents")] 
        [SerializeField] private Transform _uiParent;
        [SerializeField] private Transform _linkUIParent;

        [Header("Data")] 
        [SerializeField] private UIsConfig uIsConfig;
        #endregion

        private static UIService _instance;
        private Dictionary<Type, BaseUI> _uisMap = new Dictionary<Type, BaseUI>();
        private Dictionary<Type, BaseUI> _linkUIsMap = new Dictionary<Type, BaseUI>();
        private List<BaseUI> _menusStack = new List<BaseUI>();

        public event Action OnInitComplete;
        public event Action<BaseUI> OnHideUI;
        public event Action<BaseUI> OnShowUI;

        #region Static methods
        public static void Show<T>(Hashtable data = null) where T : BaseUI
        {
            var prefab = _instance.GetPrefab(typeof(T));
            Show(prefab, data);
        }

        public static void Show(string menuName, Hashtable data = null)
        {
            var prefab = _instance.GetPrefab(menuName);
            Show(prefab, data);
        }
        
        public static void Show(BaseUI ui, Hashtable data = null)
        {
            _instance.ShowWithType(ui, data);
        }
        
        public static void Hide(BaseUI ui)
        {
            _instance.HideWithType(ui);
        }

        public static BaseUI GetMenu(string className)
        {
            return _instance.GetPrefab(className);
        }
        
        public static BaseUI GetLinkMenu(BaseUI prefab)
        {
            return _instance.InstantiateMenu(prefab.GetType(), prefab, true);
        }

        public static void OnShowMenuRegistr(Action<BaseUI> action)
        {
            if (_instance != null)
                _instance.OnShowUI += action;
        }

        public static void OnHideMenuRegistr(Action<BaseUI> action)
        {
            if (_instance != null)
                _instance.OnHideUI += action;
        }
        
        public static void OnShowMenuUnregistr(Action<BaseUI> action)
        {
            if (_instance != null)
                _instance.OnShowUI -= action;
        }

        public static void OnHideMenuUnregistr(Action<BaseUI> action)
        {
            if (_instance != null)
                _instance.OnHideUI -= action;   
        }
        #endregion
        
        private void Awake()
        {
            _instance = this;
        }
        
        private void Start()
        {
            if (uIsConfig.StartUI != null)
                Show(uIsConfig.StartUI);
            
            OnInitComplete?.Invoke();
        }
        
        private bool IsContains<T>() where T : BaseUI
        {
            return _uisMap.ContainsKey(typeof(T));
        }

        private void ShowWithType<T>(T type, Hashtable data) where T : BaseUI
        {
            if (type != null && _uisMap != null)
            {
                var menuPrefab = GetPrefab(type.GetType(), false);

                if (menuPrefab == null)
                {
                    Debug.LogError($"MenusService.ShowWithType: Not find menu prefab for type = {type}");
                    return;
                }

                var menu = InstantiateMenu( menuPrefab.GetType(), menuPrefab);

                List<BaseUI> allLinkMenus = null;
                if (menu.NeedHideOtherMenus)
                {
                    allLinkMenus = HideMenus();

                    if (menu.LinkMenus != null)
                    {
                        foreach (var linkMenu in menu.LinkMenus)
                        {
                            allLinkMenus.Remove(linkMenu);
                            linkMenu.Show();
                        }
                    }

                    foreach (var linkMenu in allLinkMenus)
                    {
                        linkMenu.Hide();
                    }
                }

                menu.SetData(data);
                menu.Show();
                _menusStack.Add(menu);

                OnShowUI?.Invoke(menu);
            }
        }

        private void HideWithType<T>(T menuType) where T : BaseUI
        {
            if (menuType != null)
            {
                var type = menuType.GetType();
                if (_uisMap.ContainsKey(type))
                {
                    var menu = _uisMap[type];
                    if (menu != null)
                    {
                        menu.Hide();
                        OnHideUI?.Invoke(menu);
                    }
                    else
                        Debug.LogError($"MenusService.HideWithType:  menu is null in _menusMap");
                }
                else
                    Debug.LogError($"MenusService.HideWithType: not find menu in _menusMap");
            }
            else
                Debug.LogError($"MenusService.HideWithType: menuType is null");
        }
        
        private BaseUI InstantiateMenu(Type t, BaseUI prefab, bool isLinkMenu = false)
        {
            var map = isLinkMenu ? _linkUIsMap : _uisMap;
            var parent = isLinkMenu ? _linkUIParent : _uiParent;

            prefab = GetPrefab(prefab.GetType(), isLinkMenu);

            if (map != null && prefab != null && !map.ContainsKey(prefab.GetType()))
            {
                var menu = Instantiate(prefab, parent);
                map[t] = menu;
                menu.Init();
                menu.InitLinkMenus();
                
                return menu;
            }

            if (prefab == null)
                Debug.LogError($"InstantiateMenu: ERROR Prefab is null for type = {t}");
            
            return map[prefab.GetType()];
        }

        private BaseUI GetPrefab(string className, bool isLinkMenu = false)
        {
            var list = isLinkMenu ? uIsConfig.LinkMenusPrefabs : uIsConfig.MenusPrefabs;
            foreach (var prefab in list)
            {
                if (className == prefab.GetType().Name)
                    return prefab;
            }

            return null;
        }
        
        private BaseUI GetPrefab(Type type, bool isLinkMenu = false)
        {
            return GetPrefab(type.Name, isLinkMenu);
            
            // var list = isLinkMenu ? _menusData.LinkMenusPrefabs : _menusData.MenusPrefabs;
            // foreach (var prefab in list)
            // {
            //     if (type.IsAssignableFrom(prefab.GetType()))
            //         return prefab;
            // }
            //
            // return null;
        }
        
        private List<BaseUI> HideMenus()
        {
            var result = new List<BaseUI>();
            foreach (var menu in _uisMap)
            {
                var linkMenus = menu.Value.LinkMenus;
                if (linkMenus != null)
                {
                    foreach (var linkMenu in linkMenus)
                    {
                        if (!result.Contains(linkMenu))
                        {
                            result.Add(linkMenu);
                        }
                    }
                }

                Hide(menu.Value);
                menu.Value.Hide();
            }

            return result;
        }
        
// #if UNITY_EDITOR || UNITY_ANDROID
//         private void Update()
//         {
//             if (Input.GetKeyDown(KeyCode.Escape) && _currentShowMenu != null)
//             {
//                 _currentShowMenu.ClickBackButton();
//             }
//         }
// #endif

        public void SetMenusData(UIsConfig uIsConfig)
        {
            this.uIsConfig = uIsConfig;
        }
    }
}