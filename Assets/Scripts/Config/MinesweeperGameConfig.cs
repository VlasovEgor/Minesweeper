using UnityEngine;
using UnityEngine.InputSystem;

namespace Saper.Config
{
    [CreateAssetMenu(menuName = "Saper/Minesweeper Game Config", fileName = "MinesweeperGameConfig")]
    public sealed class MinesweeperGameConfig : ScriptableObject
    {   
        private const int MIN_BOARD_SIZE = 1;
        private const int MAX_BOARD_SIZE = 40;
        
        [SerializeField, Range(MIN_BOARD_SIZE, MAX_BOARD_SIZE)] private int _width = 9;
        [SerializeField, Range(MIN_BOARD_SIZE, MAX_BOARD_SIZE)] private int _height = 9;
        [SerializeField] private int _minesCount = 10;

        [SerializeField] private Key _restartKey = Key.R;

        public int Width => _width;
        public int Height => _height;
        public int MinesCount => _minesCount;
        public Key RestartKey => _restartKey;

        private void OnValidate()
        {
            _width = Mathf.Clamp(_width, MIN_BOARD_SIZE, MAX_BOARD_SIZE);
            _height = Mathf.Clamp(_height, MIN_BOARD_SIZE, MAX_BOARD_SIZE);
            _minesCount = Mathf.Max(0, _minesCount);

            int maxMinesCount = _width * _height - 1;
            _minesCount = Mathf.Clamp(_minesCount, 0, maxMinesCount);
        }
    }
}
