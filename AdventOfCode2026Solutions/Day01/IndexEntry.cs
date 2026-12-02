namespace AdventOfCode2026Solutions.Day01
{
    internal class IndexEntry(Container container)
    {
        internal string ID { get; set; } = container.ID;
        internal long IDNumber { get; set; } = container.IDNumber;
        internal long Count { get; set; } = 1;

        internal void Increment() { Count++; }
    }
}