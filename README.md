# IdV Pacman

Educational solution containing C# and Raylib projects for exploring game programming concepts and design patterns.

## Solution Structure

`IdV.sln` contains the following executable projects. The initial classroom projects are incremental and are taught in this order: **GameLoop → Component → Observer → Singleton → ServiceLocator**.

| Project | Purpose |
| --- | --- |
| `GameLoop` | First classroom stage: game loop |
| `Component` | Second classroom stage: builds on GameLoop to introduce the Component pattern |
| `Observer` | Third classroom stage: builds on Component to introduce the Observer pattern |
| `Singleton` | Fourth classroom stage: builds on Observer to introduce the Singleton pattern |
| `ServiceLocator` | Fifth classroom stage: builds on Singleton to introduce service registration and lookup through interfaces |
| `State` | Introduces the State pattern for ghost behavior |
| `DirtyFlag` | Demonstrates the Dirty Flag pattern |
| `Prototype` | Demonstrates the Prototype pattern by cloning Pacman bonus objects |
| `Flyweight` | Demonstrates the Flyweight pattern by sharing the original maze definition while keeping pellet progress separate for each maze instance |
| `Command` | Demonstrates the Command pattern for player movement and demo mode |
| `Pacman_prototype` | Internal working project for experiments and testing ideas |
| `DebugRender` | Internal working project for rendering experiments and visual debugging |
| `Pacman` | Project that will become the final game |

Each project has its own `.csproj` file, source code and asset configuration. `DebugRender` also links sprite assets from `Pacman_prototype`.

## Requirements

- .NET 9 SDK (all projects target .NET 9).
- A graphical environment capable of running Raylib.
- Internet access for the initial NuGet package restore. All projects reference Raylib-cs 8.1.0-rc.1.

## Build and Run

Restore dependencies and build the solution from the repository root:

```powershell
dotnet restore IdV.sln
dotnet build IdV.sln --configuration Debug
```

To run a project, enter its directory and select its `.csproj` file:

```powershell
cd <ProjectName>
dotnet run --project <ProjectName>.csproj --configuration Debug
```

For example, to run `Observer` from the repository root:

```powershell
cd Observer
dotnet run --project Observer.csproj --configuration Debug
```

Use the project directory as the working directory so relative asset paths resolve correctly. In an IDE, open `IdV.sln`, select the project to run and configure its working directory accordingly.
