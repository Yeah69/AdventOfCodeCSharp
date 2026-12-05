using System.Collections.Immutable;

namespace AdventOfCode.Days.Year2026;

internal class Day05 : DayOfYear2026<Day05, ImmutableArray<Day05.Button>>
{
    internal record Digit(long Value);
    internal record Multiply(long Value);
    internal record Divide(long Value);
    internal record Replace(long Replaced, long Replacement);
    internal record Octal;
    internal record Backspace;
    internal union Button(Digit, Multiply, Divide, Replace, Octal, Backspace);
    
    public override int Number => 5;

    protected override ImmutableArray<Button> ParseInput()
    {
        var inputSpan = Input.AsSpan().TrimStart('[').TrimEnd(']');
        var buttonRanges = inputSpan.Split("] [");
        var parsedInput = ImmutableArray<Button>.Empty;
        foreach (var range in buttonRanges)
        {
            var buttonText = inputSpan[range];
            var button = buttonText switch
            {
                ['o', 'c', 't'] => (Button) new Octal(),
                ['b', 'k', 's', 'p'] => new Backspace(),
                ['*', ..var numberText] => new Multiply(long.Parse(numberText)),
                ['/', ..var numberText] => new Divide(long.Parse(numberText)),
                [var replacedText, '-', '>', var replacementText] => new Replace(long.Parse([replacedText]), long.Parse([replacementText])),
                [var digitText] => new Digit(long.Parse([digitText])),
                _ => throw new Exception("Invalid input")
            };
            parsedInput = parsedInput.Add(button);
        }

        return parsedInput;
    }
    
    public override string FirstPart() => 
        SolvePart(threeRoundsLimit: true);

    public override string SecondPart() => 
        SolvePart(threeRoundsLimit: false);

    public string SolvePart(bool threeRoundsLimit)
    {
        var possibleNumbers = new HashSet<long> { 0L /* no buttons pressed */ };
        
        var currentRound = new HashSet<long> { 0L };

        var rounds = 0L;

        while (threeRoundsLimit && rounds < 3L || !threeRoundsLimit && currentRound.Count > 0)
        {
            var newRound = new HashSet<long>();
            foreach (var l in currentRound)
            {
                foreach (var button in ParsedInput.Value)
                {
                    var newL = button switch
                    {
                        Backspace => l / 10,
                        Digit { Value: var digit } => l * 10 + digit,
                        Divide { Value: var value } => l / value,
                        Multiply { Value: var value } => l * value,
                        Octal => long.Parse(Convert.ToString(l, 8)),
                        Replace { Replaced: var replaced, Replacement: var replacement } => 
                            long.Parse(
                                l.ToString().Replace(
                                    char.Parse(replaced.ToString()), 
                                    char.Parse(replacement.ToString()))),
                        null => throw new Exception("Invalid input")
                    };
                    if (!threeRoundsLimit && newL >= 10000L)
                        continue;
                    if (!possibleNumbers.Contains(newL))
                        newRound.Add(newL);
                    possibleNumbers.Add(newL);
                }
            }

            currentRound = newRound;
            rounds++;
        }
        
        return possibleNumbers.Sum().ToString();
    }
}