namespace System;

partial class UnitFormatter
{
    internal static ReadOnlySpan<byte> FormatToUtf8(scoped ReadOnlySpan<char> format)
    {
        // IFormattable requires supporting the default and general formats
        // Normalize both to the Unit Canonical Extended format
        if (format is [] or ['G' or 'g'])
        {
            format = ['U', 'X'];
        }

        return format switch
        {
            // Unit Canonical, JSON object, and Empty formats
            ['U' or 'u'] => "()"u8,
            ['J' or 'j'] => "{}"u8,
            ['E' or 'e'] => [],

            // Unit Canonical, JSON object, and Empty formats (Extended)
            ['U' or 'u', 'X' or 'x'] => "Unit:()"u8,
            ['J' or 'j', 'X' or 'x'] => "Unit:{}"u8,
            ['E' or 'e', 'X' or 'x'] => "Unit"u8,

            var unexpected
            =>
            throw CreateUnexpectedFormatException(unexpected)
        };
    }
}
