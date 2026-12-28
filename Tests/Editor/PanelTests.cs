using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unibugger.Tests
{
    internal sealed class PanelTests
    {
        private sealed class Example
        {
            [Cheat(Min = 1, Max = 80)]
            public int Level { get; set; } = 1;

            [Cheat]
            public void Advance() => Level++;
        }

        private sealed class OrderedExample
        {
            [Cheat(Group = "Unibugger Test Y", GroupOrder = 1)]
            public void Start() { }

            [Cheat(Group = "Unibugger Test Z", GroupOrder = 2, Order = 2)]
            public void Last() { }

            [Cheat(Group = "Unibugger Test Z", Order = 1)]
            public void First() { }

            [Cheat(Group = "Unibugger Test A", GroupOrder = 3)]
            public void Next() { }
        }

        [Test]
        public void FpsStartsHiddenAndToggleDoesNotChangeTheNextSession()
        {
            var options = new PanelOptions();
            var root = new VisualElement();
            var fps = new FpsDisplay(root, options);
            var overlay = root.Q<FpsDisplay>(className: "ub-fps");
            Assert.That(overlay.style.display.value, Is.EqualTo(DisplayStyle.None));
            Assert.That(overlay.pickingMode, Is.EqualTo(PickingMode.Position));
            Assert.That(overlay.Q<Label>().pickingMode, Is.EqualTo(PickingMode.Ignore));

            fps.AddButton(root);
            fps.SetWindowOpen(true);
            fps.Toggle();
            Assert.That(root.Q<Button>().ClassListContains("ub-on"), Is.True);
            Assert.That(overlay.style.display.value, Is.EqualTo(DisplayStyle.None));
            fps.SetWindowOpen(false);
            Assert.That(overlay.style.display.value, Is.EqualTo(DisplayStyle.Flex));
            Assert.That(options.showFps, Is.False);
            fps.Toggle();
            Assert.That(overlay.style.display.value, Is.EqualTo(DisplayStyle.None));
        }

        [Test]
        public void FpsCanStartBeforeOpeningThePanel()
        {
            var options = new PanelOptions { showFps = true }.Snapshot();
            var root = new VisualElement();
            var fps = new FpsDisplay(root, options);
            Assert.That(fps.style.display.value, Is.EqualTo(DisplayStyle.Flex));
            fps.Toggle();
            Assert.That(options.showFps, Is.True);
        }

        [Test]
        public void LauncherRemainsInteractiveAfterFadingAndClosingTheWindow()
        {
            var root = new VisualElement();
            var overlay = new PanelOverlay(root, new PanelOptions { showFps = true }, _ => { }, () => { });
            overlay.Resize(new Vector2(390, 844));
            var target = root.Q<TapTarget>();
            Assert.That(target.ClassListContains("ub-launcher"), Is.True);
            Assert.That(target.ClassListContains("ub-idle"), Is.False);
            overlay.Advance(2);
            Assert.That(target.ClassListContains("ub-idle"), Is.True);
            Assert.That(target.pickingMode, Is.EqualTo(PickingMode.Position));
            overlay.SetWindowOpen(true);
            Assert.That(target.style.display.value, Is.EqualTo(DisplayStyle.None));
            Assert.That(overlay.Fps.style.display.value, Is.EqualTo(DisplayStyle.None));
            overlay.SetWindowOpen(false);
            Assert.That(target.style.display.value, Is.EqualTo(DisplayStyle.Flex));
            Assert.That(overlay.Fps.style.display.value, Is.EqualTo(DisplayStyle.Flex));
        }

        [Test]
        public void BrightLauncherOpensOnceAndAnIdleLauncherNeedsAWakeTap()
        {
            int opens = 0;
            var target = new TapTarget(new PanelOptions(), () => opens++);
            target.OnPress(false);
            target.OnTap();
            Assert.That(opens, Is.EqualTo(1));
            target.Advance(2);
            target.OnPress(false);
            Assert.That(target.ClassListContains("ub-idle"), Is.False);
            target.OnTap();
            Assert.That(opens, Is.EqualTo(1));
            target.Advance(1);
            target.OnPress(false);
            target.OnTap();
            Assert.That(opens, Is.EqualTo(2));
        }

        [Test]
        public void CatchingOrDraggingTheLauncherDoesNotOpenIt()
        {
            int opens = 0;
            var target = new TapTarget(new PanelOptions(), () => opens++);
            target.OnPress(true);
            target.OnTap();
            target.OnPress(false);
            target.OnInterrupted();
            target.OnTap();
            Assert.That(opens, Is.Zero);
            target.OnPress(false);
            target.OnTap();
            Assert.That(opens, Is.EqualTo(1));
        }

        [Test]
        public void OneMemberOrdersTheWholeGroupWithoutChangingIndividualOrder()
        {
            var example = new OrderedExample();
            CheatCatalog.Register(example);
            try
            {
                var names = CheatCatalog.Members.Where(c => ReferenceEquals(c.Target, example)).Select(c => c.name);
                Assert.That(names, Is.EqualTo(new[] { "Start", "First", "Last", "Next" }));
            }
            finally
            {
                CheatCatalog.Unregister(example);
            }
        }

        [Test]
        public void ErrorDetailsStayAvailableAfterLogRolloverUntilAcknowledged()
        {
            var buffer = new LogBuffer(2);
            buffer.Add("failed", "trace", LogType.Exception);
            buffer.Add("first", null, LogType.Log);
            buffer.Add("second", null, LogType.Warning);
            long version = -1;
            var rows = new List<LogBuffer.Entry>();
            Assert.That(buffer.Read(rows, ref version), Is.True);
            Assert.That(rows.Select(r => r.message), Is.EqualTo(new[] { "first", "second" }));
            Assert.That(buffer.Read(rows, ref version), Is.False);
            Assert.That(buffer.Unread, Is.EqualTo(1));
            Assert.That(buffer.Acknowledge()?.message, Is.EqualTo("failed"));
            Assert.That(buffer.Acknowledge(), Is.Null);
            Assert.That(buffer.Unread, Is.Zero);
        }

        [Test]
        public void ClearingLogsAlsoDiscardsTheAlert()
        {
            var buffer = new LogBuffer(20);
            buffer.Add("failure", "file.cs", LogType.Assert);
            buffer.Clear();
            Assert.That(buffer.Unread, Is.Zero);
            Assert.That(buffer.Acknowledge(), Is.Null);
        }

        [Test]
        public void UnregisterDisablesExistingControlsAndReleasesInstance()
        {
            var example = new Example();
            CheatCatalog.Register(example);
            try
            {
                CheatCatalog.Register(example);
                var members = CheatCatalog.Members.Where(c => ReferenceEquals(c.Target, example)).ToList();
                Assert.That(members, Has.Count.EqualTo(2));
                var field = members.Single(m => !m.IsAction);
                field.Apply(field.Number(-1));
                Assert.That(example.Level, Is.EqualTo(1));
                field.Apply(field.Number(81));
                Assert.That(example.Level, Is.EqualTo(80));
                var action = members.Single(m => m.IsAction);
                CheatCatalog.Unregister(example);
                action.Apply();
                Assert.That(example.Level, Is.EqualTo(80));
                Assert.That(action.Target, Is.Null);
                Assert.That(action.Available, Is.False);
            }
            finally
            {
                CheatCatalog.Unregister(example);
            }
        }
    }
}
