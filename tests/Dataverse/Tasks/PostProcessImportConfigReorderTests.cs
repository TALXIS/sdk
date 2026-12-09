using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;
using TALXIS.DevKit.Build.Dataverse.Tasks.Tests.Support;
using Xunit;

namespace TALXIS.DevKit.Build.Dataverse.Tasks.Tests
{
    public class PostProcessImportConfigReorderTests : IDisposable
    {
        private readonly string _dir = Path.Combine(Path.GetTempPath(), "pp-importconfig-order-" + Guid.NewGuid().ToString("N"));
        private readonly FakeBuildEngine _engine = new FakeBuildEngine();

        public PostProcessImportConfigReorderTests() => Directory.CreateDirectory(_dir);

        public void Dispose() => Directory.Delete(_dir, true);

        [Fact]
        public void Solution_whose_zip_is_named_differently_from_its_csproj_keeps_its_reference_position()
        {
            string csproj = WriteCsproj(
                "<ProjectReference Include=\"..\\Model\\Data.Model.csproj\" />",
                "<ProjectReference Include=\"..\\Features.Log.Composition\\Data.Features.Log.Composition.csproj\" />",
                "<ProjectReference Include=\"..\\Apps.Default\\Data.Apps.Default.csproj\" />");
            string config = WriteConfig("Data.Model.zip", "Data.Apps.Default.zip", "TALXIS.Data.Features.Log.Composition.zip");

            Run(config, csproj,
                Solution("Data.Model.zip", "Data.Model.csproj"),
                Solution("TALXIS.Data.Features.Log.Composition.zip", "Data.Features.Log.Composition.csproj"),
                Solution("Data.Apps.Default.zip", "Data.Apps.Default.csproj"));

            Assert.Equal(
                new[] { "Data.Model.zip", "TALXIS.Data.Features.Log.Composition.zip", "Data.Apps.Default.zip" },
                SolutionOrder(config));
            Assert.Empty(_engine.Warnings);
        }

        [Fact]
        public void Package_reference_solution_is_ordered_by_package_id()
        {
            string csproj = WriteCsproj(
                "<PackageReference Include=\"FormButton.Solution\" Version=\"1.*\" />",
                "<ProjectReference Include=\"..\\Model\\Data.Model.csproj\" />");
            string config = WriteConfig("Data.Model.zip", "FormButton.Solution.zip");

            Run(config, csproj, Solution("Data.Model.zip", "Data.Model.csproj"), new TaskItem(Path.Combine(_dir, "FormButton.Solution.zip")));

            Assert.Equal(new[] { "FormButton.Solution.zip", "Data.Model.zip" }, SolutionOrder(config));
        }

        [Fact]
        public void Solution_matching_no_reference_is_imported_last_with_a_warning()
        {
            string csproj = WriteCsproj(
                "<ProjectReference Include=\"..\\Model\\Data.Model.csproj\" />",
                "<ProjectReference Include=\"..\\Apps.Default\\Data.Apps.Default.csproj\" />");
            string config = WriteConfig("Unknown.zip", "Data.Apps.Default.zip", "Data.Model.zip");

            Run(config, csproj, Solution("Data.Model.zip", "Data.Model.csproj"), Solution("Data.Apps.Default.zip", "Data.Apps.Default.csproj"));

            Assert.Equal(new[] { "Data.Model.zip", "Data.Apps.Default.zip", "Unknown.zip" }, SolutionOrder(config));
            Assert.Contains(_engine.Warnings, warning => warning.Contains("Unknown.zip"));
        }

        private void Run(string config, string csproj, params ITaskItem[] solutions)
        {
            var task = new PostProcessImportConfig
            {
                BuildEngine = _engine,
                ImportConfigPath = config,
                CsprojPath = csproj,
                Solutions = solutions,
            };

            Assert.True(task.Execute(), string.Join(Environment.NewLine, _engine.Errors));
        }

        private ITaskItem Solution(string zipFileName, string csprojFileName)
        {
            var item = new TaskItem(Path.Combine(_dir, "bin", zipFileName));
            item.SetMetadata("MSBuildSourceProjectFile", Path.Combine(_dir, "src", Path.GetFileNameWithoutExtension(csprojFileName), csprojFileName));
            return item;
        }

        private string WriteCsproj(params string[] references)
        {
            string path = Path.Combine(_dir, "Package.csproj");
            File.WriteAllText(path, $"<Project><ItemGroup>{string.Concat(references)}</ItemGroup></Project>");
            return path;
        }

        private string WriteConfig(params string[] zipFileNames)
        {
            string path = Path.Combine(_dir, "ImportConfig.xml");
            string solutions = string.Concat(zipFileNames.Select(zip => $"<configsolutionfile solutionpackagefilename=\"{zip}\" />"));
            File.WriteAllText(path,
                $"<?xml version=\"1.0\" encoding=\"utf-8\"?><configdatastorage installsampledata=\"false\"><solutions>{solutions}</solutions></configdatastorage>");
            return path;
        }

        private static string[] SolutionOrder(string config) =>
            XDocument.Load(config).Root!.Element("solutions")!.Elements("configsolutionfile")
                .Select(element => (string)element.Attribute("solutionpackagefilename")!)
                .ToArray();
    }
}
