using System;
using UnityEngine;

namespace stickin.asteroids
{
    public abstract class AControlTap : MonoBehaviour
    {
        public event Action OnTap;

        protected void Tap() => OnTap?.Invoke();
    }
}