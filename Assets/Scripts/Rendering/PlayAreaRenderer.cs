using System.Collections.Generic;
using UnityEngine;

namespace CCE.Rendering
{
    public class PlayAreaRenderer : IPlayAreaRenderer
    {
        // The width of the line in the line prefab
        private const float LineWidth = 0.1f;
        private readonly GameObject _linePrefab;
        private readonly List<GameObject> _lines = new();
        private readonly GameObject _playAreaParent;
        private readonly Rect _playAreaRect;
        private int _beatDivisor;
        private int _verticalLineCount;

        public PlayAreaRenderer(GameObject linePrefab, Rect playAreaRect)
        {
            _playAreaRect = playAreaRect;
            _linePrefab = linePrefab;

            _beatDivisor = 8;
            _verticalLineCount = 24;
            _playAreaParent = new GameObject("PlayArea")
            {
                transform =
                {
                    position = Vector3.zero,
                    localScale = Vector3.one
                }
            };
        }

        public bool IsInsidePlayArea(Vector2 position)
        {
            return _playAreaRect.Contains(position);
        }

        public int BeatDivisor
        {
            get => _beatDivisor;
            set
            {
                _beatDivisor = value;
                Render();
            }
        }

        public int VerticalLineCount
        {
            get => _verticalLineCount;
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

        private void InstantiateLine(Vector2 position, float length, Quaternion rotation)
        {
            _lines.Add(Object.Instantiate(_linePrefab, position, rotation, _playAreaParent.transform));
            _lines[^1].transform.localScale = new Vector3(length, 1, 1);
        }

        private void Render()
        {
            foreach (var line in _lines) Object.Destroy(line);

            _lines.Clear();

            for (var i = 0; i < _verticalLineCount; i++)
            {
                var x = _playAreaRect.x + _playAreaRect.width * i / (_verticalLineCount - 1);
                var y = _playAreaRect.y + _playAreaRect.height / 2;
                // + LineWidth / 2 so that the corners of the lines touch
                InstantiateLine(new Vector2(x, y), _playAreaRect.height + LineWidth / 2, Quaternion.Euler(0, 0, 90));
            }

            for (var i = 0; i <= _beatDivisor; i++)
            {
                var x = _playAreaRect.x + _playAreaRect.width / 2;
                var y = _playAreaRect.y + _playAreaRect.height * i / _beatDivisor;
                // + LineWidth / 2 so that the corners of the lines touch
                InstantiateLine(new Vector2(x, y), _playAreaRect.width + LineWidth / 2, Quaternion.identity);
            }
        }
    }
}