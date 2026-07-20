using System;
using System.Collections.Generic;
using CCE.Data;
using CCE.Rendering.Notes;
using UnityEngine;

namespace CCE.Rendering
{
    /// <summary>
    ///     Manages the creation and destruction of notes.
    /// </summary>
    public class NoteSpawner : INoteProvider
    {
        private const float LONG_HOLD_BODY_SIZE = 4.0f;
        private const int MAX_SORTING_ORDER = 32767;
        private readonly List<CDragHeadNoteInfo> _cDragHeadNotes;
        private readonly Chart _chart;
        private readonly ChartObjectPool _chartObjectPool;

        private readonly IChartToScreenCoordinatesConverter _chartToScreenConverter;
        private readonly List<ClickNoteInfo> _clickNotes;
        private readonly List<DragChildNoteInfo> _dragChildNotes;
        private readonly List<DragHeadNoteInfo> _dragHeadNotes;
        private readonly List<FlickNoteInfo> _flickNotes;

        private readonly List<HoldNoteInfo> _holdNotes;
        private readonly List<LongHoldNoteInfo> _longHoldNotes;

        // How much the chart is scaled down from the original Cytoid full-screen size
        private readonly float _scalingRatio;

        // The last sorting order used when spawning notes, to ensure correct ordering of notes
        private int _lastSortingOrder = MAX_SORTING_ORDER;

        public NoteSpawner(ChartObjectPool chartObjectPool, Chart chart,
            IChartToScreenCoordinatesConverter chartToScreenConverter)
        {
            _chartObjectPool = chartObjectPool;
            _chart = chart;
            _clickNotes = new List<ClickNoteInfo>();
            _holdNotes = new List<HoldNoteInfo>();
            _longHoldNotes = new List<LongHoldNoteInfo>();
            _flickNotes = new List<FlickNoteInfo>();
            _dragHeadNotes = new List<DragHeadNoteInfo>();
            _cDragHeadNotes = new List<CDragHeadNoteInfo>();
            _dragChildNotes = new List<DragChildNoteInfo>();
            _chartToScreenConverter = chartToScreenConverter;
            _scalingRatio = _chartToScreenConverter.ScreenSize / 10.0f;
        }

        public List<ClickNoteInfo> GetClickNotes()
        {
            return _clickNotes;
        }

        public List<HoldNoteInfo> GetHoldNotes()
        {
            return _holdNotes;
        }

        public List<LongHoldNoteInfo> GetLongHoldNotes()
        {
            return _longHoldNotes;
        }

        public List<FlickNoteInfo> GetFlickNotes()
        {
            return _flickNotes;
        }

        public List<DragHeadNoteInfo> GetDragHeadNotes()
        {
            return _dragHeadNotes;
        }

        public List<CDragHeadNoteInfo> GetCDragHeadNotes()
        {
            return _cDragHeadNotes;
        }

        public List<DragChildNoteInfo> GetDragChildNotes()
        {
            return _dragChildNotes;
        }

        /// <summary>
        ///     Updates all the notes on screen to what should be displayed at a specific time.
        ///     Much slower than <see cref="UpdateTimeIncremental" />, but works regardless of the
        ///     value of the time parameter.
        /// </summary>
        public void UpdateTime(double time)
        {
            ClearNotes();
            _lastSortingOrder = MAX_SORTING_ORDER;

            foreach (var note in _chart.NoteList)
            {
                var noteEndTime = note.Time;
                switch (note.Type)
                {
                    case (int)NoteType.Hold or (int)NoteType.LongHold:
                        noteEndTime += note.HoldTime;
                        break;
                    case (int)NoteType.DragHead or (int)NoteType.CDragHead:
                        noteEndTime = GetDragChain(note)[^1].Time;
                        break;
                }

                if (time < note.Time - note.ApproachTime || time > noteEndTime) continue;

                var noteObject = _chartObjectPool.GetNote((NoteType)note.Type);
                PopulateNoteInfo(noteObject, note);
                noteObject.SetActive(true);
            }
        }

        /// <summary>
        ///     Incrementally updates the notes on screen to what should be displayed at a specific
        ///     time. This is much faster than <see cref="UpdateTime" /> for values of time that are
        ///     close to the previous update's time.
        /// </summary>
        public void UpdateTimeIncremental(double time)
        {
            throw new NotImplementedException();
        }

