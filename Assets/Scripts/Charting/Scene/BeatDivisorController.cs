using System;
using System.Collections.Generic;
using System.Linq;
using CCE.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CCE.Charting.Scene
{
    public class BeatDivisorController : MonoBehaviour
    {
        [SerializeField] private TMP_InputField beatDivisorText;
        [SerializeField] private Slider beatDivisorSlider;

        private readonly int[] _allowedDivisorsSlider = { 1, 2, 3, 4, 6, 8, 12, 16 };
        private readonly List<IBeatDivisorChangedListener> _listeners = new();

        public void AddListener(IBeatDivisorChangedListener listener)
        {
            _listeners.Add(listener);
        }

        private void OnBeatDivisorChanged(int divisor)
        {
            foreach (var listener in _listeners) listener.OnBeatDivisorChanged(divisor);

            beatDivisorText.SetTextWithoutNotify(divisor.ToString());
            beatDivisorSlider.SetValueWithoutNotify(Math.Clamp(divisor, 0.0f, 16.0f));
        }

        public void OnBeatDivisorChangedSlider(float divisor)
        {
            var selectedDivisor = _allowedDivisorsSlider.Last(d => d <= (int)divisor);

            OnBeatDivisorChanged(selectedDivisor);
        }

        public void OnBeatDivisorChangedString(string divisor)
        {
            var divisorValue = int.Parse(divisor);
            if (divisorValue < 1) divisorValue = 1;
            if (divisorValue > 64) divisorValue = 64;

            OnBeatDivisorChanged(divisorValue);
        }
    }
}