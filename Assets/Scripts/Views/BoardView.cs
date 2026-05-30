using System;
using Saper.Model;
using UnityEngine;
using UnityEngine.UI;

namespace Saper.Views
{
    public sealed class BoardView : MonoBehaviour
    {   
        public event Action<int, int> OnCellLeftClicked;
        public event Action<int, int> OnCellRightClicked;
        
        [SerializeField] private RectTransform _cellsRoot;
        [SerializeField] private CellView _cellPrefab;
        [SerializeField] private GridLayoutGroup _gridLayout;

        [SerializeField] private Vector2 _cellSize = new Vector2(32f, 32f);
        [SerializeField] private Vector2 _cellSpacing = new Vector2(2f, 2f);
        [SerializeField] private float _minCellSize = 16f;
        [SerializeField] private float _maxCellSize = 48f;
        [SerializeField] private bool _useAdaptiveCellSize = true;

        private CellView[,] _cellViews;

        private int _currentWidth;
        private int _currentHeight;
        private bool _hasLoggedMissingSizeWarning;

        public void Build(MinesweeperBoard board)
        {
            Clear();

            if (board == null)
            {
                Debug.LogError($"{nameof(BoardView)} cannot build cells: board is not assigned.", this);
                return;
            }

            if (_cellsRoot == null)
            {
                Debug.LogError($"{nameof(BoardView)} cannot build cells: cells root is not assigned.", this);
                return;
            }

            if (_cellPrefab == null)
            {
                Debug.LogError($"{nameof(BoardView)} cannot build cells: cell prefab is not assigned.", this);
                return;
            }

            ConfigureGrid(board.Width, board.Height);

            _cellViews = new CellView[board.Width, board.Height];
            _currentWidth = board.Width;
            _currentHeight = board.Height;

            for (int y = 0; y < board.Height; y++)
            {
                for (int x = 0; x < board.Width; x++)
                {
                    CellView cellView = Instantiate(_cellPrefab, _cellsRoot);
                    cellView.Initialize(x, y);
                    cellView.OnLeftClicked += HandleCellLeftClicked;
                    cellView.OnRightClicked += HandleCellRightClicked;
                    _cellViews[x, y] = cellView;
                }
            }

            Refresh(board);

            if (_cellsRoot != null)
                LayoutRebuilder.ForceRebuildLayoutImmediate(_cellsRoot);
        }

        public void Refresh(MinesweeperBoard board)
        {
            if (board == null || _cellViews == null)
                return;

            foreach (CellData cell in board.Cells)
                RefreshCell(cell);
        }

        public void RefreshCell(CellData cell)
        {
            if (cell == null || !IsCellViewInBounds(cell.X, cell.Y))
                return;

            CellView cellView = _cellViews[cell.X, cell.Y];

            if (cellView != null)
                cellView.Refresh(cell);
        }

        public void RefreshLayout(MinesweeperBoard board)
        {
            if (board == null)
                return;

            ConfigureGrid(board.Width, board.Height);
        }

        private void Clear()
        {
            if (_cellViews == null)
                return;

            foreach (CellView cellView in _cellViews)
            {
                if (cellView == null)
                    continue;

                cellView.OnLeftClicked -= HandleCellLeftClicked;
                cellView.OnRightClicked -= HandleCellRightClicked;
                DestroyCellView(cellView);
            }

            _cellViews = null;
            _currentWidth = 0;
            _currentHeight = 0;
        }

        private void OnDestroy()
        {
            Clear();
        }

        private void OnValidate()
        {
            if (_cellsRoot == null)
                _cellsRoot = GetComponent<RectTransform>();

            if (_gridLayout == null)
                _gridLayout = GetComponent<GridLayoutGroup>();

            _minCellSize = Mathf.Max(1f, _minCellSize);
            _maxCellSize = Mathf.Max(_minCellSize, _maxCellSize);
        }

        private void OnRectTransformDimensionsChange()
        {
            if (_currentWidth > 0 && _currentHeight > 0)
                ConfigureGrid(_currentWidth, _currentHeight);
        }

        private void ConfigureGrid(int width, int height)
        {
            if (_gridLayout == null)
                return;

            _gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            _gridLayout.constraintCount = width;
            _gridLayout.spacing = _cellSpacing;

            if (!_useAdaptiveCellSize)
            {
                _gridLayout.cellSize = _cellSize;
                return;
            }

            RectTransform targetRect = _cellsRoot != null ? _cellsRoot : transform as RectTransform;

            if (targetRect == null || targetRect.rect.width <= 0f || targetRect.rect.height <= 0f)
            {
                _gridLayout.cellSize = _cellSize;
                LogMissingSizeWarning();
                return;
            }

            Vector2 availableSize = targetRect.rect.size;
            float totalSpacingX = _cellSpacing.x * Mathf.Max(0, width - 1);
            float totalSpacingY = _cellSpacing.y * Mathf.Max(0, height - 1);
            float availableWidth = Mathf.Max(0f, availableSize.x - totalSpacingX);
            float availableHeight = Mathf.Max(0f, availableSize.y - totalSpacingY);
            float cellWidth = availableWidth / width;
            float cellHeight = availableHeight / height;
            float cellSize = Mathf.Min(cellWidth, cellHeight);
            cellSize = Mathf.Clamp(cellSize, _minCellSize, _maxCellSize);

            _gridLayout.cellSize = new Vector2(cellSize, cellSize);
        }

        private void LogMissingSizeWarning()
        {
            if (_hasLoggedMissingSizeWarning)
                return;

            _hasLoggedMissingSizeWarning = true;
            Debug.LogWarning($"{nameof(BoardView)} cannot calculate adaptive cell size because cells root size is not ready. Fallback cell size is used.", this);
        }

        private bool IsCellViewInBounds(int x, int y)
        {
            return _cellViews != null
                && x >= 0
                && x < _cellViews.GetLength(0)
                && y >= 0
                && y < _cellViews.GetLength(1);
        }

        private void HandleCellLeftClicked(CellView cellView)
        {
            OnCellLeftClicked?.Invoke(cellView.X, cellView.Y);
        }

        private void HandleCellRightClicked(CellView cellView)
        {
            OnCellRightClicked?.Invoke(cellView.X, cellView.Y);
        }

        private void DestroyCellView(CellView cellView)
        {
            if (Application.isPlaying)
            {
                Destroy(cellView.gameObject);
                return;
            }

            DestroyImmediate(cellView.gameObject);
        }
    }
}
