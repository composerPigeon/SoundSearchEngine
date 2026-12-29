namespace WebAPI.Application;

public union OpResult(Success, Failure)
{
    public static OpResult Ok(Guid entityId) => new Success(entityId);

    public static OpResult Fail(string entityName, FailReason reason, Guid? entityId = null)
        => new Failure(entityName, reason, entityId);
}

public union OpResult<T>(Success<T>, Failure)
{
    public static OpResult<T> Ok(Guid entityId, T value) => new Success<T>(entityId, value);

    public static OpResult<T> Fail(string entityName, FailReason reason, Guid? entityId = null)
        => new Failure(entityName, reason, entityId);
}

public sealed record Success(Guid EntityId);

public sealed record Success<T>(Guid EntityId, T Value);

public sealed record Failure(string EntityName, FailReason Reason, Guid? EntityId = null);
