using System;
using UnityEngine;

namespace stickin.asteroids
{
    public class BulletView : MonoBehaviour
    {
        [SerializeField] private Rigidbody _rigidbody;
        
        private Action<BulletView> _callbackReturnBulletToPool;
        private Bullet _bullet;
        private bool _isCollision;
        
        public void Init(Bullet bullet, Transform spawnTr, Action<BulletView> callbackReturnBulletToPool)
        {
            _bullet = bullet;
            _callbackReturnBulletToPool = callbackReturnBulletToPool;
            _isCollision = false;

            transform.position = spawnTr.position;
            transform.rotation = spawnTr.rotation;

            bullet.SetRigidbody(_rigidbody);
            bullet.StartMove();
        }

        private void OnCollisionEnter(Collision other)
        {
            if (_isCollision)
                return;
            
            if (other.gameObject.TryGetComponent(out UnitView unit))
                unit.SetDamage(_bullet.Damage);

            _isCollision = true;
            DestroyBullet();
        }

        private void DestroyBullet()
        {
            _callbackReturnBulletToPool?.Invoke(this);
            _callbackReturnBulletToPool = null;
            _bullet = null;
        }
    }
}