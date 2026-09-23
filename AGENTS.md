# AGENTS.md

Unity 6 (6000.6.0f1) repo. The product is the UPM package at `Packages/me.martindevans.handykalman6d` — a pure C# 6D Kalman filter library (no Unity components). `Assets/Scenes/BasicKalmanMotion` is the demo scene; `Assets/Scripts` is demo-only support code.

## Layout

- `Packages/me.martindevans.handykalman6d/Runtime` — the library (`HandyKalman6D` asmdef). Math-only: structs + static functions, no `MonoBehaviour`/Unity APIs beyond `Unity.Mathematics` and Burst.
- `Packages/.../Tests/Editor` — all NUnit tests (EditMode, `HandyKalman6D.Editor.Tests`). `Tests/Runtime` is an empty placeholder; put package tests in `Tests/Editor`.
- `Packages/.../Editor` — empty asmdef placeholder.
- `Assets/Shapes` — third-party git submodule (Freya Holmér's Shapes). Do not modify; `Assets/Shapes/Samples` is gitignored.
- Root `*.csproj` / `Kalman3D.sln` are Unity-generated (committed, with machine-local absolute paths). Never edit them; treat as build artifacts.

## Library conventions

- Double precision throughout. `Unity.Mathematics` has double vector types only up to 4 dimensions, so the package defines its own `doubleNxM` matrix structs (`Mathematics/Matrices/`) and a `double6` vector (`Mathematics/Vectors/`) where needed. Use these; do not introduce new matrix types or float types.
- Matrices are column-major: columns are `c0..c5`. State layout: `c0.xyz` = position, `c0.wuv` = velocity.
- Static math functions live in `partial class Mathematics` (`Mathematics/Functions/`), one set of overloaded functions per file (`Matmul.cs`, `Inverse.cs`, ...). Add new functions the same way.
- Write code to be fast: no allocations in hot paths. `stackalloc`, structs, spans, and even raw pointers are available options.
- Hot paths are Burst-compiled (`[BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]`); the Runtime asmdef allows unsafe code.
- Namespaces mirror folders (`HandyKalman6D.Mathematics.*`).

## Tests

- NUnit `[TestFixture]`/`[Test]`, one `<Class>Tests.cs` per class, mirroring runtime folders under `Tests/Editor/Mathematics/`. Shared helpers in `MatrixTestHelpers.cs`.
- No CLI test runner, CI, lint, or formatter is configured. Run tests in Unity's Test Runner (Window > General > Test Runner, EditMode tab). Do not attempt `dotnet test` against the generated csproj.
