using UnityEngine;

namespace stickin.asteroids
{
    public class Enemy : Unit
    {
        private float _timeToChangeMove;
        private float _timeToShoot;
        private EnemyConfig _config;
        
        public Enemy(EnemyConfig config) : base(config)
        {
            _config = config;
        }

        public override void Update()
        {
            base.Update();
            
            TryMove();
            TryShoot();
            
            var rotation = Quaternion.LookRotation(_rigidbody.linearVelocity);
            _rigidbody.MoveRotation(rotation);
        }

        private void TryMove()
        {
            if (_timeToChangeMove <= 0)
            {
                _timeToChangeMove = Random.Range(_config.TimeToChangeMoveMin, _config.TimeToChangeMoveMax);

                var direction = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
                _rigidbody.linearVelocity = new Vector3(direction.x, 0, direction.y) * _config.MaxSpeed;
            }

            _timeToChangeMove -= Time.deltaTime;
        }

        private void TryShoot()
        {
            if (_timeToShoot <= 0)
            {
                _timeToShoot = Random.Range(_config.TimeToShootMin, _config.TimeToShootMax);
                
                AddedBullet(_config.Bullet);
            }

            _timeToShoot -= Time.deltaTime;
        }
    }
}