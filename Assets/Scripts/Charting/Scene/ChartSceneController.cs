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
        private IPlayAreaRenderer _playAreaRenderer;

        private ToolSelector _toolSelector;

        private void Awake()
        {
            _toolSelector = GetComponent<ToolSelector>();

            var playAreaRect = new Rect(-12, -6, 24, 12);
            _playAreaRenderer = new PlayAreaRenderer(linePrefab, playAreaRect);
        }

        private void Start()
        {
            _playAreaRenderer.BeatDivisor = 8;
            _playAreaRenderer.VerticalLineCount = EditorConfigProvider.Config.VerticalDivisors;
        }

        private void Update()
        {
            if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame) OnTap();
        }

        private void OnTap()
        {
            var worldPosition = Camera.main.ScreenToWorldPoint(Pointer.current.position.ReadValue());
            Debug.Log($"Mouse Position: {worldPosition}");
        }
    }
}