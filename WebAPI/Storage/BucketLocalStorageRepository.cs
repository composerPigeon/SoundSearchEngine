using System.Text.Json;
using WebAPI.Application;
using WebAPI.Domain;

namespace WebAPI.Storage;

public sealed class BucketLocalStorageRepository(
    IConfiguration configuration,
    IWebHostEnvironment environment,
    IIndexRepository indexes,
    System.Threading.Lock storageLock) : IBucketRepository
{
    private readonly string root = configuration["BucketStoragePath"]
        ?? Path.GetFullPath(Path.Combine(environment.ContentRootPath, "..", "data"));

    public OpResult<Bucket> Load(string name)
    {
        lock (storageLock)
            return LoadBucket(name);
    }

    private OpResult<Bucket> LoadBucket(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return OpResult<Bucket>.InvalidNameFail(name);

        if (Find(name) is not { } found)
            return OpResult<Bucket>.NotFoundFail(name);

        var (id, metadata) = found;
        var bucket = new Bucket(metadata.Name, indexes.Load(BucketPath(id)), metadata.ResultCount,
            metadata.DistanceThreshold) { Id = id };
        return OpResult<Bucket>.Ok(id, bucket);
    }

    public OpResult Create(Bucket bucket)
    {
        if (string.IsNullOrWhiteSpace(bucket.Name))
            return OpResult.InvalidNameFail(bucket.Name, bucket.Id);

        lock (storageLock)
        {
            if (Find(bucket.Name) is { } existing)
                return OpResult.DuplicateNameFail(bucket.Name, existing.Id);

            var directory = BucketPath(bucket.Id);
            Directory.CreateDirectory(root);
            var pendingDirectory = Path.Combine(root, $".{bucket.Id}");
            Directory.CreateDirectory(pendingDirectory);
            try
            {
                WriteMetadata(Path.Combine(pendingDirectory, "bucket_metadata.json"), bucket);
                indexes.Save(pendingDirectory, (LAESAIndex)bucket.Index);
                Directory.Move(pendingDirectory, directory);
            }
            finally
            {
                if (Directory.Exists(pendingDirectory))
                    Directory.Delete(pendingDirectory, recursive: true);
            }

            return OpResult.Ok(bucket.Id);
        }
    }

    public OpResult<Bucket> Update(string name, Action<Bucket> applyChanges)
    {
        lock (storageLock)
        {
            var result = LoadBucket(name);
            if (result is not Success<Bucket> loaded)
                return result;

            var bucket = loaded.Value;
            applyChanges(bucket);
            if (string.IsNullOrWhiteSpace(bucket.Name))
                return OpResult<Bucket>.InvalidNameFail(bucket.Name, bucket.Id);

            if (Find(bucket.Name) is { } existing && existing.Id != bucket.Id)
                return OpResult<Bucket>.DuplicateNameFail(bucket.Name, existing.Id);

            var directory = BucketPath(bucket.Id);
            var pendingMetadata = Path.Combine(directory, $"bucket_metadata.{Guid.NewGuid():N}.tmp");
            try
            {
                WriteMetadata(pendingMetadata, bucket);
                File.Move(pendingMetadata, Path.Combine(directory, "bucket_metadata.json"), overwrite: true);
            }
            finally
            {
                File.Delete(pendingMetadata);
            }

            return OpResult<Bucket>.Ok(bucket.Id, bucket);
        }
    }

    public OpResult Delete(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return OpResult.InvalidNameFail(name);

        Guid id;
        string pending;
        lock (storageLock)
        {
            if (Find(name) is not { } found)
                return OpResult.NotFoundFail(name);

            id = found.Id;
            pending = Path.Combine(root, $".deleted-{id}-{Guid.NewGuid():N}");
            Directory.Move(BucketPath(id), pending);
        }

        Directory.Delete(pending, recursive: true);
        return OpResult.Ok(id);
    }

    private (Guid Id, BucketMetadata Metadata)? Find(string name)
    {
        if (!Directory.Exists(root))
            return null;

        foreach (var directory in Directory.EnumerateDirectories(root))
        {
            if (!Guid.TryParseExact(Path.GetFileName(directory), "D", out var id))
                continue;

            var metadata = Read<BucketMetadata>(Path.Combine(directory, "bucket_metadata.json"));
            if (string.Equals(metadata.Name, name, StringComparison.Ordinal))
                return (id, metadata);
        }

        return null;
    }

    private string BucketPath(Guid id) => Path.Combine(root, id.ToString());

    private static T Read<T>(string path) where T : class =>
        JsonSerializer.Deserialize<T>(File.ReadAllText(path))
        ?? throw new JsonException($"Missing JSON object in {path}.");

    private static void WriteMetadata(string path, Bucket bucket) =>
        File.WriteAllText(path, JsonSerializer.Serialize(
            new BucketMetadata(bucket.Name, bucket.ResultCount, bucket.DistanceThreshold)));

    private sealed record BucketMetadata(string Name, int ResultCount, double DistanceThreshold);
}
