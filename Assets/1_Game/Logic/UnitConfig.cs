using UnityEngine;

namespace stickin.asteroids
{
    [System.Serializable]
    public class BulletConfig
    {
        public int Damage;
        public float Speed;
    }
    
    [CreateAssetMenu(fileName = "UnitConfig", menuName = "Stickin/Unit Config")]
    public class UnitConfig : ScriptableObject
    {
        [Header("Unit")]
        public float MaxSpeed;
        public float AccelerationSpeed;
        public int Health;

        [Header("Bullet")]
        public BulletConfig Bullet;
    }
}