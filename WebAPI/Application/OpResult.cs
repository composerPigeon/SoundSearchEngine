using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Application;

public union OpResult(Success, Failure)
{
    public static OpResult Ok(Guid entityId) => new Success(entityId);

    public static OpResult InvalidNameFail(string entityName, Guid? entityId = null)
        => Fail(entityName, FailReason.InvalidName, entityId);

    public static OpResult DuplicateNameFail(string entityName, Guid? entityId = null)
        => Fail(entityName, FailReason.DuplicateName, entityId);

    public static OpResult NotFoundFail(string entityName)
        => Fail(entityName, FailReason.NotFound);

    public static OpResult Fail(string entityName, FailReason reason, Guid? entityId = null)
        => new Failure(entityName, reason, entityId);
}

public union OpResult<T>(Success<T>, Failure)
{
    public static OpResult<T> Ok(Guid entityId, T value)
        => new Success<T>(entityId, value, SuccessReason.Ok);

    public static OpResult<T> Created(Guid entityId, T value)
        => new Success<T>(entityId, value, SuccessReason.Created);

    public static OpResult<T> InvalidNameFail(string entityName, Guid? entityId = null)
        => Fail(entityName, FailReason.InvalidName, entityId);

    public static OpResult<T> DuplicateNameFail(string entityName, Guid? entityId = null)
        => Fail(entityName, FailReason.DuplicateName, entityId);

    public static OpResult<T> NotFoundFail(string entityName)
        => Fail(entityName, FailReason.NotFound);

    public static OpResult<T> Fail(string entityName, FailReason reason, Guid? entityId = null)
        => new Failure(entityName, reason, entityId);
}

public sealed record Success(Guid EntityId);

public sealed record Success<T>(Guid EntityId, T Value, SuccessReason Reason);

public sealed record Failure(string EntityName, FailReason Reason, Guid? EntityId = null)
{
    public IActionResult ToActionResult() => Reason switch
    {
        FailReason.InvalidName => new BadRequestObjectResult(this),
        FailReason.DuplicateName => new ConflictObjectResult(this),
        FailReason.NotFound => new NotFoundObjectResult(this),
        _ => throw new ArgumentOutOfRangeException(nameof(Reason), Reason, "Unknown failure reason.")
    };
}
