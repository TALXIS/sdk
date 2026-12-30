# What a build hands the kernel

A build changes, checks and packs metadata through the
[kernel](https://github.com/TALXIS/metadata/blob/master/docs/platform/glossary.md#kernel), so the build, `txc` and the
language server work on the same metadata. The targets and tasks of the build SDK resolve the inputs, call the kernel
and report what it returns.

## Example

In the [support desk](https://github.com/TALXIS/metadata/blob/master/docs/design/purpose.md#example), the solution
project of `SupportDesk` references a script library and the solution nupkg of a knowledge base:

| The build SDK | The kernel |
|---|---|
| Bundles the script library | Adds the root component and the data file of the web resource `sd_/scripts/ticket.js` where the source files lack them |
| Takes the publisher from the project, and computes the solution version | Stamps both into what is packed |
| Lets NuGet restore resolve the knowledge base | Loads it, and checks the lookup from `sd_ticket` to `kb_article` |
| Reports each diagnostic as an MSBuild error or warning | Returns the diagnostics, and packs the solution zip |

## How it works

### The graph of solutions

NuGet restore in the build resolves the nupkgs that a solution project
[depends on](https://github.com/TALXIS/metadata/blob/master/docs/design/workspace/workspace-dependencies.md#declaring-what-a-workspace-depends-on).
The [build integration](https://github.com/TALXIS/metadata/blob/master/docs/platform/glossary.md#build-integration), the
part of the build SDK that knows how references resolve, reads the resolved graph and adds the project references. It
hands the kernel the package version of each nupkg and its place in the NuGet cache.

### The parameters of a step

A [build step](https://github.com/TALXIS/metadata/blob/master/docs/design/apis-and-tools/build-steps.md) belongs to the
kernel and has explicit parameters. The build SDK resolves them:

| Parameter | Comes from |
|---|---|
| Solution version | The project and the Git history ([Versioning](../Versioning.md)) |
| Publisher and prefix | The project |
| Managed or unmanaged ([MUB-2](https://github.com/TALXIS/metadata/blob/master/docs/design/formats/managed-and-unmanaged-builds.md#mub-2)) | The project, or else its configuration, Debug or Release |
| Names of plug-in assemblies | The output of the plug-in projects that the solution project references |

### Source files that a build completes

Some steps fill in what the source files lack, and keep what is written by hand
([what a build changes](https://github.com/TALXIS/metadata/blob/master/docs/design/apis-and-tools/build-steps.md#what-a-build-changes)).
A plug-in step that the build generated from a C# attribute goes when the attribute goes. Whatever else a code project
no longer produces stays until a person deletes it, and the build reports it ([BHK-4](#bhk-4)).

## Rules

- <a id="bhk-1"></a>BHK-1 DO change and pack solution metadata and
  [data packages](https://github.com/TALXIS/metadata/blob/master/docs/platform/glossary.md#data-package) in a target or
  a task only by calling the kernel, with parameters that the build resolved
  ([BST-1](https://github.com/TALXIS/metadata/blob/master/docs/design/apis-and-tools/build-steps.md#bst-1)). What the
  kernel lacks is added there ([PR-11](https://github.com/TALXIS/metadata/blob/master/docs/design/principles.md#pr-11))
- <a id="bhk-2"></a>BHK-2 DO resolve references to projects and nupkgs into the graph of solutions, and hand that graph
  to the kernel, which evaluates no project file
  ([WSD-2](https://github.com/TALXIS/metadata/blob/master/docs/design/workspace/workspace-dependencies.md#wsd-2))
- <a id="bhk-3"></a>BHK-3 DO check solution metadata and data packages in one shared target that runs the kernel's
  checks and none of its own
  ([CL-1](https://github.com/TALXIS/metadata/blob/master/docs/design/apis-and-tools/command-line-and-build.md#cl-1))
- <a id="bhk-4"></a>BHK-4 DO NOT delete from the source files what a code project no longer produces, such as the
  registration of a deleted plug-in class; report it. The scan of an assembly can miss a class

## Acceptance

- Source files that lack the data file of `sd_/scripts/ticket.js` build in continuous integration into a solution zip
  that holds the web resource

## Related

- [Command line and build](https://github.com/TALXIS/metadata/blob/master/docs/design/apis-and-tools/command-line-and-build.md):
  the one entry point of the kernel for both
- [Loading a workspace](https://github.com/TALXIS/cli/blob/master/docs/design/loading-a-workspace.md) in TALXIS/cli: the
  same steps on every workspace that the command line loads
- [Solution nupkgs](https://github.com/TALXIS/metadata/blob/master/docs/design/workspace/solution-nupkgs.md): what a
  solution nupkg declares, so that restore finds the whole graph
- [Building code projects](building-code-projects.md): the outputs that the steps declare
