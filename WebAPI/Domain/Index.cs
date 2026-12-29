namespace WebAPI.Domain;

public abstract class Index : Entity
{
    protected Index(int pivotCount)
    {
        PivotCount = pivotCount;
    }

    public int PivotCount { get; }
}
