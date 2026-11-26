using System;
using Puzzle15.WinUI3.CommunityToolkit.Mvvm.Services;

namespace Puzzle15.WinUI3.CommunityToolkit.Mvvm.UnitTests.Fakes;

// Таймер, который сам не тикает: тик делает тест, вызывая RaiseTick
public class FakeUITimer : IUITimer
{
    public bool IsRunning { get; private set; }

    // Делает то же, что DispatcherTimer по истечении интервала
    public void RaiseTick() =>
        Tick?.Invoke(this, EventArgs.Empty);


    #region IUITimer implementation

    public TimeSpan Interval { get; set; }

    public event EventHandler Tick;

    public void Start() =>
        IsRunning = true;

    public void Stop() =>
        IsRunning = false;

    #endregion
}
