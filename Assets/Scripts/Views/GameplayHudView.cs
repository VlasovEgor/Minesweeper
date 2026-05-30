using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Saper.Views
{
    public sealed class GameplayHudView : MonoBehaviour
    {   
        public event Action OnPauseClicked; 
        
        [SerializeField] private TMP_Text _timerLabel;
        [SerializeField] private Button _pauseButton;
        [SerializeField] private GameObject _root;

        public void SetVisible(bool isVisible)
        {
            if (_root != null)
            {
                _root.SetActive(isVisible);
                return;
            }

            gameObject.SetActive(isVisible);
        }

        public void SetTimer(float seconds)
        {
            if (_timerLabel == null)
                return;

            int totalSeconds = Mathf.Max(0, Mathf.FloorToInt(seconds));
            int minutes = totalSeconds / 60;
            int secondsPart = totalSeconds % 60;

            _timerLabel.text = $"{minutes:00}:{secondsPart:00}";
        }

        public void SetPauseButtonInteractable(bool isInteractable)
        {
            if (_pauseButton != null)
                _pauseButton.interactable = isInteractable;
        }

        private void OnEnable()
        {
            if (_pauseButton != null)
                _pauseButton.onClick.AddListener(HandlePauseClicked);
        }

        private void OnDisable()
        {
            if (_pauseButton != null)
                _pauseButton.onClick.RemoveListener(HandlePauseClicked);
        }

        private void OnValidate()
        {
            if (_pauseButton == null)
                _pauseButton = GetComponentInChildren<Button>(true);

            if (_timerLabel == null)
                _timerLabel = GetComponentInChildren<TMP_Text>(true);
        }

        private void HandlePauseClicked()
        {
            OnPauseClicked?.Invoke();
        }
    }
}
