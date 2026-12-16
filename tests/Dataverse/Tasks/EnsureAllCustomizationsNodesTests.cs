using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using TALXIS.DevKit.Build.Dataverse.Tasks.Tests.Support;
using Xunit;

namespace TALXIS.DevKit.Build.Dataverse.Tasks.Tests
{
    public class EnsureAllCustomizationsNodesTests : IDisposable
    {
        private readonly string _dir = Path.Combine(Path.GetTempPath(), "pp-customizations-" + Guid.NewGuid().ToString("N"));
        private readonly FakeBuildEngine _engine = new FakeBuildEngine();

        public EnsureAllCustomizationsNodesTests()
        {
            Directory.CreateDirectory(Path.Combine(_dir, "Other"));
            File.WriteAllText(CustomizationsPath, "<ImportExportXml><Entities /></ImportExportXml>");
        }

        public void Dispose() => Directory.Delete(_dir, true);

        private string CustomizationsPath => Path.Combine(_dir, "Other", "Customizations.xml");

        [Fact]
        public void ConnectionRoles_node_is_added_when_ConnectionRoles_xml_exists()
        {
            File.WriteAllText(Path.Combine(_dir, "Other", "ConnectionRoles.xml"), "<ConnectionRoles />");

            Assert.True(Run());

            Assert.Single(Nodes("ConnectionRoles"));
        }

        [Fact]
        public void ConnectionRoles_node_is_not_added_without_ConnectionRoles_xml()
        {
            Assert.True(Run());

            Assert.Empty(Nodes("ConnectionRoles"));
        }

        [Fact]
        public void Existing_ConnectionRoles_node_is_not_duplicated()
        {
            File.WriteAllText(CustomizationsPath, "<ImportExportXml><Entities /><ConnectionRoles /></ImportExportXml>");
            File.WriteAllText(Path.Combine(_dir, "Other", "ConnectionRoles.xml"), "<ConnectionRoles />");

            Assert.True(Run());

            Assert.Single(Nodes("ConnectionRoles"));
        }

        private bool Run() => new EnsureAllCustomizationsNodes
        {
            BuildEngine = _engine,
            CustomizationsXmlFile = CustomizationsPath,
            MetadataWorkingDirectory = _dir
        }.Execute();

        private XElement[] Nodes(string name) => XDocument.Load(CustomizationsPath).Root.Elements(name).ToArray();
    }
}
