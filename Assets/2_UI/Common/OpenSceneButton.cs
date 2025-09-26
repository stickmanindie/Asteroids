using System;
using UnityEngine;
using UnityEngine.UI;

namespace stickin.asteroids
{
    [RequireComponent(typeof(Button))]
    public class OpenSceneButton : MonoBehaviour
    {
        [SerializeField] private int _indexScene;
        
        private Button _btn;

        private void Awake()
        {
            _btn = GetComponent<Button>();
        }

        private void OnEnable()
        {
            _btn.onClick.AddListener(OnClickMenu);
        }

        private void OnDisable()
        {
            _btn.onClick.RemoveListener(OnClickMenu);
        }

        private void OnClickMenu()
        {
            SceneLoader.LoadScene(_indexScene);
        }
    }
}