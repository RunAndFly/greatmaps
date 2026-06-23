using GMap.NET;
using Xunit;

namespace GMap.NET.Core.Tests;

public class GSizeTests
{
    [Fact]
    public void DefaultConstructor_CreatesEmptySize()
    {
        var size = new GSize();
        Assert.Equal(0, size.Width);
        Assert.Equal(0, size.Height);
        Assert.True(size.IsEmpty);
    }

    [Fact]
    public void Constructor_WithDimensions_SetsWidthHeight()
    {
        var size = new GSize(100, 200);
        Assert.Equal(100, size.Width);
        Assert.Equal(200, size.Height);
        Assert.False(size.IsEmpty);
    }

    [Fact]
    public void Constructor_WithGPoint_SetsFromXY()
    {
        var point = new GPoint(30, 40);
        var size = new GSize(point);
        Assert.Equal(30, size.Width);
        Assert.Equal(40, size.Height);
    }

    [Fact]
    public void Empty_IsDefaultInstance()
    {
        Assert.True(GSize.Empty.IsEmpty);
        Assert.Equal(0, GSize.Empty.Width);
        Assert.Equal(0, GSize.Empty.Height);
    }

    [Fact]
    public void SetProperties_UpdatesValues()
    {
        var size = new GSize();
        size.Width = 50;
        size.Height = 75;
        Assert.Equal(50, size.Width);
        Assert.Equal(75, size.Height);
    }

    [Fact]
    public void AddOperator_AddsSizes()
    {
        var a = new GSize(10, 20);
        var b = new GSize(5, 15);
        var result = a + b;
        Assert.Equal(15, result.Width);
        Assert.Equal(35, result.Height);
    }

    [Fact]
    public void SubtractOperator_SubtractsSizes()
    {
        var a = new GSize(10, 20);
        var b = new GSize(3, 7);
        var result = a - b;
        Assert.Equal(7, result.Width);
        Assert.Equal(13, result.Height);
    }

    [Fact]
    public void EqualityOperator_TrueForSameDimensions()
    {
        var a = new GSize(5, 10);
        var b = new GSize(5, 10);
        Assert.True(a == b);
        Assert.False(a != b);
    }

    [Fact]
    public void EqualityOperator_FalseForDifferentDimensions()
    {
        var a = new GSize(5, 10);
        var b = new GSize(5, 11);
        Assert.False(a == b);
        Assert.True(a != b);
    }

    [Fact]
    public void Equals_WithBoxedValue_ReturnsCorrectly()
    {
        var a = new GSize(5, 10);
        object b = new GSize(5, 10);
        object c = new GSize(5, 11);
        Assert.True(a.Equals(b));
        Assert.False(a.Equals(c));
    }

    [Fact]
    public void Equals_WithNonGSize_ReturnsFalse()
    {
        var size = new GSize(5, 10);
        Assert.False(size.Equals("not a size"));
        Assert.False(size.Equals(null));
    }

    [Fact]
    public void GetHashCode_ZeroForEmpty()
    {
        var size = new GSize();
        Assert.Equal(0, size.GetHashCode());
    }

    [Fact]
    public void GetHashCode_ConsistentForSameValues()
    {
        var a = new GSize(5, 10);
        var b = new GSize(5, 10);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void ExplicitCast_ToGPoint_Converts()
    {
        var size = new GSize(10, 20);
        var point = (GPoint)size;
        Assert.Equal(10, point.X);
        Assert.Equal(20, point.Y);
    }

    [Fact]
    public void ToString_ReturnsFormattedString()
    {
        var size = new GSize(10, 20);
        var str = size.ToString();
        Assert.Contains("Width=10", str);
        Assert.Contains("Height=20", str);
    }

    [Fact]
    public void Add_StaticMethod_ReturnsSum()
    {
        var result = GSize.Add(new GSize(1, 2), new GSize(3, 4));
        Assert.Equal(4, result.Width);
        Assert.Equal(6, result.Height);
    }

    [Fact]
    public void Subtract_StaticMethod_ReturnsDifference()
    {
        var result = GSize.Subtract(new GSize(10, 20), new GSize(3, 4));
        Assert.Equal(7, result.Width);
        Assert.Equal(16, result.Height);
    }

    [Fact]
    public void IsEmpty_OnlyWhenBothZero()
    {
        Assert.True(new GSize(0, 0).IsEmpty);
        Assert.False(new GSize(1, 0).IsEmpty);
        Assert.False(new GSize(0, 1).IsEmpty);
    }
}
