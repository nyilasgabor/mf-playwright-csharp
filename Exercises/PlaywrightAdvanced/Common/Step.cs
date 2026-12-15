using System.Runtime.CompilerServices;

namespace PlaywrightAdvanced.Common;

/// <summary>
/// Exercise 18 – test steps, the .NET counterpart of the TS <c>test.step()</c>.
///
///  - the name of the step appears in the test output (and therefore in the report),
///  - if tracing is running in the context, the step is shown as a group in the Trace Viewer (Tracing.GroupAsync),
///  - box = true: a "boxed" step (TS: { box: true }) – on failure the error points to the line that
///    CALLS the step, not to the line inside the step.
/// </summary>
public static class Step
{
    public static async Task RunAsync(
        string name,
        Func<Task> body,
        IBrowserContext? context = null,
        bool box = false,
        [CallerFilePath] string callerFile = "",
        [CallerLineNumber] int callerLine = 0)
    {
        await RunAsync<object?>(name, async () => { await body(); return null; }, context, box, callerFile, callerLine);
    }

    public static async Task<T> RunAsync<T>(
        string name,
        Func<Task<T>> body,
        IBrowserContext? context = null,
        bool box = false,
        [CallerFilePath] string callerFile = "",
        [CallerLineNumber] int callerLine = 0)
    {
        TestContext.Progress.WriteLine($"  ▶ Step: {name}");
        if (context is not null)
            await context.Tracing.GroupAsync(name);

        try
        {
            var result = await body();
            TestContext.Progress.WriteLine($"  ✔ Step passed: {name}");
            return result;
        }
        catch (Exception ex) when (box && ex is not AssertionException)
        {
            TestContext.Progress.WriteLine($"  ✘ Step failed: {name}");
            // the location of the step call is reported instead of the inner location
            var firstLine = ex.Message.Split('\n')[0].Trim();
            throw new AssertionException(
                $"Step \"{name}\" failed – {Path.GetFileName(callerFile)}:{callerLine}{Environment.NewLine}{firstLine}");
        }
        catch
        {
            TestContext.Progress.WriteLine($"  ✘ Step failed: {name}");
            throw;
        }
        finally
        {
            if (context is not null)
                await context.Tracing.GroupEndAsync();
        }
    }
}
