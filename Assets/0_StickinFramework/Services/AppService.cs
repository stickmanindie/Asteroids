using System;
using UnityEngine;

namespace stickin
{
    public class AppService : BaseService
    {
        [SerializeField] private GameConfig _gameConfig;

        public GameConfig GameConfig => _gameConfig;
        public bool IsDebug => _appConfig.IsDebug;
        
        public override void Init(AppConfig appConfig, Action<BaseService, bool> callbackComplete)
        {
            base.Init(appConfig, callbackComplete);
            
#if UNITY_IOS || UNITY_IPHONE || UNITY_ANDROID
            Application.targetFrameRate = 60;
#else
            Application.targetFrameRate = -1;
#endif

            gameObject.AddComponent<Updater>();
            // gameObject.AddComponent<CoRunner>();

            InjectService.Bind<AppService>(this);
            InitComplete(true);
        }

        public void SetGameConfig(GameConfig gameConfig)
        {
            _gameConfig = gameConfig;
        }
    }
}
