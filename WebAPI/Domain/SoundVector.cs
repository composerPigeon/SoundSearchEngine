namespace WebAPI.Domain;

public readonly struct SoundVector
{
    private readonly double[]? _components;

    public SoundVector(ReadOnlySpan<double> components)
    {
        _components = components.ToArray();
    }

    public ReadOnlySpan<double> Components => _components;
}
