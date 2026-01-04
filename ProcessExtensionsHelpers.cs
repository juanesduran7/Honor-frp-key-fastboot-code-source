using MiPrograma;
using System;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

internal static class ProcessExtensionsHelpers
{
    public static Task<bool> WaitForExitAsync(this Process process, int millisecondsTimeout = -1)
    {
        TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
        process.EnableRaisingEvents = true;
        process.Exited += (s, e) => tcs.TrySetResult(true);
        if (millisecondsTimeout >= 0)
        {
            _ = process.WaitForExit(millisecondsTimeout);
        }
        return tcs.Task;
    }
        
}