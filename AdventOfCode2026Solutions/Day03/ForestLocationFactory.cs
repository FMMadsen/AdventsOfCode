using ToolsFramework.Map;

namespace AdventOfCode2026Solutions.Day03
{
    public class ForestLocationFactory : GenericMapTileFactory
    {
        public override GenericMapTile Create(int x, int y, char source)
        {
            return new ForestLocation(x, y, source);
        }
    }
}
