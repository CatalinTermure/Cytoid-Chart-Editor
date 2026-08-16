using System;
using System.Collections.Generic;
using CCE.Audio;
using CCE.Data;
using CCE.Rendering;
using CCE.Rendering.Notes;
using CCE.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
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
        [SerializeField] private TMP_Text timeText;
        [SerializeField] private TMP_Text pageText;
        [SerializeField] private Mesh triangleMesh;
        [SerializeField] private Material triangleMaterial;
        [SerializeField] private Material holdCompletionRingMaterial;
        private readonly List<IChartChangedListener> _chartChangedListeners = new();
        private IAudioManager _audioManager;
        private Chart _chart;
        private IChartToScreenCoordinatesConverter _chartToScreenConverter;
        private DragLineManager _dragLineManager;
        private IEditAreaRenderer _editAreaRenderer;
        private ILevelRenderer _editModeRenderer;
        private HoldCompletionRingManager _holdCompletionRingManager;
        private HoldTriangleManager _holdTriangleManager;
        private NoteSpawner _noteSpawner;
        private ILevelRenderer _playbackRenderer;
        private ScanlineRenderer _scanlineRenderer;
        private IChartTimeTracker _timeTracker;

        private void Awake()
        {
#if UNITY_EDITOR
            if (CurrentChartProvider.CurrentChart == null)
            {
                SceneManager.LoadScene("LevelSelectScene");
                return;
            }
#endif

            var playAreaRect = new Rect(-12, -6, 24, 12);
            _chartToScreenConverter = new ChartToScreenCoordinatesConverter(playAreaRect);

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
            _scanlineRenderer = new ScanlineRenderer(scanline, _chartToScreenConverter);
            _holdTriangleManager = new HoldTriangleManager(triangleMesh, triangleMaterial, _noteSpawner,
                _chartToScreenConverter, _scanlineRenderer);
            _holdCompletionRingManager =
                new HoldCompletionRingManager(quadMesh, holdCompletionRingMaterial, _noteSpawner, Camera.main);
            _playbackRenderer = new PlaybackRenderer(_noteSpawner, _chartToScreenConverter);

            _audioManager = AudioManagerProvider.AudioManager;
            _timeTracker = new TimeTracker(_chart, _audioManager);
            _timeTracker.OnTimeChanged += OnTimeChanged;
        }

        private void Start()
        {
            _editAreaRenderer.VerticalLineCount = EditorConfigProvider.Config.VerticalDivisors;
            _audioManager.Time = _chart.AudioTimeFromChartTime(0);
        }

        private void Update()
        {
            if (Pointer.current.press.wasPressedThisFrame) OnTap();
            _timeTracker.SetTimeFromAudioTime(_audioManager.Time);
        }

        public void OnPlayPauseClick()
        {
            if (_audioManager.IsPlaying)
            {
                _audioManager.Pause();
                _audioManager.Time = _chart.AudioTimeFromChartTime(_chart.SnapTimeToPage(_timeTracker.CurrentTime));
            }
            else
            {
                _audioManager.Play();
            }
        }

        public void OnTimelineValueChanged(float value)
        {
            var chartTime = Mathf.Clamp01(value) * _timeTracker.MaxTime;
            _audioManager.Time = _chart.AudioTimeFromChartTime(_audioManager.IsPlaying
                ? chartTime
                : _chart.SnapTimeToPage(chartTime));
        }

        public void OnPreviousPageButtonClick()
        {
            var currentPageIndex = _timeTracker.CurrentPageIndex;
            var previousPageIndex = Math.Clamp(currentPageIndex - 1, 0, _chart.PageList.Count - 1);

            // During playback, go to 1/8th of a page before the start of the current page
            if (_audioManager.IsPlaying)
            {
                var playbackOffsetTime =
                    (_chart.PageList[previousPageIndex].EndTime - _chart.PageList[previousPageIndex].StartTime) / 8;
                _audioManager.Time =
                    _chart.AudioTimeFromChartTime(
                        _chart.PageList[currentPageIndex].ActualStartTime - playbackOffsetTime);
            }
            else
            {
                _audioManager.Time = _chart.AudioTimeFromChartTime(_chart.PageList[previousPageIndex].ActualStartTime);
            }
        }

        public void OnNextPageButtonClick()
        {
            var currentPageIndex = _timeTracker.CurrentPageIndex;
            var pageIndex = Math.Clamp(currentPageIndex + 1, 0, _chart.PageList.Count - 1);

            _audioManager.Time = _chart.AudioTimeFromChartTime(_chart.PageList[pageIndex].ActualStartTime);
        }

        private void OnTap()
        {
            var worldPosition = Camera.main!.ScreenToWorldPoint(Pointer.current.position.ReadValue());
            var chartPosition = new Vector2(_chartToScreenConverter.ChartXFromScreenX(worldPosition.x),
                _chartToScreenConverter.ChartYFromScreenY(worldPosition.y));
            if (chartPosition.x is > 0.0f and < 1.0f && chartPosition.y is > 0.0f and < 1.0f)
                Debug.Log($"Mouse Position: {worldPosition}");
        }

        private void OnTimeChanged(IChartTimeTracker timeTracker)
        {
            _noteSpawner.UpdateTime(timeTracker.CurrentTime);
            _dragLineManager.Render(timeTracker.CurrentTime);
            _playbackRenderer.Render(timeTracker.CurrentTime);

            var currentPage = timeTracker.CurrentPage;
            var pageProgress = (float)(timeTracker.CurrentTick - currentPage.StartTick) / currentPage.PageSize;
            _scanlineRenderer.UpdateY(_chartToScreenConverter.ScreenYFromChartY(currentPage.ScanLineDirection == 1
                ? pageProgress
                : 1.0f - pageProgress));
            _holdTriangleManager.Render(_timeTracker.CurrentTime);
            _holdCompletionRingManager.Render(_timeTracker.CurrentTime);

            timelineSlider.SetValueWithoutNotify((float)(timeTracker.CurrentTime / timeTracker.MaxTime));
            pageText.text = (timeTracker.CurrentPageIndex + 1).ToString();
            timeText.text = TimestampParser.Serialize(_audioManager.Time);
        }
    }
}