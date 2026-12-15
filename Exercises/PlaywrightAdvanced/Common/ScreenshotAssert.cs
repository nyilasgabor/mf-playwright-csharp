using System.Runtime.CompilerServices;
using System.Text.Json;

namespace PlaywrightAdvanced.Common;

/// <summary>
/// Exercise 26/b – a .NET implementation of the TS <c>expect(page).toHaveScreenshot()</c>.
///
///  - waits until two consecutive screenshots are identical (stable page),
///  - the expected image goes to the __snapshots__ folder next to the test file (created on the first run),
///  - the comparison is done pixel by pixel on a separate browser page (canvas), so no external
///    image library is needed; the differences are shown on a "diff" image (red pixels),
///  - maxDiffPixelRatio / threshold: the counterparts of the TS options with the same names.
/// </summary>
public static class ScreenshotAssert
{
    public static async Task ToHaveScreenshotAsync(
        IPage page,
        string name,
        PageScreenshotOptions? options = null,
        double maxDiffPixelRatio = 0.01,
        double threshold = 0.2,
        [CallerFilePath] string testFile = "")
    {
        options ??= new PageScreenshotOptions();
        options.Animations ??= ScreenshotAnimations.Disabled;
        options.Caret ??= ScreenshotCaret.Hide;

        var actual = await StableScreenshotAsync(page, options);
        var expectedPath = Path.Combine(Snapshot.Folder(testFile), name);

        if (!File.Exists(expectedPath) || Snapshot.Update)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(expectedPath)!);
            await File.WriteAllBytesAsync(expectedPath, actual);
            Assert.Warn($"Reference screenshot written: {expectedPath}");
            return;
        }

        var expected = await File.ReadAllBytesAsync(expectedPath);
        var result = await CompareAsync(page.Context, expected, actual, threshold);

        if (result.SizeMismatch || result.Ratio > maxDiffPixelRatio)
        {
            var outputFolder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "screenshot-diff");
            Directory.CreateDirectory(outputFolder);
            var baseName = Path.GetFileNameWithoutExtension(name);
            var actualPath = Path.Combine(outputFolder, $"{baseName}-actual.png");
            await File.WriteAllBytesAsync(actualPath, actual);
            TestContext.AddTestAttachment(actualPath, "actual");
            TestContext.AddTestAttachment(expectedPath, "expected");
            if (result.DiffPng is not null)
            {
                var diffPath = Path.Combine(outputFolder, $"{baseName}-diff.png");
                await File.WriteAllBytesAsync(diffPath, result.DiffPng);
                TestContext.AddTestAttachment(diffPath, "diff");
            }

            Assert.Fail(result.SizeMismatch
                ? $"The screenshot size differs from the expected one ({name})."
                : $"{result.DifferentPixels} pixels differ ({result.Ratio:P2}), allowed: {maxDiffPixelRatio:P2} ({name}).");
        }
    }

    private static async Task<byte[]> StableScreenshotAsync(IPage page, PageScreenshotOptions options)
    {
        var previous = await page.ScreenshotAsync(options);
        for (var i = 0; i < 5; i++)
        {
            await Task.Delay(200);
            var next = await page.ScreenshotAsync(options);
            if (next.AsSpan().SequenceEqual(previous))
                return next;
            previous = next;
        }
        return previous;
    }

    private record Comparison(bool SizeMismatch, int DifferentPixels, double Ratio, byte[]? DiffPng);

    private static async Task<Comparison> CompareAsync(
        IBrowserContext context, byte[] expected, byte[] actual, double threshold)
    {
        var page = await context.NewPageAsync();
        try
        {
            var json = await page.EvaluateAsync<JsonElement>(@"async ([a, b, threshold]) => {
                const load = src => new Promise((resolve, reject) => {
                    const img = new Image(); img.onload = () => resolve(img); img.onerror = reject;
                    img.src = 'data:image/png;base64,' + src;
                });
                const [img1, img2] = await Promise.all([load(a), load(b)]);
                if (img1.width !== img2.width || img1.height !== img2.height)
                    return { sizeMismatch: true, different: 0, total: 0, diff: null };
                const pixels = (img) => {
                    const c = document.createElement('canvas'); c.width = img.width; c.height = img.height;
                    const ctx = c.getContext('2d'); ctx.drawImage(img, 0, 0);
                    return ctx.getImageData(0, 0, img.width, img.height);
                };
                const d1 = pixels(img1), d2 = pixels(img2);
                const c = document.createElement('canvas'); c.width = img1.width; c.height = img1.height;
                const cctx = c.getContext('2d'); const diff = cctx.createImageData(img1.width, img1.height);
                const max = 255 * 255 * 3; let different = 0;
                for (let i = 0; i < d1.data.length; i += 4) {
                    const dr = d1.data[i] - d2.data[i], dg = d1.data[i+1] - d2.data[i+1], db = d1.data[i+2] - d2.data[i+2];
                    const isDifferent = (dr*dr + dg*dg + db*db) / max > threshold * threshold;
                    if (isDifferent) different++;
                    diff.data[i] = isDifferent ? 255 : d1.data[i] * 0.3;
                    diff.data[i+1] = isDifferent ? 0 : d1.data[i+1] * 0.3;
                    diff.data[i+2] = isDifferent ? 0 : d1.data[i+2] * 0.3;
                    diff.data[i+3] = 255;
                }
                cctx.putImageData(diff, 0, 0);
                return { sizeMismatch: false, different, total: d1.data.length / 4,
                         diff: c.toDataURL('image/png').split(',')[1] };
            }", new object[] { Convert.ToBase64String(expected), Convert.ToBase64String(actual), threshold });

            var sizeMismatch = json.GetProperty("sizeMismatch").GetBoolean();
            var different = json.GetProperty("different").GetInt32();
            var total = json.GetProperty("total").GetInt32();
            var diff = json.GetProperty("diff").ValueKind == JsonValueKind.String
                ? Convert.FromBase64String(json.GetProperty("diff").GetString()!)
                : null;
            return new Comparison(sizeMismatch, different, total == 0 ? 1 : (double)different / total, diff);
        }
        finally
        {
            await page.CloseAsync();
        }
    }
}
