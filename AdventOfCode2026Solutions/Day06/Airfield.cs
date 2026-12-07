using System.Text;
using ToolsFramework;

namespace AdventOfCode2026Solutions.Day06
{
    public class Airfield
    {
        public Dictionary<int, Light> DictionraryOfLights { get; init; } = [];
        public Light[,] LightGrid { get; private set; }
        public int AirfieldSize { get; init; }

        public Airfield(string[] initLines)
        {
            InitializeLightConnections(initLines);

            InitializeLightLocationProperties();

            var lightCount = DictionraryOfLights.Count;
            AirfieldSize = (int)Math.Sqrt(lightCount);  //Only because we know the sizes are not larger than int, and it is square

            LightGrid = new Light[AirfieldSize, AirfieldSize];

            InitializeGrid();
        }

        public void TransformAirfield_MirrorHorizontally()
        {
            LightGrid = GridUtillity.FlipHorizontal(LightGrid);
            ReInitializeLightCoordinates();
        }

        public void TransformAirfield_MirrorVertically()
        {
            LightGrid = GridUtillity.FlipVertical(LightGrid);
            ReInitializeLightCoordinates();
        }

        /// <summary>
        /// Chose 1, 2 or 3 clockwise rotations, which is equivalent to 90dg, 180dg or 270 dg.
        /// </summary>
        public void TransformAirfield_RotateClockwise(int rotations)
        {
            switch (rotations)
            {
                case 1:
                    LightGrid = GridUtillity.RotateClockwise90(LightGrid);
                    ReInitializeLightCoordinates();
                    break;
                case 2:
                    LightGrid = GridUtillity.RotateClockwise180(LightGrid);
                    ReInitializeLightCoordinates();
                    break;
                case 3:
                    LightGrid = GridUtillity.RotateClockwise270(LightGrid);
                    ReInitializeLightCoordinates();
                    break;
            }
        }

        private void ReInitializeLightCoordinates()
        {
            for (int y = 0; y < AirfieldSize; y++)
                for (int x = 1; x < AirfieldSize; x++)
                    LightGrid[x, y].Coordinate!.ChangeCoordinates(x, y);
        }

        private void InitializeGrid()
        {
            LightGrid[0, 0] = DictionraryOfLights.Values.First(l => l.IsCornerLocation);
            LightGrid[0, 0].Coordinate = ToolsFramework.Geometry.Coordinate.Create(0, 0);

            for (int y = 0; y < AirfieldSize; y++)
            {
                if (y == 0)
                {
                    for (int x = 1; x < AirfieldSize; x++)
                    {
                        LightGrid[x, y] = LightGrid[x - 1, 0].Connections.First(l => l.ConnectionCount < 4 && l.Coordinate == null);
                        LightGrid[x, y].Coordinate = ToolsFramework.Geometry.Coordinate.Create(x, y);
                    }
                    continue;
                }

                for (int x = 0; x < AirfieldSize; x++)
                {
                    LightGrid[x, y] = LightGrid[x, y - 1].Connections.First(c => c.Coordinate == null);
                    LightGrid[x, y].Coordinate = ToolsFramework.Geometry.Coordinate.Create(x, y);
                }
            }
        }

        private void InitializeLightLocationProperties()
        {
            foreach (var light in DictionraryOfLights.Values)
            {
                switch (light.ConnectionCount)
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

        private void InitializeLightConnections(string[] initLines)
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

        #region PRINT TO CONSOLE

        public void PrintToConsoleWithAxis()
        {
            const int CellWidth = 4;                       // up to 4 digits
            const int AxisStart = 0;                       // 0 = upper left is (0,0). Set to 1 for 1-based labels
            const ConsoleColor AxisColor = ConsoleColor.Red;

            string margin = new string(' ', CellWidth);    // space reserved for the left axis labels

            // Horizontal line, e.g.     +----+----+----+
            var separatorBuilder = new StringBuilder(margin).Append('+');
            for (int c = 0; c < AirfieldSize; c++)
                separatorBuilder.Append(new string('-', CellWidth)).Append('+');
            string separator = separatorBuilder.ToString();

            // Writes text in the axis color, then restores the previous color
            void WriteAxis(string text)
            {
                var previous = Console.ForegroundColor;
                Console.ForegroundColor = AxisColor;
                Console.Write(text);
                Console.ForegroundColor = previous;
            }

            // Column numbers (x-axis), each placed above or below its cell
            void WriteColumnAxis()
            {
                Console.Write(margin);
                for (int c = 0; c < AirfieldSize; c++)
                {
                    Console.Write(' ');                    // lines up with the '+' / '|' column
                    WriteAxis((c + AxisStart).ToString().PadLeft(CellWidth));
                }
                Console.WriteLine();
            }

            WriteColumnAxis();                             // top x-axis
            Console.WriteLine(separator);                  // top border

            for (int r = 0; r < AirfieldSize; r++)
            {
                string rowLabel = (r + AxisStart).ToString();

                WriteAxis(rowLabel.PadLeft(CellWidth));    // left y-axis

                var row = new StringBuilder("|");          // left border
                for (int c = 0; c < AirfieldSize; c++)
                {
                    row.Append(LightGrid[c, r].LightID.ToString().PadLeft(CellWidth));
                    row.Append('|');                       // between cells / right border
                }
                Console.Write(row.ToString());

                WriteAxis(" " + rowLabel);                 // right y-axis
                Console.WriteLine();

                Console.WriteLine(separator);              // line under each row
            }

            WriteColumnAxis();                             // bottom x-axis
        }

        #endregion
    }
}