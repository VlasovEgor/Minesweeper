using System;
using Saper.Views;

namespace Saper.Presenters
{
    public sealed class PausePresenter : IDisposable
    {   
        public event Action OnRestartRequested;
        public event Action OnExitToMenuRequested;
        
        private GameplayHudView _hudView;
        private PausePopupView _pausePopupView;

        private BoardPresenter _boardPresenter;
        private TimerPresenter _timerPresenter;

        private bool _isPaused;
        private bool _isPauseAllowed;

        public PausePresenter(GameplayHudView hudView, PausePopupView pausePopupView, BoardPresenter boardPresenter,
            TimerPresenter timerPresenter)
        {
            _hudView = hudView ?? throw new ArgumentNullException(nameof(hudView));
            _pausePopupView = pausePopupView ?? throw new ArgumentNullException(nameof(pausePopupView));
            _boardPresenter = boardPresenter ?? throw new ArgumentNullException(nameof(boardPresenter));
            _timerPresenter = timerPresenter ?? throw new ArgumentNullException(nameof(timerPresenter));

            _hudView.OnPauseClicked += Pause;
            _pausePopupView.OnContinueClicked += Continue;
            _pausePopupView.OnRestartClicked += HandleRestartClicked;
            _pausePopupView.OnExitToMenuClicked += HandleExitToMenuClicked;

            _pausePopupView.SetVisible(false);
            SetPauseAllowed(true);
        }

        public void SetPauseAllowed(bool isAllowed)
        {
            _isPauseAllowed = isAllowed;
            _hudView.SetPauseButtonInteractable(_isPauseAllowed);

            if (!_isPauseAllowed && _isPaused)
                Continue();
        }

        public void Reset()
        {
            _isPaused = false;
            _isPauseAllowed = true;
            _pausePopupView.SetVisible(false);
            _hudView.SetPauseButtonInteractable(true);
        }

        public void Dispose()
        {
            if (_hudView != null)
                _hudView.OnPauseClicked -= Pause;

            if (_pausePopupView != null)
            {
                _pausePopupView.OnContinueClicked -= Continue;
                _pausePopupView.OnRestartClicked -= HandleRestartClicked;
                _pausePopupView.OnExitToMenuClicked -= HandleExitToMenuClicked;
            }

            _hudView = null;
            _pausePopupView = null;
            _boardPresenter = null;
            _timerPresenter = null;
        }

        private void Pause()
        {
            if (!_isPauseAllowed || _isPaused)
                return;

            _isPaused = true;
            _boardPresenter.SetInputEnabled(false);
            _timerPresenter.Pause();
            _pausePopupView.SetVisible(true);
        }

        private void Continue()
        {
            if (!_isPaused)
                return;

            _isPaused = false;
            _pausePopupView.SetVisible(false);
            _timerPresenter.Continue();
            _boardPresenter.SetInputEnabled(true);
        }

        private void HandleRestartClicked()
        {
            ClearPauseState();
            OnRestartRequested?.Invoke();
        }

        private void HandleExitToMenuClicked()
        {
            ClearPauseState();
            OnExitToMenuRequested?.Invoke();
        }

        private void ClearPauseState()
        {
            if (!_isPaused)
                return;

            _isPaused = false;
            _pausePopupView.SetVisible(false);
        }
    }
}
