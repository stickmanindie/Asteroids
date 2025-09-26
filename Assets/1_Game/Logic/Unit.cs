using System;
using UnityEngine;

namespace stickin.asteroids
{
    public abstract class Unit
    {
        private UnitConfig _config;
        protected Rigidbody _rigidbody;

        protected int _health;
        private bool _isDead;

        public event Action<Bullet> OnShoot;
        public event Action<Unit> OnDead;

        public Unit(UnitConfig config)
        {
            _config = config;
            _health = _config.Health;
        }

        public void SetRigidbody(Rigidbody rigidbody)
        {
            _rigidbody = rigidbody;
        }

        public virtual void Update()
        {
            if (_rigidbody.linearVelocity != Vector3.zero)
            {
                var rotation = Quaternion.LookRotation(_rigidbody.linearVelocity);
                _rigidbody.MoveRotation(rotation);
            }
        }

        public virtual void FixedUpdate()
        {

        }

        protected void AddedBullet(BulletConfig config)
        {
            var bullet = new Bullet(config);
            OnShoot?.Invoke(bullet);
        }

        protected void RestoreLife()
        {
            _health = _config.Health;
            _isDead = false;
        }

        public virtual void SetDamage(int damage)
        {
            if (_isDead)
                return;
            
            _health -= damage;

            if (_health <= 0)
                OnDead?.Invoke(this);
        }
    }
}