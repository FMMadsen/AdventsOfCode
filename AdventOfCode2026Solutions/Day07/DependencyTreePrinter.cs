using System.Text;

namespace AdventOfCode2026Solutions.Day07
{
    /// <summary>
    /// Console visualization of the Location graph: shows the unresolved Locations
    /// as dependency trees, so it becomes visible what each unresolved Location is
    /// waiting for, and whether that chain ever reaches a Location with a fixed coordinate.
    ///
    /// Legend:
    ///   #  resolved (has a coordinate)      ?  unresolved
    ///   =  vector relation   "this = other + dx,dy"
    ///   M  this is the middle of the two children
    ///   E  this is an endpoint of a line: this = 2*middle - otherEnd
    /// </summary>
    public static class DependencyTreePrinter
    {
        private const int MaxLineWidth = 118;
        private const int DefaultMaxDepth = 6;
        private const int DefaultMaxTrees = 10;

        // ASCII only - safe in any console codepage.
        private const string Tee = "+- ";
        private const string Elbow = "`- ";
        private const string Pipe = "|  ";
        private const string Space = "   ";

        // #######################  PUBLIC ENTRY POINTS  #######################

        /// <summary>Full report: summary, component analysis and the first few unresolved trees.</summary>
        public static void PrintUnresolvedReport(List<Location> locations, int maxTrees = DefaultMaxTrees, int maxDepth = DefaultMaxDepth)
        {
            PrintSummary(locations);
            PrintComponents(locations);

            var unresolved = locations.Where(l => !l.HasCoordinate).ToList();
            if (unresolved.Count == 0)
            {
                Console.WriteLine("All locations are resolved - nothing to draw.");
                return;
            }

            Header($"UNRESOLVED DEPENDENCY TREES (showing {Math.Min(maxTrees, unresolved.Count)} of {unresolved.Count})");
            foreach (var location in unresolved.Take(maxTrees))
                PrintTree(location, maxDepth);
        }

        /// <summary>Draws the dependency tree below one single Location.</summary>
        public static void PrintTree(Location root, int maxDepth = DefaultMaxDepth)
        {
            Console.WriteLine();
            Console.WriteLine(Describe(root));

            var expanded = new HashSet<string> { root.Name };
            var path = new HashSet<string> { root.Name };

            var children = ChildrenOf(root);
            for (int i = 0; i < children.Count; i++)
                PrintNode(children[i], root, string.Empty, i == children.Count - 1, 1, maxDepth, expanded, path);
        }

        /// <summary>One line per location: how many resolved / unresolved.</summary>
        public static void PrintSummary(List<Location> locations)
        {
            var resolved = locations.Count(l => l.HasCoordinate);
            var unresolved = locations.Count - resolved;
            var vectorOnly = locations.Count(l => !l.HasCoordinate && l.VectorPositions.Count > 0 && l.InlinePositions.Count == 0);
            var inlineOnly = locations.Count(l => !l.HasCoordinate && l.VectorPositions.Count == 0 && l.InlinePositions.Count > 0);
            var both = locations.Count(l => !l.HasCoordinate && l.VectorPositions.Count > 0 && l.InlinePositions.Count > 0);
            var orphans = locations.Count(l => !l.HasCoordinate && l.VectorPositions.Count == 0 && l.InlinePositions.Count == 0);

            Header("STATUS");
            Console.WriteLine($"Locations: {locations.Count}   resolved #: {resolved}   unresolved ?: {unresolved}");
            Console.WriteLine($"Unresolved by relation type -> vector only: {vectorOnly}   inline only: {inlineOnly}   both: {both}   no relations: {orphans}");
        }

        /// <summary>
        /// Groups every Location into connected components (vector + inline relations)
        /// and reports, per component holding unresolved locations, how many anchors it contains.
        /// A component without any anchor can never be resolved.
        /// </summary>
        public static void PrintComponents(List<Location> locations)
        {
            var components = BuildComponents(locations);
            var interesting = components.Where(c => c.Any(l => !l.HasCoordinate))
                                        .OrderByDescending(c => c.Count)
                                        .ToList();

            Header($"COMPONENTS CONTAINING UNRESOLVED LOCATIONS ({interesting.Count} of {components.Count})");
            Console.WriteLine("  size  anchors#  open?   members (first few)");

            foreach (var component in interesting)
            {
                var anchors = component.Count(l => l.HasCoordinate);
                var open = component.Count - anchors;
                var names = string.Join(" ", component.Where(l => !l.HasCoordinate).Take(8).Select(l => l.Name));
                if (open > 8) names += " ...";
                var flag = anchors == 0 ? "  <-- NO ANCHOR, unsolvable" : string.Empty;
                WriteTruncated($"  {component.Count,4}  {anchors,7}  {open,5}   {names}{flag}");
            }
        }

        // #######################  TREE RENDERING  #######################

