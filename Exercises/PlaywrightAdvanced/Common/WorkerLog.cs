namespace PlaywrightAdvanced.Common;

/// <summary>Logs which worker (NUnit thread) runs the current test, and when.</summary>
public static class WorkerLog
{
    public static void Write(string evt)
    {
        var ctx = TestContext.CurrentContext;
        TestContext.Progress.WriteLine(
            $"{DateTime.Now:HH:mm:ss.fff} | worker: {ctx.WorkerId ?? "-",-15} | thread: {Environment.CurrentManagedThreadId,3} | " +
            $"{ctx.Test.ClassName?.Split('.').Last()}.{ctx.Test.Name} – {evt}");
    }
}
