using System.Threading.Tasks;

namespace System;

internal static class AwaitOptions
{
    internal const ConfigureAwaitOptions Task = ConfigureAwaitOptions.None;

    internal const bool ValueTask = false;
}
