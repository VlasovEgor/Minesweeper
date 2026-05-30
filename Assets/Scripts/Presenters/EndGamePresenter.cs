using System;
using Saper.Views;

namespace Saper.Presenters
{
    public sealed class EndGamePresenter : IDisposable
    {   
        public event Action OnRestartRequested;
        public event Action OnExitToMenuRequested;
        
        private BoardPresenter _boardPresenter;
        private PausePresenter _pausePresenter;

        private EndGamePopupView _endGamePopupView;

        private bool _isCompleted;

        public EndGamePresenter(BoardPresenter boardPresenter, PausePresenter pausePresenter, EndGamePopupView endGamePopupView)
        {
            _boardPresenter = boardPresenter ?? throw new ArgumentNullException(nameof(boardPresenter));
            _pausePresenter = pausePresenter ?? throw new ArgumentNullException(nameof(pausePresenter));
            _endGamePopupView = endGamePopupView ?? throw new ArgumentNullException(nameof(endGamePopupView));

            _boardPresenter.OnWon += HandleWon;
            _boardPresenter.OnLost += HandleLost;
            _endGamePopupView.OnRestartClicked += HandleRestartClicked;
            _endGamePopupView.OnExitToMenuClicked += HandleExitToMenuClicked;

            _endGamePopupView.SetVisible(false);
        }

        public void Reset()
        {
            _isCompleted = false;
            _endGamePopupView.SetVisible(false);
        }

        public void Dispose()
        {
            if (_boardPresenter != null)
            {
                _boardPresenter.OnWon -= HandleWon;
                _boardPresenter.OnLost -= HandleLost;
            }

            if (_endGamePopupView != null)
            {
                _endGamePopupView.OnRestartClicked -= HandleRestartClicked;
                _endGamePopupView.OnExitToMenuClicked -= HandleExitToMenuClicked;
            }

            _boardPresenter = null;
            _pausePresenter = null;
            _endGamePopupView = null;
        }

        private void HandleWon()
        {
            if (_isCompleted)
                return;

            _isCompleted = true;
            _pausePresenter.SetPauseAllowed(false);
            _endGamePopupView.ShowWin();
        }

        private void HandleLost()
        {
            if (_isCompleted)
                return;

            _isCompleted = true;
            _pausePresenter.SetPauseAllowed(false);
            _endGamePopupView.ShowLose();
        }

        private void HandleRestartClicked()
        {
            OnRestartRequested?.Invoke();
        }

        private void HandleExitToMenuClicked()
        {
            OnExitToMenuRequested?.Invoke();
        }
    }
}
