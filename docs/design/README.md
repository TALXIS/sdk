# Build SDK design documents

The design documents of TALXIS/sdk describe where the build SDK, which builds a Dataverse
[workload](https://github.com/TALXIS/metadata/blob/master/docs/platform/glossary.md#workload) with `dotnet build`, will
end up. The code converges on them, and a review of every pull request checks the change against their rules
([Review questions](review-questions.md)). Start with [Purpose](purpose.md), which says which changes go to another
repository.

Each topic answers one question under the
[topic headings](https://github.com/TALXIS/metadata/blob/master/docs/contributing/writing-a-page.md#topic-headings).
Each rule has an anchor that a review comment cites, such as [BHK-1](what-a-build-hands-the-kernel.md#bhk-1). The
documents are written as the kernel's
[Writing documents](https://github.com/TALXIS/metadata/blob/master/docs/contributing/README.md#writing-documents) says.
Where they overlap with the kernel's, the kernel's documents take precedence
([CN-39](https://github.com/TALXIS/metadata/blob/master/docs/contributing/working-across-repositories.md#cn-39)).

The documents describe the target, never the code as it is. What the code still lacks is in [Gaps](../gaps.md), and the
order of work is in [Roadmap](../roadmap.md). The pages [beside this folder](../), such as
[Build process](../BuildProcess.md), describe the targets and properties that exist.

## Start here

| Page | Covers |
|---|---|
| [Purpose](purpose.md) | What the build SDK is for, and what it leaves to other repositories |
| [Review questions](review-questions.md) | The questions a review of a pull request to TALXIS/sdk asks, beside those every repository asks |
| [TALXIS repositories](https://github.com/TALXIS/metadata/blob/master/docs/platform/repositories.md) | What each repository owns |
| [Glossary](https://github.com/TALXIS/metadata/blob/master/docs/platform/glossary.md) | The terms of every repository |

## Topics

| Page | Holds |
|---|---|
| [What a build hands the kernel](what-a-build-hands-the-kernel.md) | The graph of solutions, the parameters of the build steps and the checks: what a target or a task resolves, and what it leaves to the kernel |
| [Project types](project-types.md) | What every project type has in common, and where shared targets stand |
| [Building code projects](building-code-projects.md) | The commands and the outputs of script libraries, plug-ins, code components and code apps |
| [What a build produces](what-a-build-produces.md) | The outputs of a build, the runtimes they are for, and where they are found |
| [Microsoft's build nupkgs](microsofts-build-nupkgs.md) | What the build SDK uses of Microsoft's build tooling, and what it doesn't |
| [Versioning](../Versioning.md) | How a solution version follows from the project and the Git history |
| [Node dependencies](../NodeDependencies.md#design-principles) | How the npm packages of a project are restored with `dotnet restore` |
