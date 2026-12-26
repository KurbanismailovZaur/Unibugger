using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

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

        [Test]
        public void TapSequenceRestartsAfterDelayAndAfterOpening()
        {
            var sequence = new TapSequence();
            Assert.That(sequence.Tap(0, .45), Is.False);
            Assert.That(sequence.Tap(.2, .45), Is.False);
            Assert.That(sequence.Tap(1, .45), Is.False);
            Assert.That(sequence.Tap(1.1, .45), Is.False);
            Assert.That(sequence.Tap(1.2, .45), Is.True);
            Assert.That(sequence.Tap(1.3, .45), Is.False);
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
