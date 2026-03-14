using System.Xml;
using System.Xml.Linq;

namespace DnTools.Utils;

public static class CsProj
{
	private static readonly List<string> Extensions = new([".csproj", "Directory.Packages.props"]);

	public static IEnumerable<PackageRef> GetCSProjPackagesFromDirectory(string rootPath)
	{
		rootPath = !string.IsNullOrWhiteSpace(rootPath) ? Path.GetFullPath(rootPath) : throw new ArgumentNullException();

		if (!Directory.Exists(rootPath))
		{
			throw new InvalidOperationException($"Directory '{rootPath}' does not exist.");
		}

		// var res = new List<PackageRef>();

		// res.AddRange(
		return Directory
			.EnumerateFiles(rootPath, string.Empty, SearchOption.AllDirectories)
			.Where(f => Extensions.Any(ext => f.EndsWith(ext, StringComparison.OrdinalIgnoreCase)))
			// .GetFiles(rootPath, "*.csproj", SearchOption.AllDirectories)
			.SelectMany(path => CsProj.GetCsProjPackagesFromFile(path))
			.Where(pkg => !string.IsNullOrWhiteSpace(pkg.PackageId));
		// );

		// // Directory.Packages.props
		// res.AddRange(
		// 	Directory
		// 		.GetFiles(rootPath, "Directory.Packages.props", SearchOption.AllDirectories)
		// 		.SelectMany(path => CsProj.GetCsProjPackagesFromFile(path))
		// );

		// return res;
	}

	public static IEnumerable<PackageRef> GetCsProjPackagesFromFile(string pathToCsProj)
	{
		foreach (
			var xelement in XDocument
				.Load(pathToCsProj)
				.Descendants()
				.Where(d => d.Name.LocalName == "PackageReference" || d.Name.LocalName == "PackageVersion")
		)
		{
			Path.GetDirectoryName(pathToCsProj);

			var refType = xelement.Name.LocalName == "PackageReference" ? PackageRefType.PackageReference : PackageRefType.PackageVersion;
			var refInclude = xelement.Attribute((XName)"Include")?.Value;
			var refVersion = xelement.Attribute((XName)"Version")?.Value;

			yield return new PackageRef()
			{
				PackageId = refInclude,
				PackageRefType = refType,
				PathToCsProj = pathToCsProj,
				Version = refVersion,
			};
		}
	}

	// public static IEnumerable<PackageRef> GetPackagesPropsPackagesFromFile(string pathToProps)
	// {
	// 	foreach (
	// 		var xelement in XDocument
	// 			.Load(pathToProps)
	// 			.Descendants()
	// 			.Where<XElement>((Func<XElement, bool>)(d => d.Name.LocalName == "PackageVersion"))
	// 	)
	// 	{
	// 		Path.GetDirectoryName(pathToProps);
	// 		string str1 = xelement.Attribute((XName)"Include")?.Value;
	// 		string str2 = xelement.Attribute((XName)"Version")?.Value;
	// 		if (!string.IsNullOrWhiteSpace(str1) && !string.IsNullOrWhiteSpace(str2))
	// 			yield return new PackageRef()
	// 			{
	// 				PathToCsProj = pathToProps,
	// 				PackageId = str1,
	// 				Version = str2,
	// 			};
	// 	}
	// }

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
				.Where<XElement>(
					(Func<XElement, bool>)(d => d.Name.LocalName == "PackageReference" || d.Name.LocalName == "PackageVersion")
				)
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
