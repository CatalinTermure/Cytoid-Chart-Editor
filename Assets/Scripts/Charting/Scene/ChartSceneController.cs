using CCE.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CCE.Charting.Scene
{
    [RequireComponent(typeof(ToolSelector))]
    public class ChartSceneController : MonoBehaviour
    {
        [SerializeField] private GameObject playArea;
        
        private ToolSelector _toolSelector;
        private IPlayAreaRenderer _playAreaRenderer;

        private void Awake()
        {
            _toolSelector = GetComponent<ToolSelector>();
            
            var playAreaRect = new Rect(-12, -5, 24, 10);
            _playAreaRenderer = new PlayAreaRenderer(playArea, playAreaRect);
        }

        private void Start()
        {
            _playAreaRenderer.BeatDivisor = 8;
            _playAreaRenderer.VerticalLineCount = 24;
        }

        private void Update()
        {
            if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
            {
                OnTap();
            }
        }

        private void OnTap()
        {
            var worldPosition = Camera.main.ScreenToWorldPoint(Pointer.current.position.ReadValue());
            Debug.Log($"Mouse Position: {worldPosition}");
        }
    }
}
