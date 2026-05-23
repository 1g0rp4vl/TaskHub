using System.Text.Json;

namespace TaskHub;

public static class FileService
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public static async Task SaveAsync(string path, List<HubTask> tasks)
    {
        var json = JsonSerializer.Serialize(tasks, Options);
        await File.WriteAllTextAsync(path, json);
    }

    public static async Task<List<HubTask>> LoadAsync(string path)
    {
        if (!File.Exists(path))
            return new List<HubTask>();

        var json = await File.ReadAllTextAsync(path);
        return JsonSerializer.Deserialize<List<HubTask>>(json) ?? new List<HubTask>();
    }
}
