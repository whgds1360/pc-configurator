using PcConfigurator.Shared;
using PcConfigurator.Feature.Admin;
using PcConfigurator.Ui.Helpers;
using PcConfigurator.Ui.Windows.Main;

namespace PcConfigurator.Ui.Windows.Admin;

internal partial class AdminWindow : Window
{
    internal string SelectTable { get; set; } = string.Empty;
    private List<MetaData> TablesMeta { get; set; } = new();
    internal List<string> TablesName { get; set; } = new();

    public AdminWindow()
    {
        initTablesCombo();
        InitializeComponent();
        DataContext = this; 
        GetDbInfo();
    }

    private List<TextBox> GetTexboxes()
    {
        var textBoxes = PropertyList
            .GetVisualDescendants()
            .OfType<TextBox>()
            .ToList();

        return textBoxes;
    }

    private void GoToMainHandler(object? sender, RoutedEventArgs e)
    {
        WindowsManager.changeWindow(closingWindow: this, newWindow: new MainWindow());
    }

    private Dictionary<string, string> GetValues()
    {
        Dictionary<string, string> data = new();
        var columns = TablesMeta.FirstOrDefault(table => table.TableName == SelectTable)?.Properties;
        foreach (var textbox in GetTexboxes())
        {
            if (textbox.Tag is string column && columns?.Contains(column) == true &&
                !string.IsNullOrWhiteSpace(textbox.Text))
                data[column] = textbox.Text.Trim();
        }

        return data;
    }

    private async void DeleteButtonHandler(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        button.IsEnabled = false;
        try
        {
            var (result, comment) = await RecordManager.DeleteRecord(GetValues(), SelectTable);
            ChangeStatusBar(comment, result);
        }
        finally { button.IsEnabled = true; }
    }

    private async void AddButtonHandler(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        button.IsEnabled = false;
        try
        {
            var data = GetValues();
            var table = SelectTable;
            
            if (table == "users")
            {
                if (!data.TryGetValue("password", out var password))
                {
                    ChangeStatusBar("Введите пароль.", false);
                    return;
                }

                data["password"] = Crypt.HashPassword(password);
            }

            var (result, comment) = await RecordManager.AddRecord(data, table);
            ChangeStatusBar(comment, result);
        }
        catch (Exception error) { ChangeStatusBar($"Ошибка: {error.Message}", false); }
        finally { button.IsEnabled = true; }
    }

    private void ChangeStatusBar(string comment, bool IsSuccess)
    {
        StatusBar.Content = comment;

        if (IsSuccess)
        {
            StatusBar.Foreground = new SolidColorBrush(Color.Parse("#00ff08"));
        }
        else
        {
            StatusBar.Foreground = new SolidColorBrush(Color.Parse("#f80000"));
        }
    }

    private void initTablesCombo()
    {
        var context = new ApplicationContext();
        
        TablesMeta = context.Model.GetEntityTypes()
            .Select(data => new MetaData{
                TableName = data.GetTableName(), 
                Properties =data.GetProperties().Select(p => p.GetColumnName()).ToList()
                })
            .ToList();

        foreach (var table in TablesMeta)
        {
            TablesName.Add(table.TableName ?? "");
        }      
    }

    private void ChangedTableHandler(object sender, RoutedEventArgs e)
    {
        if (SelectTable is null) return;

        var dataItems = new List<PropertyListTemplate>();

        foreach (var table in TablesMeta)
        {
            if (table.TableName == SelectTable)
            {
                if (table.Properties is null) continue;
                
                foreach (var prop in table.Properties)
                {
                    dataItems.Add(new PropertyListTemplate {Name = prop, Tag = prop});
                }
            }
        }

        PropertyList.ItemsSource =  dataItems;
    }

    private void GetDbInfo()
    {
        var data = DataBaseManager.GetInfo();

        var datalist = new List<DbInfoTemplate>
        {
          new DbInfoTemplate(){ Key = "iP сервера:", Value = data.TryGetValue("ip", out var ip) ? ip : "Неизвестно"},
          new DbInfoTemplate(){ Key = "Порт:", Value = data.TryGetValue("port", out var port) ? port : "Неизвестно"},
          new DbInfoTemplate(){ Key = "Имя БД:", Value = data.TryGetValue("db", out var db) ? db : "Неизвестно"},
          new DbInfoTemplate(){ Key = "Подключено под:", Value = data.TryGetValue("user", out var user) ? user : "Неизвестно"}  
        };

        DbInfoList.ItemsSource = datalist;
    }
}