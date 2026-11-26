# Puzzle15 Game

**Puzzle15 Game** is a demo project that is written in .NET 11 and illustrates working with:

#### .NET GUI frameworks:

 - Windows Forms with MVP pattern
 - WPF without MVVM pattern
 - WPF with MVVM pattern
 - WinUI 3 with MVVM pattern

#### Unit testing framework:
 - NUnit

Unit tests cover the common domain model, the Windows Forms presenters and the WPF and WinUI 3 MVVM view models.
The WPF project without MVVM has no unit tests: its game logic lives in the window code-behind
and can be checked only through the UI. This is one of the reasons to use the MVP or MVVM pattern.

The WinUI 3 project is an unpackaged app with the Windows App SDK deployed next to the exe (self-contained),
so it runs without installing an MSIX package or the Windows App Runtime.