        private List<Note> GetDragChain(Note headNote)
        {
            List<Note> dragChain = new() { headNote };
            var currentNote = headNote;
            while (currentNote.NextID != -1)
            {
                currentNote = _chart.NoteList[currentNote.NextID];
                dragChain.Add(currentNote);
            }

            return dragChain;
        }

        private void PopulateNoteInfo(GameObject noteObject, Note note)
        {
            switch (note.Type)
            {
                case (int)NoteType.Flick:
                    InitializeFlickNoteInfo(noteObject, note);
                    break;
                case (int)NoteType.DragChild or (int)NoteType.CDragChild:
                    InitializeDragChildNoteInfo(noteObject, note);
                    break;
                case (int)NoteType.Hold:
                    InitializeHoldNoteInfo(noteObject, note);
                    break;
                case (int)NoteType.LongHold:
                    InitializeLongHoldNoteInfo(noteObject, note);
                    break;
                case (int)NoteType.DragHead:
                    InitializeDragHeadNoteInfo(noteObject, note);
                    break;
                case (int)NoteType.CDragHead:
                    InitializeCDragHeadNoteInfo(noteObject, note);
                    break;
                default:
                    InitializeClickNoteInfo(noteObject, note);
                    break;
            }

            _lastSortingOrder -= 3;
        }

        private void InitializeClickNoteInfo(GameObject noteObject, Note note)
        {
            var clickNoteInfo = noteObject.GetComponent<ClickNoteInfo>();
            clickNoteInfo.IntroTime = note.Time - note.ApproachTime;
            clickNoteInfo.Time = note.Time;
            clickNoteInfo.Size = (float)note.ActualSize * _chartToScreenConverter.ClickNoteSize;
            clickNoteInfo.Opacity = (float)note.ActualOpacity;
            clickNoteInfo.X = _chartToScreenConverter.ScreenXFromChartX(note.X);
            clickNoteInfo.Y = _chartToScreenConverter.ScreenYFromChartY(note.Y);
            clickNoteInfo.NoteFill.color = note.ActualFillColor.WithAlpha(0.0f);
            clickNoteInfo.NoteFill.sortingOrder = _lastSortingOrder - 1;
            clickNoteInfo.NoteRing.color = note.ActualRingColor.WithAlpha(0.0f);
            clickNoteInfo.NoteRing.sortingOrder = _lastSortingOrder;
            _clickNotes.Add(clickNoteInfo);
        }

        private void InitializeCDragHeadNoteInfo(GameObject noteObject, Note note)
        {
            var cdragHeadNoteInfo = noteObject.GetComponent<CDragHeadNoteInfo>();
            cdragHeadNoteInfo.IntroTime = note.Time - note.ApproachTime;
            cdragHeadNoteInfo.StartTime = note.Time;
            var noteIndex = note.ID;
            while (_chart.NoteList[noteIndex].NextID != -1) noteIndex = _chart.NoteList[noteIndex].NextID;

            cdragHeadNoteInfo.EndTime = _chart.NoteList[noteIndex].Time;
            cdragHeadNoteInfo.Size = (float)note.ActualSize * _chartToScreenConverter.CDragHeadNoteSize;
            cdragHeadNoteInfo.Opacity = (float)note.ActualOpacity;
            cdragHeadNoteInfo.DragPath = GetDragPath(note);
            cdragHeadNoteInfo.NoteFill.color = note.ActualFillColor.WithAlpha(0.0f);
            cdragHeadNoteInfo.NoteFill.sortingOrder = _lastSortingOrder - 1;
            cdragHeadNoteInfo.NoteRing.color = note.ActualRingColor.WithAlpha(0.0f);
            cdragHeadNoteInfo.NoteRing.sortingOrder = _lastSortingOrder - 2;
            cdragHeadNoteInfo.NoteArrow.color = note.ActualRingColor.WithAlpha(0.0f);
            cdragHeadNoteInfo.NoteArrow.sortingOrder = _lastSortingOrder;
            _cDragHeadNotes.Add(cdragHeadNoteInfo);
        }

