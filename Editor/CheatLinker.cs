using System.IO;
using System.Linq;
using System.Xml.Linq;
using Mono.Cecil;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.UnityLinker;

namespace Unibugger.Editor
{
    // Просматриваем именно сборки Player, включая читы под платформенными директивами.
    internal sealed class CheatLinker : IUnityLinkerProcessor
    {
        public int callbackOrder => 0;

        public string GenerateAdditionalLinkXmlFile(BuildReport report, UnityLinkerBuildPipelineData data)
        {
            if (!Bootstrap.Enabled)
                return null;

            var root = new XElement("linker");
            if (Bootstrap.Assemblies == null)
                throw new BuildFailedException("Unibugger could not read player assemblies.");
            foreach (var file in Bootstrap.Assemblies)
            {
                using var module = ModuleDefinition.ReadModule(file);
                if (!module.AssemblyReferences.Any(reference => reference.Name == "Unibugger"))
                    continue;

                var assembly = new XElement("assembly", new XAttribute("fullname", module.Assembly.Name.Name));
                foreach (var type in module.GetTypes())
                {
                    if (!type.HasFields && !type.HasMethods)
                        continue;
                    var definition = new XElement("type", new XAttribute("fullname", type.FullName),
                        new XAttribute("preserve", "nothing"));
                    foreach (var field in type.Fields)
                        if (Marked(field))
                            definition.Add(Element("field", field.Name));
                    foreach (var method in type.Methods)
                        if (Marked(method))
                            definition.Add(Element("method", method.Name));
                    foreach (var property in type.Properties)
                        if (Marked(property))
                            definition.Add(Element("property", property.Name));
                    if (definition.HasElements)
                        assembly.Add(definition);
                }
                if (assembly.HasElements)
                    root.Add(assembly);
            }

            var path = Path.GetFullPath("Library/Unibugger/link.xml");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            root.Save(path);
            return path;
        }

        private static bool Marked(ICustomAttributeProvider member) =>
            member.HasCustomAttributes && member.CustomAttributes.Any(a =>
                a.AttributeType.FullName == typeof(CheatAttribute).FullName);

        private static XElement Element(string kind, string name) =>
            new(kind, new XAttribute("name", name));
    }
}
