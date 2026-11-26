using System;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;

namespace Puzzle15.WinUI3.CommunityToolkit.Mvvm.Views;

public sealed partial class SplashScreenWindow : Window
{
    public SplashScreenWindow()
    {
        InitializeComponent();

        // Окно без рамки и заголовка, которое нельзя растянуть и которого нет
        // ни на панели задач, ни в Alt+Tab (WindowStyle="None", ResizeMode="NoResize" и ShowInTaskbar="False" в WPF)
        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.SetBorderAndTitleBar(hasBorder: false, hasTitleBar: false);
            presenter.IsResizable = false;
            presenter.IsMaximizable = false;
            presenter.IsMinimizable = false;
        }
        AppWindow.IsShownInSwitchers = false;
        // Рамку, которую оставляет SetBorderAndTitleBar, и скругленные углы убираем средствами Win32
        this.RemoveFrame();

        // Окно размером с картинку посередине экрана
        this.SetSize(250, 252);
        this.CenterOnScreen();

        // Плавно проявляем окно, как в WPF: там у окна было свойство Opacity, а здесь его заменяет SetOpacity.
        // DispatcherTimer тот же, что и в WPF, только из пространства имен Microsoft.UI.Xaml.
        double opacity = 0;
        this.SetOpacity(opacity);
        var opacityTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1) };
        opacityTimer.Tick += (sender, args) =>
        {
            opacity = Math.Min(opacity + 0.005d, 1);
            this.SetOpacity(opacity);
            if (opacity == 1)
                opacityTimer.Stop();
        };
        opacityTimer.Start();

        // Окно могут закрыть раньше, чем оно проявится полностью
        Closed += (sender, args) => opacityTimer.Stop();
    }
}
