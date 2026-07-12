using UnityEngine;

namespace CCE.Rendering
{
    public class PlayAreaRenderer : IPlayAreaRenderer
    {
        private readonly Rect _playAreaRect;
        private readonly LineRenderer _lineRenderer;
        private int _beatDivisor;
        private int _verticalLineCount;

        public PlayAreaRenderer(GameObject playArea, Rect playAreaRect)
        {
            _playAreaRect = playAreaRect;

            _beatDivisor = 8;
            _verticalLineCount = 24;

            _lineRenderer = playArea.GetComponent<LineRenderer>();
            _lineRenderer.loop = false;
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
                _verticalLineCount = value;
                Render();
            }
        }

        private void Render()
        {
            _lineRenderer.positionCount = 2 * _verticalLineCount + 2 * (_beatDivisor + 1);
            var positions = new Vector3[_lineRenderer.positionCount];
            for (var i = 0; i < _verticalLineCount; i++)
            {
                var x = _playAreaRect.xMin + i * _playAreaRect.width / _verticalLineCount;
                positions[2 * i] = new Vector3(x, _playAreaRect.yMin);
                positions[2 * i + 1] = new Vector3(x, _playAreaRect.yMax);
            }

            var arrayOffset = _verticalLineCount * 2;
            for (var i = 0; i <= _beatDivisor; i++)
            {
                var y = _playAreaRect.yMin + i * _playAreaRect.height / _beatDivisor;
                positions[arrayOffset + 2 * i] = new Vector3(_playAreaRect.xMin, y);
                positions[arrayOffset + 2 * i + 1] = new Vector3(_playAreaRect.xMax, y);
            }

            _lineRenderer.SetPositions(positions);
        }
    }
}