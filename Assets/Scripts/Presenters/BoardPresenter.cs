using System;
using Saper.Model;
using Saper.Views;

namespace Saper.Presenters
{
    public sealed class BoardPresenter : IDisposable
    {   
        public event Action OnFirstCellRevealed;
        public event Action OnWon;
        public event Action OnLost;
        
        private BoardView _boardView;
        private MinesweeperBoard _board;

        private bool _inputEnabled;
        private bool _isCompleted;

        public BoardPresenter(BoardView boardView)
        {
            _boardView = boardView ?? throw new ArgumentNullException(nameof(boardView));
            _boardView.OnCellLeftClicked += HandleCellLeftClicked;
            _boardView.OnCellRightClicked += HandleCellRightClicked;
        }

        public void Initialize(MinesweeperBoard board)
        {
            _board = board ?? throw new ArgumentNullException(nameof(board));
            _inputEnabled = true;
            _isCompleted = false;

            _boardView.Build(_board);
        }

        public void SetInputEnabled(bool isEnabled)
        {
            _inputEnabled = isEnabled;
        }

        public void Refresh()
        {
            if (_board == null)
                return;

            _boardView.Refresh(_board);
        }

        public void Dispose()
        {
            if (_boardView == null)
                return;

            _boardView.OnCellLeftClicked -= HandleCellLeftClicked;
            _boardView.OnCellRightClicked -= HandleCellRightClicked;
            _boardView = null;
        }

        private void HandleCellLeftClicked(int x, int y)
        {
            if (!CanHandleInput())
                return;

            bool wasStarted = _board.HasStarted;
            CellRevealResult result = _board.RevealCell(x, y);

            switch (result)
            {
                case CellRevealResult.Revealed:
                {
                    _boardView.Refresh(_board);

                    if (!wasStarted)
                        OnFirstCellRevealed?.Invoke();

                    if (_board.HasWon)
                    {
                        Complete();
                        OnWon?.Invoke();
                    }

                    return;
                }
                case CellRevealResult.MineHit:
                {
                    _board.RevealAllMines();
                    _boardView.Refresh(_board);
                    Complete();
                    OnLost?.Invoke();
                    break;
                }
            }
        }

        private void HandleCellRightClicked(int x, int y)
        {
            if (!CanHandleInput())
                return;

            bool changed = _board.ToggleFlag(x, y);

            if (!changed)
                return;

            CellData cell = _board.GetCell(x, y);

            if (cell != null)
                _boardView.RefreshCell(cell);
        }

        private bool CanHandleInput()
        {
            return _inputEnabled && _board != null && !_isCompleted;
        }

        private void Complete()
        {
            _isCompleted = true;
            _inputEnabled = false;
        }
    }
}
