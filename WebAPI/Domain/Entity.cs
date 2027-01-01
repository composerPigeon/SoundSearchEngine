namespace WebAPI.Domain;

public abstract class Entity(string name)
{
    [System.Text.Json.Serialization.JsonInclude]
    public Guid Id { get; internal init; } = Guid.NewGuid();
    
    public string Name { get; protected set; } = name;
}
