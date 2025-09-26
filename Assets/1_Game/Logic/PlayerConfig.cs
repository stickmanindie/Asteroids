using UnityEngine;

namespace stickin.asteroids
{
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "Stickin/Player Config")]
    public class PlayerConfig : UnitConfig
    {
        public int MaxHolderBullets = 5;
        public int Lives = 3;
    }
}