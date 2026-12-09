using System.Collections.Immutable;
using AdventOfCode.Extensions;

namespace AdventOfCode.Days.Year2026;

internal class Day09 : DayOfYear2026<Day09, ImmutableDictionary<Pos2D, Day09.Tile>>
{
    internal enum Tile
    {
        Obstruction,
        Damaged,
        Vertical,
        Horizontal,
        BelowRight,
        BelowLeft,
        AboveRight,
        AboveLeft,
    }

    private static Tile ToTile(char tile) => tile switch
    {
        '#' => Tile.Obstruction,
        '.' => Tile.Damaged,
        '|' => Tile.Vertical,
        '-' => Tile.Horizontal,
        'F' => Tile.BelowRight,
        '7' => Tile.BelowLeft,
        'L' => Tile.AboveRight,
        'J' => Tile.AboveLeft,
        _ => throw new ArgumentOutOfRangeException(nameof(tile), tile, null)
    };

    private static char ToChar(Tile tile) => tile switch
    {
        Tile.Obstruction => '#',
        Tile.Damaged => '.',
        Tile.Vertical => '|',
        Tile.Horizontal => '-',
        Tile.BelowRight => 'F',
        Tile.BelowLeft => '7',
        Tile.AboveRight => 'L',
        Tile.AboveLeft => 'J',
        _ => throw new ArgumentOutOfRangeException(nameof(tile), tile, null)
    };

    private static long BasePrintTime(Tile tile) => tile switch
    {
        Tile.Vertical => 2L,
        Tile.Horizontal => 3L,
        Tile.BelowRight => 5L,
        Tile.BelowLeft => 7L,
        Tile.AboveRight => 11L,
        Tile.AboveLeft => 13L,
        _ => 0
    };

    private static long PrintTime(long x, long y, Tile tile) =>
        tile is not (Tile.Vertical or Tile.Horizontal or Tile.BelowRight or Tile.BelowLeft or Tile.AboveRight
            or Tile.AboveLeft)
            ? 0L
            : BasePrintTime(tile) * (1 + y + 1000 * x);

    public override int Number => 9;

    protected override ImmutableDictionary<Pos2D, Tile> ParseInput()
    {
        var inputSpan = Input.AsSpan();
        var lineRanges = inputSpan.Split(Environment.NewLine);
        var map = ImmutableDictionary<Pos2D, Tile>.Empty;
        var y = 0L;
        foreach (var range in lineRanges)
        {
            var line = inputSpan[range];
            var x = 0L;
            foreach (var charTile in line)
            {
                map = map.Add((x, y), ToTile(charTile));
                ++x;
            }

            ++y;
        }

        return map;
    }

    public override string FirstPart()
    {
        var map = ParsedInput.Value;
        var done = true;
        while (done)
        {
            done = false;
            var damaged = map.Where(kvp => kvp.Value == Tile.Damaged).ToImmutableArray();
            foreach (var kvp in damaged)
            {
                if (GetUniquePossibleTile(kvp.Key, map) is not { } tile)
                    continue;

                done = true;
                map = map.SetItem(kvp.Key, tile);
            }
        }

        return map.Sum(kvp => PrintTime(kvp.Key.X, kvp.Key.Y, kvp.Value)).ToString();
    }

