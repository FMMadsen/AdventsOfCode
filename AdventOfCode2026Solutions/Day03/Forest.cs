using ToolsFramework.Map;

namespace AdventOfCode2026Solutions.Day03
{
    internal class Forest : GenericMap
    {
        private readonly ForestLocation[,] forestLocations;

        public Forest(string[] mapLines) : base(mapLines, new ForestLocationFactory())
        {
            forestLocations = new ForestLocation[NoOfXTiles, NoOfYTiles];
            for (int x = 0; x < NoOfXTiles; x++)
                for (int y = 0; y < NoOfYTiles; y++)
                    forestLocations[x, y] = (ForestLocation)MapTiles[x, y];
        }

        public ForestLocation GetLocation(int x, int y) => forestLocations[x, y];

        public bool IsTree(int x, int y) => forestLocations[x, y].IsTree;
    }
}