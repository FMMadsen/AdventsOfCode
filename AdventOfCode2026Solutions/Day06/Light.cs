using System.Collections.ObjectModel;

namespace AdventOfCode2026Solutions.Day06
{
    public class Light
    {
        public required int LightID { get; init; }
        public int ConnectionCount { get; set; } = 0;

        public bool IsCornerLocation { get; set; } = false;
        public bool IsPeremiterLocation { get; set; } = false;
        public bool IsInnerLocation { get; set; } = false;

        public ReadOnlyCollection<Light> Connections => connections.AsReadOnly();

        private List<Light> connections = [];

        public void AddConnection(Light newConnection)
        {
            connections.Add(newConnection);
            ConnectionCount++;
        }
    }
}
