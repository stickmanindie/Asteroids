using UnityEngine;

namespace stickin.asteroids
{
    public class PlayerView : UnitView
    {
        protected override void OnReturnBulletToPool(BulletView bulletView)
        {
            base.OnReturnBulletToPool(bulletView);
            
            if (_unit is Player)
                (_unit as Player).ReturnBulletToHolder();
            else
                Debug.LogError("PlayerView: unit don't Player");
        }
    }
}
