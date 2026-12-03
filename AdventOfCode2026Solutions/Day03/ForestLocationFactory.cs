using ToolsFramework.Map;

namespace AdventOfCode2024Solutions.Day12
{
    public class ForestLocationFactory : GenericMapTileFactory
    {
        public override GenericMapTile Create(int x, int y, char source)
        {
            return new ForestLocation(x, y, source);


        }
    }
}
