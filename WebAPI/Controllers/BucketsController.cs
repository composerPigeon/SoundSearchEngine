using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Application;
using WebAPI.Contracts.Responses;
using WebAPI.Domain;
using WebAPI.Storage;

namespace WebAPI.Controllers;

[ApiController]
[Route("buckets")]
public sealed class BucketsController(IBucketRepository repository) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<EntityResponse>(StatusCodes.Status201Created)]
    public IActionResult Create(CreateBucketRequest request)
    {
        var index = new LAESAIndex(request.PivotCount);
        var bucket = new Bucket(request.Name, index,
            request.ResultCount, request.DistanceThreshold);
        return repository.Create(bucket) switch
        {
            Success => StatusCode(StatusCodes.Status201Created, EntityResponse.From(bucket)),
            Failure failure => failure.ToActionResult()
        };
    }

    [HttpPatch("{name}")]
    [ProducesResponseType<EntityResponse>(StatusCodes.Status200OK)]
    public IActionResult Update(string name, UpdateBucketRequest request)
    {
        var result = repository.Update(name, bucket => bucket.Update(
            request.NewName ?? bucket.Name,
            request.ResultCount ?? bucket.ResultCount,
            request.DistanceThreshold ?? bucket.DistanceThreshold));

        return result switch
        {
            Success<Bucket> updated => Ok(EntityResponse.From(updated.Value)),
            Failure failure => failure.ToActionResult()
        };
    }

    [HttpDelete("{name}")]
    public IActionResult Delete(string name) => repository.Delete(name) switch
    {
        Success => NoContent(),
        Failure failure => failure.ToActionResult()
    };

    public sealed record CreateBucketRequest(
        string Name,
        [Range(1, int.MaxValue)] int PivotCount = 10,
        [Range(1, int.MaxValue)] int ResultCount = 10,
        [Range(0, double.MaxValue)] double DistanceThreshold = double.MaxValue);

    public sealed record UpdateBucketRequest(
        string? NewName,
        [Range(1, int.MaxValue)] int? ResultCount,
        [Range(0, double.MaxValue)] double? DistanceThreshold);
}
