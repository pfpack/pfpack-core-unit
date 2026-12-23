namespace System;

partial class UnitFormatter
{
    internal static string Format(scoped ReadOnlySpan<char> format)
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
            ['U' or 'u'] => "()",
            ['J' or 'j'] => "{}",
            ['E' or 'e'] => "",

            // Unit Canonical, JSON object, and Empty formats (Extended)
            ['U' or 'u', 'X' or 'x'] => "Unit:()",
            ['J' or 'j', 'X' or 'x'] => "Unit:{}",
            ['E' or 'e', 'X' or 'x'] => "Unit",

            var unexpected
            =>
            throw CreateUnexpectedFormatException(unexpected)
        };
    }
}
