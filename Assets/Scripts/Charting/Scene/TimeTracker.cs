using System;
using CCE.Audio;
using CCE.Data;

namespace CCE.Charting.Scene
{
    public class TimeTracker : IChartTimeTracker
    {
        private readonly Chart _chart;

        public TimeTracker(Chart chart, IAudioManager audioManager)
        {
            _chart = chart;
            CurrentTick = 0;
            CurrentPageIndex = 0;
            CurrentTime = 0;
            MaxTime = Math.Clamp(audioManager.MaxTime - _chart.MusicOffset, 0, audioManager.MaxTime);
        }

        public double CurrentTime { get; private set; }
        public double MaxTime { get; }
        public int CurrentTick { get; private set; }
        public int CurrentPageIndex { get; private set; }
        public Page CurrentPage => _chart.PageList[CurrentPageIndex];

        public void SetTimeFromAudioTime(double audioTime)
        {
            var chartTime = Math.Clamp(audioTime + _chart.MusicOffset, 0, MaxTime);
            CurrentTick = _chart.GetTickByTime(chartTime);
            CurrentTime = Math.Clamp(chartTime, 0, MaxTime);
            CurrentPageIndex = _chart.GetPageIndexByTick(CurrentTick);
            OnTimeChanged(this);
        }

        public event IChartTimeTracker.TimeChangedDelegate OnTimeChanged = delegate { };
    }
}