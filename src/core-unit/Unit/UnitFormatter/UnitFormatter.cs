namespace System;

internal static partial class UnitFormatter
{
    private static FormatException CreateUnexpectedFormatException(scoped ReadOnlySpan<char> format)
        =>
        new($"An unexpected format specifier (\"{format}\").");
}
