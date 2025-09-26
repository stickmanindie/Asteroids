using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace stickin
{
    [System.Serializable]
    public class OrientationParams
    {
        [Header("Camera params")] 
        public float FieldOfView = 0;
        public float OrthographicSize;

        [Header("Canvas params")]
        public Vector2 ReferenceResolution;

    }

    public class OrientationChanger : MonoBehaviour
    {
        [SerializeField] private OrientationParams _landscapeParams;
        [SerializeField] private OrientationParams _portraitParams;
        
        private Camera _camera;
        private CanvasScaler _canvasScaler;
        private int _screenWidth;
        private int _screenHeight;
        
        protected virtual void Start()
        {
            _camera = GetComponent<Camera>();
            _canvasScaler = GetComponent<CanvasScaler>();

            StartCoroutine(CheckChangeOrientation());
        }

        private IEnumerator CheckChangeOrientation()
        {
            var delay = new WaitForSeconds(1f);
            
            while (true)
            {
                if (_screenWidth != Screen.width || _screenHeight != Screen.height)
                {
                    _screenWidth = Screen.width;
                    _screenHeight = Screen.height;

                    ChangeOrientation(_screenWidth > _screenHeight ? _landscapeParams : _portraitParams);
                    
                }
                yield return delay;
            }
        }

        protected virtual void ChangeOrientation(OrientationParams p)
        {
            if (p != null)
            {
                if (_camera != null)
                {
                    if (_camera.orthographic)
                    {
                        _camera.orthographicSize = p.OrthographicSize;
                    }
                    else
                    {
                        _camera.fieldOfView = p.FieldOfView;
                    }
                }
                else if (_canvasScaler != null)
                {
                    _canvasScaler.referenceResolution = p.ReferenceResolution;
                }
                // else
                //     Debug.LogError("OrientationChanger: Unknown type");
            }

        }
    }
}