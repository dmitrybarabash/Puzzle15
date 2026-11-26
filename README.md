# Puzzle15 Game

**Puzzle15 Game** is a demo project that is written in .NET 11 and illustrates working with:

#### .NET GUI frameworks:

 - Windows Forms with MVP pattern
 - WPF without MVVM pattern
 - WPF with MVVM pattern
 - WinUI 3 with MVVM pattern
 - WinUI 3 with MVVM pattern and Windows Community Toolkit

#### Unit testing framework:
 - NUnit

Unit tests cover the common domain model, the Windows Forms presenters and the WPF and WinUI 3 MVVM view models.
The WPF project without MVVM has no unit tests: its game logic lives in the window code-behind
and can be checked only through the UI. This is one of the reasons to use the MVP or MVVM pattern.

The WinUI 3 projects are unpackaged apps with the Windows App SDK deployed next to the exe (self-contained),
so they run without installing an MSIX package or the Windows App Runtime.

The two WinUI 3 projects implement the same game with the same views. Puzzle15.WinUI3.Mvvm writes the MVVM plumbing
by hand: property change notification, commands, a uniform grid panel and binding helper functions.
Puzzle15.WinUI3.CommunityToolkit.Mvvm takes all of them from the Windows Community Toolkit: CommunityToolkit.Mvvm
(ObservableObject, [ObservableProperty], [RelayCommand]) and CommunityToolkit.WinUI (UniformGrid, converters,
HeaderedContentControl, FrameworkElementExtensions, TextBoxExtensions, FocusBehavior).
