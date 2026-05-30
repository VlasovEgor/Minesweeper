using System;
using TMPro;
using Saper.Model;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Saper.Views
{
    public sealed class CellView : MonoBehaviour, IPointerClickHandler
    {
        private const string FLAG_LABEL = "F";
        private const string MINE_LABEL = "*";
        
        public event Action<CellView> OnLeftClicked;
        public event Action<CellView> OnRightClicked;

        [SerializeField] private Image _background;
        [SerializeField] private TMP_Text _label;

        [SerializeField] private Color _closedColor = Color.gray;
        [SerializeField] private Color _revealedColor = Color.white;
        [SerializeField] private Color _flaggedColor = Color.yellow;
        [SerializeField] private Color _mineColor = Color.red;

        public int X { get; private set; }
        public int Y { get; private set; }

        public void Initialize(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void Refresh(CellData cell)
        {
            if (!cell.IsRevealed)
            {
                SetVisual(cell.IsFlagged ? _flaggedColor : _closedColor, cell.IsFlagged ? FLAG_LABEL : string.Empty);
                return;
            }

            if (cell.HasMine)
            {
                SetVisual(_mineColor, MINE_LABEL);
                return;
            }

            string label = cell.NeighborMineCount > 0 ? cell.NeighborMineCount.ToString() : string.Empty;
            SetVisual(_revealedColor, label);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            switch (eventData.button)
            {
                case PointerEventData.InputButton.Left:
                    OnLeftClicked?.Invoke(this);
                    return;
                case PointerEventData.InputButton.Right:
                    OnRightClicked?.Invoke(this);
                    break;
            }
        }

        private void OnValidate()
        {
            if (_background == null)
                _background = GetComponent<Image>();

            if (_label == null)
                _label = GetComponentInChildren<TMP_Text>(true);
        }

        private void SetVisual(Color backgroundColor, string label)
        {
            if (_background != null)
                _background.color = backgroundColor;

            if (_label != null)
                _label.text = label;
        }
    }
}
