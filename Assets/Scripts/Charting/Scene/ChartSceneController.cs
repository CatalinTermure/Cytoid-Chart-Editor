using System.Collections.Generic;
using CCE.Audio;
using CCE.Data;
using CCE.Rendering;
using CCE.Rendering.Notes;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CCE.Charting.Scene
{
    [RequireComponent(typeof(ToolSelector))]
    public class ChartSceneController : MonoBehaviour
    {
        [SerializeField] private GameObject scanline;
        [SerializeField] private GameObject linePrefab;
        [SerializeField] private BeatDivisorController beatDivisorController;
        [SerializeField] private NotePrefabs prefabs;
        [SerializeField] private Mesh quadMesh;
        [SerializeField] private Material dragLineMaterial;
        [SerializeField] private Slider timelineSlider;
        private readonly List<IChartChangedListener> _chartChangedListeners = new();
        private IAudioManager _audioManager;
        private Chart _chart;
        private IChartToScreenCoordinatesConverter _chartToScreenConverter;
        private DragLineManager _dragLineManager;
        private IEditAreaRenderer _editAreaRenderer;
        private ILevelRenderer _editModeRenderer;
        private NoteSpawner _noteSpawner;
        private ILevelRenderer _playbackRenderer;

        /// <summary>
        ///     The current time in the chart, accounting for offset.
        /// </summary>
        private double CurrentTime
        {
            get => _audioManager.Time + _chart.MusicOffset;
            set
            {
                if (value < _chart.MusicOffset) value = _chart.MusicOffset;
                _audioManager.Time = value - _chart.MusicOffset;
            }
        }

        private void Awake()
        {
            var playAreaRect = new Rect(-12, -6, 24, 12);
            _chartToScreenConverter = new ChartToScreenCoordinatesConverter(playAreaRect);

            scanline.transform.position = new Vector3(_chartToScreenConverter.ScreenXFromChartX(0.5f),
                _chartToScreenConverter.ScreenYFromChartY(0.5f), 0);
            scanline.transform.localScale = new Vector3(playAreaRect.width, 1, 1);

            var editAreaRenderer = new EditAreaRenderer(linePrefab, _chartToScreenConverter);
            _editAreaRenderer = editAreaRenderer;
            beatDivisorController.AddListener(editAreaRenderer);

            _chart = CurrentChartProvider.CurrentChart;

            _chartChangedListeners.Add(new NoteTimingCalculator(_chart));
            _chartChangedListeners.Add(new NoteVisualsCalculator(_chart));

            var chartObjectPool = new ChartObjectPool(prefabs);
            _noteSpawner = new NoteSpawner(chartObjectPool, CurrentChartProvider.CurrentChart,
                _chartToScreenConverter);
            _dragLineManager = new DragLineManager(quadMesh, dragLineMaterial, _noteSpawner, _chartToScreenConverter);
            _playbackRenderer = new PlaybackRenderer(_noteSpawner, _chartToScreenConverter);

            _audioManager = AudioManagerProvider.AudioManager;
        }

        private void Start()
        {
            _editAreaRenderer.VerticalLineCount = EditorConfigProvider.Config.VerticalDivisors;
            _audioManager.Time = 0;
        }

        private void Update()
        {
            if (Pointer.current.press.wasPressedThisFrame) OnTap();
            OnTimeChanged(CurrentTime);
        }

        public void OnPlayPauseClick()
        {
            if (_audioManager.IsPlaying)
                _audioManager.Pause();
            else
                _audioManager.Play();
        }

        public void OnTimelineValueChanged(float value)
        {
            var time = Mathf.Clamp01(value) * _audioManager.MaxTime;
            CurrentTime = _audioManager.IsPlaying ? time : SnapTimeToPage(time);
        }

        private void OnTap()
        {
            var worldPosition = Camera.main!.ScreenToWorldPoint(Pointer.current.position.ReadValue());
            var chartPosition = new Vector2(_chartToScreenConverter.ChartXFromScreenX(worldPosition.x),
                _chartToScreenConverter.ChartYFromScreenY(worldPosition.y));
            if (chartPosition.x is > 0.0f and < 1.0f && chartPosition.y is > 0.0f and < 1.0f)
                Debug.Log($"Mouse Position: {worldPosition}");
        }

        private void OnTimeChanged(double time)
        {
            _noteSpawner.UpdateTime(time);
            _dragLineManager.Render(time);
            _playbackRenderer.Render(time);

            var tick = GetTickByTime(time);
            var currentPage = _chart.PageList[GetPageIndexByTick(tick)];
            var pageProgress = (float)(tick - currentPage.ActualStartTick) / currentPage.PageSize;
            scanline.transform.position = new Vector3(
                scanline.transform.position.x,
                _chartToScreenConverter.ScreenYFromChartY(currentPage.ScanLineDirection == 1
                    ? pageProgress
                    : 1.0f - pageProgress));

            timelineSlider.SetValueWithoutNotify((float)(time / _audioManager.MaxTime));
        }

        private int GetPageIndexByTick(int tick)
        {
            if (tick < 0) return 0;
            if (tick >= _chart.PageList[^1].EndTick) return _chart.PageList.Count - 1;
            return _chart.PageList.FindIndex(p => p.ActualStartTick <= tick && p.EndTick >= tick);
        }

        private int GetTempoIndexByTime(double time)
        {
            return _chart.TempoList.FindLastIndex(t => t.Time <= time);
        }

        private int GetTickByTime(double time)
        {
            var currentTempo = _chart.TempoList[GetTempoIndexByTime(time)];
            return currentTempo.Tick + (int)((time - currentTempo.Time) * 1000000 /
                currentTempo.Value * _chart.TimeBase);
        }

        private double SnapTimeToPage(double time)
        {
            var pageIndex = GetPageIndexByTick(GetTickByTime(time));
            return _chart.PageList[pageIndex].ActualStartTime;
        }
    }
}