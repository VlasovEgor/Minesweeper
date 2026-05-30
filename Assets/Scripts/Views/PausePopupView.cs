using System;
using UnityEngine;
using UnityEngine.UI;

namespace Saper.Views
{
    public sealed class PausePopupView : MonoBehaviour
    {   
        public event Action OnContinueClicked;
        public event Action OnRestartClicked;
        public event Action OnExitToMenuClicked;
        
        [SerializeField] private GameObject _root;

        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _exitToMenuButton;

        private void OnEnable()
        {
            if (_continueButton != null)
                _continueButton.onClick.AddListener(HandleContinueClicked);

            if (_restartButton != null)
                _restartButton.onClick.AddListener(HandleRestartClicked);

            if (_exitToMenuButton != null)
                _exitToMenuButton.onClick.AddListener(HandleExitToMenuClicked);
        }

        private void OnDisable()
        {
            if (_continueButton != null)
                _continueButton.onClick.RemoveListener(HandleContinueClicked);

            if (_restartButton != null)
                _restartButton.onClick.RemoveListener(HandleRestartClicked);

            if (_exitToMenuButton != null)
                _exitToMenuButton.onClick.RemoveListener(HandleExitToMenuClicked);
        }

        public void SetVisible(bool isVisible)
        {
            if (_root != null)
            {
                _root.SetActive(isVisible);
                return;
            }

            gameObject.SetActive(isVisible);
        }

        public void SetButtonsInteractable(bool isInteractable)
        {
            if (_continueButton != null)
                _continueButton.interactable = isInteractable;

            if (_restartButton != null)
                _restartButton.interactable = isInteractable;

            if (_exitToMenuButton != null)
                _exitToMenuButton.interactable = isInteractable;
        }

        private void OnValidate()
        {
            if (_continueButton != null && _restartButton != null && _exitToMenuButton != null)
                return;

            Button[] buttons = GetComponentsInChildren<Button>(true);

            if (buttons.Length != 3)
                return;

            _continueButton ??= buttons[0];
            _restartButton ??= buttons[1];
            _exitToMenuButton ??= buttons[2];
        }

        private void HandleContinueClicked()
        {
            OnContinueClicked?.Invoke();
        }

        private void HandleRestartClicked()
        {
            OnRestartClicked?.Invoke();
        }

        private void HandleExitToMenuClicked()
        {
            OnExitToMenuClicked?.Invoke();
        }
    }
}
