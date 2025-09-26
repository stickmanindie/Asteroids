using UnityEngine;

namespace stickin.asteroids
{
    public class Player : Unit
    {
        private PlayerConfig _config;
        private Vector3 _direction;
        private int _bulletsInHolder;
        private int _lifes;

        public bool IsHaveLifes => _lifes > 0;
        public int Lifes => _lifes;

        public Player(PlayerConfig config) : base(config)
        {
            _config = config;
            _bulletsInHolder = _config.MaxHolderBullets;
            _lifes = _config.Lives;
        }
        
        public void MoveTo(Vector2 direction)
        {
            _direction = new Vector3(direction.x, 0, direction.y);
        }

        public void Shoot()
        {
            if (_bulletsInHolder > 0)
            {
                _bulletsInHolder--;
                AddedBullet(_config.Bullet);
            }
        }

        public void ReturnBulletToHolder()
        {
            _bulletsInHolder = Mathf.Min(_bulletsInHolder + 1, _config.MaxHolderBullets);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            
            if (_rigidbody != null)
            {
                if (_direction != Vector3.zero)
                    _rigidbody.AddForce(_direction * _config.AccelerationSpeed, ForceMode.VelocityChange);

                if (_rigidbody.linearVelocity.sqrMagnitude >= _config.MaxSpeed * _config.MaxSpeed)
                    _rigidbody.linearVelocity = _rigidbody.linearVelocity.normalized * _config.MaxSpeed;
            }
        }

        public void DecreaseLife()
        {
            _lifes--;
            RestoreLife();
        }
    }
}