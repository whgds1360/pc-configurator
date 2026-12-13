using PcConfigurator.Ui.Windows.Configurator;
using PcConfigurator.Ui.Helpers;
using PcConfigurator.Feature.Main.Configs;
using PcConfigurator.Shared.Models;
using PcConfigurator.Shared;

namespace PcConfigurator.Ui.Windows.Main;

internal partial class MainWindow : Window
{
    private Button? _currentConfiguration = null;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += CreateButtons;
    }

    private async void CreateButtons(object? sender, RoutedEventArgs e)
    {
        Configuration.Children.Clear();

        List<Config> configs;

        try { configs = await GetConfigs.GetAllConfiguration(); }
        catch (Exception error) { ConfigStatus.Content = $"Ошибка загрузки конфигураций: {error.Message}"; return; }


        foreach (var config in configs)
        {
            Button btn = new();
            btn.Content = config.Name;
            btn.Tag = config.Id;
            btn.Classes.Add("Configuration");
            btn.Click += SelectHandler;
            btn.DoubleTapped += OpenCurrentConfiguration;
            
            Configuration.Children.Add(btn);
        }   
    }

    private async void OpenCurrentConfiguration(object? sender, RoutedEventArgs e)
    {
        var result = await GetConfigInfo(_currentConfiguration?.Content?.ToString() ?? "");
        
        if(result.Keys.Count == 0)
        {
            Debug.WriteLine("При открытии сборки что-то пошло не так, прилетел пустой словарь со комплектующими сборки");
        };

        WindowsManager.changeWindow(closingWindow: this, newWindow: new ConfiguratorWindow(
           cpu: result.TryGetValue("Cpu", out var cpu)? (Cpu)cpu! : null,
           gpu: result.TryGetValue("Gpu", out var gpu)? (Gpu)gpu! : null,
           ram: result.TryGetValue("Ram", out var ram)? (Ram)ram! : null,
           motherboard: result.TryGetValue("MotherBoard", out var motherboard)? (Motherboard)motherboard! : null,
           pcCase: result.TryGetValue("PcCase", out var pccase)? (PcCase)pccase! : null,
           cooler: result.TryGetValue("Cooler", out var cooler)? (Cooler)cooler! : null,
           powerUnit: result.TryGetValue("PowerUnit", out var powerunit)? (PowerUnit)powerunit!: null
        ));
    }

    private async Task<Dictionary<string, object?>> GetConfigInfo(string configName)
    {
        if (!string.IsNullOrEmpty(configName))
        {
            using (var connect = DataBaseManager.GetConnection())
            {
                var cpu = await connect.QueryFirstOrDefaultAsync<Cpu>(
                    "SELECT * FROM `cpus` WHERE id = (SELECT cpu_id FROM `configs` WHERE name = @name)",
                    new { name = configName });

                var gpu = await connect.QueryFirstOrDefaultAsync<Gpu>(
                    "SELECT * FROM `gpus` WHERE id = (SELECT gpu_id FROM `configs` WHERE name = @name)",
                    new { name = configName });

                var ram = await connect.QueryFirstOrDefaultAsync<Ram>(
                    "SELECT * FROM `rams` WHERE id = (SELECT ram_id FROM `configs` WHERE name = @name)",
                    new { name = configName });

                var motherboard = await connect.QueryFirstOrDefaultAsync<Motherboard>(
                    "SELECT * FROM `motherboards` WHERE id = (SELECT motherboard_id FROM `configs` WHERE name = @name)",
                    new { name = configName });

                var powerunit = await connect.QueryFirstOrDefaultAsync<PowerUnit>(
                    "SELECT * FROM `power_units` WHERE id = (SELECT power_unit_id FROM `configs` WHERE name = @name)",
                    new { name = configName });

                var pccase = await connect.QueryFirstOrDefaultAsync<PcCase>(
                    "SELECT * FROM `pc_cases` WHERE id = (SELECT pc_case_id FROM `configs` WHERE name = @name)",
                    new { name = configName });

                var cooler = await connect.QueryFirstOrDefaultAsync<Cooler>(
                    "SELECT * FROM `coolers` WHERE id = (SELECT cooler_id FROM `configs` WHERE name = @name)",
                    new { name = configName });

                return new()
                {
                    ["Cpu"] = cpu,
                    ["Gpu"] = gpu,
                    ["Ram"] = ram,
                    ["PowerUnit"] = powerunit,
                    ["MotherBoard"] = motherboard,
                    ["PcCase"] = pccase,
                    ["Cooler"] = cooler,
                };
            }
        }

        return new();
    }

    private void SelectHandler(object? sender, RoutedEventArgs e)
    {   
        if (sender is Button)
        {   
            _currentConfiguration?.Background = Brush.Parse("#3F4347");

            _currentConfiguration = (Button)sender;
            _currentConfiguration.Background = Brush.Parse("#2b0179");
        }
    }

    private void CreateHandler(object? sender, RoutedEventArgs e)
    {
        WindowsManager.changeWindow(closingWindow: this, newWindow: new ConfiguratorWindow());
    }

    private async void DeleteHandler(object? sender, RoutedEventArgs e)
    {
        if (_currentConfiguration is null) return;
        
        var selected = _currentConfiguration;
        if (selected.Tag is not int id) return;

        var button = (Button)sender!;
        button.IsEnabled = false;
        try
        {
            var (success, comment) = await DeleteConfigs.DeleteOneConfiguration(id: id);
            if (success)
            {
                Configuration.Children.Remove(selected);
                if (_currentConfiguration == selected) _currentConfiguration = null;
            }
            ConfigStatus.Content = comment;
        }
        catch (Exception error)
        {
            Debug.WriteLine($"Ошибка удаления: {error.Message}");
            ConfigStatus.Content = "Ошибка удаления";
        }
        finally
        {
            button.IsEnabled = true;
        }
    }
}