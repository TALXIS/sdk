# Microsoft's build nupkgs

Microsoft publishes MSBuild targets for Power Platform projects as nupkgs, `Microsoft.PowerApps.MSBuild.*`. The build
SDK uses some of them beneath its own targets. This page says what it uses of Microsoft's build tooling, and what it
doesn't.

## How it works

| Of Microsoft's tooling | In the build SDK |
|---|---|
| SolutionPackager | Not called by the build SDK. The kernel packs ([BHK-1](what-a-build-hands-the-kernel.md#bhk-1)), with SolutionPackager or a [format package](https://github.com/TALXIS/metadata/blob/master/docs/design/formats/solution-formats.md) of its own |
| The nupkgs `Microsoft.PowerApps.MSBuild.*` | Used beneath TALXIS's targets, all at the one package version that was tested ([MBP-2](#mbp-2)) |
| The telemetry targets in those nupkgs | Not imported ([MBP-1](#mbp-1)) |
| The code app tooling, such as `@microsoft/power-apps-vite` | Not used ([BCP-3](building-code-projects.md#bcp-3)) |

## Rules

- <a id="mbp-1"></a>MBP-1 DO NOT import the telemetry targets of Microsoft's nupkgs, which report each build to
  Microsoft
- <a id="mbp-2"></a>MBP-2 DO pin all of Microsoft's build nupkgs to the one package version that was tested, never to a
  floating one

## Related

- [Project types](project-types.md): TALXIS's targets, which are the same for every project type
- [Updating dependencies](../Developing.md#updating-dependencies): where the package version is set
