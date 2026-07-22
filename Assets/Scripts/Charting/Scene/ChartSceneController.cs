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
        private IEditAreaRenderer _editAreaRenderer;
        private ILevelRenderer _editModeRenderer;
        private NoteSpawner _noteSpawner;
        private ILevelRenderer _playbackRenderer;
        private double CurrentTime => _audioManager.Time + _chart.MusicOffset;

        private void Awake()
        {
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
            _playbackRenderer = new PlaybackRenderer(_noteSpawner, _chartToScreenConverter);

            _audioManager = AudioManagerProvider.AudioManager;
        }

        private void Start()
        {
            _editAreaRenderer.VerticalLineCount = EditorConfigProvider.Config.VerticalDivisors;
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
            var chartPosition = new Vector2(_chartToScreenConverter.ChartXFromScreenX(worldPosition.x),
                _chartToScreenConverter.ChartYFromScreenY(worldPosition.y));
            if (chartPosition.x is > 0.0f and < 1.0f && chartPosition.y is > 0.0f and < 1.0f)
                Debug.Log($"Mouse Position: {worldPosition}");
        }

        private void OnTimelineChanged(double time)
        {
            _noteSpawner.UpdateTime(time);
            _dragLineManager.Render(time);
            _playbackRenderer.Render(time);
        }
    }
}