        private void InitializeDragHeadNoteInfo(GameObject noteObject, Note note)
        {
            var dragHeadNoteInfo = noteObject.GetComponent<DragHeadNoteInfo>();
            dragHeadNoteInfo.IntroTime = note.Time - note.ApproachTime;
            dragHeadNoteInfo.StartTime = note.Time;
            var noteIndex = note.ID;
            while (_chart.NoteList[noteIndex].NextID != -1) noteIndex = _chart.NoteList[noteIndex].NextID;

            dragHeadNoteInfo.EndTime = _chart.NoteList[noteIndex].Time;
            dragHeadNoteInfo.Size = (float)note.ActualSize * _chartToScreenConverter.DragHeadNoteSize;
            dragHeadNoteInfo.Opacity = (float)note.ActualOpacity;
            dragHeadNoteInfo.DragPath = GetDragPath(note);
            dragHeadNoteInfo.NoteRing.color = note.ActualRingColor.WithAlpha(0.0f);
            dragHeadNoteInfo.NoteRing.sortingOrder = _lastSortingOrder - 1;
            dragHeadNoteInfo.NoteFill.color = note.ActualFillColor.WithAlpha(0.0f);
            dragHeadNoteInfo.NoteFill.sortingOrder = _lastSortingOrder;
            _dragHeadNotes.Add(dragHeadNoteInfo);
        }

        private void InitializeLongHoldNoteInfo(GameObject noteObject, Note note)
        {
            var longHoldNoteInfo = noteObject.GetComponent<LongHoldNoteInfo>();
            longHoldNoteInfo.IntroTime = note.Time - note.ApproachTime;
            longHoldNoteInfo.StartTime = note.Time;
            longHoldNoteInfo.EndTime = note.Time + note.HoldTime;
            longHoldNoteInfo.Size = (float)note.ActualSize * _chartToScreenConverter.LongHoldNoteSize;
            longHoldNoteInfo.Opacity = (float)note.ActualOpacity;
            longHoldNoteInfo.X = _chartToScreenConverter.ScreenXFromChartX(note.X);
            longHoldNoteInfo.Y = _chartToScreenConverter.ScreenYFromChartY(note.Y);
            longHoldNoteInfo.NoteFill.color = note.ActualFillColor.WithAlpha(0.0f);
            longHoldNoteInfo.NoteFill.sortingOrder = _lastSortingOrder - 1;
            longHoldNoteInfo.NoteRing.color = note.ActualRingColor.WithAlpha(0.0f);
            longHoldNoteInfo.NoteRing.sortingOrder = _lastSortingOrder;
            longHoldNoteInfo.NoteBodyBackgroundTop.color = Color.white.WithAlpha(0.0f);
            longHoldNoteInfo.NoteBodyBackgroundTop.size = new Vector3(1.0f,
                _chartToScreenConverter.ScreenSize * LONG_HOLD_BODY_SIZE / _scalingRatio);
            longHoldNoteInfo.NoteBodyBackgroundTop.sortingOrder = _lastSortingOrder - 1;
            longHoldNoteInfo.NoteBodyBackgroundBottom.color = Color.white.WithAlpha(0.0f);
            longHoldNoteInfo.NoteBodyBackgroundBottom.size = new Vector3(1.0f,
                _chartToScreenConverter.ScreenSize * LONG_HOLD_BODY_SIZE / _scalingRatio);
            longHoldNoteInfo.NoteBodyBackgroundBottom.sortingOrder = _lastSortingOrder - 1;
            longHoldNoteInfo.NoteCompletedBodyTop.color = note.ActualFillColor;
            longHoldNoteInfo.NoteCompletedBodyTop.size = new Vector3(0.0f, 0.0f);
            longHoldNoteInfo.NoteCompletedBodyTop.sortingOrder = _lastSortingOrder;
            longHoldNoteInfo.NoteCompletedBodyBottom.color = note.ActualFillColor;
            longHoldNoteInfo.NoteCompletedBodyBottom.size = new Vector3(0.0f, 0.0f);
            longHoldNoteInfo.NoteCompletedBodyBottom.sortingOrder = _lastSortingOrder;
            longHoldNoteInfo.NoteBodyTransform.localScale = new Vector2(0, _scalingRatio);
            longHoldNoteInfo.SpriteMask.frontSortingOrder = _lastSortingOrder;
            longHoldNoteInfo.SpriteMask.backSortingOrder = _lastSortingOrder - 1;
            _longHoldNotes.Add(longHoldNoteInfo);
        }

