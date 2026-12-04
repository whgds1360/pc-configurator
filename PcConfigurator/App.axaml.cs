using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using PcConfigurator.Ui.Windows.PreMain;
using PcConfigurator.Feature.PreLoad;
using PcConfigurator.Ui.Windows.Auth;

namespace PcConfigurator;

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
            var path = ConFileManager.PathCreator("config.ini");
            ConFileManager.ChangedCurrentPath(path);

            if (ConFileManager.CheckConfig(path))
            {
                desktop.MainWindow = new AuthWindow();
            }
            else
            {
                desktop.MainWindow = new PreMainWindow();
            }
        }

        base.OnFrameworkInitializationCompleted();
    }
}