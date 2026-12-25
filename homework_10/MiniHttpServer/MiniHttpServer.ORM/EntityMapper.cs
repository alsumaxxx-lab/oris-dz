using System.Globalization;
using System.Reflection;

namespace MiniHttpServer.ORM;

public static class EntityMapper
{
    public static T Map<T>(Func<int, object> getValue, IEnumerable<string> columnNames) where T : class, new()
    {
        var columns = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        int index = 0;
        foreach (string name in columnNames)
            columns[name] = index++;
        T entity = new();
        foreach (PropertyInfo property in typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (!property.CanWrite || property.SetMethod?.IsPublic != true || !columns.TryGetValue(property.Name, out int ordinal))
                continue;
            object value = getValue(ordinal);
            if (value == DBNull.Value)
            {
                if (!property.PropertyType.IsValueType || Nullable.GetUnderlyingType(property.PropertyType) != null)
                    property.SetValue(entity, null);
                continue;
            }
            Type targetType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
            object converted = ConvertValue(value, targetType);
            property.SetValue(entity, converted);
        }
        return entity;
    }

    public static object ConvertValue(object value, Type targetType)
    {
        Type effectiveType = Nullable.GetUnderlyingType(targetType) ?? targetType;
        if (effectiveType.IsInstanceOfType(value))
            return value;
        if (effectiveType.IsEnum)
            return value is string text ? Enum.Parse(effectiveType, text, true) : Enum.ToObject(effectiveType, value);
        if (effectiveType == typeof(Guid))
            return value is Guid guid ? guid : Guid.Parse(Convert.ToString(value, CultureInfo.InvariantCulture)!);
        if (effectiveType == typeof(DateOnly))
            return DateOnly.FromDateTime(Convert.ToDateTime(value, CultureInfo.InvariantCulture));
        if (effectiveType == typeof(TimeOnly))
            return TimeOnly.FromDateTime(Convert.ToDateTime(value, CultureInfo.InvariantCulture));
        return Convert.ChangeType(value, effectiveType, CultureInfo.InvariantCulture);
    }
}
