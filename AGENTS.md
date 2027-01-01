# SoundSearchEngine

Before making changes, read the relevant sections of [project_proposal.md](project_proposal.md). Keep generated output and Rider's `.idea/` files out of Git, use local configuration for secrets, and report which checks ran and any failures that remain.

**Git.** Agents must never create commits under any circumstances. Use read-only Git commands such as `git status`, `git diff`, `git diff --staged`, and `git log` to inspect the working tree, staged changes, and history.

## .NET WebAPI

### Project layout

- The proposal introduction describes the LAESA indexing goal. `Technologie` outlines the stack, and `Operace` defines bucket management, recording uploads and removals, and similarity search.
- `SoundSearchEngine.slnx` contains `WebAPI`, an ASP.NET Core project targeting .NET 11. SDK selection is defined in `global.json`.
- `WebAPI/Program.cs` configures services and middleware. Its weather forecast route is scaffold code.
- `WebAPI/Properties/launchSettings.json` defines local launch profiles. `WebAPI/WebAPI.http` contains HTTP requests for manual checks.

### Class architecture

- Add application endpoints as ASP.NET Core controllers under `WebAPI/Controllers/`.
- Use `IEntityRepository<TEntity>` as the shared repository interface and constrain it with `where TEntity : Entity`. Use non-generic interfaces for specific entities, such as `IBucketRepository : IEntityRepository<Bucket>` and `IIndexRepository : IEntityRepository<Index>`.
- Register repository implementations as transient services and inject them through their interfaces. Local storage repositories read and write JSON using `System.Text.Json`.
- Use `LocalStorageRepository` in the names of concrete repository classes that persist entities as JSON on the local filesystem, such as `BucketLocalStorageRepository` and `IndexLocalStorageRepository`.
- Keep entity creation and updates in controllers. Repositories handle persistence through `Save`, `Load`, and deletion where applicable. Bucket repository methods validate names and return operation results for missing or duplicate names.
- Record further class design decisions here as we agree on them.

#### Operation results

- Return `OpResult` for operations with no success payload and `OpResult<T>` for operations that return a value. Declare each with the native C# `union` keyword with `Success` and `Failure` cases. The generic success case carries the value, and the failure case carries the application error.
- Both success cases carry a `Guid EntityId`. Both failure cases carry the user-defined entity name, a `FailReason`, and the entity ID when known.
- Both result types expose static `Ok` and `Fail` factory methods. Use named factories such as `InvalidNameFail`, `DuplicateNameFail`, and `NotFoundFail` for known failure reasons. Use `OpResult<T>.Created` for creation success.
- Return `Failure` for expected application errors such as invalid names, duplicate names, or missing buckets and sounds. Reserve exceptions for unexpected failures. Controllers translate result cases into the appropriate HTTP responses.

#### Domain classes

- Before creating a new domain class, consult a developer and obtain approval for its design. If a developer has already approved the class, implement it as agreed. Consult them again before deviating from that design.
- Use `Entity` as the abstract base class for domain entities.
- Define `Bucket` as an `Entity` with an immutable ID and a user-defined name. The bucket holds its `Index` instance, result count, and distance threshold. The index reference is read-only and supplies the pivot count. The `Update` method changes the name, result count, and distance threshold.
- Define `Index` as an abstract `Entity` with a read-only `PivotCount` set by its protected constructor. `LAESAIndex` derives from it and passes the pivot count to the base constructor.
- Define `Sound` as an `Entity` whose constructor sets its read-only `Name` and `Embedding` properties.
- Store an uploaded sound's embedding on the sound entity as a `SoundVector` value. Use the sound entity itself as the repository entity type. Define `SoundVector` as a `readonly struct` with privately owned `double[]` storage and expose a `ReadOnlySpan<double>` view for computations. Persist its components as a JSON array in the sound metadata.
- Define static operators on `SoundVector` for arithmetic the project uses. Use named methods for operations such as distance, and reject mismatched dimensions in operations that require equal lengths.

### Bucket and sound names

- Resolve bucket and sound operations by their user-provided names. Bucket names are unique across the store, and sound names are unique within their bucket.
- Reject empty names and check name uniqueness against metadata when creating or renaming an entity.
- Renaming a bucket updates its name in `bucket_metadata.json`. Its ID and directory path remain stable.

### Storage

Persist entities to the `data/` directory, using `System.Text.Json` for JSON files. Use immutable, generated IDs for bucket and sound directory names.

```text
data/
└── <bucket-id>/
    ├── bucket_metadata.json
    ├── index.json
    └── <sound-id>/
        ├── <uploaded-file>.wav
        └── sound_metadata.json
```

- Each bucket's `bucket_metadata.json` stores its user-defined name, result count, and distance threshold.
- Each bucket's `index.json` stores the state needed to restore its own LAESA index, including the pivot count.
- Store the uploaded WAV file and `sound_metadata.json` together in the sound's ID directory within its bucket.
- `sound_metadata.json` stores the computed embedding vector, the human-readable sound name, and any other properties that need to persist for the sound.

### Development commands

Run these commands from the repository root.

- Build the solution with `dotnet build SoundSearchEngine.slnx`.
- Run the API with `dotnet run --project WebAPI/WebAPI.csproj --launch-profile http`. The HTTP profile listens on `http://localhost:5019`.
- For API changes, exercise the affected endpoints using `WebAPI/WebAPI.http` or `curl`. OpenAPI is available at `/openapi/v1.json` under the Development launch profile.
- There is currently no test project. Run `dotnet test SoundSearchEngine.slnx` when the solution includes automated tests.

### Implementation guidelines

- Use plain HTTP for the WebAPI and its calls to VectorEngine. Keep the local school project free of HTTPS, authentication, and authorization setup.
- Follow the existing C# conventions and keep changes focused on the request. Preserve nullable reference types and implicit usings.
- Update the relevant request examples in `WebAPI/WebAPI.http` when changing routes or request contracts.

## Python VectorEngine

- `VectorEngine/` is the planned Python FastAPI service. It will convert WAV audio into vector embeddings for indexing uploaded sounds.
- Read `Technologie` in the proposal for the embedding options. Follow the chosen FastAPI service design for implementation.
- Serve the local API over plain HTTP without authentication or authorization.