        private void InitializeHoldNoteInfo(GameObject noteObject, Note note)
        {
            var holdNoteInfo = noteObject.GetComponent<HoldNoteInfo>();
            var page = _chart.PageList[note.PageIndex];
            holdNoteInfo.IntroTime = note.Time - note.ApproachTime;
            holdNoteInfo.StartTime = note.Time;
            holdNoteInfo.EndTime = note.Time + note.HoldTime;
            holdNoteInfo.Size = (float)note.ActualSize * _chartToScreenConverter.HoldNoteSize;
            holdNoteInfo.Opacity = (float)note.ActualOpacity;
            holdNoteInfo.X = _chartToScreenConverter.ScreenXFromChartX(note.X);
            holdNoteInfo.Y = _chartToScreenConverter.ScreenYFromChartY(note.Y);
            holdNoteInfo.NoteFill.color = note.ActualFillColor.WithAlpha(0.0f);
            holdNoteInfo.NoteFill.sortingOrder = _lastSortingOrder - 1;
            holdNoteInfo.NoteRing.color = note.ActualRingColor.WithAlpha(0.0f);
            holdNoteInfo.NoteRing.sortingOrder = _lastSortingOrder;
            holdNoteInfo.NoteBodyBackground.color = Color.white.WithAlpha(0.0f);
            holdNoteInfo.NoteBodyBackground.sortingOrder = _lastSortingOrder - 1;
            holdNoteInfo.NoteCompletedBody.color = note.ActualFillColor;
            holdNoteInfo.NoteCompletedBody.size = new Vector3(0.0f, 0.0f);
            holdNoteInfo.NoteCompletedBody.sortingOrder = _lastSortingOrder;
            holdNoteInfo.SpriteMask.frontSortingOrder = _lastSortingOrder;
            holdNoteInfo.SpriteMask.backSortingOrder = _lastSortingOrder - 2;
            var pageFillPercentage = (float)note.HoldTick / page.ActualPageSize;
            holdNoteInfo.NoteBodyBackground.size = new Vector3(0.0f,
                (_chartToScreenConverter.ScreenYFromChartY(pageFillPercentage)
                 - _chartToScreenConverter.ScreenYFromChartY(0)) / _scalingRatio);
            holdNoteInfo.NoteBodyTransform.localScale = new Vector2(0, _scalingRatio);
            holdNoteInfo.NoteBodyTransform.localRotation = page.ScanLineDirection < 0
                ? Quaternion.Euler(0.0f, 0.0f, 180.0f)
                : Quaternion.identity;

            _holdNotes.Add(holdNoteInfo);
        }

        private void InitializeDragChildNoteInfo(GameObject noteObject, Note note)
        {
            var dragChildNoteInfo = noteObject.GetComponent<DragChildNoteInfo>();
            dragChildNoteInfo.IntroTime = note.Time - note.ApproachTime;
            dragChildNoteInfo.Time = note.Time;
            dragChildNoteInfo.Size = (float)note.ActualSize * _chartToScreenConverter.DragChildNoteSize;
            dragChildNoteInfo.Opacity = (float)note.ActualOpacity;
            dragChildNoteInfo.X = _chartToScreenConverter.ScreenXFromChartX(note.X);
            dragChildNoteInfo.Y = _chartToScreenConverter.ScreenYFromChartY(note.Y);
            dragChildNoteInfo.NoteFill.color = note.ActualFillColor.WithAlpha(0.0f);
            dragChildNoteInfo.NoteFill.sortingOrder = _lastSortingOrder - 1;
            _dragChildNotes.Add(dragChildNoteInfo);
        }

        private void InitializeFlickNoteInfo(GameObject noteObject, Note note)
        {
            var flickNoteInfo = noteObject.GetComponent<FlickNoteInfo>();
            flickNoteInfo.IntroTime = note.Time - note.ApproachTime;
            flickNoteInfo.Time = note.Time;
            flickNoteInfo.Size = (float)note.ActualSize * _chartToScreenConverter.FlickNoteSize;
            flickNoteInfo.Opacity = (float)note.ActualOpacity;
            flickNoteInfo.X = _chartToScreenConverter.ScreenXFromChartX(note.X);
            flickNoteInfo.Y = _chartToScreenConverter.ScreenYFromChartY(note.Y);
            // Note arrow sorting order is left default intentionally for consistency with Cytoid
            flickNoteInfo.LeftArrow.color = new Color(1.0f, 1.0f, 1.0f, 0.0f);
            flickNoteInfo.RightArrow.color = new Color(1.0f, 1.0f, 1.0f, 0.0f);
            flickNoteInfo.NoteFill.color = note.ActualFillColor.WithAlpha(0.0f);
            flickNoteInfo.NoteFill.sortingOrder = _lastSortingOrder - 1;
            flickNoteInfo.NoteRing.color = note.ActualRingColor.WithAlpha(0.0f);
            flickNoteInfo.NoteRing.sortingOrder = _lastSortingOrder;
            _flickNotes.Add(flickNoteInfo);
        }

