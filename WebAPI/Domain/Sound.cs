namespace WebAPI.Domain;

public class Sound(string name, SoundVector embedding) : Entity(name)
{
    public SoundVector Embedding { get; } = embedding;
}
