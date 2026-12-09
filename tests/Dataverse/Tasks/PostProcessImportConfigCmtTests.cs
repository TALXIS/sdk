using System;
using System.IO;
using System.Xml.Linq;
using TALXIS.DevKit.Build.Dataverse.Tasks.Tests.Support;
using Xunit;

namespace TALXIS.DevKit.Build.Dataverse.Tasks.Tests
{
    public class PostProcessImportConfigCmtTests : IDisposable
    {
        private readonly string _dir = Path.Combine(Path.GetTempPath(), "pp-importconfig-" + Guid.NewGuid().ToString("N"));
        private readonly FakeBuildEngine _engine = new FakeBuildEngine();

        public PostProcessImportConfigCmtTests() => Directory.CreateDirectory(_dir);

        public void Dispose() => Directory.Delete(_dir, true);

        [Fact]
        public void Discovered_cmt_package_is_set_on_the_config()
        {
            string config = WriteConfig("");

            Run(config, cmtDataFileName: "MainCmtPackage.zip", staleCmtDataFileName: "MainCmtPackage.zip");

            Assert.Equal("MainCmtPackage.zip", CmtAttribute(config));
        }

        [Fact]
        public void Reference_left_by_an_earlier_build_is_cleared_when_no_cmt_package_is_found()
        {
            string config = WriteConfig("MainCmtPackage.zip");

            Run(config, cmtDataFileName: "", staleCmtDataFileName: "MainCmtPackage.zip");

            Assert.Equal("", CmtAttribute(config));
        }

        [Fact]
        public void User_cmt_reference_is_kept_when_no_cmt_package_is_found()
        {
            string config = WriteConfig("CustomerData.zip");

            Run(config, cmtDataFileName: "", staleCmtDataFileName: "MainCmtPackage.zip");

            Assert.Equal("CustomerData.zip", CmtAttribute(config));
        }

        private void Run(string config, string cmtDataFileName, string staleCmtDataFileName)
        {
            var task = new PostProcessImportConfig
            {
                BuildEngine = _engine,
                ImportConfigPath = config,
                CmtDataFileName = cmtDataFileName,
                StaleCmtDataFileName = staleCmtDataFileName,
            };

            Assert.True(task.Execute(), string.Join(Environment.NewLine, _engine.Errors));
        }

        private string WriteConfig(string cmtDataFileName)
        {
            string path = Path.Combine(_dir, "ImportConfig.xml");
            File.WriteAllText(path,
                $"<?xml version=\"1.0\" encoding=\"utf-8\"?><configdatastorage installsampledata=\"false\" crmmigdataimportfile=\"{cmtDataFileName}\"><solutions /></configdatastorage>");
            return path;
        }

        private static string CmtAttribute(string config) =>
            (string)XDocument.Load(config).Root!.Attribute("crmmigdataimportfile");
    }
}
