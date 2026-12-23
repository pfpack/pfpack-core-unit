using System.Runtime.CompilerServices;

namespace System;

internal static partial class UnitFormatter
{
    // IFormattable requires supporting the default and general formats
    // Normalize both to the Unit Canonical Extended format
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ReadOnlySpan<char> NormalizeFormat(ReadOnlySpan<char> format)
        =>
        format switch
        {
            [] or ['G' or 'g'] => ['U', 'X'],
            _ => format
        };

    private static FormatException CreateUnexpectedFormatException(scoped ReadOnlySpan<char> format)
        =>
        new($"An unexpected format specifier (\"{format}\").");
}
