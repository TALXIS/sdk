# What a build produces

A build makes the files that a deployment takes. This page says which, for which
[runtime](https://github.com/TALXIS/metadata/blob/master/docs/platform/glossary.md#runtime), and where `txc`, continuous
integration or a person finds them.

## How it works

### Runtimes and outputs

Which runtime a build is for, Dataverse or the TALXIS runtime, and which output it makes are parameters of the build.
Outputs are a solution zip, a PD package, an import into a TALXIS environment and a self-contained bundle. Neither
parameter changes the source files. Dataverse is one runtime among others
([PR-7](https://github.com/TALXIS/metadata/blob/master/docs/design/principles.md#pr-7)).

### Where an output is found

Any .NET tool finds an output through the MSBuild properties that .NET defines, as
`dotnet msbuild -getProperty:TargetPath` prints it:

| Output | Made by | Found through |
|---|---|---|
| Solution zip | `dotnet build` of the solution project | `TargetPath`, a file in `OutDir` |
| PD package | `dotnet publish` of its project | `PublishDir`, which `-o` sets |

## Rules

- <a id="wbp-1"></a>WBP-1 DO write each output and each intermediate file to the folder that .NET's own MSBuild
  properties name, such as `TargetPath`, `PublishDir` and `IntermediateOutputPath`. A tool otherwise has to know the
  folders of each project type

## Acceptance

- `dotnet publish` of the support desk's PD package with `-o ./drop` leaves the PD package in `./drop`, with no copy
  step after it

## Related

- [Managed and unmanaged builds](https://github.com/TALXIS/metadata/blob/master/docs/design/formats/managed-and-unmanaged-builds.md):
  both kinds of solution zip from one folder
- [Solution nupkgs](https://github.com/TALXIS/metadata/blob/master/docs/design/workspace/solution-nupkgs.md): the nupkg
  around a solution zip
- [Deploying solutions and PD packages](https://github.com/TALXIS/cli/blob/master/docs/design/environments/deploying-solutions-and-pd-packages.md)
  in TALXIS/cli: what takes the outputs
