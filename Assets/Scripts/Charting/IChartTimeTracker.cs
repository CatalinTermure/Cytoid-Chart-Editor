using CCE.Data;

namespace CCE.Charting
{
    /// <summary>
    ///     Interface for
    /// </summary>
    public interface IChartTimeTracker
    {
        delegate void TimeChangedDelegate(IChartTimeTracker timeTracker);

        /// <summary>
        ///     The current time of the chart, accounting for offset.
        /// </summary>
        double CurrentTime { get; }

        /// <summary>
        ///     The maximum time of the chart, accounting for offset.
        /// </summary>
        double MaxTime { get; }

        int CurrentTick { get; }
        int CurrentPageIndex { get; }
        Page CurrentPage { get; }

        /// <summary>
        ///     Sets the chart time based on the audio time, taking into account the chart's offset. This notifies listeners.
        /// </summary>
        /// <param name="audioTime"> Time in the audio stream that should be tracked </param>
        void SetTimeFromAudioTime(double audioTime);

        event TimeChangedDelegate OnTimeChanged;
    }
}