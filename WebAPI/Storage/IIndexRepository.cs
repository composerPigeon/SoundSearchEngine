using WebAPI.Domain;

namespace WebAPI.Storage;

public interface IIndexRepository : IEntityRepository<WebAPI.Domain.Index>
{
    LAESAIndex Load(string bucketDirectory);
    void Save(string bucketDirectory, LAESAIndex index);
}
