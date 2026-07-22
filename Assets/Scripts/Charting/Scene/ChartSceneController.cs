using System.Collections.Generic;
using CCE.Audio;
using CCE.Data;
using CCE.Rendering;
using CCE.Rendering.Notes;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CCE.Charting.Scene
{
    [RequireComponent(typeof(ToolSelector))]
    public class ChartSceneController : MonoBehaviour
    {
        [SerializeField] private GameObject linePrefab;
        [SerializeField] private BeatDivisorController beatDivisorController;
        [SerializeField] private NotePrefabs prefabs;
        [SerializeField] private Mesh quadMesh;
        [SerializeField] private Material dragLineMaterial;
        private readonly List<IChartChangedListener> _chartChangedListeners = new();
        private IAudioManager _audioManager;
        private Chart _chart;
        private IChartToScreenCoordinatesConverter _chartToScreenConverter;
        private DragLineManager _dragLineManager;
        private ILevelRenderer _editModeRenderer;
        private NoteSpawner _noteSpawner;
        private IPlayAreaRenderer _playAreaRenderer;
        private ILevelRenderer _playbackRenderer;
        private double CurrentTime => _audioManager.Time + _chart.MusicOffset;

        private void Awake()
        {
            var playAreaRect = new Rect(-12, -6, 24, 12);

            var playAreaRenderer = new PlayAreaRenderer(linePrefab, playAreaRect);
            _playAreaRenderer = playAreaRenderer;
            beatDivisorController.AddListener(playAreaRenderer);

            _chart = CurrentChartProvider.CurrentChart;

            _chartChangedListeners.Add(new NoteTimingCalculator(_chart));
            _chartChangedListeners.Add(new NoteVisualsCalculator(_chart));

            _chartToScreenConverter = new ChartToScreenCoordinatesConverter(playAreaRect);

            var chartObjectPool = new ChartObjectPool(prefabs);
            _noteSpawner = new NoteSpawner(chartObjectPool, CurrentChartProvider.CurrentChart,
                _chartToScreenConverter);
            _dragLineManager = new DragLineManager(quadMesh, dragLineMaterial, _noteSpawner, _chartToScreenConverter);
            _playbackRenderer = new PlaybackRenderer(_noteSpawner, _chartToScreenConverter);

            _audioManager = AudioManagerProvider.AudioManager;
        }

        private void Start()
        {
            _playAreaRenderer.VerticalLineCount = EditorConfigProvider.Config.VerticalDivisors;
            _audioManager.Play();
        }

        private void Update()
        {
            if (Pointer.current.press.wasPressedThisFrame) OnTap();
            OnTimelineChanged(CurrentTime);
        }

        private void OnTap()
        {
            var worldPosition = Camera.main!.ScreenToWorldPoint(Pointer.current.position.ReadValue());
            if (_playAreaRenderer.IsInsidePlayArea(worldPosition)) Debug.Log($"Mouse Position: {worldPosition}");
        }

        private void OnTimelineChanged(double time)
        {
            _noteSpawner.UpdateTime(time);
            _dragLineManager.Render(time);
            _playbackRenderer.Render(time);
        }
    }
}