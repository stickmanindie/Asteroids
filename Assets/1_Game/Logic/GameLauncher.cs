using System.Collections;
using stickin.ui;
using UnityEngine;

namespace stickin.asteroids
{
    public class GameLauncher : MonoBehaviour
    {
        [SerializeField] private GameConfig _gameConfig;
        [SerializeField] private AsteroidsGameView _gameView;

        [InjectField] private AControlTap _tapButton;
        [InjectField] private AControlDirection _joystick;
        
        private AsteroidsGame _game;
        
        private void Start()
        {
            InjectService.Bind<GameLauncher>(this);
            
            _game = new AsteroidsGame(_gameConfig);
            _gameView.Init(_game);

            _game.OnChangeGameState += OnChangeGameState;

            StartCoroutine(InitControls());
        }

        private void OnDestroy()
        {
            if (_game != null)
                _game.Destroy();
        }

        private IEnumerator InitControls()
        {
            while (_joystick == null || _tapButton == null) // need wait init game menu
            {
                InjectService.BindFields(this);
                yield return null;
            }

            _game.InitControls(_joystick, _tapButton);
        }

        public void StartGame()
        {
            _game.Start();
        }

        private void Update() => _game.Update();
        private void FixedUpdate() => _game.FixedUpdate();
        
        private void OnChangeGameState(GameState state)
        {
            switch (state)
            {
                case GameState.Init:
                    break;

                case GameState.Run:
                    UIService.Show<GameUI>(new Hashtable {["game"] = _game});
                    break;

                case GameState.Win:
                    UIService.Show<WinUI>();
                    break;

                case GameState.Lose:
                    UIService.Show<LoseUI>();
                    break;
            }
        }
    }
}