using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace baYan.Components.Layout.Tabs
{
    public class TabService 
    {
        public event Action? OnChange;

        public List<TabModel> OpenTabs { get; } = new();
        public TabModel? ActiveTab { get; private set; }

        public void OpenTab(string title, Type componentType, Dictionary<string, object>? parameters = null,bool reloadIfExists = false)
        {
            var existing = FindExisting(componentType, parameters);

            if (existing is not null)
            {
                if (reloadIfExists)
                    existing.InstanceId = Guid.NewGuid();   
                Activate(existing);
                return;
            }

            var tab = new TabModel(title, componentType, parameters);
            OpenTabs.Add(tab);
            Activate(tab);
        }

        public void OpenSelf(string title, Type componentType, Dictionary<string, object>? parameters = null,
                             bool reloadIfExists = false)
            => OpenTab(title, componentType, parameters, reloadIfExists);

        public void Activate(TabModel tab)
        {
            if (!OpenTabs.Contains(tab)) return;
            ActiveTab = tab;
            Notify();
        }

        public void CloseTab(Guid id) => CloseTab(OpenTabs.FirstOrDefault(t => t.Id == id));

        public void CloseTab(TabModel? tab)
        {
            if (tab is null) return;
            var index = OpenTabs.IndexOf(tab);
            if (index < 0) return;

            OpenTabs.Remove(tab);

            if (ActiveTab == tab)
                ActiveTab = OpenTabs.Count > 0
                    ? OpenTabs[Math.Min(index, OpenTabs.Count - 1)]
                    : null;

            Notify();
        }

        public void CloseActive()
        {
            if (ActiveTab is not null) CloseTab(ActiveTab);
        }

        public void ReloadActive()
        {
            if (ActiveTab is null) return;
            ActiveTab.InstanceId = Guid.NewGuid();
            Notify();
        }

        private TabModel? FindExisting(Type type, Dictionary<string, object>? parameters)
            => OpenTabs.FirstOrDefault(t =>
                t.ComponentType == type && SameParameters(t.Parameters, parameters));

        private static bool SameParameters(Dictionary<string, object> a, Dictionary<string, object>? b)
        {
            b ??= new Dictionary<string, object>();
            if (a.Count != b.Count) return false;
            foreach (var (k, v) in b)
                if (!a.TryGetValue(k, out var av) || !Equals(av, v)) return false;
            return true;
        }

        private void Notify() => OnChange?.Invoke();
    }


}

