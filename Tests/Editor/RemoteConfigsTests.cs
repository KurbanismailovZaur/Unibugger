using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine.UIElements;
using Layer = Unibugger.RemoteConfigsView.Layer;

namespace Unibugger.Tests
{
    internal sealed class RemoteConfigsTests
    {
        private sealed class Source : IRemoteConfigs
        {
            private readonly List<RemoteConfigEntry> _entries = new();

            public IReadOnlyList<RemoteConfigEntry> Entries => _entries;
            public bool LocalOnlyNextLaunch { get; set; }
            public string Status => "Ready";
            public int Listeners => changed?.GetInvocationList().Length ?? 0;
            public event Action changed;

            internal void Add(RemoteConfigEntry item)
            {
                _entries.Add(item);
                changed?.Invoke();
            }

            public bool TryOverride(string key, string value, out string error) => throw new NotSupportedException();
            public void ClearOverride(string key) => throw new NotSupportedException();
            public void ClearOverrides() => throw new NotSupportedException();
            public void ClearCache()
            {
                _entries.Clear();
                changed?.Invoke();
            }
        }

        [Test]
        public void SearchDistinguishesMissingLayersFromEmptyStrings()
        {
            var entry = new RemoteConfigEntry("Greeting", "String", null, "Morning", "", "");
            Assert.That(RemoteConfigsView.Matches(entry, Layer.Local, ""), Is.False);
            Assert.That(RemoteConfigsView.Matches(entry, Layer.Overrides, ""), Is.True);
            Assert.That(RemoteConfigsView.Matches(entry, Layer.Effective, "gReEt"), Is.True);
            Assert.That(RemoteConfigsView.Matches(entry, Layer.Fetched, "STR"), Is.True);
            Assert.That(RemoteConfigsView.Matches(entry, Layer.Fetched, "mor"), Is.True);
            Assert.That(RemoteConfigsView.Matches(entry, Layer.Effective, "mor"), Is.False);
        }

        [Test]
        public void LateRegistrationReplacesSourceAndReleasesViewsOnUnregister()
        {
            var register = DebugPanel.register;
            var first = new Source();
            var second = new Source();
            var parent = new VisualElement();
            var tabs = new VisualElement();
            parent.Add(tabs);
            bool selected = false;
            using var tab = new RemoteConfigsTab(parent, tabs, active => selected = active, true);
            try
            {
                DebugPanel.register = null;
                DebugPanel.RegisterRemoteConfigs(first);
                Assert.That(DebugPanel.RemoteConfigs, Is.Null);
                Assert.That(tabs.style.display.value, Is.EqualTo(DisplayStyle.None));
                DebugPanel.register = _ => { };
                DebugPanel.RegisterRemoteConfigs(first);
                Assert.That(tabs.style.display.value, Is.EqualTo(DisplayStyle.Flex));
                tab.Open();
                DebugPanel.RegisterRemoteConfigs(first);
                Assert.That(first.Listeners, Is.EqualTo(1));
                DebugPanel.RegisterRemoteConfigs(second);
                DebugPanel.UnregisterRemoteConfigs(first);
                Assert.That(first.Listeners, Is.Zero);
                Assert.That(second.Listeners, Is.EqualTo(1));
                Assert.That(selected, Is.True);
                Assert.That(DebugPanel.RemoteConfigs, Is.SameAs(second));
                DebugPanel.UnregisterRemoteConfigs(second);
                Assert.That(second.Listeners, Is.Zero);
                Assert.That(selected, Is.False);
                Assert.That(tabs.style.display.value, Is.EqualTo(DisplayStyle.None));
                Assert.That(parent.Q<RemoteConfigsView>(), Is.Null);
            }
            finally
            {
                DebugPanel.UnregisterRemoteConfigs(first);
                DebugPanel.UnregisterRemoteConfigs(second);
                DebugPanel.register = register;
            }
        }

        [Test]
        public void TwoPanelsRefreshRemoteOnlyEntriesAndDetachIndependently()
        {
            var source = new Source();
            using var game = new RemoteConfigsView(source);
            var editor = new RemoteConfigsView(source);
            try
            {
                source.Add(new RemoteConfigEntry("greeting", "String", null, "", null, ""));
                Assert.That(game.Q<ListView>().itemsSource.Count, Is.EqualTo(1));
                Assert.That(editor.Q<ListView>().itemsSource.Count, Is.EqualTo(1));
            }
            finally { editor.Dispose(); }

            source.ClearCache();
            Assert.That(game.Q<ListView>().itemsSource.Count, Is.Zero);
            Assert.That(source.Listeners, Is.EqualTo(1));
        }
    }
}