    public override string SecondPart()
    {
        var map = ParsedInput.Value;
        var done = true;
        while (done)
        {
            done = false;
            var damaged = map.Where(kvp => kvp.Value == Tile.Damaged).ToImmutableArray();
            foreach (var kvp in damaged)
            {
                if (GetUniquePossibleTile(kvp.Key, map) is { } tile)
                {
                    done = true;
                    map = map.SetItem(kvp.Key, tile);
                }
            }

            if (!done)
            {
                damaged = [.. map.Where(kvp => kvp.Value == Tile.Damaged)];

                var groups = GetDamagedGroups(damaged);
                foreach (var group in groups)
                {
                    if (FindSplit(group, map) is { Position: var splitPosition, Tile: var splitTile })
                    {
                        done = true;
                        map = map.SetItem(splitPosition, splitTile);
                    }
                }
            }

            if (!done)
            {
                damaged = [.. map.Where(kvp => kvp.Value == Tile.Damaged)];

                var groups = GetDamagedGroups(damaged);
                mostOuter: foreach (var group in groups)
                {
                    var entryPoints = GetEntryPoints(group, map);
                    for (var i = 0; i < entryPoints.Length; i++)
                    {
                        var (firstEntryPoint, firstDamaged) = entryPoints[i];
                        for (var j = 0; j < entryPoints.Length; j++)
                        {
                            var (secondEntryPoint, secondDamaged) = entryPoints[j];
                            var manhattanDistance = Math.Abs(firstDamaged.X - secondDamaged.X) +  Math.Abs(firstDamaged.Y - secondDamaged.Y);
                            if (manhattanDistance == 1)
                            {
                                var endOfFirstEntryPoint = GetEndOfPath(firstEntryPoint, firstDamaged, map);
                                if (endOfFirstEntryPoint == secondEntryPoint)
                                {
                                    if (GetNonShortcuttingTile(firstDamaged, firstEntryPoint, secondDamaged, map) is
                                        {} firstTile)
                                    {
                                        map = map.SetItem(firstDamaged, firstTile);
                                        done = true;
                                    }

                                    if (GetNonShortcuttingTile(secondDamaged, secondEntryPoint, firstDamaged, map) is
                                        { } secondTile)
                                    {
                                        map = map.SetItem(secondDamaged, secondTile);
                                        done = true;
                                    }

                                    if (done)
                                        break mostOuter;
                                }

                                static Tile? GetNonShortcuttingTile(Pos2D oneDamaged, Pos2D oneEntryPoint,
                                    Pos2D otherDamaged, ImmutableDictionary<Pos2D, Tile> map)
                                {
                                    var neighbors = oneDamaged.Neighbors
                                        .Where(n => n != oneEntryPoint && n != otherDamaged)
                                        .Select(n => (n, map.GetValueOrDefault(n, Tile.Obstruction)))
                                        .Where(t => t.Item2 is Tile.Damaged)
                                        .ToArray();
                                    if (neighbors is [var (position, _)])
                                    {
                                        var abovePoint = (oneDamaged.X, oneDamaged.Y - 1);
                                        var belowPoint = (oneDamaged.X, oneDamaged.Y + 1);
                                        var leftPoint = (oneDamaged.X - 1, oneDamaged.Y);
                                        var rightPoint = (oneDamaged.X + 1, oneDamaged.Y);
                                        if (oneEntryPoint == abovePoint || position == abovePoint)
                                        {
                                            if (oneEntryPoint == belowPoint || position == belowPoint)
                                                return Tile.Vertical;
                                            if (oneEntryPoint == leftPoint || position == leftPoint)
                                                return Tile.AboveLeft;
                                            if (oneEntryPoint == rightPoint || position == rightPoint)
                                                return Tile.AboveRight;
                                        }

                                        if (oneEntryPoint == belowPoint || position == belowPoint)
                                        {
                                            if (oneEntryPoint == leftPoint || position == leftPoint)
                                                return Tile.BelowLeft;
                                            if (oneEntryPoint == rightPoint || position == rightPoint)
                                                return Tile.BelowRight;
                                        }

                                        if ((oneEntryPoint == leftPoint || position == leftPoint)
                                            && (oneEntryPoint == rightPoint || position == rightPoint))
                                            return Tile.Horizontal;
                                    }

                                    return null;
                                }
                            }
                        }
                    }

                    static Pos2D GetEndOfPath(Pos2D start, Pos2D previous, ImmutableDictionary<(long X, long Y), Tile> map)
                    {
                        var current = start;
                        var currentTile = map[current];
                        while (currentTile != Tile.Damaged)
                        {
                            var (one, other) = GetPositionsOnEnds(current, map);
                            var next = one == previous ? other : one;
                            previous = current;
                            current = next;
                            currentTile = map[current];
                        }

                        return previous;

                        static (Pos2D One, Pos2D Other) GetPositionsOnEnds(Pos2D start,
                            ImmutableDictionary<(long X, long Y), Tile> map)
                        {
                            var tile = map[start];
                            return tile switch
                            {
                                Tile.Horizontal => ((start.X - 1, start.Y), (start.X + 1, start.Y)),
                                Tile.Vertical => ((start.X, start.Y - 1), (start.X, start.Y + 1)),
                                Tile.AboveLeft => ((start.X, start.Y - 1), (start.X - 1, start.Y)),
                                Tile.AboveRight => ((start.X, start.Y - 1), (start.X + 1, start.Y)),
                                Tile.BelowLeft => ((start.X, start.Y + 1), (start.X - 1, start.Y)),
                                Tile.BelowRight => ((start.X, start.Y + 1), (start.X + 1, start.Y)),
                                _ => throw new ArgumentOutOfRangeException()
                            };
                        }
                    }

                    static ImmutableArray<(Pos2D EntryPoint, Pos2D Damaged)> GetEntryPoints(ImmutableArray<Pos2D> groupOfDamaged,
                        ImmutableDictionary<Pos2D, Tile> map)
                    {
                        var ret = ImmutableArray<(Pos2D, Pos2D)>.Empty;
                        foreach (var damaged in groupOfDamaged)
                        {
                            var leftPoint = (damaged.X - 1, damaged.Y);
                            var rightPoint = (damaged.X + 1, damaged.Y);
                            var abovePoint = (damaged.X, damaged.Y - 1);
                            var belowPoint = (damaged.X, damaged.Y + 1);
                            var left = map.GetValueOrDefault(leftPoint, Tile.Obstruction);
                            var right = map.GetValueOrDefault(rightPoint, Tile.Obstruction);
                            var above = map.GetValueOrDefault(abovePoint, Tile.Obstruction);
                            var below = map.GetValueOrDefault(belowPoint, Tile.Obstruction);
                            if (left is Tile.BelowRight or Tile.AboveRight or Tile.Horizontal)
                                ret = ret.Add((leftPoint, damaged));
                            if (right is Tile.BelowLeft or Tile.AboveLeft or Tile.Horizontal)
                                ret = ret.Add((rightPoint, damaged));
                            if (above is Tile.BelowRight or Tile.BelowLeft or Tile.Vertical)
                                ret = ret.Add((abovePoint, damaged));
                            if (below is Tile.AboveRight or Tile.AboveLeft or Tile.Vertical)
                                ret = ret.Add((belowPoint, damaged));
                        }

                        return ret;
                    }
                }
            }
        }

        return map.Sum(kvp => PrintTime(kvp.Key.X, kvp.Key.Y, kvp.Value)).ToString();
    }

