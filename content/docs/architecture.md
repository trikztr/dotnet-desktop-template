# Architecture

The app uses one Avalonia project with MVVM and dependency injection.

Responsibilities are grouped by folder:

- `Views`: XAML windows and controls
- `ViewModels`: bindable state and commands
- `Models`: small shared data types
- `Services`: application behavior
- `Infrastructure`: persistence, configuration, filesystem, and serialization

This is intentionally not strict clean architecture. Split into more projects only when the app grows enough to justify the complexity.
