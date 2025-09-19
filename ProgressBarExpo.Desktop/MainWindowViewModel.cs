using System.Reactive;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace ProgressBarExpo.Desktop;

public partial class MainWindowViewModel : ReactiveObject
{
    private CancellationTokenSource _cts;
    
    [Reactive] private int _min = 0;
    [Reactive] private int _max = 100;
    //[Reactive] private int _value = 50;
    
    private int _value;
    public int Value
    {
        get => _value;
        set => this.RaiseAndSetIfChanged(ref _value, value);
    }
    
    public ReactiveCommand<Unit, Unit> CommandStart { get; }
    public ReactiveCommand<Unit, Unit> CommandPause { get; }
    public ReactiveCommand<Unit, Unit> CommandStop { get; }

    public MainWindowViewModel()
    {
        CommandStart = ReactiveCommand.CreateFromTask(Start);
        CommandStop = ReactiveCommand.CreateFromTask(Stop);
    }

    private async Task Start()
    {
        _cts = new CancellationTokenSource();
        
        var progress = new Progress<int>(i => Value = i);
        
        await Method(_min, _max, _cts.Token, progress);
    }

    private async Task Stop()
    {
        await _cts.CancelAsync();
    }

    private async Task Method(int begin, int end, CancellationToken cancellationToken = default, IProgress<int>? progress = null)
    {
        for (var i = begin; i <= end; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            
            progress?.Report(i);
            await Task.Delay(500, cancellationToken);
        }
    }
}