using WebAPI.Domain;

namespace WebAPI.Contracts.Responses;

public record EntityResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    
    private EntityResponse(Guid id, string name) {
        Id = id;
        Name = name;
    }
    
    public static EntityResponse From<TEntity>(TEntity entity)
        where TEntity : Entity
    {
        return new EntityResponse(entity.Id, entity.Name);
    }
}
