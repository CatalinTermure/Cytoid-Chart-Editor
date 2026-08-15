using System.Collections.Generic;
using CCE.Data;
using CCE.Rendering.Notes;
using UnityEngine;
using UnityEngine.Rendering;

namespace CCE.Rendering
{
    /// <summary>
    ///     Manages batched GPU-instanced rendering of hold triangles for hold notes.
    ///     Renders a triangle connecting the hold note's position to the scanline endpoints.
    /// </summary>
    public class HoldTriangleManager
    {
        private const float BaseTriangleZ = 1.0f;
        private const float DefaultAlpha = 0.2f;
        private static readonly int ColorProp = Shader.PropertyToID("_Color");
        private static readonly int TilingProps = Shader.PropertyToID("_TilingProps");
        private readonly INoteProvider _noteProvider;
        private readonly MaterialPropertyBlock _props;
        private readonly IScanlineYProvider _scanlineYProvider;
        private readonly float _screenLeftX;
        private readonly float _screenRightX;

        private readonly float _tilingScale;
        private readonly Material _triangleMaterial;

        private readonly Mesh _triangleMesh;

        public HoldTriangleManager(Mesh triangleMesh, Material triangleMaterial, INoteProvider noteProvider,
            IChartToScreenCoordinatesConverter chartToScreenConverter, IScanlineYProvider scanlineYProvider)
        {
            _triangleMesh = triangleMesh;
            _triangleMaterial = triangleMaterial;
            _noteProvider = noteProvider;
            _props = new MaterialPropertyBlock();
            _scanlineYProvider = scanlineYProvider;

            var screenWidth = chartToScreenConverter.AspectRatio * chartToScreenConverter.ScreenSize;
            var screenMiddle = chartToScreenConverter.ScreenXFromChartX(0.5);
            _screenLeftX = screenMiddle - screenWidth / 2;
            _screenRightX = screenMiddle + screenWidth / 2;
            _tilingScale = 50.0f / Mathf.Max(chartToScreenConverter.ScreenSize, 0.001f);
        }

        private Matrix4x4 CalculateTriangleMatrix(float noteX, float noteY, float scanlineY)
        {
            var matrix = new Matrix4x4();
            matrix.SetColumn(0, -new Vector4(noteX - _screenLeftX, noteY - scanlineY, 0.0f, 0.0f));
            matrix.SetColumn(1, -new Vector4(_screenRightX - noteX, scanlineY - noteY, 0.0f, 0.0f));
            matrix.SetColumn(2, new Vector4(0.0f, 0.0f, 0.0f, 0.0f));
            matrix.SetColumn(3, new Vector4(noteX, noteY, BaseTriangleZ, 1.0f));
            return matrix;
        }

        /// <summary>
        ///     Renders hold triangles for all active hold notes at the specified time.
        /// </summary>
        public void Render(double time)
        {
            if (_triangleMaterial == null || _triangleMesh == null) return;

            var scanlineY = _scanlineYProvider.GetScanlineY();

            var holdNotes = _noteProvider.GetHoldNotes();
            var longHoldNotes = _noteProvider.GetLongHoldNotes();
            if (holdNotes.Count == 0 && longHoldNotes.Count == 0) return;

            var matrices = new List<Matrix4x4>();
            var colors = new List<Vector4>();
            var tilingProps = new List<Vector4>();

            foreach (var holdNote in holdNotes)
                ProcessHoldNote(time, scanlineY, holdNote, matrices, colors, tilingProps);

            foreach (var longHoldNote in _noteProvider.GetLongHoldNotes())
                ProcessHoldNote(time, scanlineY, longHoldNote, matrices, colors, tilingProps);

            if (matrices.Count == 0) return;

            _props.Clear();
            _props.SetVectorArray(ColorProp, colors.ToArray());
            _props.SetVectorArray(TilingProps, tilingProps.ToArray());

            Graphics.DrawMeshInstanced(_triangleMesh, 0, _triangleMaterial, matrices.ToArray(),
                matrices.Count, _props,
                ShadowCastingMode.Off,
                /* receiveShadows= */ false,
                /* layer= */ 0);
        }

        private void ProcessHoldNote<T>(double time, float scanlineY, T holdNote, List<Matrix4x4> matrices,
            List<Vector4> colors,
            List<Vector4> tilingProps)
        {
            if (holdNote == null) return;

            double startTime, endTime;
            float x, y;

            switch (holdNote)
            {
                case HoldNoteInfo h:
                    (startTime, endTime, x, y) = (h.StartTime, h.EndTime, h.X, h.Y);
                    break;
                case LongHoldNoteInfo l:
                    (startTime, endTime, x, y) = (l.StartTime, l.EndTime, l.X, l.Y);
                    break;
                default:
                    return;
            }

            if (time < startTime || time > endTime) return;

            var triangleColor = new Color(1, 1, 1, DefaultAlpha);
            var matrix = CalculateTriangleMatrix(x, y, scanlineY);

            matrices.Add(matrix);
            colors.Add(new Vector4(triangleColor.r, triangleColor.g, triangleColor.b, triangleColor.a));
            tilingProps.Add(new Vector4(_tilingScale, _tilingScale, 0.0f, 0.0f));
        }
    }
}