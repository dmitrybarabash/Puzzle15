using System;
using Microsoft.UI.Xaml;

namespace Puzzle15.WinUI3.CommunityToolkit.Mvvm.Services;

// IUITimer на основе DispatcherTimer из WinUI 3. Создавать его нужно в UI-потоке.
public class DispatcherUITimer : IUITimer
{
    private readonly DispatcherTimer _timer = new();


    public DispatcherUITimer()
    {
        _timer.Tick += (sender, e) => Tick?.Invoke(this, EventArgs.Empty);
    }


    #region IUITimer implementation

    public TimeSpan Interval
    {
        get => _timer.Interval;
        set => _timer.Interval = value;
    }

    public event EventHandler Tick;

    public void Start() =>
        _timer.Start();

    public void Stop() =>
        _timer.Stop();

    #endregion
}
