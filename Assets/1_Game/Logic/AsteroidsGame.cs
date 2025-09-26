using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace stickin.asteroids
{
    public enum GameState
    {
        Init,
        Run,
        Win,
        Lose
    }

    public class AsteroidsGame
    {
        private Player _player;
        private GameConfig _gameConfig;
        private AControlDirection _controlDirection;
        private AControlTap _controlTap;
        private List<Unit> _units;
        private GameState _gameState;
        private int _enemiesLeft;
        private int _enemiesSpawn;

        public event Action<GameState> OnChangeGameState; 
        public event Action<Player> OnSpawnPlayer;
        public event Action<Enemy> OnSpawnEnemy;
        public event Action OnDeadEnemy;

        public int PlayerLifes => _player.Lifes;
        public int EnemiesLeft => _enemiesLeft;

        public AsteroidsGame(GameConfig gameConfig)
        {
            _gameConfig = gameConfig;
            
            _player = new Player(gameConfig.Player);
            _player.OnDead += OnDeadPlayer;
            
            _units = new List<Unit>();
            _units.Add(_player);

            _gameState = GameState.Init;
            _enemiesLeft = _gameConfig.MaxEnemiesOnLevel;
        }

        public void InitPlayer()
        {
            TrySpawnPlayer(_player);
        }
        
        #region Control
        public void InitControls(AControlDirection controlDirection, AControlTap controlTap)
        {
            _controlDirection = controlDirection;
            _controlTap = controlTap;

            _controlDirection.OnChangeDirection += OnMovePlayer;
            _controlTap.OnTap += OnShootPlayer;
        }
        
        private void OnMovePlayer(Vector2 direction) => _player.MoveTo(direction);
        private void OnShootPlayer() => _player.Shoot();
        #endregion

        public void Start()
        {
            SetGameState(GameState.Run);

            for(var i = 0; i < _gameConfig.SpawnEnemiesOnStart; i++)
                SpawnEnemy(_gameConfig.StartDelayEnemiesSpawnMilliseconds);
        }

        public void Destroy()
        {
            if (_controlDirection != null)
                _controlDirection.OnChangeDirection -= OnMovePlayer;
            
            if (_controlTap != null)
                _controlTap.OnTap -= OnShootPlayer;

            if (_player != null)
                _player.OnDead -= OnDeadPlayer;
        }

        private void SetGameState(GameState state)
        {
            if (_gameState != GameState.Win && 
                _gameState != GameState.Lose)
            {
                _gameState = state;
                OnChangeGameState?.Invoke(_gameState);
            }
        }

        #region Spawn Player/Enemies
        private void TrySpawnPlayer(Player player)
        {
            if (player.IsHaveLifes)
                OnSpawnPlayer?.Invoke(player);
            else
                SetGameState(GameState.Lose);
        }

        private async Task SpawnEnemy(int delay)
        {
            _enemiesSpawn++;
            
            await Task.Delay(delay);
                
            var enemy = new Enemy(_gameConfig.Enemy);
            enemy.OnDead += DeadEnemy;
            _units.Add(enemy);
            
            OnSpawnEnemy?.Invoke(enemy);
        }

        private void DeadEnemy(Unit enemy)
        {
            enemy.OnDead -= DeadEnemy;
            _enemiesLeft--;
            _units.Remove(enemy);
            
            OnDeadEnemy?.Invoke();

            if (_enemiesSpawn < _gameConfig.MaxEnemiesOnLevel)
                SpawnEnemy(_gameConfig.DelayEnemiesSpawnMilliseconds);
            else if (_enemiesLeft <= 0)
                SetGameState(GameState.Win);
        }

        private void OnDeadPlayer(Unit _)
        {
            _player.DecreaseLife();
            TrySpawnPlayer(_player);
        }
        #endregion

        #region Updates
        public void Update()
        {
            if (_gameState != GameState.Run)
                return;
            
            foreach (var unit in _units)
                unit.Update();
        }

        public void FixedUpdate()
        {
            if (_gameState != GameState.Run)
                return;
            
            foreach (var unit in _units)
                unit.FixedUpdate();   
        }
        #endregion
    }
}