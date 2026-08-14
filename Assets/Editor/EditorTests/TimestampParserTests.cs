using System;
using CCE.Utils;
using NUnit.Framework;

namespace CCE.EditorTests
{
    public class TimestampParserTests
    {
        [Test]
        public void Parse_ThrowsFormatException_WhenContainingParentheses()
        {
            var ex = Assert.Throws<FormatException>(() => TimestampParser.Parse("(1, 2)"));
            Assert.AreEqual("Use ParseNoteTimestamp instead.", ex.Message);
        }

        [Test]
        public void Parse_ParsesPlainSeconds()
        {
            Assert.AreEqual(0.0, TimestampParser.Parse("0"), 1e-5);
            Assert.AreEqual(12.34, TimestampParser.Parse("12.34"), 1e-5);
            Assert.AreEqual(-5.5, TimestampParser.Parse("-5.5"), 1e-5);
        }

        [Test]
        public void Parse_ParsesMinutesAndSeconds()
        {
            Assert.AreEqual(5.0, TimestampParser.Parse("00:05"), 1e-5);
            Assert.AreEqual(83.456, TimestampParser.Parse("01:23.456"), 1e-5);
            Assert.AreEqual(125.0, TimestampParser.Parse("02:05.000"), 1e-5);
            Assert.AreEqual(3661.05, TimestampParser.Parse("61:01.050"), 1e-5);
        }

        [TestCase("invalid")]
        [TestCase("abc:12")]
        [TestCase("12:abc")]
        [TestCase("::")]
        public void Parse_ThrowsFormatException_OnInvalidFormats(string invalidTimestamp)
        {
            var ex = Assert.Throws<FormatException>(() => TimestampParser.Parse(invalidTimestamp));
            Assert.AreEqual("Could not parse timestamp. Invalid Format", ex.Message);
        }

        [Test]
        public void Serialize_Zero_ReturnsZeroTimestamp()
        {
            Assert.AreEqual("00:00.000", TimestampParser.Serialize(0));
        }

        [Test]
        public void Serialize_PositiveValues_FormatsCorrectly()
        {
            Assert.AreEqual("00:01.234", TimestampParser.Serialize(1.234));
            Assert.AreEqual("01:05.432", TimestampParser.Serialize(65.432));
            Assert.AreEqual("02:05.000", TimestampParser.Serialize(125.0));
            Assert.AreEqual("61:01.050", TimestampParser.Serialize(3661.050));
        }

        [Test]
        public void Serialize_NegativeValues_FormatsWithLeadingMinus()
        {
            Assert.AreEqual("-00:00.500", TimestampParser.Serialize(-0.5));
            Assert.AreEqual("-01:15.123", TimestampParser.Serialize(-75.123));
        }

        [TestCase(0.0)]
        [TestCase(1.234)]
        [TestCase(65.432)]
        [TestCase(125.0)]
        [TestCase(3661.05)]
        public void SerializeAndParse_RoundTrip_MatchesOriginalValue(double time)
        {
            var serialized = TimestampParser.Serialize(time);
            var parsed = TimestampParser.Parse(serialized);
            Assert.AreEqual(time, parsed, 1e-3);
        }
    }
}
