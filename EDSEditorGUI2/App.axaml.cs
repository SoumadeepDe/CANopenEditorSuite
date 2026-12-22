using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using EDSEditorGUI2.ViewModels;
using EDSEditorGUI2.Views;

namespace EDSEditorGUI2;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Line below is needed to remove Avalonia data validation.
            // Without this line you will get duplicate validations from both Avalonia and CT
            BindingPlugins.DataValidators.RemoveAt(0);
            desktop.MainWindow = desktop.Args is ["--legacy-network"]
                ? new MainWindow { DataContext = new MainWindowViewModel() }
                : new WorkbenchWindow();
            if (desktop.MainWindow is WorkbenchWindow window && desktop.Args is [string path] &&
                string.Equals(System.IO.Path.GetExtension(path), ".xdd", System.StringComparison.OrdinalIgnoreCase))
                window.Opened += (_, _) => window.OpenPath(path);
        }

        base.OnFrameworkInitializationCompleted();
    }
}