using System;
using UnityEngine;

namespace stickin
{
    public class BaseService : MonoBehaviour
    {
        [SerializeField] private bool _immediateComplete;
        
        protected AppConfig _appConfig;
        private Action<BaseService, bool> _callbackComplete;

        public bool IsComplete { get; private set; }
        public AppConfig AppConfig => _appConfig;
        
        public event Action<AppConfig> OnInitComplete; 

        public virtual void Init(AppConfig appConfig, Action<BaseService, bool> callbackComplete)
        {
            _appConfig = appConfig;
            _callbackComplete = callbackComplete;
            
            if (_immediateComplete)
                InitComplete(true);
        }

        protected void InitComplete(bool success)
        {
            _callbackComplete?.Invoke(this, success);
            _callbackComplete = null;

            IsComplete = success;
            OnInitComplete?.Invoke(_appConfig);
        }
    }
}