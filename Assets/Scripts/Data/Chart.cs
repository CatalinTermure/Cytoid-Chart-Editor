using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace CCE.Data
{
    [SuppressMessage("ReSharper", "UnusedMember.Global",
        Justification = "Newtonsoft.Json uses reflection for ShouldSerialize methods")]
    public class Chart
    {
        [JsonIgnore] public static readonly string[] DefaultFillColors =
        {
            "#35A7FF", "#FF5964", "#39E59E", "#39E59E", "#35A7FF", "#FF5964", "#F2C85A", "#F2C85A", "#35A7FF",
            "#FF5964", "#39E59E", "#39E59E"
        };

        /// <summary>
        ///     Index into the FillColors array by the note type. This is for the color when the
        ///     scanline is going down. To get the color of the note when the scanline is going up, add
        ///     1 to the value.
        /// </summary>
        public static readonly int[] ColorIndexByNoteType = { 0, 4, 6, 2, 2, 8, 10, 10 };

        [JsonProperty("display_background")] public bool? DisplayBackground;

        [JsonProperty("display_boundaries")] public bool? DisplayBoundaries;

        /// <summary>
        ///     Fill color override for notes. The array goes like this:
        ///     <list>
        ///         <item> 0 = Click down </item>
        ///         <item> 1 = Click up </item>
        ///         <item> 2 = Drag down </item>
        ///         <item> 3 = Drag up </item>
        ///         <item> 4 = Hold down </item>
        ///         <item> 5 = Hold up </item>
        ///         <item> 6 = Long hold down </item>
        ///         <item> 7 = Long hold up </item>
        ///         <item> 8 = Flick down </item>
        ///         <item> 9 = Flick up </item>
        ///         <item> 10 = CDrag down </item>
        ///         <item> 11 = CDrag up </item>
        ///     </list>
        /// </summary>
        [JsonProperty("fill_colors")] public List<string> FillColors =
            new(12) { null, null, null, null, null, null, null, null, null, null, null, null };

        [JsonProperty("format_version")] public int FormatVersion;
        [JsonProperty("horizontal_margin")] public int? HorizontalMargin;
        [JsonIgnore] [NonSerialized] public ChartMetadata Metadata;
        [JsonProperty("music_offset")] public double MusicOffset;
        [JsonProperty("note_list")] public List<Note> NoteList = new();
        [JsonProperty("opacity")] public double Opacity = 1.0;
        [JsonProperty("event_order_list")] public List<EventBatch> OrderedEventBatches = new();

        [JsonProperty("page_list")] public List<Page> PageList = new();

        [JsonProperty("ring_color")] public string RingColor;

        [JsonProperty("size")] public double Size = 1.0;

        [JsonProperty("skip_music_on_completion")]
        public bool? SkipMusicOnCompletion;

        [JsonProperty("tempo_list")] public List<Tempo> TempoList = new();

        /// <summary>
        ///     Duration of a beat in ticks
        /// </summary>
        [JsonProperty("time_base")] public int TimeBase = 480;

        [JsonProperty("vertical_margin")] public int? VerticalMargin;

        /// <summary>
        ///     Gets the index of the page that contains the given tick. If the tick is on the boundary between two pages, the
        ///     index of the second page is returned.
        /// </summary>
        public int GetPageIndexByTick(int tick)
        {
            if (tick < 0) return 0;
            if (tick >= PageList[^1].EndTick) return PageList.Count - 1;
            return PageList.FindLastIndex(p => p.ActualStartTick <= tick && p.EndTick >= tick);
        }

        public int GetTickByTime(double time)
        {
            if (time < 0) return 0;
            if (time >= PageList[^1].EndTime) return PageList[^1].EndTick;
            var currentTempo = TempoList[GetTempoIndexByTime(time)];
            return currentTempo.Tick + (int)Math.Round((time - currentTempo.Time) * 1000000 /
                currentTempo.Value * TimeBase);
        }

        public double SnapTimeToPage(double time)
        {
            var pageIndex = GetPageIndexByTick(GetTickByTime(time));
            return PageList[pageIndex].ActualStartTime;
        }

        public double AudioTimeFromChartTime(double chartTime)
        {
            return chartTime - MusicOffset;
        }

        public bool ShouldSerializeSize()
        {
            return Math.Abs(Size - 1.0) > 0.001;
        }

        public bool ShouldSerializeOpacity()
        {
            return Math.Abs(Opacity - 1.0) > 0.001;
        }

        public bool ShouldSerializeRingColor()
        {
            return !string.IsNullOrEmpty(RingColor);
        }

        public bool ShouldSerializeFillColors()
        {
            return !FillColors.TrueForAll(string.IsNullOrEmpty);
        }

        /// <summary>
        ///     Gets the index of the tempo that contains the given time. If the time is on the boundary between two tempos,
        ///     the index of the second tempo is returned.
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        private int GetTempoIndexByTime(double time)
        {
            return TempoList.FindLastIndex(t => t.Time <= time);
        }
    }
}