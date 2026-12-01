using AdventOfCode.Days;
using Avalonia.Media;

namespace AdventOfCode.View.ViewModels;

internal abstract class PartViewModelBase : ViewModelBase
{
    internal bool Solved
    {
        get;
        private set => SetField(ref field, value);
    }

    internal string Solution
    {
        get;
        private set => SetField(ref field, value);
    } = "";

    internal string? KnownSolution
    {
        get;
        private set => SetField(ref field, value);
    }

    internal ResultStatus ResultStatus
    {
        get;
        private set => SetField(ref field, value);
    } = ResultStatus.Uncertain;

    internal IBrush ResultBrush => ResultStatus switch
    {
        ResultStatus.Correct => Brushes.DarkGreen,
        ResultStatus.Incorrect => Brushes.DarkRed,
        _ => Brushes.DarkGoldenrod
    };

    protected abstract string Solve();
    protected abstract string GetTaskLabel();

    internal void SolvePart()
    {
        Solution = Solve();
        KnownSolution = Solutions.ResourceManager.GetString(GetTaskLabel());
        ResultStatus = KnownSolution is null
            ? ResultStatus.Uncertain
            : Solution == KnownSolution ? ResultStatus.Correct : ResultStatus.Incorrect;
        OnPropertyChanged(nameof(ResultBrush));
        Solved = true;
    }
}

internal sealed class FirstPartViewModel(IDay day) : PartViewModelBase
{
    protected override string Solve() =>
        day.FirstPart();

    protected override string GetTaskLabel() =>
        day.GetShortDayLabelText(Stage.FirstPart);
}

internal sealed class SecondPartViewModel(IDay day) : PartViewModelBase
{
    protected override string Solve() =>
        day.SecondPart();

    protected override string GetTaskLabel() =>
        day.GetShortDayLabelText(Stage.SecondPart);
}