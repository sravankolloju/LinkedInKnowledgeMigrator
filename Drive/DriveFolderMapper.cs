namespace LinkedInKnowledgeMigrator.Drive;

using System.Text.Json;

public class DriveFolderMapper
{
    private readonly string _mapPath;
    private Dictionary<string, string> _map;

    public DriveFolderMapper()
    {
        _mapPath = Path.Combine(
            AppContext.BaseDirectory,
            "DriveFolderMap.json");

        _map = Load();
    }

    /// <summary>
    /// Logical Drive path mapping (no API)
    /// Example:
    /// LinkedIn Knowledge Library/AI & GenAI/RAG Architecture
    /// </summary>
    public string Register(string logicalPath)
    {
        if (!_map.ContainsKey(logicalPath))
        {
            _map[logicalPath] = logicalPath;
            Save();
        }

        return logicalPath;
    }

    public IReadOnlyDictionary<string, string> GetAll() => _map;

    private Dictionary<string, string> Load()
    {
        if (!File.Exists(_mapPath))
            return new Dictionary<string, string>();

        return JsonSerializer.Deserialize<Dictionary<string, string>>(
            File.ReadAllText(_mapPath))!;
    }

    private void Save()
    {
        File.WriteAllText(
            _mapPath,
            JsonSerializer.Serialize(_map, new JsonSerializerOptions
            {
                WriteIndented = true
            }));
    }
}
