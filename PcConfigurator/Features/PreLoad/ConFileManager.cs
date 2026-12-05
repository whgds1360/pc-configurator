namespace PcConfigurator.Feature.PreLoad;

internal static class ConFileManager
{
    private static string currentPath { get; set; } = string.Empty;

    internal static bool CheckConfig(string path)
    {
        return File.Exists(path);
    }

    internal static (string server, string port, string db, string user, string password, string model, string apiKey) GetDataFromConfig()
    {

        var config = Configuration.LoadFromFile(GetCurrentPath());
        var dbSection = config["DB"];

        string server = dbSection["SERVER"].StringValue;
        string port = dbSection["PORT"].StringValue;
        string db = dbSection["DB"].StringValue;
        string user = dbSection["USER"].StringValue;
        string password = dbSection["PASS"].StringValue;

        var aiSection = config["AI"];

        string model = aiSection["MODEL"].StringValue;
        string apiKey = aiSection["APIKEY"].StringValue;

        return (server, port, db, user, password, model, apiKey);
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
                                                                                    string password,
                                                                                    string model,
                                                                                    string apiKey)
    {
        Dictionary<string, Dictionary<string, string>> data = new()
        {
            ["DB"] = new()
            {
                ["SERVER"] = server,
                ["PORT"] = port,
                ["DB"] = db,
                ["USER"] = user,
                ["PASS"] = password
            },
            ["AI"] = new()
            {
                ["MODEL"] = model,
                ["APIKEY"] = apiKey
            }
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