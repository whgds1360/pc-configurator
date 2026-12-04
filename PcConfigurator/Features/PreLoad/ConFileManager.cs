namespace PcConfigurator.Feature.PreLoad;

internal static class ConFileManager
{
    private static string currentPath { get; set; } = string.Empty;

    internal static bool CheckConfig(string path)
    {
        return File.Exists(path);
    }

    internal static void ChangedCurrentPath(string path)
    {
        currentPath = path;
    }

    internal static string GetCurrentPath() => currentPath;


    internal static string PathCreator(string filename)
    {
        return Path.Combine(AppContext.BaseDirectory, filename);
    }

    internal static Dictionary<string, Dictionary<string, string>> CreateConfigData(string server,
                                                                                    string port, 
                                                                                    string db, 
                                                                                    string user, 
                                                                                    string password)
    {
        Dictionary<string, Dictionary<string, string>> data = new()
        {
            ["DB"] = new()
            {
                ["HOST"] = server,
                ["PORT"] = port,
                ["DB"] = db,
                ["USER"] = user,
                ["PASS"] = password
            },
        };

        return data;
    }

    internal static void CreateConfig(string path, Dictionary<string, Dictionary<string, string>> data)
    {
        StringBuilder result = new();

        foreach (var section in data.Keys)
        {
            result.Append($"[{section}]");
            result.AppendLine();

            foreach (var field in data[section].Keys)
            {
                result.AppendLine($"{field} = {data[section][field]}");
            }

            result.AppendLine();
        }

        File.WriteAllText(path, result.ToString());
    }
}