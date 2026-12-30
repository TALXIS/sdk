# Building code projects

A [code project](https://github.com/TALXIS/metadata/blob/master/docs/design/versions/compiled-content.md#build-output)
compiles content that a solution declares, such as a script library, a plug-in or a code component. This page says what
the build SDK and a project's template give, so that the
[local process](https://github.com/TALXIS/metadata/blob/master/docs/platform/glossary.md#local-process) can keep the
output of each code project current and a debugger can read it.

## How it works

The build SDK names each code project's watch or build command and its output folder ([BCP-1](#bcp-1)). The local
process of TALXIS/cli runs a watcher for each code project in use
([watching code projects](https://github.com/TALXIS/cli/blob/master/docs/design/local-stack/watching-code-projects.md)).

What a template of TALXIS/templates must put into a code project stands here too, because that repository has no design
documents.

## Rules

- <a id="bcp-1"></a>BCP-1 DO let the build SDK name each code project's watch or build command and its output folder.
  Any bundler then works
- <a id="bcp-3"></a>BCP-3 DO build every component type through TALXIS's own build targets, never Microsoft's code app
  tooling. Each component type then has the same hot reload and the same way to debug
- <a id="bcp-4"></a>BCP-4 DO keep source maps and PDBs with every output of a build. A debugger otherwise shows the
  bundle or nothing
- <a id="bcp-5"></a>BCP-5 DO make a project's familiar commands, such as `npm run dev`, `dotnet run` or F5, call the
  command line's start of the local stack. Agents try them before `txc`

## Related

- [Build output](https://github.com/TALXIS/metadata/blob/master/docs/design/versions/compiled-content.md#build-output):
  the output folder as a metadata source, and compiled content in a metadata version
- [Node dependencies](../NodeDependencies.md#design-principles): how the build SDK finds a project's package manager
- [Watching code projects](https://github.com/TALXIS/cli/blob/master/docs/design/local-stack/watching-code-projects.md)
  in TALXIS/cli: when a watcher starts and stops
- [Running the local stack](https://github.com/TALXIS/cli/blob/master/docs/design/local-stack/running-the-local-stack.md)
  in TALXIS/cli: what starts the watchers, and what a familiar command joins
- [Debugging and tracing](https://github.com/TALXIS/cli/blob/master/docs/design/local-stack/debugging-and-tracing.md) in
  TALXIS/cli: how a debugger attaches to the local stack
- [From an edit to the screen](https://github.com/TALXIS/metadata/blob/master/docs/platform/local-development/from-edit-to-screen.md):
  how a new output reaches an open screen
