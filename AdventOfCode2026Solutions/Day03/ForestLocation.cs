using ToolsFramework.Map;

namespace AdventOfCode2026Solutions.Day03
{
    public class ForestLocation(int x, int y, char source) : GenericMapTile(x, y, source)
    {
        public bool IsTree {  get; init; } = source == '#';
    }
}