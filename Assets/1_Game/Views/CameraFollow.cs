using UnityEngine;

namespace stickin.asteroids
{
    public class CameraFollow : MonoBehaviour
    {
        private Transform _target;
        private Vector3 _offset;
        private bool _isCalculateOffset;
        
        public void SetTarget(Transform target)
        {
            _target = target;

            if (!_isCalculateOffset)
            {
                _isCalculateOffset = true;
                _offset = transform.position - _target.position;
            }
        }

        private void LateUpdate()
        {
            if (_target != null)
                transform.position = _target.position + _offset;
        }
    }
}