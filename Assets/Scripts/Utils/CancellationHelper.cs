using System.Threading;

public static class CancellationHelper {
    public static void Cancel(ref CancellationTokenSource source) {
        source.Cancel();
        source.Dispose();
        source = new();
    }
}
