# Project types

A [project type](https://github.com/TALXIS/metadata/blob/master/docs/platform/glossary.md#project-type), the MSBuild
property `ProjectType`, says what a project builds, such as a solution, a plug-in assembly or a code component. Its
nupkg in the build SDK brings the targets for it. All project types work alike, so a person or a coding agent who knows
one can read the others.

## Example

In the [support desk](https://github.com/TALXIS/metadata/blob/master/docs/design/purpose.md#example), each project needs
little more than its project type:

| Project | `ProjectType` | In the solution zip |
|---|---|---|
| `SupportDesk` | `Solution` | The solution itself. It references the projects below |
| The script library of the main form of tickets | `ScriptLibrary` | A web resource |
| The plug-ins of `sd_ticket` | `Plugin` | A plug-in assembly and its steps |
| The dataset control of "Active tickets" | `Pcf` | A code component |

## How it works

A project reference from the solution project is all that a developer adds. The solution project then does the same with
every referenced project. It asks for the project type, builds the project in the same configuration, Debug or Release,
and takes over the output. `dotnet restore`, `build`, `publish` and `clean` work the same for each
([Node dependencies](../NodeDependencies.md#verb-parity)). What each nupkg adds to the build is in
[Build process](../BuildProcess.md#what-each-project-type-package-wires-into-the-build).

## Rules

- <a id="pty-1"></a>PTY-1 DO give every project type the same steps as the others, with the same names of targets and a
  nupkg made in the same way
- <a id="pty-2"></a>PTY-2 DO keep a target or a task that more than one project type needs, such as the restore of
  npm packages, once in the shared nupkg `TALXIS.DevKit.Build.Dataverse.Tasks`. A fix to one copy misses the others
- <a id="pty-3"></a>PTY-3 DO name a property or a target after what it does, with no TALXIS prefix. Start the name of a
  target that only the build SDK calls with an underscore

## Related

- [Building code projects](building-code-projects.md#bcp-3): one way to build every component type
- [Component types](https://github.com/TALXIS/metadata/blob/master/docs/design/metadata/component-types.md): what the
  kernel knows of the component type that a project builds
- [Template pack](https://github.com/TALXIS/metadata/blob/master/docs/platform/glossary.md#template-pack): the templates
  that create a project of each project type
