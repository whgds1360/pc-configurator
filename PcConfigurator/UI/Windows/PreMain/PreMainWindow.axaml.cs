using PcConfigurator.Shared;
using PcConfigurator.Ui.Helpers;
using PcConfigurator.Ui.Windows.PreMain.ControlTemplates;
using PcConfigurator.Ui.Windows.Auth;
using PcConfigurator.Feature.Configurator;

namespace PcConfigurator.Ui.Windows.PreMain;

internal sealed partial class PreMainWindow : Window
{
    private List<DbProperties> _dbProperties = new(); 

    public PreMainWindow()
    {
        InitializeComponent();
        Loaded += CreateItems;
    }

    private void CreateItems(object? sender, RoutedEventArgs e)
    {
        _dbProperties = new List<DbProperties>()
        {
            new DbProperties {Title = "iP сервера", Tag = "ip"},
            new DbProperties {Title = "Порт для подключения", Tag = "port"},
            new DbProperties {Title = "Имя БД", Tag = "db"},
            new DbProperties {Title = "Имя пользователя", Tag = "username"},
            new DbProperties {Title = "Пароль", Tag = "password"},
            new DbProperties {Title = "Имя модели", Tag = "model"},
            new DbProperties {Title = "Api Ключ", Tag = "apiKey"}
        };

        ConnectProperties.ItemsSource = _dbProperties;
    }
    
    private async void ConnectHandler(object sender, RoutedEventArgs e)
    {   
        var ip = _dbProperties.FirstOrDefault(v => v.Tag == "ip")?.Value ?? string.Empty;
        var port = _dbProperties.FirstOrDefault(v => v.Tag == "port")?.Value ?? string.Empty;
        var db = _dbProperties.FirstOrDefault(v => v.Tag == "db")?.Value ?? string.Empty;
        var user = _dbProperties.FirstOrDefault(v => v.Tag == "username")?.Value ?? string.Empty;
        var password = _dbProperties.FirstOrDefault(v => v.Tag == "password")?.Value ?? string.Empty;
        var model = _dbProperties.FirstOrDefault(v => v.Tag == "model")?.Value ?? string.Empty;
        var apiKey = _dbProperties.FirstOrDefault(v => v.Tag == "apiKey")?.Value ?? string.Empty;

        var button = (Button)sender;
        button.IsEnabled = false;
        var result = await ConnectToDatabaseHandler.ConnectToDataBase(server: ip, port: port, db: db, user: user, password: password, model: model, apiKey: apiKey);

        button.IsEnabled = true;
        if (result)
        {
            try
                {
                    AIManager.AgenInit(apiKey: apiKey,
                    model: model,
                    temperature: 0.5,
                    maxtokensonresp: 1000);
                }
                catch (Exception error)
                {
                    Debug.WriteLine($"Ошибка при инициализации ИИ {error.Message}");
                }

            WindowsManager.changeWindow(closingWindow: this, newWindow: new AuthWindow());
        }
        else
        {
            StatusBar.Content = "Не удалось подключиться к базе данных или обновить пароли. Проверьте подключение и права.";
            StatusBar.Background = new SolidColorBrush(Color.Parse("#b8ab71"));
        }
    }
}