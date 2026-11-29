using PcConfigurator.Shared;

namespace PcConfigurator.Feature.Admin;

internal static class RecordManager
{
    internal static async Task<(bool Success, string Comment)> AddRecord(Dictionary<string, string> data, string selectTable)
    {
        data.Remove("id"); // В таблицах проекта id заполняется базой.
        if (data.Count == 0) return (false, "Нет данных для вставки.");
        try
        {
            using var connect = DataBaseManager.GetConnection();

            var columns = string.Join(", ", data.Keys.Select(column => $"`{column}`"));
            var parameters = RequestManager.CreateRequestParams(data.Values.ToList(), out var placeholders);

            await connect.ExecuteAsync($"INSERT INTO `{selectTable}` ({columns}) VALUES ({string.Join(", ", placeholders)})", parameters);
            return (true, "Запись добавлена!");
        }
        catch (Exception error) { return (false, $"Ошибка записи в БД: {error.Message}"); }
    }

    internal static async Task<(bool Success, string Comment)> DeleteRecord(Dictionary<string, string> data, string selectTable)
    {
        if (data.Count != 1 || !data.TryGetValue("id", out var id)) return (false, "Для удаления укажите только id.");
        try
        {
            using var connect = DataBaseManager.GetConnection();
            var affected = await connect.ExecuteAsync($"DELETE FROM `{selectTable}` WHERE id = @id;", new { id });
            return affected == 1 ? (true, "Успешно удалено!") : (false, affected == 0 ? "Запись не найдена!" : "Удалено больше одной записи!");
        }
        catch (Exception error) { return (false, $"Ошибка удаления из БД: {error.Message}"); }
    }
}
