using CCE.Audio;
using CCE.Charting;
using CCE.Data;
using CCE.Rendering;
using CCE.Rendering.Notes;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CCE.Storyboard
{
    public class StoryboardSceneController : MonoBehaviour
    {
        [SerializeField] private NotePrefabs notePrefabs;
        [SerializeField] private Mesh quadMesh;
        [SerializeField] private Material dragLineMaterial;
        [SerializeField] private GameObject scanlinePrefab;
        [SerializeField] private Slider timeSlider;
        [SerializeField] private Mesh triangleMesh;
        [SerializeField] private Material triangleMaterial;
        [SerializeField] private Material holdCompletionRingMaterial;

        private IAudioManager _audioManager;
        private Chart _chart;
        private ChartObjectPool _chartObjectPool16X9;
        private ChartObjectPool _chartObjectPool4X3;
        private IChartToScreenCoordinatesConverter _chartToScreenCoordinatesConverter16X9;
        private IChartToScreenCoordinatesConverter _chartToScreenCoordinatesConverter4X3;
        private DragLineManager _dragLineManager16X9;
        private DragLineManager _dragLineManager4X3;
        private HoldCompletionRingManager _holdCompletionRingManager16X9;
        private HoldCompletionRingManager _holdCompletionRingManager4X3;
        private HoldTriangleManager _holdTriangleManager16X9;
        private HoldTriangleManager _holdTriangleManager4X3;
        private NoteSpawner _noteSpawner16X9;
        private NoteSpawner _noteSpawner4X3;
        private NoteTimingCalculator _noteTimingCalculator;
        private NoteVisualsCalculator _noteVisualsCalculator;
        private PlaybackRenderer _playbackRenderer16X9;
        private PlaybackRenderer _playbackRenderer4X3;
        private ScanlineRenderer _scanlineRenderer16X9;
        private ScanlineRenderer _scanlineRenderer4X3;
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

            _chartToScreenCoordinatesConverter16X9 =
                new ChartToScreenCoordinatesConverter(GetScreenRect(new Vector2(3.5f, 0), 16.0f / 9.0f, 5.0f));
            _chartToScreenCoordinatesConverter4X3 =
                new ChartToScreenCoordinatesConverter(GetScreenRect(new Vector2(-5f, 0), 4.0f / 3.0f, 5.0f));
            _chart = CurrentChartProvider.CurrentChart;
            _noteTimingCalculator = new NoteTimingCalculator(_chart);
            _noteVisualsCalculator = new NoteVisualsCalculator(_chart);
            _chartObjectPool16X9 = new ChartObjectPool(notePrefabs);
            _chartObjectPool4X3 = new ChartObjectPool(notePrefabs);
            _noteSpawner16X9 = new NoteSpawner(_chartObjectPool16X9, _chart, _chartToScreenCoordinatesConverter16X9);
            _noteSpawner4X3 = new NoteSpawner(_chartObjectPool4X3, _chart, _chartToScreenCoordinatesConverter4X3);
            _playbackRenderer16X9 = new PlaybackRenderer(_noteSpawner16X9, _chartToScreenCoordinatesConverter16X9);
            _playbackRenderer4X3 = new PlaybackRenderer(_noteSpawner4X3, _chartToScreenCoordinatesConverter4X3);
            _dragLineManager16X9 = new DragLineManager(quadMesh, dragLineMaterial, _noteSpawner16X9,
                _chartToScreenCoordinatesConverter16X9);
            _dragLineManager4X3 = new DragLineManager(quadMesh, dragLineMaterial, _noteSpawner4X3,
                _chartToScreenCoordinatesConverter4X3);
            _scanlineRenderer16X9 =
                new ScanlineRenderer(scanlinePrefab, _chartToScreenCoordinatesConverter16X9);
            _scanlineRenderer4X3 = new ScanlineRenderer(scanlinePrefab, _chartToScreenCoordinatesConverter4X3);
            _holdTriangleManager16X9 =
                new HoldTriangleManager(triangleMesh, triangleMaterial, _noteSpawner16X9,
                    _chartToScreenCoordinatesConverter16X9, _scanlineRenderer16X9);
            _holdTriangleManager4X3 =
                new HoldTriangleManager(triangleMesh, triangleMaterial, _noteSpawner4X3,
                    _chartToScreenCoordinatesConverter4X3, _scanlineRenderer4X3);
            _holdCompletionRingManager16X9 =
                new HoldCompletionRingManager(quadMesh, holdCompletionRingMaterial, _noteSpawner16X9, Camera.main);
            _holdCompletionRingManager4X3 =
                new HoldCompletionRingManager(quadMesh, holdCompletionRingMaterial, _noteSpawner4X3, Camera.main);
            _audioManager = AudioManagerProvider.AudioManager;
            _timeTracker = new TimeTracker(_chart, _audioManager);
        }

        private void Update()
        {
            _timeTracker.SetTimeFromAudioTime(_audioManager.Time);
            var time = _timeTracker.CurrentTime;
            _noteSpawner16X9.UpdateTime(time);
            _playbackRenderer16X9.Render(time);
            _noteSpawner4X3.UpdateTime(time);
            _playbackRenderer4X3.Render(time);
            _dragLineManager16X9.Render(time);
            _dragLineManager4X3.Render(time);

            var currentPage = _timeTracker.CurrentPage;
            var pageProgress = (float)(_timeTracker.CurrentTick - currentPage.StartTick) / currentPage.PageSize;
            _scanlineRenderer16X9.UpdateY(_chartToScreenCoordinatesConverter16X9.ScreenYFromChartY(
                currentPage.ScanLineDirection == 1
                    ? pageProgress
                    : 1.0f - pageProgress));
            _scanlineRenderer4X3.UpdateY(_chartToScreenCoordinatesConverter4X3.ScreenYFromChartY(
                currentPage.ScanLineDirection == 1
                    ? pageProgress
                    : 1.0f - pageProgress));

            _holdTriangleManager4X3.Render(time);
            _holdTriangleManager16X9.Render(time);
            _holdCompletionRingManager4X3.Render(time);
            _holdCompletionRingManager16X9.Render(time);
            if (_audioManager.IsPlaying) timeSlider.SetValueWithoutNotify((float)(time / _audioManager.MaxTime));
        }

        public void TogglePlayPause()
        {
            if (_audioManager.IsPlaying)
                _audioManager.Pause();
            else
                _audioManager.Play();
        }

        public void SetTime(float timePercentage)
        {
            var time = timePercentage * _timeTracker.MaxTime;
            _audioManager.Time = _chart.AudioTimeFromChartTime(time);
        }

        private Rect GetScreenRect(Vector2 center, float aspectRatio, float height)
        {
            var width = aspectRatio * height;
            var x = center.x - width / 2.0f;
            var y = center.y - height / 2.0f;
            return new Rect(x, y, width, height);
        }
    }
}