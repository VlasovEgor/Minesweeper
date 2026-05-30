using System;
using Saper.Config;
using Saper.Model;
using Saper.Views;

namespace Saper.Presenters
{
    public sealed class GameFlowPresenter : IDisposable
    {
        private MainMenuView _mainMenuView;
        private GameplayHudView _gameplayHudView;

        private BoardPresenter _boardPresenter;
        private TimerPresenter _timerPresenter;
        private PausePresenter _pausePresenter;
        private EndGamePresenter _endGamePresenter;

        private MinesweeperGameConfig _config;

        private MinesweeperGameState _state;

        public GameFlowPresenter(MainMenuView mainMenuView, GameplayHudView gameplayHudView, BoardPresenter boardPresenter,
            TimerPresenter timerPresenter, PausePresenter pausePresenter, EndGamePresenter endGamePresenter,
            MinesweeperGameConfig config)
        {
            _mainMenuView = mainMenuView ?? throw new ArgumentNullException(nameof(mainMenuView));
            _gameplayHudView = gameplayHudView ?? throw new ArgumentNullException(nameof(gameplayHudView));
            _boardPresenter = boardPresenter ?? throw new ArgumentNullException(nameof(boardPresenter));
            _timerPresenter = timerPresenter ?? throw new ArgumentNullException(nameof(timerPresenter));
            _pausePresenter = pausePresenter ?? throw new ArgumentNullException(nameof(pausePresenter));
            _endGamePresenter = endGamePresenter ?? throw new ArgumentNullException(nameof(endGamePresenter));
            _config = config ?? throw new ArgumentNullException(nameof(config));

            _mainMenuView.OnStartClicked += StartGame;
            _pausePresenter.OnRestartRequested += Restart;
            _pausePresenter.OnExitToMenuRequested += ShowMainMenu;
            _endGamePresenter.OnRestartRequested += Restart;
            _endGamePresenter.OnExitToMenuRequested += ShowMainMenu;
            _boardPresenter.OnFirstCellRevealed += HandleFirstCellRevealed;
            _boardPresenter.OnWon += HandleWon;
            _boardPresenter.OnLost += HandleLost;

            ShowMainMenu();
        }

        public void Restart()
        {
            if (_state == MinesweeperGameState.MainMenu)
                return;

            StartGame();
        }

        public void Dispose()
        {
            if (_mainMenuView != null)
                _mainMenuView.OnStartClicked -= StartGame;

            if (_pausePresenter != null)
            {
                _pausePresenter.OnRestartRequested -= Restart;
                _pausePresenter.OnExitToMenuRequested -= ShowMainMenu;
            }

            if (_endGamePresenter != null)
            {
                _endGamePresenter.OnRestartRequested -= Restart;
                _endGamePresenter.OnExitToMenuRequested -= ShowMainMenu;
            }

            if (_boardPresenter != null)
            {
                _boardPresenter.OnFirstCellRevealed -= HandleFirstCellRevealed;
                _boardPresenter.OnWon -= HandleWon;
                _boardPresenter.OnLost -= HandleLost;
            }

            _mainMenuView = null;
            _gameplayHudView = null;
            _boardPresenter = null;
            _timerPresenter = null;
            _pausePresenter = null;
            _endGamePresenter = null;
            _config = null;
        }

        private void ShowMainMenu()
        {
            _state = MinesweeperGameState.MainMenu;
            _mainMenuView.SetVisible(true);
            _gameplayHudView.SetVisible(false);
            ResetSessionState();
            _boardPresenter.SetInputEnabled(false);
            _mainMenuView.SetStartButtonInteractable(true);
        }

        private void StartGame()
        {
            MinesweeperBoard board = new MinesweeperBoard(_config.Width, _config.Height, _config.MinesCount);

            _boardPresenter.Initialize(board);
            ResetSessionState();
            _pausePresenter.SetPauseAllowed(true);
            _gameplayHudView.SetVisible(true);
            _mainMenuView.SetVisible(false);
            _state = MinesweeperGameState.Ready;
        }

        private void ResetSessionState()
        {
            _timerPresenter.Reset();
            _pausePresenter.Reset();
            _endGamePresenter.Reset();
        }

        private void HandleFirstCellRevealed()
        {
            if (_state == MinesweeperGameState.Ready)
                _state = MinesweeperGameState.Playing;
        }

        private void HandleWon()
        {
            _state = MinesweeperGameState.Won;
        }

        private void HandleLost()
        {
            _state = MinesweeperGameState.Lost;
        }
    }
}
