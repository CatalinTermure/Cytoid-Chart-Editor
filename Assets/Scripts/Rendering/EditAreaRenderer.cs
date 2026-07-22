using System.Collections.Generic;
using CCE.Data;
using UnityEngine;

namespace CCE.Rendering
{
    public class EditAreaRenderer : IEditAreaRenderer, IBeatDivisorChangedListener
    {
        // The width of the line in the line prefab
        private const float LineWidth = 0.1f;
        private readonly IChartToScreenCoordinatesConverter _chartToScreenConverter;
        private readonly GameObject _editAreaParent;
        private readonly GameObject _linePrefab;
        private readonly List<GameObject> _lines = new();
        private int _beatDivisor;
        private int _verticalLineCount;

        public EditAreaRenderer(GameObject linePrefab,
            IChartToScreenCoordinatesConverter chartToScreenCoordinatesConverter)
        {
            _chartToScreenConverter = chartToScreenCoordinatesConverter;
            _linePrefab = linePrefab;

            _beatDivisor = 8;
            _verticalLineCount = 24;
            _editAreaParent = new GameObject("EditArea")
            {
                transform =
                {
                    position = Vector3.zero,
                    localScale = Vector3.one
                }
            };
        }

        public void OnBeatDivisorChanged(int beatDivisor)
        {
            _beatDivisor = beatDivisor;
            Render();
        }

        public int VerticalLineCount
        {
            set
            {
                if (value < 2)
                {
                    value = 2;
                    Debug.LogWarning("Vertical line count must be at least 2");
                }

                _verticalLineCount = value;
                Render();
            }
        }

        private void Render()
        {
            foreach (var line in _lines) Object.Destroy(line);

            _lines.Clear();

            for (var i = 0; i < _verticalLineCount; i++)
            {
                var x = _chartToScreenConverter.ScreenXFromChartX(1.0f * i / (_verticalLineCount - 1));
                var y = _chartToScreenConverter.ScreenYFromChartY(0.5f);
                var line = Object.Instantiate(_linePrefab, new Vector2(x, y),
                    Quaternion.Euler(0, 0, 90), _editAreaParent.transform);
                // + LineWidth / 2 so that the corners of the lines touch
                var lineLength = _chartToScreenConverter.ScreenYFromChartY(1.0f) -
                    _chartToScreenConverter.ScreenYFromChartY(0.0f) + LineWidth / 2;
                line.transform.localScale = new Vector3(lineLength, 1, 1);
                _lines.Add(line);
            }

            for (var i = 0; i <= _beatDivisor; i++)
            {
                var x = _chartToScreenConverter.ScreenXFromChartX(0.5f);
                var y = _chartToScreenConverter.ScreenYFromChartY(1.0f * i / _beatDivisor);
                var line = Object.Instantiate(_linePrefab, new Vector2(x, y),
                    Quaternion.identity, _editAreaParent.transform);
                // + LineWidth / 2 so that the corners of the lines touch
                var lineLength = _chartToScreenConverter.ScreenXFromChartX(1.0f) -
                    _chartToScreenConverter.ScreenXFromChartX(0.0f) + LineWidth / 2;
                line.transform.localScale = new Vector3(lineLength, 1, 1);
                _lines.Add(line);
            }
        }
    }
}