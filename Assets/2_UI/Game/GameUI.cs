using System.Collections;
using stickin.ui;
using UnityEngine;
using UnityEngine.UI;

namespace stickin.asteroids
{
    public class GameUI : BaseUI
    {
        [SerializeField] private Text _playerLifesText;
        [SerializeField] private Text _enemiesLeftText;

        private AsteroidsGame _game;

        public override void SetData(Hashtable data = null)
        {
            base.SetData(data);

            if (data != null && data.ContainsKey("game"))
                _game = (AsteroidsGame) data["game"];
            else
                Debug.LogError("GameUI: data is null");

            if (_game != null)
            {
                _game.OnSpawnPlayer += OnSpawnPlayer;
                _game.OnDeadEnemy += OnDeadEnemy;
            }
            
            Refresh();
        }

        private void OnDestroy()
        {
            if (_game != null)
            {
                _game.OnSpawnPlayer -= OnSpawnPlayer;
                _game.OnDeadEnemy -= OnDeadEnemy;
            }
        }

        private void OnSpawnPlayer(Player _) => Refresh();
        private void OnDeadEnemy() => Refresh();

        private void Refresh()
        {
            if (_game != null)
            {
                _playerLifesText.text = $"Lifes: {_game.PlayerLifes}";
                _enemiesLeftText.text = $"Enemies left: {_game.EnemiesLeft}";
            }
        }
    }
}