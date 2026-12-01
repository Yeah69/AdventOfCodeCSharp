using System.Collections.Immutable;

namespace AdventOfCode.Days.Year2026;

internal class Day12 : DayOfYear2026<Day12, ImmutableArray<long>>
{
    public override int Number => 12;

    protected override ImmutableArray<long> ParseInput()
    {
        var inputSpan = Input.AsSpan();
        var lineRanges = inputSpan.Split(Environment.NewLine);
        var parsedInput = new List<long>();
        foreach (var range in lineRanges)
        {
            var line = inputSpan[range];
            var number = long.Parse(line);
            parsedInput.Add(number);
        }

        return [..parsedInput];
    }
    
    public override string FirstPart()
    {
        return Consts.NoSolutionFound;
    }

    public override string SecondPart()
    {
        return Consts.NoSolutionFound;
    }
}