    private static Tile? GetUniquePossibleTile(
        Pos2D position,
        ImmutableDictionary<Pos2D, Tile> map)
    {
        var left = map.GetValueOrDefault((position.X - 1, position.Y), Tile.Obstruction);
        var right = map.GetValueOrDefault((position.X + 1, position.Y), Tile.Obstruction);
        var above = map.GetValueOrDefault((position.X, position.Y - 1), Tile.Obstruction);
        var below = map.GetValueOrDefault((position.X, position.Y + 1), Tile.Obstruction);

        var possibleTiles = ImmutableArray<Tile>.Empty;

        if (Vertical(above, below, left, right))
            possibleTiles = possibleTiles.Add(Tile.Vertical);
        if (Horizontal(above, below, left, right))
            possibleTiles = possibleTiles.Add(Tile.Horizontal);
        if (BelowRight(above, below, left, right))
            possibleTiles = possibleTiles.Add(Tile.BelowRight);
        if (BelowLeft(above, below, left, right))
            possibleTiles = possibleTiles.Add(Tile.BelowLeft);
        if (AboveRight(above, below, left, right))
            possibleTiles = possibleTiles.Add(Tile.AboveRight);
        if (AboveLeft(above, below, left, right))
            possibleTiles = possibleTiles.Add(Tile.AboveLeft);

        return possibleTiles is [var tile] ? tile : null;

        static bool Vertical(Tile above, Tile below, Tile left, Tile right) =>
            above is Tile.BelowRight or Tile.BelowLeft or Tile.Vertical
            && below is Tile.AboveRight or Tile.AboveLeft or Tile.Vertical
            ||
            above is Tile.Damaged or Tile.BelowRight or Tile.BelowLeft or Tile.Vertical
            && below is Tile.Damaged or Tile.AboveRight or Tile.AboveLeft or Tile.Vertical
            && left is Tile.Obstruction or Tile.BelowLeft or Tile.AboveLeft or Tile.Vertical
            && right is Tile.Obstruction or Tile.BelowRight or Tile.AboveRight or Tile.Vertical;

        static bool Horizontal(Tile above, Tile below, Tile left, Tile right) =>
            left is Tile.BelowRight or Tile.AboveRight or Tile.Horizontal
            && right is Tile.BelowLeft or Tile.AboveLeft or Tile.Horizontal
            ||
            above is Tile.Obstruction or Tile.AboveRight or Tile.AboveLeft or Tile.Horizontal
            && below is Tile.Obstruction or Tile.BelowRight or Tile.BelowLeft or Tile.Horizontal
            && left is Tile.Damaged or Tile.BelowRight or Tile.AboveRight or Tile.Horizontal
            && right is Tile.Damaged or Tile.BelowLeft or Tile.AboveLeft or Tile.Horizontal;

        static bool BelowRight(Tile above, Tile below, Tile left, Tile right) =>
            right is Tile.BelowLeft or Tile.AboveLeft or Tile.Horizontal
            && below is Tile.AboveRight or Tile.AboveLeft or Tile.Vertical
            ||
            left is Tile.Obstruction or Tile.BelowLeft or Tile.AboveLeft or Tile.Vertical
            && right is Tile.Damaged or Tile.BelowLeft or Tile.AboveLeft or Tile.Horizontal
            && above is Tile.Obstruction or Tile.AboveRight or Tile.AboveLeft or Tile.Horizontal
            && below is Tile.Damaged or Tile.AboveRight or Tile.AboveLeft or Tile.Vertical;

        static bool BelowLeft(Tile above, Tile below, Tile left, Tile right) =>
            left is Tile.BelowRight or Tile.AboveRight or Tile.Horizontal
            && below is Tile.AboveRight or Tile.AboveLeft or Tile.Vertical
            ||
            left is Tile.Damaged or Tile.BelowRight or Tile.AboveRight or Tile.Horizontal
            && right is Tile.Obstruction or Tile.BelowRight or Tile.AboveRight or Tile.Vertical
            && above is Tile.Obstruction or Tile.AboveRight or Tile.AboveLeft or Tile.Horizontal
            && below is Tile.Damaged or Tile.AboveRight or Tile.AboveLeft or Tile.Vertical;

        static bool AboveRight(Tile above, Tile below, Tile left, Tile right) =>
            right is Tile.BelowLeft or Tile.AboveLeft or Tile.Horizontal
            && above is Tile.BelowRight or Tile.BelowLeft or Tile.Vertical
            ||
            left is Tile.Obstruction or Tile.BelowLeft or Tile.AboveLeft or Tile.Vertical
            && right is Tile.Damaged or Tile.BelowLeft or Tile.AboveLeft or Tile.Horizontal
            && above is Tile.Damaged or Tile.BelowRight or Tile.BelowLeft or Tile.Vertical
            && below is Tile.Obstruction or Tile.BelowRight or Tile.BelowLeft or Tile.Horizontal;

        static bool AboveLeft(Tile above, Tile below, Tile left, Tile right) =>
            left is Tile.AboveRight or Tile.BelowRight or Tile.Horizontal
            && above is Tile.BelowRight or Tile.BelowLeft or Tile.Vertical
            ||
            left is Tile.Damaged or Tile.AboveRight or Tile.BelowRight or Tile.Horizontal
            && right is Tile.Obstruction or Tile.AboveRight or Tile.BelowRight or Tile.Vertical
            && above is Tile.Damaged or Tile.BelowRight or Tile.BelowLeft or Tile.Vertical
            && below is Tile.Obstruction or Tile.BelowRight or Tile.BelowLeft or Tile.Horizontal;
    }

