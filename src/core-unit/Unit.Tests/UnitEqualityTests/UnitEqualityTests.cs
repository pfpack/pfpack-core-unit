using System;
using Xunit;

namespace PrimeFuncPack.Core.Tests;

public static class UnitEqualityTests
{
    [Fact]
    public static void EqualityOperator_ExpectTrue()
    {
        Unit left = new();
        Unit right = new();
        var actual = left == right;
        Assert.True(actual);
    }

    [Fact]
    public static void InequalityOperator_ExpectFalse()
    {
        Unit left = new();
        Unit right = new();
        var actual = left != right;
        Assert.False(actual);
    }

    [Fact]
    public static void EqualsStatic_ExpectTrue()
    {
        Unit left = new();
        Unit right = new();
        var actual = Unit.Equals(left, right);
        Assert.True(actual);
    }

    [Fact]
    public static void Equals_ExpectTrue()
    {
        Unit source = new();
        Unit other = new();
        var actual = source.Equals(other);
        Assert.True(actual);
    }

    [Fact]
    public static void EqualsObject_ObjIsUnit_ExpectTrue()
    {
        Unit source = default;
        object? obj = source;
        var actual = source.Equals(obj);
        Assert.True(actual);
    }

    [Theory]
    [MemberData(nameof(EqualsObject_NotUnitCases))]
    public static void EqualsObject_ObjIsNotUnit_ExpectFalse(object? obj)
    {
        Unit source = default;
        var actual = source.Equals(obj);
        Assert.False(actual);
    }

    [Fact]
    public static void GetHashCode_DifferentInstances_ExpectEqual()
    {
        Unit first = new();
        Unit second = new();
        var firstActual = first.GetHashCode();
        var secondActual = second.GetHashCode();
        Assert.StrictEqual(firstActual, secondActual);
    }


    [Fact]
    public static void GetHashCode_SameInstance_ExpectEqual()
    {
        Unit source = default;
        var firstActual = source.GetHashCode();
        var secondActual = source.GetHashCode();
        Assert.StrictEqual(firstActual, secondActual);
    }

    [Fact]
    public static void GetHashCode_ExpectZero()
    {
        Unit source = default;
        var actual = source.GetHashCode();

        Assert.StrictEqual(0, actual);
    }

    public static TheoryData<object?> EqualsObject_NotUnitCases
        =>
        [(object?)null, new object(), 0, 1, "", "1"];
}
