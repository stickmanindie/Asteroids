using UnityEngine;

namespace stickin.asteroids
{
    public class Bullet
    {
        private BulletConfig _config;
        private Rigidbody _rigidbody;
        
        public int Damage => _config.Damage;

        public Bullet(BulletConfig config)
        {
            _config = config;
        }

        public void SetRigidbody(Rigidbody rigidbody)
        {
            _rigidbody = rigidbody;
        }

        public void StartMove()
        {
            _rigidbody.linearVelocity = _rigidbody.transform.forward * _config.Speed;
        }
    }
}