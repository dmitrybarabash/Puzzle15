using System;

namespace Puzzle15.WinUI3.CommunityToolkit.Mvvm.Services;

// Таймер, события Tick которого приходят в потоке UI.
//
// В WPF ViewModel создавала DispatcherTimer сама. В WinUI 3 DispatcherTimer можно создать только
// в UI-потоке запущенного приложения WinUI, а в модульных тестах такого потока нет. Поэтому ViewModel
// получает таймер через этот интерфейс, а в тестах его заменяет заглушка, которую тест "тикает" сам.
public interface IUITimer
{
    TimeSpan Interval { get; set; }

    event EventHandler Tick;

    void Start();

    void Stop();
}
