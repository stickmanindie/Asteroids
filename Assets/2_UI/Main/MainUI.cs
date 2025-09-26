using System;
using stickin.ui;
using UnityEngine;
using UnityEngine.UI;

namespace stickin.asteroids
{
    public class MainUI : BaseUI
    {
        [SerializeField] private Button _playBtn;

        [InjectField] private GameLauncher _gameLauncher;
        
        private void OnEnable()
        {
            _playBtn.onClick.AddListener(OnClickPlay);
        }

        private void OnDisable()
        {
            _playBtn.onClick.RemoveListener(OnClickPlay);
        }

        private void OnClickPlay()
        {
            InjectService.BindFields(this);
            _gameLauncher.StartGame();
        }
    }
}