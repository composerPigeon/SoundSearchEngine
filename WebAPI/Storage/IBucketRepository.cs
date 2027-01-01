using WebAPI.Application;
using WebAPI.Domain;

namespace WebAPI.Storage;

public interface IBucketRepository : IEntityRepository<Bucket>
{
    OpResult<Bucket> Load(string name);
    OpResult Create(Bucket bucket);
    OpResult<Bucket> Update(string name, Action<Bucket> applyChanges);
    OpResult Delete(string name);
}