        private static void PrintNode(Edge edge, Location parent, string indent, bool isLast, int depth, int maxDepth, HashSet<string> expanded, HashSet<string> path)
        {
            var connector = isLast ? Elbow : Tee;
            var location = edge.Target;

            var suffix = StopReason(location, parent, depth, maxDepth, expanded, path);
            var expandable = suffix == null;

            WriteTruncated($"{indent}{connector}{edge.Label} {Describe(location)}{suffix}");

            if (!expandable) return;

            expanded.Add(location.Name);
            path.Add(location.Name);

            var childIndent = indent + (isLast ? Space : Pipe);
            var children = ChildrenOf(location, parent);
            for (int i = 0; i < children.Count; i++)
                PrintNode(children[i], location, childIndent, i == children.Count - 1, depth + 1, maxDepth, expanded, path);

            path.Remove(location.Name);
        }

        /// <summary>Why the walk stops at this node - null when the node should be expanded.</summary>
        private static string? StopReason(Location location, Location parent, int depth, int maxDepth, HashSet<string> expanded, HashSet<string> path)
        {
            if (location.HasCoordinate) return string.Empty;            // anchor - the chain ends here
            if (path.Contains(location.Name)) return "  (cycle)";
            if (expanded.Contains(location.Name)) return "  (see above)";
            if (depth >= maxDepth) return "  (...)";
            if (ChildrenOf(location, parent).Count == 0) return "  (dead end)";
            return null;
        }

        /// <summary>Everything the given Location can be derived from, except the way back to its parent.</summary>
        private static List<Edge> ChildrenOf(Location location, Location? parent = null)
        {
            var edges = new List<Edge>();

            // "location = other + dx,dy"
            foreach (var vectorPosition in location.VectorPositions)
            {
                var vector = vectorPosition.Vector;
                edges.Add(new Edge(vectorPosition.Location, $"= {Signed(vector.X)},{Signed(vector.Y)} from"));
            }

            // line [A, B, C] : B is the middle between A and C
            foreach (var line in location.InlinePositions)
            {
                if (line.Length != 3) continue;

                if (ReferenceEquals(line[1], location))
                {
                    edges.Add(new Edge(line[0], "mid-of "));
                    edges.Add(new Edge(line[2], "mid-of "));
                }
                else if (ReferenceEquals(line[0], location))
                {
                    edges.Add(new Edge(line[1], "ext-mid"));
                    edges.Add(new Edge(line[2], "ext-end"));
                }
                else if (ReferenceEquals(line[2], location))
                {
                    edges.Add(new Edge(line[1], "ext-mid"));
                    edges.Add(new Edge(line[0], "ext-end"));
                }
            }

            return edges
                .Where(e => !ReferenceEquals(e.Target, location))                       // self reference
                .Where(e => parent == null || !ReferenceEquals(e.Target, parent))       // the relation we just came from
                .DistinctBy(e => (e.Target.Name, e.Label))                              // same relation stated twice
                .OrderByDescending(e => e.Target.HasCoordinate)                         // anchors first - the useful ones
                .ToList();
        }

        // #######################  HELPERS  #######################

        private static List<List<Location>> BuildComponents(List<Location> locations)
        {
            var visited = new HashSet<string>();
            var components = new List<List<Location>>();

            foreach (var start in locations)
            {
                if (!visited.Add(start.Name)) continue;

                var component = new List<Location>();
                var queue = new Queue<Location>();
                queue.Enqueue(start);

                while (queue.Count > 0)
                {
                    var current = queue.Dequeue();
                    component.Add(current);

                    foreach (var neighbour in NeighboursOf(current))
                        if (visited.Add(neighbour.Name))
                            queue.Enqueue(neighbour);
                }
                components.Add(component);
            }
            return components;
        }

        private static IEnumerable<Location> NeighboursOf(Location location)
        {
            foreach (var vectorPosition in location.VectorPositions)
                yield return vectorPosition.Location;

            foreach (var line in location.InlinePositions)
                foreach (var member in line)
                    if (!ReferenceEquals(member, location))
                        yield return member;
        }

        private static string Describe(Location location)
            => location.HasCoordinate ? $"{location.Name} # {location.CoordinateAsString}" : $"{location.Name} ?";

        private static string Signed(float value) => value >= 0 ? $"+{value:0.##}" : $"{value:0.##}";

        private static void WriteTruncated(string line)
            => Console.WriteLine(line.Length <= MaxLineWidth ? line : string.Concat(line.AsSpan(0, MaxLineWidth - 1), "~"));

        private static void Header(string title)
        {
            Console.WriteLine();
            Console.WriteLine(new string('-', Math.Min(MaxLineWidth, title.Length + 6)));
            Console.WriteLine($"-- {title}");
            Console.WriteLine(new string('-', Math.Min(MaxLineWidth, title.Length + 6)));
        }

        private sealed record Edge(Location Target, string Label);
    }
}
