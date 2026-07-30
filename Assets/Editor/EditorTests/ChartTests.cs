using System.Collections.Generic;
using CCE.Data;
using NUnit.Framework;

namespace CCE.EditorTests
{
    public class ChartTests
    {
        private readonly Chart _testChart = new()
        {
            PageList = new List<Page>
            {
                new()
                {
                    StartTick = 0, ActualStartTick = 0, EndTick = 100,
                    StartTime = 0, ActualStartTime = 0, EndTime = 2
                },
                new()
                {
                    StartTick = 100, ActualStartTick = 100, EndTick = 200,
                    StartTime = 2, ActualStartTime = 2, EndTime = 4
                },
                new()
                {
                    StartTick = 200, ActualStartTick = 200, EndTick = 300,
                    StartTime = 4, ActualStartTime = 4, EndTime = 5
                },
                new()
                {
                    StartTick = 300, ActualStartTick = 300, EndTick = 400,
                    StartTime = 5, ActualStartTime = 5, EndTime = 6
                }
            },
            TempoList = new List<Tempo>
            {
                new() { Tick = 0, Time = 0, Value = Tempo.ComputeValueFromBpm(60) },
                new() { Tick = 200, Time = 4, Value = Tempo.ComputeValueFromBpm(120) }
            },
            TimeBase = 100
        };

        [Test]
        public void GetPageIndexByTick_NegativeTick_ReturnsFirstPage()
        {
            Assert.AreEqual(0, _testChart.GetPageIndexByTick(-1));
        }

        [Test]
        public void GetPageIndexByTick_PageBoundaryTick_ReturnsSecondPage()
        {
            Assert.AreEqual(1, _testChart.GetPageIndexByTick(100));
        }

        [Test]
        public void GetPageIndexByTick_TickInFirstPage_ReturnsFirstPage()
        {
            Assert.AreEqual(0, _testChart.GetPageIndexByTick(0));
        }

        [Test]
        public void GetPageIndexByTick_TickAfterLastPage_ReturnsLastPage()
        {
            Assert.AreEqual(3, _testChart.GetPageIndexByTick(450));
        }

        [Test]
        public void GetTickByTime_NegativeTime_ReturnsFirstTick()
        {
            Assert.AreEqual(0, _testChart.GetTickByTime(0));
        }

        [Test]
        public void GetTickByTime_TimeAfterLastPage_ReturnsLastTick()
        {
            Assert.AreEqual(400, _testChart.GetTickByTime(10));
        }

        [Test]
        public void GetTickByTime_ZeroTime_ReturnsFirstTick()
        {
            Assert.AreEqual(0, _testChart.GetTickByTime(0));
        }

        [Test]
        public void GetTickByTime_FirstTempo_CorrectTick()
        {
            Assert.AreEqual(150, _testChart.GetTickByTime(3));
        }

        [Test]
        public void GetTickByTime_SecondTempo_CorrectTick()
        {
            Assert.AreEqual(300, _testChart.GetTickByTime(5));
        }

        [Test]
        public void GetTickByTime_FloatingPointError_CorrectTick()
        {
            Assert.AreEqual(300, _testChart.GetTickByTime(4.999));
        }

        [Test]
        public void SnapTimeToPage_NegativeTime_FirstPage()
        {
            Assert.AreEqual(0, _testChart.SnapTimeToPage(-1));
        }

        [Test]
        public void SnapTimeToPage_TimeAfterLastPage_LastPage()
        {
            Assert.AreEqual(5, _testChart.SnapTimeToPage(10));
        }

        [Test]
        public void SnapTimeToPage_ZeroTime_FirstPage()
        {
            Assert.AreEqual(0, _testChart.SnapTimeToPage(0));
        }

        [Test]
        public void SnapTimeToPage_InsidePage_CorrectTime()
        {
            Assert.AreEqual(2, _testChart.SnapTimeToPage(3.5));
        }

        [Test]
        public void SnapTimeToPage_PageBoundary_CorrectTime()
        {
            Assert.AreEqual(5, _testChart.SnapTimeToPage(5));
        }

        [Test]
        public void AudioTimeFromChartTime_ZeroOffset_ReturnsSameTime()
        {
            var chart = new Chart { MusicOffset = 0.0 };
            Assert.AreEqual(3.5, chart.AudioTimeFromChartTime(3.5));
        }

        [Test]
        public void AudioTimeFromChartTime_PositiveOffset_ReturnsSubtractedTime()
        {
            var chart = new Chart { MusicOffset = 1.5 };
            Assert.AreEqual(2.0, chart.AudioTimeFromChartTime(3.5));
        }

        [Test]
        public void AudioTimeFromChartTime_NegativeOffset_ReturnsAddedTime()
        {
            var chart = new Chart { MusicOffset = -1.0 };
            Assert.AreEqual(4.5, chart.AudioTimeFromChartTime(3.5));
        }
    }
}