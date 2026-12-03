using ToolsFramework.Map;

namespace AdventOfCode2024Solutions.Day12
{
    public class ForestLocation(int x, int y, char source) : GenericMapTile(x, y, source)
    {
        public int RegionID { get; set; } = -1;
        public ForestLocation? NorthRegionLink { get; set; } = null;
        public ForestLocation? SouthRegionLink { get; set; } = null;
        public ForestLocation? EastRegionLink { get; set; } = null;
        public ForestLocation? WestRegionLink { get; set; } = null;

        public int CountPeremiters()
        {
            int count = 0;
            if (NorthRegionLink == null)
                count++;
            if (SouthRegionLink == null)
                count++;
            if (EastRegionLink == null)
                count++;
            if (WestRegionLink == null)
                count++;
            return count;
        }
    }
}