        private void ClearNotes()
        {
            foreach (var clickNote in _clickNotes) _chartObjectPool.ReturnToPool(clickNote.gameObject, NoteType.Click);
            _clickNotes.Clear();

            foreach (var flickNote in _flickNotes) _chartObjectPool.ReturnToPool(flickNote.gameObject, NoteType.Flick);
            _flickNotes.Clear();

            foreach (var dragChildNote in _dragChildNotes)
                _chartObjectPool.ReturnToPool(dragChildNote.gameObject, NoteType.DragChild);
            _dragChildNotes.Clear();

            foreach (var holdNote in _holdNotes) _chartObjectPool.ReturnToPool(holdNote.gameObject, NoteType.Hold);
            _holdNotes.Clear();

            foreach (var longHoldNote in _longHoldNotes)
                _chartObjectPool.ReturnToPool(longHoldNote.gameObject, NoteType.LongHold);
            _longHoldNotes.Clear();

            foreach (var dragHeadNote in _dragHeadNotes)
                _chartObjectPool.ReturnToPool(dragHeadNote.gameObject, NoteType.DragHead);
            _dragHeadNotes.Clear();

            foreach (var cDragHeadNote in _cDragHeadNotes)
                _chartObjectPool.ReturnToPool(cDragHeadNote.gameObject, NoteType.CDragHead);
            _cDragHeadNotes.Clear();
        }

        private List<DragPathNode> GetDragPath(Note note)
        {
            var dragPath = new List<DragPathNode>
            {
                new()
                {
                    X = _chartToScreenConverter.ScreenXFromChartX(note.X),
                    Y = _chartToScreenConverter.ScreenYFromChartY(note.Y),
                    Time = 0.0f,
                    IntroTime = 0.0f,
                    Rotation = Quaternion.identity
                },
                new()
                {
                    X = _chartToScreenConverter.ScreenXFromChartX(note.X),
                    Y = _chartToScreenConverter.ScreenYFromChartY(note.Y),
                    Time = note.Time,
                    IntroTime = note.Time - note.ApproachTime,
                    Rotation = Quaternion.identity
                }
            };
            var noteIndex = _chart.NoteList[note.ID].NextID;
            while (noteIndex != -1)
            {
                var chainNote = _chart.NoteList[noteIndex];
                Vector2 prevPos = new(dragPath[^1].X, dragPath[^1].Y);
                Vector2 currPos = new(
                    _chartToScreenConverter.ScreenXFromChartX(chainNote.X),
                    _chartToScreenConverter.ScreenYFromChartY(chainNote.Y));
                var rotation = Quaternion.FromToRotation(Vector2.up, currPos - prevPos);
                dragPath.Add(new DragPathNode
                {
                    X = currPos.x,
                    Y = currPos.y,
                    Time = chainNote.Time,
                    IntroTime = chainNote.Time - chainNote.ApproachTime,
                    Rotation = rotation
                });
                noteIndex = chainNote.NextID;
            }

            if (dragPath.Count > 2)
            {
                dragPath[0] = new DragPathNode
                {
                    X = dragPath[0].X,
                    Y = dragPath[0].Y,
                    Time = dragPath[0].Time,
                    IntroTime = dragPath[0].IntroTime,
                    Rotation = dragPath[2].Rotation
                };
                dragPath[1] = new DragPathNode
                {
                    X = dragPath[1].X,
                    Y = dragPath[1].Y,
                    Time = dragPath[1].Time,
                    IntroTime = dragPath[1].IntroTime,
                    Rotation = dragPath[2].Rotation
                };
            }

            return dragPath;
        }
    }
}