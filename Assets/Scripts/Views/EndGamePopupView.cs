using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Saper.Views
{
    public sealed class EndGamePopupView : MonoBehaviour
    {
        private const string WIN_RESULT_TEXT = "WIN";
        private const string LOSE_RESULT_TEXT = "LOSE";
        
        public event Action OnRestartClicked;
        public event Action OnExitToMenuClicked;

        [SerializeField] private GameObject _root;
        [SerializeField] private TMP_Text _resultLabel;

        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _exitToMenuButton;

        private void OnEnable()
        {
            if (_restartButton != null)
                _restartButton.onClick.AddListener(HandleRestartClicked);

            if (_exitToMenuButton != null)
                _exitToMenuButton.onClick.AddListener(HandleExitToMenuClicked);
        }

        private void OnDisable()
        {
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

        public void ShowWin()
        {
            SetResultText(WIN_RESULT_TEXT);
            SetVisible(true);
        }

        public void ShowLose()
        {
            SetResultText(LOSE_RESULT_TEXT);
            SetVisible(true);
        }

        private void SetResultText(string text)
        {
            if (_resultLabel != null)
                _resultLabel.text = text;
        }

        public void SetButtonsInteractable(bool isInteractable)
        {
            if (_restartButton != null)
                _restartButton.interactable = isInteractable;

            if (_exitToMenuButton != null)
                _exitToMenuButton.interactable = isInteractable;
        }

        private void OnValidate()
        {
            if (_resultLabel == null)
                _resultLabel = GetComponentInChildren<TMP_Text>(true);

            if (_restartButton != null && _exitToMenuButton != null)
                return;

            Button[] buttons = GetComponentsInChildren<Button>(true);

            if (buttons.Length != 2)
                return;

            _restartButton ??= buttons[0];
            _exitToMenuButton ??= buttons[1];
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
