using Saper.Config;
using Saper.Presenters;
using Saper.Views;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Saper.Runtime
{
    public sealed class MinesweeperGameRoot : MonoBehaviour
    {
        [SerializeField] private MainMenuView _mainMenuView;
        [SerializeField] private GameplayHudView _gameplayHudView;
        [SerializeField] private PausePopupView _pausePopupView;
        [SerializeField] private EndGamePopupView _endGamePopupView;
        [SerializeField] private BoardView _boardView;

        [SerializeField] private MinesweeperGameConfig _config;

        private BoardPresenter _boardPresenter;
        private TimerPresenter _timerPresenter;
        private PausePresenter _pausePresenter;
        private EndGamePresenter _endGamePresenter;
        private GameFlowPresenter _gameFlowPresenter;

        private void Awake()
        {
            if (!ValidateReferences())
            {
                enabled = false;
                return;
            }

            CreatePresenters();
        }

        private void Update()
        {
            if (_timerPresenter != null)
                _timerPresenter.Tick(Time.deltaTime);

            if (Keyboard.current != null && _gameFlowPresenter != null
                                         && Keyboard.current[_config.RestartKey].wasPressedThisFrame)
            {
                _gameFlowPresenter.Restart();
            }
        }

        private void OnDestroy()
        {
            DisposePresenters();
        }

        private bool ValidateReferences()
        {
            bool isValid = true;

            if (_config == null)
                isValid = LogMissingReference(nameof(_config));

            if (_mainMenuView == null)
                isValid = LogMissingReference(nameof(_mainMenuView));

            if (_gameplayHudView == null)
                isValid = LogMissingReference(nameof(_gameplayHudView));

            if (_pausePopupView == null)
                isValid = LogMissingReference(nameof(_pausePopupView));

            if (_endGamePopupView == null)
                isValid = LogMissingReference(nameof(_endGamePopupView));

            if (_boardView == null)
                isValid = LogMissingReference(nameof(_boardView));

            return isValid;
        }

        private bool LogMissingReference(string fieldName)
        {
            Debug.LogError($"{nameof(MinesweeperGameRoot)} is missing required reference: {fieldName}.", this);
            return false;
        }

        private void CreatePresenters()
        {
            _boardPresenter = new BoardPresenter(_boardView);
            _timerPresenter = new TimerPresenter(_boardPresenter, _gameplayHudView);
            _pausePresenter = new PausePresenter(_gameplayHudView, _pausePopupView, _boardPresenter, _timerPresenter);
            _endGamePresenter = new EndGamePresenter(_boardPresenter, _pausePresenter, _endGamePopupView);
            _gameFlowPresenter = new GameFlowPresenter(
                _mainMenuView,
                _gameplayHudView,
                _boardPresenter,
                _timerPresenter,
                _pausePresenter,
                _endGamePresenter,
                _config);
        }

        private void DisposePresenters()
        {
            _gameFlowPresenter?.Dispose();
            _endGamePresenter?.Dispose();
            _pausePresenter?.Dispose();
            _timerPresenter?.Dispose();
            _boardPresenter?.Dispose();

            _gameFlowPresenter = null;
            _endGamePresenter = null;
            _pausePresenter = null;
            _timerPresenter = null;
            _boardPresenter = null;
        }
    }
}
