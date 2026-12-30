# Purpose

The build SDK turns the source files of a Dataverse
[workload](https://github.com/TALXIS/metadata/blob/master/docs/platform/glossary.md#workload) into what an
[environment](https://github.com/TALXIS/metadata/blob/master/docs/platform/glossary.md#environment) takes.
`dotnet build` compiles the code, has the
[kernel](https://github.com/TALXIS/metadata/blob/master/docs/platform/glossary.md#kernel) complete and check the
metadata, and packs a
[solution zip](https://github.com/TALXIS/metadata/blob/master/docs/platform/glossary.md#solution-zip). People,
[coding agents](https://github.com/TALXIS/metadata/blob/master/docs/platform/glossary.md#coding-agent) and continuous
integration run the same build, with no live environment.

A workload that runs on Dataverse with Power Apps gets the same build as one for the TALXIS runtime
([the TALXIS runtime](https://github.com/TALXIS/metadata/blob/master/docs/platform/repositories.md#the-talxis-runtime)).

## Example

In the [support desk](https://github.com/TALXIS/metadata/blob/master/docs/design/purpose.md#example), a coding agent
adds the attribute `sd_priority` to the entity `sd_ticket`, and a script that sets it:

| Step | Where | The build SDK |
|---|---|---|
| The coding agent runs `dotnet build` | A container | Bundles the script library, checks the solution with the kernel and packs it. A form that binds an attribute that doesn't exist fails the build, at its place in the source files |
| It opens a pull request | Continuous integration | Runs the same build in a fresh clone |
| A person merges the pull request | Continuous integration | `dotnet publish` makes the [PD package](https://github.com/TALXIS/metadata/blob/master/docs/platform/glossary.md#pd-package), with a solution version from the Git history. `txc` deploys it |

## How it works

| What the build SDK does | Page |
|---|---|
| Resolves what a solution depends on, and calls the kernel to change, check and pack its metadata | [What a build hands the kernel](what-a-build-hands-the-kernel.md) |
| Builds every kind of project the same way | [Project types](project-types.md) |
| Runs the compilers and bundlers of code projects, and names their commands to the [local process](https://github.com/TALXIS/metadata/blob/master/docs/platform/glossary.md#local-process) | [Building code projects](building-code-projects.md) |
| Makes solution zips, solution nupkgs and PD packages | [What a build produces](what-a-build-produces.md) |
| Computes solution versions | [Versioning](../Versioning.md) |

## Out of scope

| A change to | Goes to |
|---|---|
| What solution files mean: reading, completing, checking or packing them. The same for [data packages](https://github.com/TALXIS/metadata/blob/master/docs/platform/glossary.md#data-package) | TALXIS/metadata, the kernel ([build steps](https://github.com/TALXIS/metadata/blob/master/docs/design/apis-and-tools/build-steps.md)) |
| What a new project or component instance starts with | TALXIS/templates |
| Deploying a solution or a PD package, signing in to an environment, running the local stack, watching code projects | TALXIS/cli |
| How a workload runs on the TALXIS runtime | TALXIS/backend and TALXIS/frontend |

The page [TALXIS repositories](https://github.com/TALXIS/metadata/blob/master/docs/platform/repositories.md) names what
each repository owns.

## Related

- [Design index](README.md): every topic of the build SDK's design
- [Roadmap](../roadmap.md): the order of work
