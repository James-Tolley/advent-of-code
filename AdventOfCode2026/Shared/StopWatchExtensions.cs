using System.Diagnostics;

namespace Shared
{
    public static class StopWatchExtensions
    {
        public static string FormatPretty(this Stopwatch sw)
        {
            return sw.ElapsedTicks switch
            {
                < TimeSpan.TicksPerMillisecond => $"{sw.ElapsedTicks / TimeSpan.TicksPerMicrosecond}us",
                < TimeSpan.TicksPerSecond => $"{sw.ElapsedTicks / TimeSpan.TicksPerMillisecond}ms",
                _ => $"{sw.ElapsedTicks / TimeSpan.TicksPerSecond}s",
            };
        }
    }
}
