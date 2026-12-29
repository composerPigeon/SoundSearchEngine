namespace WebAPI.Domain;

public class Bucket(string name, Index index, int resultCount, double distanceThreshold) : Entity
{
    public string Name { get; private set; } = name;
    public Index Index { get; } = index;
    public int PivotCount => Index.PivotCount;
    public int ResultCount { get; private set; } = resultCount;
    public double DistanceThreshold { get; private set; } = distanceThreshold;

    public void Update(string name, int resultCount, double distanceThreshold)
    {
        Name = name;
        ResultCount = resultCount;
        DistanceThreshold = distanceThreshold;
    }
}
