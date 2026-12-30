# Gaps

Gaps are what the design asks for and the code doesn't do, by milestone of the [roadmap](roadmap.md). The design
documents carry no status, so this is the one document of the [design](design/README.md) that describes the code as it
is.

Each row links the rule it misses, and doesn't repeat it. The Code column says what the code does instead.
[GAP-1](https://github.com/TALXIS/metadata/blob/master/docs/contributing/design-gaps-and-roadmap.md#gap-1) to
[GAP-4](https://github.com/TALXIS/metadata/blob/master/docs/contributing/design-gaps-and-roadmap.md#gap-4),
[RUL-3](https://github.com/TALXIS/metadata/blob/master/docs/contributing/writing-a-rule.md#rul-3) and
[RUL-4](https://github.com/TALXIS/metadata/blob/master/docs/contributing/writing-a-rule.md#rul-4) are the rules for this
file. An id with G alone is a row of the kernel's [gaps](https://github.com/TALXIS/metadata/blob/master/docs/gaps.md).

## 1. One build for every project type

| Id | Design | Code |
|---|---|---|
| GS101 | [PTY-1](design/project-types.md#pty-1) | `Solution.targets` doesn't import `Solution.GenPages.targets`, so the output of a referenced `GenPage` project is missing from the solution zip, without a warning. The nupkg for `Pcf` has no target `GetProjectType`. The READMEs write the PD package's `ProjectType` as `PdPackage`, the template writes `PDPackage` |
| GS102 | [PTY-2](design/project-types.md#pty-2) | Eight files, such as `Solution.Plugin.targets` and `PdPackage.targets`, each ask the referenced projects for their project type in a copy of the same target. `GenPage` runs `npx` with a fixed TypeScript instead of the shared `NodeRestore` and `NodeBuild`. `EnsureWorkflowActivityAssemblyDataXml` is a second `EnsurePluginAssemblyDataXml` |
| GS103 | [PTY-3](design/project-types.md#pty-3) | `Sdk.props` has properties such as `TALXISDevKitDataversePackageBase`. Targets that only the build SDK calls, such as `CopyCodeAppsToMetadata`, have no underscore |
| GS104 | [WBP-1](design/what-a-build-produces.md#wbp-1) | `TargetPath` of a solution project names a `.dll` that no build makes. The solution zip is found through `SolutionPackageZipFilePath`, and the PD package lies in `PackageOutputPath`, not in `PublishDir`. The bundlers write to `dist`, `build` or `out/controls` in the project folder. `-o` of `dotnet publish` also reaches the nested publish of a plug-in project, and `EnsurePluginAssemblyDataXml` then doesn't find the assembly |
| GS105 | [MBP-1](design/microsofts-build-nupkgs.md#mbp-1) | The nupkgs for solutions, plug-ins, code components and PD packages depend on `Microsoft.PowerApps.MSBuild.*`. The targets of those import `Microsoft.PowerPlatform.MSBuild.Telemetry.Tasks.tasks` |
| GS106 | [MBP-2](design/microsofts-build-nupkgs.md#mbp-2) | Three package versions: 1.48.2 in `Directory.Build.props`, 1.50.1 in `PdPackage.props`, and the floating `1.*` for `Microsoft.PowerApps.MSBuild.Plugin` in `Plugin.props` |

## 2. Whole-workload workspace

| Id | Design | Code |
|---|---|---|
| GS201 | [BHK-2](design/what-a-build-hands-the-kernel.md#bhk-2) | None. `ValidateSolution` hands the kernel the folder of one solution, and the kernel takes no more ([G108](https://github.com/TALXIS/metadata/blob/master/docs/gaps.md)) |
| GS202 | [SN-1](https://github.com/TALXIS/metadata/blob/master/docs/design/workspace/solution-nupkgs.md#sn-1) | `Solution.Pack.targets` sets `SuppressDependenciesWhenPacking`, so a solution nupkg declares no dependencies |

## 3. Offline loop

| Id | Design | Code |
|---|---|---|
| GS301 | [BHK-1](design/what-a-build-hands-the-kernel.md#bhk-1), for what is packed | MSBuild tasks, such as `PatchSolutionXml`, `ApplyVersionNumber`, `ApplyPluginVersionNumberInSolution` and `EnsureAllCustomizationsNodes`, change the build's copy of the source files. Microsoft's task `ProcessCdsProjectReferencesOutputs` adds a code component's root component there. The kernel has no build steps ([G410](https://github.com/TALXIS/metadata/blob/master/docs/gaps.md)) |
| GS302 | [BHK-1](design/what-a-build-hands-the-kernel.md#bhk-1), for the source files | `AddRootComponentToSolution`, `EnsureWebResourceDataXml`, `EnsurePluginAssemblyDataXml`, `EnsureSdkMessageProcessingStepXml`, `GenerateCodeAppMetaXml` and `EnsureCustomizationsNode` write them with code of their own. `AddRootComponentToSolution` saves `Solution.xml` on every build, also when it adds nothing ([WB-1](https://github.com/TALXIS/metadata/blob/master/docs/design/formats/writing-back.md#wb-1)). `GenerateCodeAppMetaXml` writes the `.meta.xml` anew on every build, over what a person changed and with the time of the build in it ([what a build changes](https://github.com/TALXIS/metadata/blob/master/docs/design/apis-and-tools/build-steps.md#what-a-build-changes), [PR-15](https://github.com/TALXIS/metadata/blob/master/docs/design/principles.md#pr-15)) |
| GS303 | [BHK-1](design/what-a-build-hands-the-kernel.md#bhk-1), for data packages | `MergeCmtDataXml` and `MergeCmtDataSchemaXml` merge data packages with code of their own, beside the kernel's [data packages library](https://github.com/TALXIS/metadata/blob/master/docs/design/libraries/data-packages-library.md) |
| GS304 | [CI-9](https://github.com/TALXIS/metadata/blob/master/docs/design/metadata/component-instances.md#ci-9) | `EnsureWebResourceDataXml`, `EnsurePluginAssemblyDataXml` and `EnsureWorkflowActivityAssemblyDataXml` write a random id (`Guid.NewGuid()`) into a data file they add, so a build from source files without that file mints another. Plug-in step ids are derived (`DeterministicGuid`) |
| GS305 | [BHK-3](design/what-a-build-hands-the-kernel.md#bhk-3) | `ValidateSolution`, `ValidateXmlFiles`, `ValidateJsonFiles` and `ValidateDuplicateGuids` run checks of the kernel, spread over several targets. `ValidateQuickFindViews`, `ValidatePcfDependencies` and `ValidateConnectorSwagger` are checks of the build alone. Nothing checks a data package |
| GS306 | [DG-8](https://github.com/TALXIS/metadata/blob/master/docs/design/checking/diagnostics.md#dg-8) | The target `_ValidateSolutionBeforePackage` validates the build's copy of the source files, and its diagnostics name the copy's files |
| GS307 | [BHK-4](design/what-a-build-hands-the-kernel.md#bhk-4) | `EnsurePluginAssemblyDataXml` keeps the registration of a deleted plug-in class and reports nothing |
| GS308 | [BCP-1](design/building-code-projects.md#bcp-1), [BCP-5](design/building-code-projects.md#bcp-5) | The build SDK names no watch command: `Direct.targets` runs the `build` script of the project's `package.json`. Nothing sets a `RunCommand` for `dotnet run`. In TALXIS/templates, the `dev` script of the code app template starts Vite, and `start` of the code component template runs `pcf-scripts start`, Microsoft's test harness |
| GS309 | [BCP-3](design/building-code-projects.md#bcp-3) | The code app template of TALXIS/templates builds with Microsoft's `@microsoft/power-apps-vite` |
| GS310 | [BCP-4](design/building-code-projects.md#bcp-4) | `CopyScriptLibraryMainToOutput` copies only the `.js` file of a script library, with no source map beside it. `AssemblyMergeDependencies` writes a merged plug-in assembly that no PDB matches. `pcf-scripts` 1.51.1 writes a development bundle with no source map |

## 5. Builds for the TALXIS runtime

| Id | Design | Code |
|---|---|---|
| GS501 | An import into a TALXIS environment and a self-contained bundle ([runtimes and outputs](design/what-a-build-produces.md#runtimes-and-outputs)) | None. A build makes solution zips, solution nupkgs and PD packages |
