using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

/// <summary>
/// Renames PluginAssemblies/**/*.data.xml in the packager working copy to the assembly file they describe.
/// </summary>
public class AlignPluginAssemblyDataXmlFileNames : Task
{
    [Required]
    public string WorkingDirectoryPath { get; set; } = "";

    public override bool Execute()
    {
        var pluginAssembliesRoot = Path.Combine(WorkingDirectoryPath, "PluginAssemblies");
        if (!Directory.Exists(pluginAssembliesRoot)) return true;

        foreach (var dataXmlPath in Directory.EnumerateFiles(pluginAssembliesRoot, "*.data.xml", SearchOption.AllDirectories).ToList())
        {
            var expectedName = ResolveExpectedFileName(dataXmlPath);
            if (expectedName == null) continue;

            var currentName = Path.GetFileName(dataXmlPath);
            if (string.Equals(currentName, expectedName, StringComparison.OrdinalIgnoreCase)) continue;

            // PAC looks the registration up by "<dll file name>.data.xml", so a shortened name makes the build fail.
            var targetPath = Path.Combine(Path.GetDirectoryName(dataXmlPath)!, expectedName);
            if (File.Exists(targetPath))
            {
                Log.LogWarning($"Cannot rename {dataXmlPath} to {expectedName}: the file already exists.");
                continue;
            }

            File.Move(dataXmlPath, targetPath);
            Log.LogMessage(MessageImportance.High, $"Renamed plugin assembly registration {currentName} to {expectedName}");
        }

        return true;
    }

    private static string ResolveExpectedFileName(string dataXmlPath)
    {
        XElement root;
        try
        {
            root = XDocument.Load(dataXmlPath).Root;
        }
        catch (System.Xml.XmlException)
        {
            return null;
        }

        if (root == null || root.Name.LocalName != "PluginAssembly") return null;

        var fileName = root.Elements().FirstOrDefault(e => e.Name.LocalName == "FileName")?.Value.Trim();
        var dllName = string.IsNullOrEmpty(fileName) ? null : Path.GetFileName(fileName.Replace('\\', '/'));

        if (string.IsNullOrEmpty(dllName))
        {
            var assemblyName = root.Attribute("FullName")?.Value.Split(',')[0].Trim();
            if (string.IsNullOrEmpty(assemblyName)) return null;
            dllName = assemblyName + ".dll";
        }

        return dllName + ".data.xml";
    }
}
