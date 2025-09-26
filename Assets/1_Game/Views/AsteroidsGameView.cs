using System.Collections.Generic;
using UnityEngine;

namespace stickin.asteroids
{
    public class AsteroidsGameView : MonoBehaviour
    {
        [SerializeField] private PlayerView _playerPrefab;
        [SerializeField] private EnemyView _enemyPrefab;
        [SerializeField] private CameraFollow _cameraFollow;
        [SerializeField] private Transform _elementsParent;
        [SerializeField] private Transform _playerSpawnTr;
        [SerializeField] private List<Transform> _enemiesSpawnTr;
        
        private AsteroidsGame _game;
        private int _currentSpawnEnemyIndex;
        
        public void Init(AsteroidsGame game)
        {
            _game = game;

            _game.OnSpawnPlayer += OnSpawnPlayer;
            _game.OnSpawnEnemy += OnSpawnEnemy;
            
            _game.InitPlayer();
            
            _enemiesSpawnTr.Shuffle();
        }

        private void OnDestroy()
        {
            if (_game != null)
            {
                _game.OnSpawnPlayer -= OnSpawnPlayer;
                _game.OnSpawnEnemy -= OnSpawnEnemy;
            }
        }

        private void OnSpawnPlayer(Player player)
        {
            var playerView = Instantiate(_playerPrefab, _elementsParent);
            playerView.Init(player);
            playerView.transform.position = _playerSpawnTr.position;
            
            _cameraFollow.SetTarget(playerView.transform);
        }

        private void OnSpawnEnemy(Enemy enemy)
        {
            var enemyView = Instantiate(_enemyPrefab, _elementsParent);
            enemyView.Init(enemy);
            enemyView.transform.position = _enemiesSpawnTr.GetElement(_currentSpawnEnemyIndex).position;
            
            _currentSpawnEnemyIndex++;
        }
    }
}
