using System.Collections.Immutable;

namespace AdventOfCode.Days.Year2026;

internal class Day01 : DayOfYear2026<Day01, ImmutableArray<long>>
{
    public override int Number => 1;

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
    
    public override string FirstPart() =>
        SolvePart(true);

    public override string SecondPart() =>
        SolvePart(false);

    private string SolvePart(bool descending)
    {
        var groups = ParsedInput.Value.GroupBy(x => x);
        var ordered = descending ? groups.OrderByDescending(g => g.Count()) : groups.OrderBy(g => g.Count());
        return ordered
            .Select(g => g.Key)
            .Take(3)
            .Aggregate(1L, (a, b) => a * b)
            .ToString();
    }
}