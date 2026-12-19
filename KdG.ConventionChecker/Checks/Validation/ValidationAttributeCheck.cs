using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Checks.Validation;

public class ValidationAttributeCheck : ICheck
{
    private const string Rule = "ValidationAttributes";
    private const BindingFlags AllDeclared =
        BindingFlags.Public | BindingFlags.NonPublic |
        BindingFlags.Instance | BindingFlags.Static |
        BindingFlags.DeclaredOnly;

    public string Name { get; } = "Validation attributes on correct property types";

    public IEnumerable<Finding> Run(IReadOnlyList<Type> types)
    {
        var findings = new List<Finding>();
        foreach (var t in types)
        {
            if (CheckHelpers.IsCompilerGenerated(t)) continue;
            findings.AddRange(CheckLengthAttributes(t));
            findings.AddRange(CheckStringLength(t));
            findings.AddRange(CheckRequired(t));
            findings.AddRange(CheckEmailAddress(t));
        }
        return findings;
    }

    private IEnumerable<Finding> CheckLengthAttributes(Type t)
    {
        foreach (var property in PropertiesWith(t, typeof(MinLengthAttribute), typeof(MaxLengthAttribute)))
        {
            if (!IsNonStringCollection(property.PropertyType)) continue;

            yield return CreateFinding(Severity.Warning, t, property,
                $"[MinLength]/[MaxLength] on '{property.Name}' ({property.PropertyType.Name}) only works on strings and arrays");
        }
    }

    private IEnumerable<Finding> CheckStringLength(Type t)
    {
        foreach (var property in PropertiesWith(t, typeof(StringLengthAttribute)))
        {
            if (property.PropertyType == typeof(string)) continue;

            yield return CreateFinding(Severity.Warning, t, property,
                $"[StringLength] on '{property.Name}' should only be used on string, not {property.PropertyType.Name}");
        }
    }

    private IEnumerable<Finding> CheckRequired(Type t)
    {
        foreach (var property in PropertiesWith(t, typeof(RequiredAttribute)))
        {
            if (!IsNonNullableValueType(property.PropertyType)) continue;

            yield return CreateFinding(Severity.Info, t, property,
                $"[Required] on '{property.Name}' is redundant: {property.PropertyType.Name} can never be null");
        }
    }

    private IEnumerable<Finding> CheckEmailAddress(Type t)
    {
        foreach (var property in PropertiesWith(t, typeof(EmailAddressAttribute)))
        {
            if (property.PropertyType == typeof(string)) continue;

            yield return CreateFinding(Severity.Warning, t, property,
                $"[EmailAddress] on '{property.Name}' should only be used on string, not {property.PropertyType.Name}");
        }
    }

    private static IEnumerable<PropertyInfo> PropertiesWith(Type t, params Type[] attributeTypes) =>
        t.GetProperties(AllDeclared)
            .Where(p => attributeTypes.Any(a => p.IsDefined(a, false)));

    private static bool IsNonStringCollection(Type type) =>
        type != typeof(string)
        && !type.IsArray
        && typeof(IEnumerable).IsAssignableFrom(type);

    private static bool IsNonNullableValueType(Type type) =>
        type.IsValueType && Nullable.GetUnderlyingType(type) is null;

    private static Finding CreateFinding(Severity severity, Type t, PropertyInfo property, string message) =>
        new(Rule, severity, $"{t.FullName}.{property.Name}", message);
}