using System.Collections.Generic;
using UnityEngine;

namespace stickin
{
    [CreateAssetMenu(fileName = "AppConfig", menuName = "Stickin/AppConfig")]
    public class AppConfig : ScriptableObject
    {
        public Object[] ScenesMobile;
        public bool IsDebug;
        public List<ScriptableObject> CustomConfigs;
        
        public T GetCustomConfig<T>() where  T : ScriptableObject
        {
            if (CustomConfigs != null)
            {
                foreach (var customConfig in CustomConfigs)
                {
                    if (customConfig.GetType() == typeof(T))
                        return customConfig as T;
                }
            }

            return default;
        }
    }
}