namespace PcConfigurator.Feature.PreLoad;

internal static class ConFileManager
{
    internal static bool CheckConfig(string path)
    {
        return File.Exists(path);
    }

    internal static string PathCreator(string filename)
    {
        return Path.Combine(AppContext.BaseDirectory, filename);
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