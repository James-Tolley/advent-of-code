namespace Shared
{
    public static class Time
    {
        public static string FormatTicks(long ticks)
        {
            return ticks switch
            {
                < TimeSpan.TicksPerMillisecond => $"{ticks / TimeSpan.TicksPerMicrosecond}us",
                < TimeSpan.TicksPerSecond => $"{ticks / TimeSpan.TicksPerMillisecond}ms",
                _ => $"{ticks / TimeSpan.TicksPerMinute}s",
            };
        }
    }
}
