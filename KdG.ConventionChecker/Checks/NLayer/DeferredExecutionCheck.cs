using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using KdG.ConventionChecker.Model;

namespace KdG.ConventionChecker.Checks.NLayer;

public class DeferredExecutionCheck : ICheck
{
    private const string Rule = "DeferredExecution";
    public string Name { get; } = "Repositories return materialized collections, not IQueryable";

    private static readonly HashSet<string> Materializers = new(StringComparer.Ordinal)
    {
        "ToList", "ToArray", "ToDictionary", "ToHashSet",
        "ToListAsync", "ToArrayAsync", "ToDictionaryAsync", "ToHashSetAsync"
    };

    private static readonly Dictionary<short, OpCode> OpCodeTable = typeof(OpCodes)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Select(f => (OpCode)f.GetValue(null)!)
        .ToDictionary(o => o.Value);

    public IEnumerable<Finding> Run(IReadOnlyList<Type> types)
    {
        var findings = new List<Finding>();

        foreach (var t in types)
        {
            if (CheckHelpers.IsCompilerGenerated(t)) continue;
            if (!IsRepository(t)) continue;

            findings.AddRange(CheckMethods(t));
            findings.AddRange(CheckProperties(t));
        }
        return findings;
    }

    private List<Finding> CheckMethods(Type t)
    {
        var findings = new List<Finding>();
        var methods = t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        foreach (var method in methods)
        {
            if (method.IsSpecialName) continue;

            var leaksQueryable = IsDeferred(method.ReturnType);
            var leaksLazyEnumerable = IsLazyEnumerable(method.ReturnType) && BuildsLazyQuery(method);

            if (leaksQueryable || leaksLazyEnumerable)
                findings.Add(CreateFinding(t, method.Name, method.ReturnType));
        }
        return findings;
    }

    private List<Finding> CheckProperties(Type t)
    {
        var findings = new List<Finding>();
        var properties = t.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        foreach (var property in properties)
        {
            if (!IsDeferred(property.PropertyType)) continue;

            findings.Add(CreateFinding(t, property.Name, property.PropertyType));
        }
        return findings;
    }

    private static bool IsRepository(Type t)
    {
        return CheckHelpers.StripGenericSuffix(t.Name).EndsWith("Repository", StringComparison.Ordinal);
    }
    
    private static bool IsDeferred(Type returnType)
    {
        return typeof(IQueryable).IsAssignableFrom(UnwrapTask(returnType));
    }
    
    private static bool IsLazyEnumerable(Type returnType)
    {
        var type = UnwrapTask(returnType);
        if (type == typeof(System.Collections.IEnumerable)) return true;
        return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IEnumerable<>);
    }

    private static Type UnwrapTask(Type type)
    {
        if (!type.IsGenericType) return type;

        var definition = type.GetGenericTypeDefinition();
        var isTask = definition == typeof(Task<>) || definition == typeof(ValueTask<>);
        return isTask ? type.GetGenericArguments()[0] : type;
    }
    
    private static bool BuildsLazyQuery(MethodInfo method)
    {
        var target = ResolveBodyMethod(method);

        byte[]? il;
        try
        {
            il = target.GetMethodBody()?.GetILAsByteArray();
        }
        catch
        {
            return false;
        }
        if (il is null) return false;

        var typeArgs = target.DeclaringType is { IsGenericType: true }
            ? target.DeclaringType.GetGenericArguments()
            : null;
        var methodArgs = target.IsGenericMethod ? target.GetGenericArguments() : null;

        var materializes = false;
        var buildsLazy = false;

        var i = 0;
        while (i < il.Length)
        {
            OpCode op;
            if (il[i] == 0xFE)
            {
                op = OpCodeTable[unchecked((short)(0xFE00 | il[i + 1]))];
                i += 2;
            }
            else
            {
                op = OpCodeTable[il[i]];
                i++;
            }

            if (op.OperandType == OperandType.InlineMethod)
            {
                try
                {
                    var called = target.Module.ResolveMethod(BitConverter.ToInt32(il, i), typeArgs, methodArgs);
                    if (called != null)
                    {
                        if (Materializers.Contains(called.Name)) materializes = true;
                        else if (IsLazySource(called)) buildsLazy = true;
                    }
                }
                catch (ArgumentException)
                {
                    continue;
                }
            }

            i += op.OperandType switch
            {
                OperandType.InlineNone => 0,
                OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1,
                OperandType.InlineVar => 2,
                OperandType.InlineI8 or OperandType.InlineR => 8,
                OperandType.InlineSwitch => 4 + 4 * BitConverter.ToInt32(il, i),
                _ => 4
            };
        }

        return buildsLazy && !materializes;
    }
    
    private static bool IsLazySource(MethodBase called)
    {
        if (called is not MethodInfo info) return false;
        if (info.Name == "Empty") return false;

        if (typeof(IQueryable).IsAssignableFrom(info.ReturnType)) return true;

        var declaring = info.DeclaringType;
        if (declaring != typeof(Enumerable) && declaring != typeof(Queryable)) return false;

        var returnType = info.ReturnType;
        if (!returnType.IsGenericType) return false;

        var definition = returnType.GetGenericTypeDefinition();
        return definition == typeof(IEnumerable<>) || definition == typeof(IOrderedEnumerable<>);
    }
    
    private static MethodBase ResolveBodyMethod(MethodInfo method)
    {
        var stateMachine = method.GetCustomAttribute<AsyncStateMachineAttribute>()?.StateMachineType;
        var moveNext = stateMachine?.GetMethod(
            "MoveNext",
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        return moveNext ?? method;
    }

    private static string DisplayName(Type type)
    {
        if (!type.IsGenericType) return type.Name;

        var name = CheckHelpers.StripGenericSuffix(type.Name);
        var arguments = string.Join(", ", type.GetGenericArguments().Select(DisplayName));
        return $"{name}<{arguments}>";
    }

    private Finding CreateFinding(Type t, string memberName, Type returnType)
    {
        return new Finding(
            Rule,
            Severity.Warning,
            $"{t.FullName}.{memberName}",
            $"repository member '{memberName}' returns {DisplayName(returnType)}; materialize the query and return a List or IReadOnlyList instead");
    }
}