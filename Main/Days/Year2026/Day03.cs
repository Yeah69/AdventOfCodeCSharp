using System.Collections.Immutable;

namespace AdventOfCode.Days.Year2026;

internal class Day03 : DayOfYear2026<Day03, (long Width, long Height, ImmutableHashSet<(long X, long Y)>)>
{
    public override int Number => 3;

    protected override (long Width, long Height, ImmutableHashSet<(long X, long Y)>) ParseInput()
    {
        var inputSpan = Input.AsSpan();
        var lineRanges = inputSpan.Split(Environment.NewLine);
        var parsedInput = ImmutableHashSet<(long X, long Y)>.Empty;
        var y = 0;
        var width = 0;
        var height = 0;
        foreach (var range in lineRanges)
        {
            var line = inputSpan[range];
            var x = 0;
            foreach (var c in line)
            {
                if (c == '#')
                    parsedInput = parsedInput.Add((x, y));
                if (width < x)
                    width = x;
                ++x;
            }
            if (height < y)
                height = y;
            ++y;
        }

        return (width + 1, height + 1, parsedInput);
    }
    
    public override string FirstPart() => 
        SolvePart(rotatedToo: false);

    public override string SecondPart() => 
        SolvePart(rotatedToo: true);

    public string SolvePart(bool rotatedToo)
    {
        var (width, height, trees) = ParsedInput.Value;
        var squareCount = 0L;
        var maxEdgeLength = Math.Max(width, height) - 1 ;
        foreach (var (x, y) in trees)
        {
            var edgeLength = maxEdgeLength;
            while (edgeLength > 0)
            {
                if (trees.Contains((x + edgeLength, y + edgeLength))
                    && trees.Contains((x, y + edgeLength))
                    && trees.Contains((x + edgeLength, y)))
                    squareCount++;
                if (rotatedToo)
                {
                    for (var i = edgeLength - 1; i > 0; i--)
                    {
                        var j = edgeLength - i;
                        if (trees.Contains((x + i, y + j))
                            && trees.Contains((x + i - j, y + j + i))
                            && trees.Contains((x - j, y + i)))
                            squareCount++;
                    }
                }
                edgeLength--;
            }
        }
        return squareCount.ToString();
    }
}