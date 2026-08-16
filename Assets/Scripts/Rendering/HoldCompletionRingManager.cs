using System;
using System.Collections.Generic;
using CCE.Rendering.Notes;
using UnityEngine;
using UnityEngine.Rendering;

namespace CCE.Rendering
{
    /// <summary>
    ///     Manages batched GPU-instanced rendering of radial completion rings for hold notes.
    ///     Renders a ring that starts empty at hold note StartTime and fills itself radially until hold note EndTime.
    /// </summary>
    public class HoldCompletionRingManager : IDisposable
    {
        private const float BaseRingZ = 0.0f;
        private static readonly int ColorProp = Shader.PropertyToID("_Color");
        private static readonly int FillProps = Shader.PropertyToID("_FillProps");
        private readonly CommandBuffer _commandBuffer;
        private readonly INoteProvider _noteProvider;
        private readonly MaterialPropertyBlock _props;
        private readonly Mesh _quadMesh;
        private readonly Material _ringMaterial;

        private readonly Camera _targetCamera;
        private bool _commandBufferAttached;

        public HoldCompletionRingManager(Mesh quadMesh, Material ringMaterial, INoteProvider noteProvider,
            Camera targetCamera)
        {
            _quadMesh = quadMesh;
            _ringMaterial = ringMaterial;
            _noteProvider = noteProvider;
            _props = new MaterialPropertyBlock();

            _targetCamera = targetCamera;
            _commandBuffer = new CommandBuffer { name = "Hold Completion Rings" };
        }

        /// <summary>
        ///     Call when this manager is no longer needed (e.g. scene teardown) to detach and release the buffer.
        /// </summary>
        public void Dispose()
        {
            DetachIfNeeded();
            _commandBuffer.Release();
        }

        private static Matrix4x4 CalculateRingMatrix(float noteX, float noteY, float noteSize)
        {
            return Matrix4x4.TRS(new Vector3(noteX, noteY, BaseRingZ), Quaternion.identity,
                new Vector3(1.75f * noteSize, 1.75f * noteSize, 1.0f));
        }

        /// <summary>
        ///     Rebuilds and (re)schedules completion ring draws for all active hold notes at the specified time.
        ///     Safe to call every frame/Update — the command buffer is cleared and re-recorded each call.
        /// </summary>
        public void Render(double time)
        {
            var holdNotes = _noteProvider.GetHoldNotes();
            var longHoldNotes = _noteProvider.GetLongHoldNotes();

            _commandBuffer.Clear();

            if (holdNotes.Count == 0 && longHoldNotes.Count == 0)
            {
                DetachIfNeeded();
                return;
            }

            var matrices = new List<Matrix4x4>();
            var colors = new List<Vector4>();
            var fillProperties = new List<Vector4>();

            foreach (var holdNote in holdNotes)
                ProcessHoldNote(time, holdNote, matrices, colors, fillProperties);

            foreach (var longHoldNote in longHoldNotes)
                ProcessHoldNote(time, longHoldNote, matrices, colors, fillProperties);

            if (matrices.Count == 0)
            {
                DetachIfNeeded();
                return;
            }

            _props.Clear();
            _props.SetVectorArray(ColorProp, colors.ToArray());
            _props.SetVectorArray(FillProps, fillProperties.ToArray());

            // Record the instanced draw into the command buffer instead of issuing it directly.
            // Matrix4x4[] overload is required for CommandBuffer.DrawMeshInstanced.
            _commandBuffer.DrawMeshInstanced(_quadMesh, 0, _ringMaterial, 0,
                matrices.ToArray(), matrices.Count, _props);

            AttachIfNeeded();
        }

        private void AttachIfNeeded()
        {
            if (_commandBufferAttached || _targetCamera == null) return;
            // Always render these on top
            _targetCamera.AddCommandBuffer(CameraEvent.AfterForwardAlpha, _commandBuffer);
            _commandBufferAttached = true;
        }

        private void DetachIfNeeded()
        {
            if (!_commandBufferAttached || _targetCamera == null) return;
            _targetCamera.RemoveCommandBuffer(CameraEvent.AfterForwardAlpha, _commandBuffer);
            _commandBufferAttached = false;
        }

        private void ProcessHoldNote<T>(double time, T holdNote, List<Matrix4x4> matrices,
            List<Vector4> colors,
            List<Vector4> fillProperties)
        {
            double startTime, endTime;
            Color color;
            float x, y, size, opacity;

            switch (holdNote)
            {
                case HoldNoteInfo h:
                    (startTime, endTime, x, y, size, color, opacity) = (h.StartTime, h.EndTime, h.X, h.Y, h.Size,
                        h.NoteFill.color, h.Opacity);
                    break;
                case LongHoldNoteInfo l:
                    (startTime, endTime, x, y, size, color, opacity) = (l.StartTime, l.EndTime, l.X, l.Y, l.Size,
                        l.NoteFill.color, l.Opacity);
                    break;
                default:
                    return;
            }

            if (time < startTime || time > endTime) return;

            var fillAmount = Mathf.Clamp01((float)((time - startTime) / (endTime - startTime)));
            if (fillAmount <= 0.0f) return;

            var matrix = CalculateRingMatrix(x, y, size);
            var alpha = opacity;
            var ringColor = new Vector4(color.r, color.g, color.b, alpha);

            matrices.Add(matrix);
            colors.Add(ringColor);
            fillProperties.Add(new Vector4(fillAmount, 0.0f, 0.0f, 0.0f));
        }
    }
}