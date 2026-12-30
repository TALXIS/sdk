# Roadmap

The roadmap gives the order of the build SDK's milestones. Each milestone lists the topics of the
[design](design/README.md) it reaches and the part of each topic it adds. It also names what it needs from other
repositories. A milestone is done when the Acceptance scenarios of those parts hold.

The roadmap carries no dates and no status. What the code still lacks is in [Gaps](gaps.md), by milestone; work in
flight is in the issue tracker.

Each milestone starts with a thin slice
([GAP-5](https://github.com/TALXIS/metadata/blob/master/docs/contributing/design-gaps-and-roadmap.md#gap-5)). Milestones
2 to 4 follow those of the same name in the kernel's
[roadmap](https://github.com/TALXIS/metadata/blob/master/docs/roadmap.md).

## 1. One build for every project type

Every project type builds in the same way, and its output is found with .NET's own means. The milestone needs nothing
from another repository.

| Topic | Part this milestone adds |
|---|---|
| [Project types](design/project-types.md) | All |
| [What a build produces](design/what-a-build-produces.md) | Where an output is found |
| [Microsoft's build nupkgs](design/microsofts-build-nupkgs.md) | All |

## 2. Whole-workload workspace

A build checks a solution together with every solution it depends on.

| Needs | From |
|---|---|
| A load that takes the graph of solutions ([workspace dependencies](https://github.com/TALXIS/metadata/blob/master/docs/design/workspace/workspace-dependencies.md)) | The kernel |

| Topic | Part this milestone adds |
|---|---|
| [What a build hands the kernel](design/what-a-build-hands-the-kernel.md) | The graph of solutions, but for PD packages |

## 3. Offline loop

The local process and the build see the same metadata and the same compiled content.

| Needs | From |
|---|---|
| The [build steps](https://github.com/TALXIS/metadata/blob/master/docs/design/apis-and-tools/build-steps.md) | The kernel |
| The start of the local stack that a familiar command calls ([running the local stack](https://github.com/TALXIS/cli/blob/master/docs/design/local-stack/running-the-local-stack.md)) | TALXIS/cli |

| Topic | Part this milestone adds |
|---|---|
| [What a build hands the kernel](design/what-a-build-hands-the-kernel.md) | The build steps and the checks |
| [Building code projects](design/building-code-projects.md) | All: what TALXIS/sdk and TALXIS/templates give |

## 4. Solution lifecycle

| Needs | From |
|---|---|
| A PD package as an entry point ([WSD-3](https://github.com/TALXIS/metadata/blob/master/docs/design/workspace/workspace-dependencies.md#wsd-3)) | The kernel |

| Topic | Part this milestone adds |
|---|---|
| [What a build hands the kernel](design/what-a-build-hands-the-kernel.md) | The PD packages in the graph of solutions |

## 5. Builds for the TALXIS runtime

| Topic | Part this milestone adds |
|---|---|
| [What a build produces](design/what-a-build-produces.md#runtimes-and-outputs) | The import into a TALXIS environment and the self-contained bundle |
