namespace AdventOfCode2026Solutions.Day06
{
    public class Airfield
    {
        public Dictionary<int, Light> DictionraryOfLights { get; init; } = [];
        public List<Light> CornerLights { get; init; }

        public int LightCount { get; init; }
        public int AirfieldSize { get; init; }

        public Airfield(string[] initLines)
        {
            InitializeLightConnection(initLines);

            InitializeLightLocationProperties();

            CornerLights = DictionraryOfLights.Values.Where(l => l.IsCornerLocation).ToList();

            LightCount = DictionraryOfLights.Count;
            
            AirfieldSize = (int)Math.Sqrt(LightCount);  //Only because we know the sizes are not larger than int, and it is square
        }

        private void InitializeLightLocationProperties()
        {
            foreach(var light in DictionraryOfLights.Values)
            {
                switch(light.ConnectionCount)
                {
                    case 4:
                        light.IsInnerLocation = true;
                        break;
                    case 3:
                        light.IsPeremiterLocation = true;
                        break;
                    case 2:
                        light.IsCornerLocation = true;
                        break;
                }
            }
        }

        private void InitializeLightConnection(string[] initLines)
        {
            foreach (var initLine in initLines)
            {
                var initLineSplit = initLine.Split('-');
                var lightID = int.Parse(initLineSplit[0]);
                var connectionLightIDs = initLineSplit[1].Split(',').Select(x => int.Parse(x)).ToList();

                if (!DictionraryOfLights.TryGetValue(lightID, out Light? light))
                {
                    light = new() { LightID = lightID };
                    DictionraryOfLights.Add(lightID, light);
                }

                foreach (var connectionLightID in connectionLightIDs)
                {
                    if (!DictionraryOfLights.TryGetValue(connectionLightID, out Light? connectionLight))
                    {
                        connectionLight = new() { LightID = connectionLightID };
                        DictionraryOfLights.Add(connectionLightID, connectionLight);
                    }
                    connectionLight.AddConnection(light);
                    light.AddConnection(connectionLight);
                }
            }
        }
    }
}