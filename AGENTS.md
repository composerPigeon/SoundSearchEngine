# SoundSearchEngine

Before making changes, read the relevant sections of [project_proposal.md](project_proposal.md). Keep generated output and Rider's `.idea/` files out of Git, use local configuration for secrets, and report which checks ran and any failures that remain.

**Git.** Agents must never create commits under any circumstances. Use read-only Git commands such as `git status`, `git diff`, `git diff --staged`, and `git log` to inspect the working tree, staged changes, and history.

## .NET WebAPI

### Project layout

- The proposal introduction describes the LAESA indexing goal. `Technologie` outlines the stack, and `Operace` defines bucket management, recording uploads and removals, and similarity search.
- `SoundSearchEngine.slnx` contains `WebAPI`, an ASP.NET Core project targeting .NET 10. SDK selection is defined in `global.json`.
- `WebAPI/Program.cs` configures services and middleware. Its weather forecast route is scaffold code.
- `WebAPI/Properties/launchSettings.json` defines local launch profiles. `WebAPI/WebAPI.http` contains HTTP requests for manual checks.

### Class architecture

- Add application endpoints as ASP.NET Core controllers under `WebAPI/Controllers/`.
- Use generic `I*Repository<TEntity>` interfaces for entities that need persistence. Their generic implementations read and write JSON on the local filesystem using `System.Text.Json`. Constrain both the interfaces and implementations with `where TEntity : Entity`.
- Use `LocalStorageRepository` in the names of concrete repository classes that persist entities as JSON on the local filesystem, such as `LocalStorageRepository<TEntity>` or `SoundLocalStorageRepository<TEntity>`.
- Record further class design decisions here as we agree on them.

#### Operation results

- Return `OpResult` for operations with no success payload and `OpResult<T>` for operations that return a value. Model each as a discriminated union with `Success` and `Failure` cases. The generic success case carries the value, and the failure case carries the application error.
- Return `Failure` for expected application errors such as invalid names, duplicate names, or missing buckets and sounds. Reserve exceptions for unexpected failures. Controllers translate result cases into the appropriate HTTP responses.

#### Domain classes

- Before creating a new domain class, consult a developer and obtain approval for its design. If a developer has already approved the class, implement it as agreed. Consult them again before deviating from that design.
- Use `Entity` as the abstract base class for domain entities.
- Store an uploaded sound's embedding on the sound entity as a `SoundVector` value. The `Entity` base class and repository type constraint apply to the sound entity itself. Define `SoundVector` as a `readonly struct` with privately owned `double[]` storage and expose a `ReadOnlySpan<double>` view for computations. Persist its components as a JSON array in the sound metadata.
- Define static operators on `SoundVector` for arithmetic the project uses. Use named methods for operations such as distance, and reject mismatched dimensions in operations that require equal lengths.

### Bucket and sound names

- Use user-provided names as identifiers for bucket and sound operations. Bucket names are unique in `data/`, and sound names are unique within their bucket.
- Use each accepted name directly as a single directory component. Reject invalid path components, including empty names, `.` and `..`, and names containing path separators. Reject names that collide with existing entries in the target directory.
- Renaming a bucket also renames its directory. Keep its index and sound folders together during the rename.

### Storage

Persist entities to the `data/` directory, using `System.Text.Json` for JSON files.

```text
data/
└── <bucket-name>/
    ├── index.json
    └── <sound-name>/
        ├── <uploaded-file>.wav
        └── sound_metadata.json
```

- Each bucket's `index.json` stores the state needed to restore its own LAESA index.
- Store the uploaded WAV file and `sound_metadata.json` together in the sound's named directory within its bucket.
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
