using CCE.Data;
using CCE.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CCE.Charting.Scene
{
    [RequireComponent(typeof(ToolSelector))]
    public class ChartSceneController : MonoBehaviour
    {
        [SerializeField] private GameObject linePrefab;
        [SerializeField] private BeatDivisorController beatDivisorController;
        private IPlayAreaRenderer _playAreaRenderer;

        private void Awake()
        {
            var playAreaRect = new Rect(-12, -6, 24, 12);
            var playAreaRenderer = new PlayAreaRenderer(linePrefab, playAreaRect);
            beatDivisorController.AddListener(playAreaRenderer);
            _playAreaRenderer = playAreaRenderer;
        }

        private void Start()
        {
            _playAreaRenderer.VerticalLineCount = EditorConfigProvider.Config.VerticalDivisors;
        }

        private void Update()
        {
            if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame) OnTap();
        }

        private void OnTap()
        {
            var worldPosition = Camera.main.ScreenToWorldPoint(Pointer.current.position.ReadValue());
            if (_playAreaRenderer.IsInsidePlayArea(worldPosition)) Debug.Log($"Mouse Position: {worldPosition}");
        }
    }
}