using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using PcConfigurator.Ui.Windows.PreMain;
using PcConfigurator.Feature.PreLoad;
using PcConfigurator.Ui.Windows.Auth;
using PcConfigurator.Shared;
using PcConfigurator.Feature.Configurator;

namespace PcConfigurator;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override async void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var path = ConFileManager.PathCreator("config.ini");
            ConFileManager.ChangedCurrentPath(path);

            if (ConFileManager.CheckConfig(path))
            {
                var data = ConFileManager.GetDataFromConfig();

                try
                {
                    AIManager.AgenInit(apiKey: data.apiKey,
                    model: data.model,
                    temperature: 0.5,
                    maxtokensonresp: 1000);
                }
                catch (Exception error)
                {
                    Debug.WriteLine($"Ошибка при инициализации ИИ {error.Message}");
                }

                desktop.MainWindow = new AuthWindow();

                var result = await ConnectToDatabaseHandler.ConnectToDataBase(   server: data.server,
                                                                    port: data.port,
                                                                    db: data.db,
                                                                    user: data.user,
                                                                    password: data.password,
                                                                    model: data.model,
                                                                    apiKey: data.apiKey);

                if (!result)
                {
                    desktop.MainWindow = new PreMainWindow();
                }
            }
            else
            {
                desktop.MainWindow = new PreMainWindow();
            }
        }

        base.OnFrameworkInitializationCompleted();
    }
}