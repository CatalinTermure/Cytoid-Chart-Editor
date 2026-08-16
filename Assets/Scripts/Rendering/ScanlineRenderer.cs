using CCE.Data;
using UnityEngine;

namespace CCE.Rendering
{
    public class ScanlineRenderer : IScanlineYProvider
    {
        private readonly GameObject _scanline;

        public ScanlineRenderer(GameObject scanlinePrefab,
            IChartToScreenCoordinatesConverter chartToScreenCoordinatesConverter)
        {
            Vector2 initialPosition = new(chartToScreenCoordinatesConverter.ScreenXFromChartX(0.5),
                chartToScreenCoordinatesConverter.ScreenYFromChartY(0));
            _scanline = Object.Instantiate(scanlinePrefab, initialPosition, Quaternion.identity);
            var lineRenderer = _scanline.GetComponent<LineRenderer>();
            var screenWidth = chartToScreenCoordinatesConverter.AspectRatio *
                              chartToScreenCoordinatesConverter.ScreenSize;
            lineRenderer.positionCount = 2;
            // TODO: Make the width accurate with Cytoid
            lineRenderer.startWidth = lineRenderer.endWidth = 0.1f;
            lineRenderer.SetPosition(0, new Vector3(-screenWidth / 2, 0, 0));
            lineRenderer.SetPosition(1, new Vector3(screenWidth / 2, 0, 0));
        }

        public float GetScanlineY()
        {
            return _scanline.transform.position.y;
        }

        public void UpdateY(float y)
        {
            var scanlinePosition = _scanline.transform.position;
            scanlinePosition.y = y;
            _scanline.transform.position = scanlinePosition;
        }
    }
}