using System.Collections.Generic;
using Xunit;

namespace Pfpack.Core.Tests;

public static partial class UnitParseTests
{
    public static IEnumerable<TheoryDataRow<string?>> ParseCases
        =>
        [(string?)null, .. EnumerateNotNullParseCases()];

    public static IEnumerable<TheoryDataRow<string>> NotNullParseCases
        =>
        [.. EnumerateNotNullParseCases()];

    private static IEnumerable<string> EnumerateNotNullParseCases()
        =>
        [
            "()",
            "{}",
            "",
            "Unit:()",
            "Unit:{}",
            "Unit",
            "AnUnknown"
        ];
}