    private static (Pos2D Position, Tile Tile)? FindSplit(ImmutableArray<Pos2D> group,
        ImmutableDictionary<Pos2D, Tile> map)
    {
        var groupSet = group.ToHashSet();
        foreach (var current in group)
        {
            var neighbors = current.Neighbors.Where(groupSet.Contains).ToArray();
            if (neighbors.Length == 2)
            {
                var setWithoutCurrent = group.Remove(current).ToHashSet();
                var left = map.GetValueOrDefault((current.X - 1, current.Y), Tile.Obstruction);
                var right = map.GetValueOrDefault((current.X + 1, current.Y), Tile.Obstruction);
                var above = map.GetValueOrDefault((current.X, current.Y - 1), Tile.Obstruction);
                var below = map.GetValueOrDefault((current.X, current.Y + 1), Tile.Obstruction);
                if (left is Tile.Damaged && right is Tile.Damaged)
                {
                    var leftGroup = GetDamagedGroup((current.X - 1, current.Y), setWithoutCurrent);
                    if (leftGroup.Contains((current.X + 1, current.Y)))
                        continue; // current ist kein Trennpunkt, die Parität sagt dann nichts aus
                    var rightGroup = GetDamagedGroup((current.X + 1, current.Y), setWithoutCurrent);
                    if (above is Tile.BelowLeft or Tile.BelowRight or Tile.Vertical
                        && below is Tile.BelowLeft or Tile.BelowRight or Tile.Horizontal or Tile.Obstruction)
                    {
                        var leftGroupCount = CountEntryPoints(leftGroup, map);
                        var rightGroupCount = CountEntryPoints(rightGroup, map);
                        if (leftGroupCount % 2 == 1 && rightGroupCount % 2 == 0)
                            return (current, Tile.AboveLeft);
                        if (rightGroupCount % 2 == 1 && leftGroupCount % 2 == 0)
                            return (current, Tile.AboveRight);
                    }
                    else if (below is Tile.AboveRight or Tile.AboveLeft or Tile.Vertical
                             && above is Tile.AboveRight or Tile.AboveLeft or Tile.Horizontal or Tile.Obstruction)
                    {
                        var leftGroupCount = CountEntryPoints(leftGroup, map);
                        var rightGroupCount = CountEntryPoints(rightGroup, map);
                        if (leftGroupCount % 2 == 1 && rightGroupCount % 2 == 0)
                            return (current, Tile.BelowLeft);
                        if (rightGroupCount % 2 == 1 && leftGroupCount % 2 == 0)
                            return (current, Tile.BelowRight);
                    }
                }
                else if (above is Tile.Damaged && below is Tile.Damaged)
                {
                    var aboveGroup = GetDamagedGroup((current.X, current.Y - 1), setWithoutCurrent);
                    if (aboveGroup.Contains((current.X, current.Y + 1)))
                        continue; // current ist kein Trennpunkt, die Parität sagt dann nichts aus
                    var belowGroup = GetDamagedGroup((current.X, current.Y + 1), setWithoutCurrent);
                    if (left is Tile.AboveRight or Tile.BelowRight or Tile.Horizontal
                        && right is Tile.AboveRight or Tile.BelowRight or Tile.Vertical or Tile.Obstruction)
                    {
                        var aboveGroupCount = CountEntryPoints(aboveGroup, map);
                        var belowGroupCount = CountEntryPoints(belowGroup, map);
                        if (aboveGroupCount % 2 == 1 && belowGroupCount % 2 == 0)
                            return (current, Tile.AboveLeft);
                        if (belowGroupCount % 2 == 1 && aboveGroupCount % 2 == 0)
                            return (current, Tile.BelowLeft);
                    }
                    else if (right is Tile.AboveLeft or Tile.BelowLeft or Tile.Horizontal
                             && left is Tile.AboveLeft or Tile.BelowLeft or Tile.Vertical or Tile.Obstruction)
                    {
                        var aboveGroupCount = CountEntryPoints(aboveGroup, map);
                        var belowGroupCount = CountEntryPoints(belowGroup, map);
                        if (aboveGroupCount % 2 == 1 && belowGroupCount % 2 == 0)
                            return (current, Tile.AboveRight);
                        if (belowGroupCount % 2 == 1 && aboveGroupCount % 2 == 0)
                            return (current, Tile.BelowRight);
                    }
                }
            }
        }

        return null;
    }

