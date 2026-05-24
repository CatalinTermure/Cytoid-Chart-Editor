using UnityEngine;
using UnityEngine.UI;

namespace CCE.Charting.Scene
{
    public class ToolSelector : MonoBehaviour
    {
        private ChartingTool _selectedTool;
        public ChartingTool SelectedTool
        {
            get => _selectedTool;
            set
            {
                _selectedTool = value;
                UpdateButtonVisualState();
            }
        }

        [SerializeField] private Button _clickButton;
        [SerializeField] private Button _holdButton;
        [SerializeField] private Button _dragButton;
        [SerializeField] private Button _flickButton;
        [SerializeField] private Button _scanlineButton;
        [SerializeField] private Button _moveButton;

        [SerializeField] private Sprite _holdSprite;
        [SerializeField] private Sprite _longHoldSprite;

        private void SetOrClearSelectedTool(ChartingTool tool)
        {
            if (SelectedTool == tool)
            {
                SelectedTool = ChartingTool.None;
            }
            else
            {
                SelectedTool = tool;
            }
        }

        public void OnClickAddClickNoteButton()
        {
            SetOrClearSelectedTool(ChartingTool.Click);
        }

        public void OnClickAddHoldNoteButton()
        {
            if (SelectedTool == ChartingTool.LongHold)
            {
                SelectedTool = ChartingTool.None;
            }
            else if (SelectedTool == ChartingTool.None)
            {
                SelectedTool = ChartingTool.Hold;
            }
            else
            {
                SelectedTool = ChartingTool.LongHold;
            }
        }

        public void OnClickAddDragNoteButton()
        {
            SetOrClearSelectedTool(ChartingTool.Drag);
        }

        public void OnClickAddFlickNoteButton()
        {
            SetOrClearSelectedTool(ChartingTool.Flick);
        }

        public void OnClickAddScanlineButton()
        {
            SetOrClearSelectedTool(ChartingTool.Scanline);
        }

        public void OnClickAddMoveButton()
        {
            SetOrClearSelectedTool(ChartingTool.Move);
        }

        private void UpdateButtonVisualState()
        {
            Color baseColor = new(0.5f, 0.5f, 0.5f);
            Color selectColor = Color.white;

            _clickButton.image.color = SelectedTool == ChartingTool.Click ? selectColor : baseColor;
            _dragButton.image.color = SelectedTool == ChartingTool.Drag ? selectColor : baseColor;
            _flickButton.image.color = SelectedTool == ChartingTool.Flick ? selectColor : baseColor;
            _scanlineButton.image.color = SelectedTool == ChartingTool.Scanline ? selectColor : baseColor;
            _moveButton.image.color = SelectedTool == ChartingTool.Move ? selectColor : baseColor;

            if (SelectedTool == ChartingTool.Hold || SelectedTool == ChartingTool.LongHold)
            {
                _holdButton.image.color = selectColor;
                _holdButton.image.sprite = SelectedTool == ChartingTool.Hold ? _holdSprite : _longHoldSprite;
            }
            else
            {
                _holdButton.image.color = baseColor;
                _holdButton.image.sprite = _holdSprite;
            }
        }
    }
}
