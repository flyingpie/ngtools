using System.Xml;
using System.Xml.Linq;

namespace DnTools.Utils;

public static class CsProj
{
	public static IEnumerable<PackageRef> GetCSProjPackagesFromDirectory(string rootPath)
	{
		rootPath = !string.IsNullOrWhiteSpace(rootPath) ? Path.GetFullPath(rootPath) : throw new ArgumentNullException();
		return Directory.Exists(rootPath)
			? ((IEnumerable<string>)Directory.GetFiles(rootPath, "*.csproj", SearchOption.AllDirectories)).SelectMany<string, PackageRef>(
				(Func<string, IEnumerable<PackageRef>>)(path => CsProj.GetCsProjPackagesFromFile(path))
			)
			: throw new InvalidOperationException($"Directory '{rootPath}' does not exist.");
	}

	public static IEnumerable<PackageRef> GetCsProjPackagesFromFile(string pathToCsProj)
	{
		foreach (
			XElement xelement in XDocument
				.Load(pathToCsProj)
				.Descendants()
				.Where<XElement>((Func<XElement, bool>)(d => d.Name.LocalName == "PackageReference"))
		)
		{
			Path.GetDirectoryName(pathToCsProj);
			string str1 = xelement.Attribute((XName)"Include")?.Value;
			string str2 = xelement.Attribute((XName)"Version")?.Value;
			if (!string.IsNullOrWhiteSpace(str1) && !string.IsNullOrWhiteSpace(str2))
				yield return new PackageRef()
				{
					PathToCsProj = pathToCsProj,
					PackageId = str1,
					Version = str2,
				};
		}
	}

	public static void ReplacePackage(string pathToCsProj, string oldPackageId, string newPackageId, string newVersion)
	{
		XDocument xml = XDocument.Load(pathToCsProj);
		foreach (
			XElement xelement in xml.Descendants()
				.Where<XElement>((Func<XElement, bool>)(d => d.Name.LocalName == "PackageReference"))
				.ToList<XElement>()
		)
		{
			XAttribute xattribute1 = xelement
				.Attributes()
				.FirstOrDefault<XAttribute>(
					(Func<XAttribute, bool>)(a => a.Name.LocalName.Equals("include", StringComparison.OrdinalIgnoreCase))
				);
			if (!string.IsNullOrWhiteSpace(xattribute1?.Value))
			{
				XAttribute xattribute2 = xelement
					.Attributes()
					.FirstOrDefault<XAttribute>(
						(Func<XAttribute, bool>)(a => a.Name.LocalName.Equals("version", StringComparison.OrdinalIgnoreCase))
					);
				if (
					!string.IsNullOrWhiteSpace(xattribute2?.Value)
					&& xattribute1.Value.Equals(oldPackageId, StringComparison.OrdinalIgnoreCase)
				)
				{
					xattribute1.Value = newPackageId;
					xattribute2.Value = newVersion;
				}
			}
		}
		CsProj.WriteCsProj(pathToCsProj, xml);
	}

	public static void UpdatePackage(string pathToCsProj, string packageId, string newVersion)
	{
		XDocument xml = XDocument.Load(pathToCsProj);
		foreach (
			XElement xelement in xml.Descendants()
				.Where<XElement>((Func<XElement, bool>)(d => d.Name.LocalName == "PackageReference"))
				.ToList<XElement>()
		)
		{
			XAttribute xattribute1 = xelement
				.Attributes()
				.FirstOrDefault<XAttribute>(
					(Func<XAttribute, bool>)(a => a.Name.LocalName.Equals("include", StringComparison.OrdinalIgnoreCase))
				);
			if (!string.IsNullOrWhiteSpace(xattribute1?.Value))
			{
				XAttribute xattribute2 = xelement
					.Attributes()
					.FirstOrDefault<XAttribute>(
						(Func<XAttribute, bool>)(a => a.Name.LocalName.Equals("version", StringComparison.OrdinalIgnoreCase))
					);
				if (
					!string.IsNullOrWhiteSpace(xattribute2?.Value)
					&& xattribute1.Value.Equals(packageId, StringComparison.OrdinalIgnoreCase)
				)
					xattribute2.Value = newVersion;
			}
		}
		CsProj.WriteCsProj(pathToCsProj, xml);
	}

	private static void WriteCsProj(string pathToCsProj, XDocument xml)
	{
		using (MemoryStream memoryStream = new MemoryStream())
		{
			MemoryStream output = memoryStream;
			using (XmlWriter writer = XmlWriter.Create((Stream)output, new XmlWriterSettings() { Indent = true, IndentChars = "\t" }))
			{
				xml.Save(writer);
				writer.Flush();
				File.WriteAllBytes(pathToCsProj, memoryStream.ToArray());
			}
		}
	}
}