    private static long CountEntryPoints(ImmutableArray<Pos2D> groupOfDamaged,
        ImmutableDictionary<Pos2D, Tile> map)
    {
        var count = 0L;
        foreach (var damaged in groupOfDamaged)
        {
            var left = map.GetValueOrDefault((damaged.X - 1, damaged.Y), Tile.Obstruction);
            var right = map.GetValueOrDefault((damaged.X + 1, damaged.Y), Tile.Obstruction);
            var above = map.GetValueOrDefault((damaged.X, damaged.Y - 1), Tile.Obstruction);
            var below = map.GetValueOrDefault((damaged.X, damaged.Y + 1), Tile.Obstruction);
            if (left is Tile.BelowRight or Tile.AboveRight or Tile.Horizontal)
                ++count;
            if (right is Tile.BelowLeft or Tile.AboveLeft or Tile.Horizontal)
                ++count;
            if (above is Tile.BelowRight or Tile.BelowLeft or Tile.Vertical)
                ++count;
            if (below is Tile.AboveRight or Tile.AboveLeft or Tile.Vertical)
                ++count;
        }

        return count;
    }

    private static ImmutableArray<ImmutableArray<Pos2D>> GetDamagedGroups(
        ImmutableArray<KeyValuePair<Pos2D, Tile>> damaged)
    {
        var ret = ImmutableArray<ImmutableArray<Pos2D>>.Empty;
        var remaining = damaged.Select(kvp => kvp.Key).ToHashSet();
        while (remaining.Count > 0)
            ret = ret.Add(GetDamagedGroup(remaining.First(), remaining));

        return ret;
    }

    private static ImmutableArray<Pos2D> GetDamagedGroup(Pos2D start, HashSet<Pos2D> remaining)
    {
        var group = ImmutableArray<Pos2D>.Empty;
        var queue = new Queue<Pos2D>();
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (!remaining.Remove(current))
                continue;
            group = group.Add(current);
            remaining.Remove(current);
            var sequence = current.Neighbors.Where(remaining.Contains);
            foreach (var neighbor in sequence)
                queue.Enqueue(neighbor);
        }

        return group;
    }
}