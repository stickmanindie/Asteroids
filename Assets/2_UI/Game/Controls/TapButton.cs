using UnityEngine;
using UnityEngine.EventSystems;

namespace stickin.asteroids
{
    public class TapButton : AControlTap, IPointerDownHandler
    {
        [SerializeField] private bool _workKeyboard = true;
        
        private void Start()
        {
            InjectService.Bind<AControlTap>(this);
        }

        public void OnPointerDown(PointerEventData eventData) => Tap();

        private void Update()
        {
            if (!_workKeyboard)
                return;
            
            if (Input.GetKeyDown(KeyCode.Space))
                Tap();
        }
    }
}