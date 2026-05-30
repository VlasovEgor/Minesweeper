using System;
using Saper.Views;

namespace Saper.Presenters
{
    public sealed class TimerPresenter : IDisposable
    {
        private BoardPresenter _boardPresenter;
        private GameplayHudView _hudView;

        private float _elapsedSeconds;

        private bool _isRunning;
        private bool _isPaused;
        private bool _isCompleted;

        public TimerPresenter(BoardPresenter boardPresenter, GameplayHudView hudView)
        {
            _boardPresenter = boardPresenter ?? throw new ArgumentNullException(nameof(boardPresenter));
            _hudView = hudView ?? throw new ArgumentNullException(nameof(hudView));

            _boardPresenter.OnFirstCellRevealed += HandleFirstCellRevealed;
            _boardPresenter.OnWon += HandleCompleted;
            _boardPresenter.OnLost += HandleCompleted;

            _hudView.SetTimer(0f);
        }

        public void Reset()
        {
            _elapsedSeconds = 0f;
            _isRunning = false;
            _isPaused = false;
            _isCompleted = false;

            _hudView.SetTimer(0f);
        }

        public void Tick(float deltaTime)
        {
            if (!_isRunning || _isPaused || _isCompleted || deltaTime <= 0f)
                return;

            _elapsedSeconds += deltaTime;
            _hudView.SetTimer(_elapsedSeconds);
        }

        public void Pause()
        {
            if (!_isCompleted)
                _isPaused = true;
        }

        public void Continue()
        {
            if (!_isCompleted)
                _isPaused = false;
        }

        public void Dispose()
        {
            if (_boardPresenter == null)
                return;

            _boardPresenter.OnFirstCellRevealed -= HandleFirstCellRevealed;
            _boardPresenter.OnWon -= HandleCompleted;
            _boardPresenter.OnLost -= HandleCompleted;
            _boardPresenter = null;
            _hudView = null;
        }

        private void HandleFirstCellRevealed()
        {
            if (_isCompleted || _isRunning)
                return;

            _isRunning = true;
            _isPaused = false;
        }

        private void HandleCompleted()
        {
            _isCompleted = true;
            Stop();
        }

        private void Stop()
        {
            _isRunning = false;
            _isPaused = false;
        }
    }
}
