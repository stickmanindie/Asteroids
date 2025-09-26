using System;
using UnityEngine;

namespace stickin.asteroids
{
    public abstract class AControlDirection : MonoBehaviour
    {
        public event Action<Vector2> OnChangeDirection;

        private Vector2 _direction;

        protected void ChangeDirection(Vector2 direction)
        {
            if (_direction != direction)
            {
                _direction = direction;
                OnChangeDirection?.Invoke(_direction);
            }
        }
    }
}