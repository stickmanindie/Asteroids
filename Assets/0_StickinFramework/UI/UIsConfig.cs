using UnityEngine;

namespace stickin.ui
{
    [CreateAssetMenu(fileName = "UIsConfig", menuName = "Stickin/UIsConfig")]
    public class UIsConfig : ScriptableObject
    {
        [SerializeField] private BaseUI startUI;
        [SerializeField] private BaseUI[] _menusPrefabs;
        [SerializeField] private BaseUI[] _linkMenusPrefabs;

        public BaseUI StartUI => startUI;
        public BaseUI[] MenusPrefabs => _menusPrefabs;
        public BaseUI[] LinkMenusPrefabs => _linkMenusPrefabs;

    }
}