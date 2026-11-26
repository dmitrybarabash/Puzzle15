namespace Puzzle15.WinUI3.CommunityToolkit.Mvvm.ViewModels;

// Одна строка таблицы рекордов в том виде, в котором ее показывает диалог
public record BestScoreRowViewModel(int Place, string Name, string Moves, string Timer);
