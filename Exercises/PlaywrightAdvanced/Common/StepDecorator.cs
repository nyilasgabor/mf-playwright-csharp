using System.Reflection;

namespace PlaywrightAdvanced.Common;

/// <summary>
/// Exercise 18/c – a "step decorator" in C#.
///
/// A TypeScript decorator (@step) wraps a method in test.step() automatically.
/// In C# an attribute does not run any code by itself, so a <see cref="DispatchProxy"/> does the
/// "decorating": methods marked with [Step] and called through the proxy automatically run as
/// <see cref="Common.Step.RunAsync{T}"/> steps.
/// (Alternative: the [AllureStep] attribute of the Allure.NUnit package, which weaves the step in at compile time.)
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class StepAttribute : Attribute
{
    public StepAttribute(string name) => Name = name;
    public string Name { get; }
    public bool Box { get; init; }
}

public class StepProxy<T> : DispatchProxy where T : class
{
    private T _target = null!;
    private IBrowserContext? _context;

    /// <summary>Wraps the target object in a proxy implementing the T interface.</summary>
    public static T Decorate(T target, IBrowserContext? context = null)
    {
        var proxy = Create<T, StepProxy<T>>();
        var stepProxy = (StepProxy<T>)(object)proxy;
        stepProxy._target = target;
        stepProxy._context = context;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        ArgumentNullException.ThrowIfNull(method);

        // the attribute is looked up on the method of the implementing class
        var implementation = _target.GetType().GetMethod(
            method.Name, method.GetParameters().Select(p => p.ParameterType).ToArray());
        var step = implementation?.GetCustomAttribute<StepAttribute>();

        Task<object?> Call() => CallAsync(method, args);

        if (step is null || !typeof(Task).IsAssignableFrom(method.ReturnType))
            return Direct(method, args);

        // the parameters appear in the step name too, e.g. "Deposit (25.50)"
        var name = args is { Length: > 0 } ? $"{step.Name} ({string.Join(", ", args)})" : step.Name;
        var run = Step.RunAsync(name, Call, _context, step.Box);

        if (method.ReturnType == typeof(Task))
            return run;

        // for a Task<TResult> return type the typed task has to be returned
        var resultType = method.ReturnType.GetGenericArguments()[0];
        return typeof(StepProxy<T>)
            .GetMethod(nameof(Convert), BindingFlags.NonPublic | BindingFlags.Static)!
            .MakeGenericMethod(resultType)
            .Invoke(null, new object[] { run });
    }

    private object? Direct(MethodInfo method, object?[]? args)
    {
        try { return method.Invoke(_target, args); }
        catch (TargetInvocationException ex) when (ex.InnerException is not null) { throw ex.InnerException; }
    }

    private async Task<object?> CallAsync(MethodInfo method, object?[]? args)
    {
        var task = (Task)Direct(method, args)!;
        await task;
        return task.GetType().IsGenericType ? task.GetType().GetProperty("Result")!.GetValue(task) : null;
    }

    private static async Task<TResult> Convert<TResult>(Task<object?> task) => (TResult)(await task)!;
}
