using System.Collections.Immutable;

namespace AdventOfCode.Days.Year2026;

internal class Day04 : DayOfYear2026<Day04, ImmutableArray<string>>
{
    public override int Number => 4;

    protected override ImmutableArray<string> ParseInput()
    {
        var inputSpan = Input.AsSpan();
        var lineRanges = inputSpan.Split(Environment.NewLine);
        var array = ImmutableArray<string>.Empty;
        foreach (var range in lineRanges)
        {
            var line = inputSpan[range];
            array = array.Add(line.ToString());
        }

        return array;
    }
    
    public override string FirstPart() => 
        ParsedInput.Value.Sum(CalculateMinimalInstructionCount).ToString();

    public override string SecondPart() => 
        CalculateMinimalInstructionCount(string.Join("", ParsedInput.Value)).ToString();

    private static long CalculateMinimalInstructionCount(string barcode)
    {
        var chars = barcode.Distinct().Where(c => c != '?').ToImmutableArray();
        if (chars is [] or [_] /* if only '?' or just one character/color */)
            return 1L;

        var trimmed = barcode.TrimEnd('?'); // Placeholders at the end can be ignored
        var instructionCount = chars.Length;
        outer: while (true)
        {
            var chunks = trimmed.Chunk(instructionCount).ToImmutableArray();
            for (var j = 0L; j < instructionCount; ++j)
            {
                var chunkChars = chunks
                    .SelectMany<char[], char>(chunk => chunk.Length > j ? [chunk[j]] : [])
                    .Distinct()
                    .Where(c => c != '?')
                    .ToImmutableArray();
                if (chunkChars is not [_, _, ..] /* continue if only one same char for each chunk or none (i.e. all are '?')*/)
                    continue;
                // if it doesn't work for any position, then the instruction count needs to be increased and the whole process repeated
                ++instructionCount;
                continue outer;
            }
            
            // if no issues found, then the current instructionCount works
            break;
        }

        return instructionCount;
    }
}