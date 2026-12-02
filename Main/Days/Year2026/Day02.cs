using System.Collections.Immutable;

namespace AdventOfCode.Days.Year2026;

internal class Day02 : DayOfYear2026<Day02, ImmutableArray<long>>
{
    public override int Number => 2;

    private readonly ImmutableDictionary<char, long> _positions = ImmutableDictionary.Create<char, long>()
        .Add('r', 0L)
        .Add('o', 1L)
        .Add('y', 2L)
        .Add('g', 3L)
        .Add('b', 4L)
        .Add('v', 5L);

    private long PositionsCount => _positions.Count;

    protected override ImmutableArray<long> ParseInput() => 
        [..Input.Select(c => _positions[c])];

    public override string FirstPart() =>
        SolvePart(ParsedInput.Value);

    public override string SecondPart()
    {
        var map = ParsedInput.Value.GroupBy(l => l).ToDictionary(g => g.Key, g => g.Count());
        var current = 0L;
        var list = new List<KeyValuePair<long, int>>();
        while (map.Count > 0)
        {
            var kvp = map.MaxBy(kvp => CalculateSteps(current, kvp.Key));
            current = kvp.Key;
            list.Add(kvp);
            map.Remove(kvp.Key);
        }
        return SolvePart([..list.SelectMany(kvp => Enumerable.Repeat(kvp.Key, kvp.Value))]);
    }

    private string SolvePart(ImmutableArray<long> input)
    {
        var current = 0L;
        var steps = 0L;
        foreach (var next in input)
        {
            steps += CalculateSteps(current, next);
            current = next;
        }
        return steps.ToString();
    }

    private long CalculateSteps(long current, long next) => 
        (next > current ? 0L : PositionsCount) + next - current;
}