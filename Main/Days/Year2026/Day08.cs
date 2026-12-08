namespace AdventOfCode.Days.Year2026;

internal class Day08 : DayOfYear2026<Day08, Day08.Parameters>
{
    public override int Number => 8;

    internal record Parameters(string Seed, long Start, long Length);

    protected override Parameters ParseInput()
    {
        var inputSpan = Input.AsSpan();
        var lineRanges = inputSpan.Split(Environment.NewLine);

        lineRanges.MoveNext();
        var seedLineRange = lineRanges.Current;
        var seedLine = inputSpan[seedLineRange];
        var seedLineParts = seedLine.Split(": ");
        seedLineParts.MoveNext();
        seedLineParts.MoveNext();
        var seed = seedLine[seedLineParts.Current].ToString();
        
        lineRanges.MoveNext();
        var startLineRange = lineRanges.Current;
        var startLine = inputSpan[startLineRange];
        var startLineParts = startLine.Split(": ");
        startLineParts.MoveNext();
        startLineParts.MoveNext();
        var start = long.Parse(startLine[startLineParts.Current]);
        
        lineRanges.MoveNext();
        var lengthLineRange = lineRanges.Current;
        var lengthLine = inputSpan[lengthLineRange];
        var lengthLineParts = lengthLine.Split(": ");
        lengthLineParts.MoveNext();
        lengthLineParts.MoveNext();
        var length = long.Parse(lengthLine[lengthLineParts.Current]);

        return new Parameters(seed, start, length);
    }
    
    public override string FirstPart() => 
        SolvePart(ParsedInput.Value.Seed, ParsedInput.Value.Start,  ParsedInput.Value.Length);

    public override string SecondPart() => 
        SolvePart(ParsedInput.Value.Seed, ParsedInput.Value.Start + 100000000000000L,  ParsedInput.Value.Length);

    private static string SolvePart(string seed, long pwStart, long pwLength)
    {
        var seedLength = seed.Length;
        return new string(Enumerable
            .Repeat(pwStart, (int) pwLength)
            .Select((n, i) => n + i)
            .Select(GetCharacter)
            .ToArray());

        char GetCharacter(long i)
        {
            var position = i;
            while (position > seedLength)
            {
                var block = (long) Math.Sqrt((position - seedLength) * 2);
                while (seedLength + GaussSum(block) < position)
                    block++;
                var previousChars = seedLength + GaussSum(block - 1);
                var normal = position - previousChars;
                var index = block - normal;
                position = block + index;
            }

            return seed[(int) position - 1];

            static long GaussSum(long n) => 
                n * (n + 1) / 2;
        }
    }
}