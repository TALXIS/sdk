# Review questions

A review of a pull request to TALXIS/sdk checks its diff against the rules of these documents. The
[pull request check](https://github.com/TALXIS/metadata/blob/master/docs/platform/glossary.md#pull-request-check) runs
it on every pull request, and people review the same way.
[Reviewing pull requests](https://github.com/TALXIS/metadata/blob/master/docs/contributing/reviewing-pull-requests.md)
holds what every TALXIS repository shares, and this page adds what the build SDK needs.

## Example

A pull request adds a task that reads every view and warns when one shows an attribute that its entity lacks. The
reviewer writes a finding on the line that loads the file. The finding cites
[PR-11](https://github.com/TALXIS/metadata/blob/master/docs/design/principles.md#pr-11) and suggests a validation rule
in the kernel, which `txc` then runs too ([BHK-3](what-a-build-hands-the-kernel.md#bhk-3)). PR-11 is a DO NOT rule, so
the finding fails the check
([PRC-1](https://github.com/TALXIS/metadata/blob/master/docs/contributing/automated-pull-request-review.md#prc-1)).

## Where the rules are

| Document | Holds |
|---|---|
| The topic of the changed code | Its rules |
| [Versioning](../Versioning.md#problem-statement) and [Node dependencies](../NodeDependencies.md#design-principles) | The constraints on solution versions, and the principles for npm packages |
| [What the reviewer reads](https://github.com/TALXIS/metadata/blob/master/docs/contributing/reviewing-pull-requests.md#what-the-reviewer-reads) | The rules every TALXIS repository shares, read from the default branch of TALXIS/metadata |
| [Gaps](../gaps.md) | What the code still lacks |

## What to check

The reviewer answers the
[questions every repository asks](https://github.com/TALXIS/metadata/blob/master/docs/contributing/reviewing-pull-requests.md#what-to-check),
then each of these that applies to the change:

| Subject | Question | Rules |
|---|---|---|
| Scope | Does it belong in the kernel, the templates, the command line, the backend or the frontend instead? | [Purpose](purpose.md#out-of-scope), [TALXIS repositories](https://github.com/TALXIS/metadata/blob/master/docs/platform/repositories.md) |
| Kernel | Does a target or a task read, write or check a solution file or a data package with code of its own? | [PR-11](https://github.com/TALXIS/metadata/blob/master/docs/design/principles.md#pr-11), [BHK-1](what-a-build-hands-the-kernel.md#bhk-1) to [BHK-3](what-a-build-hands-the-kernel.md#bhk-3) |
| Source files | Does a build write more into the source files than they lack, change what a person wrote, or delete something? | [What a build changes](https://github.com/TALXIS/metadata/blob/master/docs/design/apis-and-tools/build-steps.md#what-a-build-changes), [WB-10](https://github.com/TALXIS/metadata/blob/master/docs/design/formats/writing-back.md#wb-10), [BHK-4](what-a-build-hands-the-kernel.md#bhk-4) |
| Same result everywhere | Do the same source files give the same output, ids included, on every machine and in continuous integration? | [CI-9](https://github.com/TALXIS/metadata/blob/master/docs/design/metadata/component-instances.md#ci-9), [PR-15](https://github.com/TALXIS/metadata/blob/master/docs/design/principles.md#pr-15) |
| One way for all | Does it give one project type what the others lack, or copy what another one has? | [PTY-1](project-types.md#pty-1), [PTY-2](project-types.md#pty-2) |
| Names | Does a reader of a project file understand each new property without a manual? | [PTY-3](project-types.md#pty-3) |
| Code projects | Can a project keep its own bundler, and does a debugger find the sources of its output? | [BCP-1](building-code-projects.md#bcp-1), [BCP-4](building-code-projects.md#bcp-4) |
| Outputs | Does a tool find each output with .NET's own MSBuild properties? | [WBP-1](what-a-build-produces.md#wbp-1) |
| Solution versions | Does a changed solution get a higher solution version, and a local build never that of a release? | [Versioning](../Versioning.md#problem-statement) |
| Microsoft's tooling | Does it bring in telemetry, code app tooling or an untested package version of Microsoft's? | [MBP-1](microsofts-build-nupkgs.md#mbp-1), [MBP-2](microsofts-build-nupkgs.md#mbp-2), [BCP-3](building-code-projects.md#bcp-3) |
| Runtimes | Does it assume that Dataverse is the only runtime, or need the TALXIS runtime? | [PR-7](https://github.com/TALXIS/metadata/blob/master/docs/design/principles.md#pr-7) |

## Related

- [Reviewing pull requests](https://github.com/TALXIS/metadata/blob/master/docs/contributing/reviewing-pull-requests.md):
  the procedure every TALXIS repository shares
- [Purpose](purpose.md): what the build SDK is for, and what it leaves to other repositories
- [Roadmap](../roadmap.md): the milestones a pull request serves
