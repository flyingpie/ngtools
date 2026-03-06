using System.ComponentModel;
using System.Reflection;

namespace DnTools.Utils;

public static class SystemExtensions
{
	public static string GetDescription(this Enum value)
	{
		Type enumType = value != null ? value.GetType() : throw new ArgumentNullException(nameof(value));
		string name = Enum.GetName(enumType, (object)value);
		FieldInfo element =
			name != null
				? enumType.GetField(name)
				: throw new InvalidOperationException($"Enum type '{enumType.FullName}' and value '{value}' returned null name.");
		return ((object)element != null ? element.GetCustomAttribute<DescriptionAttribute>()?.Description : (string)null) ?? name;
	}
}
