using System.Collections.Immutable;

namespace AdventOfCode.Days.Year2026;

internal class Day06 : DayOfYear2026<Day06, ImmutableDictionary<long, Day06.Node>>
{
    public override int Number => 6;

    internal class Node(long id)
    {
        public long Id => id;
        public Node? N0 { get; set; }
        public Node? N1 { get; set; }
        public Node? N2 { get; set; }
        public Node? N3 { get; set; }
    }

    protected override ImmutableDictionary<long, Node> ParseInput()
    {
        var lines = Input.Split(Environment.NewLine);
        var map = ImmutableDictionary<long, Node>.Empty;
        foreach (var line in lines)
        {
            var lineParts = line.Split('-');
            var leftNumber = long.Parse(lineParts[0]);
            if (!map.TryGetValue(leftNumber, out var node))
            {
                node = new(leftNumber);
                map = map.Add(leftNumber, node);
            }
            var listParts = lineParts[1].Split(',');
            foreach (var listPart in listParts)
            {
                var rightNumber = long.Parse(listPart);
                if (!map.TryGetValue(rightNumber, out var rNode))
                {
                    rNode = new(rightNumber);
                    map = map.Add(rightNumber, rNode);
                }
                Set(node, rNode);
                Set(rNode, node);

                continue;

                void Set(Node n0, Node n1)
                {
                    if (n0.N0 is null)
                        n0.N0 = n1;
                    else if (n0.N1 is null)
                        n0.N1 = n1;
                    else if (n0.N2 is null)
                        n0.N2 = n1;
                    else if (n0.N3 is null)
                        n0.N3 = n1;
                }
            }
        }

        return map;
    }

    public override string FirstPart()
    {
        var map = ParsedInput.Value;
        var remainingSet = new HashSet<Node>(map.Values);
        while (remainingSet.Count > 1)
        {
            var newSet = new HashSet<Node>();
            foreach (var node in remainingSet)
            {
                if (new[] { node.N0, node.N1, node.N2, node.N3 }
                        .OfType<Node>()
                        .Count(n => remainingSet.Contains(n)) == 4)
                    newSet.Add(node);
            }
            remainingSet = newSet;
        }

        return remainingSet.First().Id.ToString();
    }

    public override string SecondPart()
    {
        var gtNode1 = SampleNumber == 1 ? (11L, 20L) : (47L, 30L);
        var gtNode2 = SampleNumber == 1 ? (10L, 22L) : (29L, 59L);
        var gtNode3 = SampleNumber == 1 ? (12L, 20L) : (56L, 35L);

        var map = ParsedInput.Value;
        var corners = map.Values.Where(n => n.N2 is null).ToImmutableArray();
        var node1 = map[1L];
        var node2 = map[2L];
        var node3 = map[3L];
        var nodeReturn = map[SampleNumber is 1 ? 7 : 2026];
        foreach (var corner in corners)
        {
            var n0Map = GetCoords(c => c.N0!);
            if (Check(n0Map) is {} n0Result)
                return n0Result;
            var n1Map = GetCoords(c => c.N1!);
            if (Check(n1Map) is {} n1Result)
                return n1Result;
            continue;

            string? Check(Dictionary<Node, (long X, long Y)> coordsMap)
            {
                var coords1 = coordsMap[node1];
                var coords2 = coordsMap[node2];
                var coords3 = coordsMap[node3];

                var vec = (gtNode1.Item1 - coords1.X, gtNode1.Item2 - coords1.Y);
                if ((coords2.X + vec.Item1, coords2.Y + vec.Item2) != gtNode2
                    || (coords3.X + vec.Item1, coords3.Y + vec.Item2) != gtNode3)
                    return null;

                var coordsCoords = coordsMap[nodeReturn];
                return $"{coordsCoords.X + vec.Item1},{coordsCoords.Y + vec.Item2}";
            }

            Dictionary<Node, (long X, long Y)> GetCoords(Func<Node, Node> getDown)
            {
                var coordinates = new Dictionary<Node, (long X, long Y)>(corners.Length)
                {
                    [corner] = (0, 0)
                };
                var currentColumn = new List<Node> { corner };

                // Do first column
                var down = getDown(corner);
                var y = 1L;
                while (!corners.Contains(down))
                {
                    coordinates[down] = (0, y);
                    currentColumn.Add(down);
                    down = new[] { down.N0, down.N1, down.N2, down.N3 }
                        .OfType<Node>()
                        .Single(n => !coordinates.ContainsKey(n) && n.N3 is null);
                    ++y;
                }

                coordinates[down] = (0, y);
                currentColumn.Add(down);

                // Do all other columns
                var firstOfNextColumn = new[] { currentColumn[0].N0, currentColumn[0].N1, currentColumn[0].N2, currentColumn[0].N3 }
                    .OfType<Node>()
                    .SingleOrDefault(n => !coordinates.ContainsKey(n));

                while (firstOfNextColumn is not null)
                {
                    var firstOfCurrentColumnCoords = coordinates[currentColumn[0]];
                    var nextX = firstOfCurrentColumnCoords.X + 1;
                    var nextColumn = new List<Node>();
                    foreach (var node in currentColumn)
                    {
                        var next = new[] { node.N0, node.N1, node.N2, node.N3 }
                            .OfType<Node>()
                            .Single(n => !coordinates.ContainsKey(n));
                        var nodeCoords = coordinates[node];
                        coordinates[next] = (nextX, nodeCoords.Y);
                        nextColumn.Add(next);
                    }
                    currentColumn = nextColumn;
                    firstOfNextColumn = new[] { currentColumn[0].N0, currentColumn[0].N1, currentColumn[0].N2, currentColumn[0].N3 }
                        .OfType<Node>()
                        .SingleOrDefault(n => !coordinates.ContainsKey(n));
                }

                return coordinates;
            }
        }

        return Consts.NoSolutionFound;
    }
}