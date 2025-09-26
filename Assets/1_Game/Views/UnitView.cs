using UnityEngine;

namespace stickin.asteroids
{
    public class UnitView : MonoBehaviour
    {
        private const int BULLETS_POOL_SIZE = 3;
            
        [SerializeField] protected Rigidbody _rigidbody;
        [SerializeField] protected BulletView _bulletPrefab;
        [SerializeField] protected Transform _bulletSpawnTr;
        
        protected Unit _unit;
        private ObjectsPool<BulletView> _bulletsPool;

        public void Init(Unit unit)
        {
            _unit = unit;
            _unit.OnShoot += OnShoot;
            _unit.OnDead += OnDead;
            _unit.SetRigidbody(_rigidbody);
            
            _bulletsPool = ObjectsPool<BulletView>.NewInstance(BULLETS_POOL_SIZE, _bulletPrefab, transform.parent);
        }

        private void OnShoot(Bullet bullet)
        {
            var bulletView = _bulletsPool.Pop();
            
            bulletView.Init(bullet, _bulletSpawnTr, OnReturnBulletToPool);
        }

        private void OnDead(Unit unit)
        {
            gameObject.SetActive(false); // need some animation
            // Destroy(gameObject);
            
            Clear();
        }

        private void OnDestroy()
        {
            Clear();
        }

        private void Clear()
        {
            if (_unit != null)
            {
                _unit.OnShoot -= OnShoot;
                _unit.OnDead -= OnDead;
                _unit = null;
            }
        }

        protected virtual void OnReturnBulletToPool(BulletView bulletView)
        {
            if (gameObject != null)
                _bulletsPool.Push(bulletView);
            else
                Destroy(bulletView.gameObject);
        }

        public void SetDamage(int damage)
        {
            _unit.SetDamage(damage);
        }
    }
}