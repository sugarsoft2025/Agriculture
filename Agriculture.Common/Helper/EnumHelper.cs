using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Agriculture.Common;

public static class EnumHelper<T>
    where T : struct, Enum
{
    public static IList<T> GetValues(Enum value)
    {
        return value.GetType().GetFields(BindingFlags.Static | BindingFlags.Public)
            .Select(fi => (T)Enum.Parse(value.GetType(), fi.Name, false)).ToList();
    }

    public static T Parse(string value)
    {
        return (T)Enum.Parse(typeof(T), value, true);
    }

    public static IEnumerable<string> GetNames(Enum value)
    {
        return value.GetType().GetFields(BindingFlags.Static | BindingFlags.Public)
            .Select(fi => fi.Name).ToList();
    }

    public static List<string?> GetDisplayValues(Enum value)
    {
        return GetNames(value).Select(obj => GetDisplayValue(Parse(obj))).ToList();
    }

    public static string GetDisplayValue(T value)
    {
        var fieldInfo = value.GetType().GetField(value.ToString());
        var descriptionAttributes = fieldInfo?.GetCustomAttributes(
            typeof(DisplayAttribute), false) as DisplayAttribute[];
        var descriptionAttribute = descriptionAttributes?[0];

        if (descriptionAttributes?[0].ResourceType != null)
            return LookupResource(descriptionAttribute?.ResourceType, descriptionAttribute?.Name);

        if (descriptionAttributes == null) return string.Empty;
        return descriptionAttributes.Length > 0 ? descriptionAttribute?.Name ?? string.Empty : value.ToString();
    }

    private static string LookupResource(Type? resourceManagerProvider, string? resourceKey)
    {
        if (resourceManagerProvider == null)
            throw new ArgumentNullException(nameof(resourceManagerProvider));
        if (resourceKey == null) return string.Empty;

        var resourceKeyProperty = resourceManagerProvider.GetProperty(resourceKey,
            BindingFlags.Static | BindingFlags.Public, null, typeof(string),
            Type.EmptyTypes, null);

        return resourceKeyProperty != null
            ? (string)(resourceKeyProperty.GetMethod?.Invoke(null, null) ?? string.Empty)
            : resourceKey;
    }
}
