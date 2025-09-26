using UnityEngine;

namespace stickin.asteroids
{
    [CreateAssetMenu(fileName = "EnemyConfig", menuName = "Stickin/Enemy Config")]
    public class EnemyConfig : UnitConfig
    {
        public float TimeToChangeMoveMin = 1f;
        public float TimeToChangeMoveMax = 2f;
        
        public float TimeToShootMin = 0.6f;
        public float TimeToShootMax = 1.2f;
    }
}