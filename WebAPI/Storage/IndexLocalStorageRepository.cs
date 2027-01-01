using System.Text.Json;
using WebAPI.Domain;

namespace WebAPI.Storage;

public sealed class IndexLocalStorageRepository : IIndexRepository
{
    public LAESAIndex Load(string bucketDirectory)
    {
        var path = Path.Combine(bucketDirectory, "index.json");
        return JsonSerializer.Deserialize<LAESAIndex>(File.ReadAllText(path))
            ?? throw new JsonException($"Missing JSON object in {path}.");
    }

    public void Save(string bucketDirectory, LAESAIndex index) =>
        File.WriteAllText(Path.Combine(bucketDirectory, "index.json"), JsonSerializer.Serialize(index));
}
