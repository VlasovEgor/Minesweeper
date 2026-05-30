using System;
using UnityEngine;
using UnityEngine.UI;

namespace Saper.Views
{
    public sealed class MainMenuView : MonoBehaviour
    {   
        public event Action OnStartClicked;
        
        [SerializeField] private GameObject _root;
        [SerializeField] private Button _startButton;
        
        private void OnEnable()
        {
            if (_startButton != null)
                _startButton.onClick.AddListener(HandleStartClicked);
        }

        private void OnDisable()
        {
            if (_startButton != null)
                _startButton.onClick.RemoveListener(HandleStartClicked);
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

        public void SetStartButtonInteractable(bool isInteractable)
        {
            if (_startButton != null)
                _startButton.interactable = isInteractable;
        }

        private void OnValidate()
        {
            if (_startButton == null)
                _startButton = GetComponentInChildren<Button>(true);
        }

        private void HandleStartClicked()
        {
            OnStartClicked?.Invoke();
        }
    }
}
