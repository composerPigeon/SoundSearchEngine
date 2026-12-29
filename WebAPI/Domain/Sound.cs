namespace WebAPI.Domain;

public class Sound(string name, SoundVector embedding) : Entity
{
    public string Name { get; } = name;
    public SoundVector Embedding { get; } = embedding;
}
