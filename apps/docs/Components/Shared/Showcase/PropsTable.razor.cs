using System.Reflection;
using System.Xml.Linq;
using Microsoft.AspNetCore.Components;

namespace Prism.Docs.Components.Shared.Showcase;

/// <summary>
/// Auto-generates an API reference table for a Blazor component by reflecting
/// over its [Parameter] properties and reading XML documentation comments.
/// </summary>
public partial class PropsTable
{
    /// <summary>
    /// The component Type to document (e.g., typeof(PrismButton)).
    /// </summary>
    [Parameter, EditorRequired]
    public Type For { get; set; } = default!;

    private List<PropInfo> _properties = new();

    protected override void OnParametersSet()
    {
        _properties = GetComponentProperties(For);
    }

    private static List<PropInfo> GetComponentProperties(Type componentType)
    {
        var xmlDocs = LoadXmlDocs(componentType.Assembly);
        var defaultInstance = CreateDefaultInstance(componentType);

        // Walk the full type hierarchy to get inherited [Parameter] properties
        var props = GetAllParameterProperties(componentType);

        return props
            .Where(p =>
            {
                var paramAttr = p.GetCustomAttribute<ParameterAttribute>();
                return paramAttr != null && !paramAttr.CaptureUnmatchedValues;
            })
            .Select(p => BuildPropInfo(p, defaultInstance, xmlDocs, componentType))
            .OrderBy(p => p.Name)
            .ToList();
    }

    /// <summary>
    /// Gets all properties with [Parameter] attribute, walking the full type hierarchy.
    /// Handles partial classes and inheritance (e.g., PrismComponentBase -> PrismButton).
    /// </summary>
    private static List<PropertyInfo> GetAllParameterProperties(Type type)
    {
        var properties = new Dictionary<string, PropertyInfo>();
        var current = type;

        while (current != null && current != typeof(object))
        {
            foreach (var prop in current.GetProperties(
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                if (prop.GetCustomAttribute<ParameterAttribute>() != null
                    && !properties.ContainsKey(prop.Name))
                {
                    properties[prop.Name] = prop;
                }
            }
            current = current.BaseType;
        }

        return properties.Values.ToList();
    }

    private static PropInfo BuildPropInfo(
        PropertyInfo prop,
        object? defaultInstance,
        Dictionary<string, string> xmlDocs,
        Type componentType)
    {
        var propType = prop.PropertyType;
        var underlyingType = Nullable.GetUnderlyingType(propType) ?? propType;
        var isNullable = Nullable.GetUnderlyingType(propType) != null
                         || (propType.IsClass && prop.PropertyType.IsGenericType is false);

        // Type display name
        var typeDisplay = GetTypeDisplayName(propType);

        // Enum values
        string[]? enumValues = null;
        if (underlyingType.IsEnum)
        {
            enumValues = Enum.GetNames(underlyingType);
        }

        // Default value
        string? defaultValue = null;
        if (defaultInstance != null)
        {
            try
            {
                var val = prop.GetValue(defaultInstance);
                defaultValue = FormatDefaultValue(val, underlyingType);
            }
            catch
            {
                defaultValue = null;
            }
        }

        // XML doc description — try declaring type first, then component type
        string? description = null;
        var declaringType = prop.DeclaringType ?? componentType;
        var memberKey = $"P:{declaringType.FullName}.{prop.Name}";
        if (xmlDocs.TryGetValue(memberKey, out var desc))
        {
            description = desc;
        }
        else
        {
            // Try the component type itself (partial class merging)
            memberKey = $"P:{componentType.FullName}.{prop.Name}";
            xmlDocs.TryGetValue(memberKey, out description);
        }

        return new PropInfo
        {
            Name = prop.Name,
            TypeDisplay = typeDisplay,
            EnumValues = enumValues,
            DefaultValue = defaultValue,
            Description = description
        };
    }

    private static string GetTypeDisplayName(Type type)
    {
        var underlying = Nullable.GetUnderlyingType(type);
        if (underlying != null)
            return GetTypeDisplayName(underlying) + "?";

        if (type == typeof(string)) return "string";
        if (type == typeof(bool)) return "bool";
        if (type == typeof(int)) return "int";
        if (type == typeof(long)) return "long";
        if (type == typeof(float)) return "float";
        if (type == typeof(double)) return "double";
        if (type == typeof(decimal)) return "decimal";

        if (type.IsGenericType)
        {
            var name = type.Name.Split('`')[0];
            var args = string.Join(", ", type.GetGenericArguments().Select(GetTypeDisplayName));
            return $"{name}<{args}>";
        }

        return type.Name;
    }

    private static string? FormatDefaultValue(object? value, Type underlyingType)
    {
        if (value == null) return "null";
        if (underlyingType == typeof(string))
        {
            var s = (string)value;
            return string.IsNullOrEmpty(s) ? "\"\"" : $"\"{s}\"";
        }
        if (underlyingType == typeof(bool)) return (bool)value ? "true" : "false";
        if (underlyingType.IsEnum) return $"{underlyingType.Name}.{value}";

        var str = value.ToString();
        return string.IsNullOrEmpty(str) || str == "0" ? null : str;
    }

    private static object? CreateDefaultInstance(Type type)
    {
        try
        {
            return Activator.CreateInstance(type);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Loads XML documentation from the assembly's companion .xml file.
    /// Returns a dictionary of member name -> summary text.
    /// </summary>
    private static Dictionary<string, string> LoadXmlDocs(Assembly assembly)
    {
        var docs = new Dictionary<string, string>();

        try
        {
            var assemblyLocation = assembly.Location;
            if (string.IsNullOrEmpty(assemblyLocation))
                return docs;

            var xmlPath = Path.ChangeExtension(assemblyLocation, ".xml");
            if (!File.Exists(xmlPath))
                return docs;

            var doc = XDocument.Load(xmlPath);
            var members = doc.Descendants("member");

            foreach (var member in members)
            {
                var name = member.Attribute("name")?.Value;
                var summary = member.Element("summary")?.Value;

                if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(summary))
                {
                    // Clean up whitespace in the summary
                    var cleaned = string.Join(" ",
                        summary.Split(new[] { '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                               .Select(s => s.Trim())
                               .Where(s => !string.IsNullOrEmpty(s)));

                    docs[name] = cleaned;
                }
            }
        }
        catch
        {
            // If XML docs can't be loaded, we'll just show dashes
        }

        return docs;
    }

    /// <summary>
    /// Internal record for holding property metadata.
    /// </summary>
    private class PropInfo
    {
        public string Name { get; set; } = string.Empty;
        public string TypeDisplay { get; set; } = string.Empty;
        public string[]? EnumValues { get; set; }
        public string? DefaultValue { get; set; }
        public string? Description { get; set; }
    }
}
