using UnityEngine;
using UnityEngine.InputSystem;

namespace CCE.Charting.Scene
{
    [RequireComponent(typeof(ToolSelector))]
    public class ChartSceneController : MonoBehaviour
    {
        private ToolSelector _toolSelector;

        private void Awake()
        {
            _toolSelector = GetComponent<ToolSelector>();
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
