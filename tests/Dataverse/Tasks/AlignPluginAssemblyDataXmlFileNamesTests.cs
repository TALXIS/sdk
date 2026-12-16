using System;
using System.IO;
using TALXIS.DevKit.Build.Dataverse.Tasks.Tests.Support;
using Xunit;

namespace TALXIS.DevKit.Build.Dataverse.Tasks.Tests
{
    public class AlignPluginAssemblyDataXmlFileNamesTests : IDisposable
    {
        private readonly string _dir = Path.Combine(Path.GetTempPath(), "pp-plugin-dataxml-" + Guid.NewGuid().ToString("N"));
        private readonly FakeBuildEngine _engine = new FakeBuildEngine();

        public AlignPluginAssemblyDataXmlFileNamesTests() => Directory.CreateDirectory(Path.Combine(_dir, "PluginAssemblies"));

        public void Dispose() => Directory.Delete(_dir, true);

        [Fact]
        public void Shortened_registration_file_is_renamed_after_its_FileName()
        {
            Write("File.Composition.dll.data.xml", Registration("Contoso.Features.File.Composition", "/PluginAssemblies/Contoso.Features.File.Composition.dll"));

            Run();

            Assert.True(File.Exists(InPluginAssemblies("Contoso.Features.File.Composition.dll.data.xml")));
            Assert.False(File.Exists(InPluginAssemblies("File.Composition.dll.data.xml")));
            Assert.Empty(_engine.Warnings);
        }

        [Fact]
        public void Registration_without_FileName_falls_back_to_the_assembly_name()
        {
            Write(Path.Combine("Sub-0000", "Short.dll.data.xml"), Registration("Contoso.Plugins", null));

            Run();

            Assert.True(File.Exists(InPluginAssemblies(Path.Combine("Sub-0000", "Contoso.Plugins.dll.data.xml"))));
        }

        [Fact]
        public void Correctly_named_registration_is_left_alone()
        {
            Write("Contoso.Plugins.dll.data.xml", Registration("Contoso.Plugins", "/PluginAssemblies/Contoso.Plugins.dll"));

            Run();

            Assert.True(File.Exists(InPluginAssemblies("Contoso.Plugins.dll.data.xml")));
            Assert.Empty(_engine.Warnings);
        }

        [Fact]
        public void Existing_target_file_is_not_overwritten()
        {
            Write("Short.dll.data.xml", Registration("Contoso.Plugins", "/PluginAssemblies/Contoso.Plugins.dll"));
            Write("Contoso.Plugins.dll.data.xml", Registration("Contoso.Plugins", "/PluginAssemblies/Contoso.Plugins.dll"));

            Run();

            Assert.True(File.Exists(InPluginAssemblies("Short.dll.data.xml")));
            Assert.Single(_engine.Warnings);
        }

        private void Run()
        {
            var task = new AlignPluginAssemblyDataXmlFileNames { BuildEngine = _engine, WorkingDirectoryPath = _dir };
            Assert.True(task.Execute());
        }

        private string InPluginAssemblies(string relativePath) => Path.Combine(_dir, "PluginAssemblies", relativePath);

        private void Write(string relativePath, string content)
        {
            var path = InPluginAssemblies(relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, content);
        }

        private static string Registration(string assemblyName, string fileName) =>
            $"<PluginAssembly FullName=\"{assemblyName}, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null\">"
            + (fileName == null ? "" : $"<FileName>{fileName}</FileName>")
            + "</PluginAssembly>";
    }
}
