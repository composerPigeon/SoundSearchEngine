namespace WebAPI.Domain;

public abstract class Index : Entity
{
    protected Index(int pivotCount) : base("INDEX")
    {
        PivotCount = pivotCount;
    }

    public int PivotCount { get; }
}
