using System.Reflection;

namespace DualLedger.Infrastructure.Repositories;

internal static class ReflectionHelper
{
    public static void SetField<T>(object obj, string fieldName, T value)
    {
        var field = obj.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        if (field is not null)
        {
            field.SetValue(obj, value);
            return;
        }
        var backingField = obj.GetType().GetField($"<{fieldName}>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);
        backingField?.SetValue(obj, value);
    }

    public static void SetProperty<T>(object obj, string propertyName, T value)
    {
        var prop = obj.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        prop?.SetValue(obj, value);
    }
}
