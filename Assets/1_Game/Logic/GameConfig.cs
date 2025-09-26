using UnityEngine;

namespace stickin.asteroids
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Stickin/Game Config")]
    public class GameConfig : ScriptableObject
    {
        public PlayerConfig Player;
        public EnemyConfig Enemy;
        
        [Header("Params")]
        public int MaxEnemiesOnLevel = 25;
        public int SpawnEnemiesOnStart = 5;
        public int StartDelayEnemiesSpawnMilliseconds = 2000;
        public int DelayEnemiesSpawnMilliseconds = 3000;
    }
}