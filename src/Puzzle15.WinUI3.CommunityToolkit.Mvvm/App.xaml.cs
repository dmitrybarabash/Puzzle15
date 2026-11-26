using System;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Puzzle15.Common.DomainModel;
using Puzzle15.WinUI3.CommunityToolkit.Mvvm.Services;
using Puzzle15.WinUI3.CommunityToolkit.Mvvm.ViewModels;
using Puzzle15.WinUI3.CommunityToolkit.Mvvm.Views;

namespace Puzzle15.WinUI3.CommunityToolkit.Mvvm;

public partial class App : Application
{
    // Экземпляр модели нашего приложения
    public IPuzzleDomainModel Model { get; private set; }


    public App()
    {
        InitializeComponent();

        // Необработанное исключение показываем пользователю и закрываем приложение.
        // Иначе ошибка при создании главного окна оставила бы на экране висящий splash screen.
        UnhandledException += App_UnhandledException;
    }


    //
    // Метод OnLaunched — аналог OnStartup из WPF, и выполняет он здесь те же две задачи:
    //
    //    1. Splash Screen.
    //         Показывает splash screen, а только затем показывает главное окно приложения.
    //
    //    2. Является Application Root нашего приложения.
    //         Создает экземпляр модели — единственный на всё приложение — и вместе со службой диалогов
    //         и игровым таймером передает его во ViewModel главного окна.
    //
    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        // Создаем окно splash screen и показываем его пользователю.
        // Свойства MainWindow, как в WPF, у Application в WinUI 3 нет:
        // приложение работает, пока открыто хоть одно окно.
        var splashScreen = new SplashScreenWindow();
        splashScreen.Activate();

        // Чтобы UI оставался отзывчивым, асинхронно делаем паузу
        // и потом переходим к показу настоящего главного окна
        await Task.Delay(5000);

        // Создаем модель
        Model = new PuzzleDomainModel();

        // Создаем настоящее главное окно типа PuzzleWindow и показываем его пользователю.
        // Службе диалогов нужно само окно, поэтому ViewModel создаем после окна, но до его показа:
        // привязки x:Bind берут значения, когда содержимое окна загружается, т. е. уже после Activate.
        var puzzleWindow = new PuzzleWindow();
        puzzleWindow.ViewModel = new PuzzleViewModel(Model, new DialogService(puzzleWindow), new DispatcherUITimer());
        puzzleWindow.Activate();

        // Закрываем splash screen
        splashScreen.Close();
    }

    private void App_UnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        // Диалогу ContentDialog нужно уже показанное окно, а ошибка могла случиться и до его показа,
        // поэтому здесь, как и в WPF, показываем обычный MessageBox — только через Win32, в WinUI 3 его нет
        NativeMethods.MessageBox(
            0,
            $"Произошла непредвиденная ошибка, и игра будет закрыта.\n\n{e.Exception.GetBaseException().Message}",
            "Пятнашки",
            NativeMethods.MB_ICONERROR);

        // Помечаем исключение обработанным, чтобы WinUI не завершил процесс аварийно, и закрываем приложение сами
        e.Handled = true;
        Environment.ExitCode = 1;
        Exit();
    }
}
