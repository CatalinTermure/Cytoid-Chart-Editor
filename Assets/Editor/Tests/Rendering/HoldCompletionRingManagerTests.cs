using System.Collections.Generic;
using CCE.Rendering;
using CCE.Rendering.Notes;
using NUnit.Framework;
using UnityEngine;

namespace CCE.Tests.Rendering
{
    public class HoldCompletionRingManagerTests
    {
        private FakeNoteProvider _fakeNoteProvider;
        private HoldNoteInfo _holdNoteInfo;
        private GameObject _holdNoteObject;
        private LongHoldNoteInfo _longHoldNoteInfo;
        private GameObject _longHoldNoteObject;

        private Mesh _quadMesh;
        private Material _ringMaterial;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var quadGo = GameObject.CreatePrimitive(PrimitiveType.Quad);
            _quadMesh = quadGo.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(quadGo);

            var shader = Shader.Find("Cytoid/HoldCompletionRingBatch");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            _ringMaterial = new Material(shader) { enableInstancing = true };
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            if (_ringMaterial != null) Object.DestroyImmediate(_ringMaterial);
        }

        [SetUp]
        public void SetUp()
        {
            _fakeNoteProvider = new FakeNoteProvider();

            _holdNoteObject = new GameObject("HoldNoteTest");
            _holdNoteInfo = _holdNoteObject.AddComponent<HoldNoteInfo>();
            _holdNoteInfo.StartTime = 2.0;
            _holdNoteInfo.EndTime = 4.0;
            _holdNoteInfo.X = 1.5f;
            _holdNoteInfo.Y = -2.0f;
            _holdNoteInfo.Size = 1.2f;
            _holdNoteInfo.Opacity = 0.9f;

            _longHoldNoteObject = new GameObject("LongHoldNoteTest");
            _longHoldNoteInfo = _longHoldNoteObject.AddComponent<LongHoldNoteInfo>();
            _longHoldNoteInfo.StartTime = 1.0;
            _longHoldNoteInfo.EndTime = 5.0;
            _longHoldNoteInfo.X = -3.0f;
            _longHoldNoteInfo.Y = 2.5f;
            _longHoldNoteInfo.Size = 1.0f;
            _longHoldNoteInfo.Opacity = 1.0f;
        }

        [TearDown]
        public void TearDown()
        {
            if (_holdNoteObject != null) Object.DestroyImmediate(_holdNoteObject);
            if (_longHoldNoteObject != null) Object.DestroyImmediate(_longHoldNoteObject);
        }

        [Test]
        public void Render_WithNullParameters_DoesNotThrow()
        {
            var managerWithNullMaterial =
                new HoldCompletionRingManager(_quadMesh, null, _fakeNoteProvider, Camera.main);
            Assert.DoesNotThrow(() => managerWithNullMaterial.Render(3.0));

            var managerWithNullMesh =
                new HoldCompletionRingManager(null, _ringMaterial, _fakeNoteProvider, Camera.main);
            Assert.DoesNotThrow(() => managerWithNullMesh.Render(3.0));

            var managerWithNullProvider = new HoldCompletionRingManager(_quadMesh, _ringMaterial, null, Camera.main);
            Assert.DoesNotThrow(() => managerWithNullProvider.Render(3.0));
        }

        [Test]
        public void Render_WithEmptyNotes_DoesNotThrow()
        {
            var manager = new HoldCompletionRingManager(_quadMesh, _ringMaterial, _fakeNoteProvider, Camera.main);
            Assert.DoesNotThrow(() => manager.Render(2.5));
        }

        [Test]
        public void Render_HoldNote_BeforeStartTime_DoesNotThrow()
        {
            _fakeNoteProvider.HoldNotes.Add(_holdNoteInfo);
            var manager = new HoldCompletionRingManager(_quadMesh, _ringMaterial, _fakeNoteProvider, Camera.main);

            Assert.DoesNotThrow(() => manager.Render(1.0)); // Before StartTime (2.0)
        }

        [Test]
        public void Render_HoldNote_DuringHold_ExecutesSuccessfully()
        {
            _fakeNoteProvider.HoldNotes.Add(_holdNoteInfo);
            var manager = new HoldCompletionRingManager(_quadMesh, _ringMaterial, _fakeNoteProvider, Camera.main);

            Assert.DoesNotThrow(() => manager.Render(2.0)); // At StartTime
            Assert.DoesNotThrow(() => manager.Render(3.0)); // Mid-Hold (50%)
            Assert.DoesNotThrow(() => manager.Render(4.0)); // At EndTime (100%)
        }

        [Test]
        public void Render_HoldNote_AfterEndTime_DoesNotThrow()
        {
            _fakeNoteProvider.HoldNotes.Add(_holdNoteInfo);
            var manager = new HoldCompletionRingManager(_quadMesh, _ringMaterial, _fakeNoteProvider, Camera.main);

            Assert.DoesNotThrow(() => manager.Render(4.5)); // After EndTime (4.0)
        }

        [Test]
        public void Render_LongHoldNote_DuringHold_ExecutesSuccessfully()
        {
            _fakeNoteProvider.LongHoldNotes.Add(_longHoldNoteInfo);
            var manager = new HoldCompletionRingManager(_quadMesh, _ringMaterial, _fakeNoteProvider, Camera.main);

            Assert.DoesNotThrow(() => manager.Render(1.0));
            Assert.DoesNotThrow(() => manager.Render(3.0));
            Assert.DoesNotThrow(() => manager.Render(5.0));
        }

        [Test]
        public void Render_MultipleHoldNotes_BatchedTogether_ExecutesSuccessfully()
        {
            _fakeNoteProvider.HoldNotes.Add(_holdNoteInfo);
            _fakeNoteProvider.LongHoldNotes.Add(_longHoldNoteInfo);
            var manager = new HoldCompletionRingManager(_quadMesh, _ringMaterial, _fakeNoteProvider, Camera.main);

            Assert.DoesNotThrow(() => manager.Render(3.0)); // Both active at time 3.0
        }

        [Test]
        public void Render_ZeroDurationHoldNote_HandledGracefully()
        {
            _holdNoteInfo.StartTime = 3.0;
            _holdNoteInfo.EndTime = 3.0;
            _fakeNoteProvider.HoldNotes.Add(_holdNoteInfo);

            var manager = new HoldCompletionRingManager(_quadMesh, _ringMaterial, _fakeNoteProvider, Camera.main);
            Assert.DoesNotThrow(() => manager.Render(3.0));
        }

        private class FakeNoteProvider : INoteProvider
        {
            public List<HoldNoteInfo> HoldNotes { get; } = new();
            public List<LongHoldNoteInfo> LongHoldNotes { get; } = new();

            public List<ClickNoteInfo> GetClickNotes()
            {
                return new List<ClickNoteInfo>();
            }

            public List<FlickNoteInfo> GetFlickNotes()
            {
                return new List<FlickNoteInfo>();
            }

            public List<DragChildNoteInfo> GetDragChildNotes()
            {
                return new List<DragChildNoteInfo>();
            }

            public List<HoldNoteInfo> GetHoldNotes()
            {
                return HoldNotes;
            }

            public List<LongHoldNoteInfo> GetLongHoldNotes()
            {
                return LongHoldNotes;
            }

            public List<DragHeadNoteInfo> GetDragHeadNotes()
            {
                return new List<DragHeadNoteInfo>();
            }

            public List<CDragHeadNoteInfo> GetCDragHeadNotes()
            {
                return new List<CDragHeadNoteInfo>();
            }
        }
    }
}