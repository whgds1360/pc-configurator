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
            var configColumn = selectTable switch
            {
                "cpus" => "cpu_id",
                "gpus" => "gpu_id",
                "motherboards" => "motherboard_id",
                "power_units" => "power_unit_id",
                "rams" => "ram_id",
                "pc_cases" => "pc_case_id",
                "coolers" => "cooler_id",
                _ => null
            };

            await connect.OpenAsync();
            using var transaction = await connect.BeginTransactionAsync();
            if (configColumn is not null)
            {
                // Блокировка комплектующей не даёт параллельно создать сборку с этим FK.
                var component = await connect.QuerySingleOrDefaultAsync<int?>(
                    $"SELECT id FROM `{selectTable}` WHERE id = @id FOR UPDATE", new { id }, transaction);
                if (component is null) return (false, "Запись не найдена!");

                var used = await connect.QueryFirstOrDefaultAsync<int>(
                    $"SELECT 1 FROM configs WHERE `{configColumn}` = @id LIMIT 1 FOR UPDATE", new { id }, transaction);
                if (used == 1) return (false, "Удаление невозможно: комплектующая используется в сохранённых сборках.");
            }

            var affected = await connect.ExecuteAsync($"DELETE FROM `{selectTable}` WHERE id = @id;", new { id }, transaction);
            await transaction.CommitAsync();
            return affected == 1 ? (true, "Успешно удалено!") : (false, affected == 0 ? "Запись не найдена!" : "Удалено больше одной записи!");
        }
        catch (Exception error) { return (false, $"Ошибка удаления из БД: {error.Message}"); }
    }
}
