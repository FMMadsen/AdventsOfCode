using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode2026Solutions.Day01
{
    internal class Manifest
    {
        private List<Container> Containers = [];
        private Dictionary<string, IndexEntry> Index = [];

        internal void AddContainer(string id)
        {
            var container = CreateContainer(id);
            Containers.Add(container);
            AddToIndex(container);
        }

        internal List<IndexEntry> GetSortedIndexDesc()
        {
            List<IndexEntry> indexEntryList = Index.Select(i => i.Value).ToList();
            indexEntryList.Sort(delegate(IndexEntry a, IndexEntry b) { return b.Count.CompareTo(a.Count); });
            return indexEntryList;
        }

        internal List<IndexEntry> GetSortedIndexAsc()
        {
            List<IndexEntry> indexEntryList = Index.Select(i => i.Value).ToList();
            indexEntryList.Sort(delegate (IndexEntry a, IndexEntry b) { return a.Count.CompareTo(b.Count); });
            return indexEntryList;
        }

        private void AddToIndex(Container container)
        {
            if (Index.TryGetValue(container.ID, out IndexEntry? indexEntry))
            {
                indexEntry.Increment();
            }
            else
            {
                Index.Add(container.ID, new IndexEntry(container));
            }
        }

        private static Container CreateContainer(string id)
        {
            var container = new Container(id);
            return container;
        }
    }
}