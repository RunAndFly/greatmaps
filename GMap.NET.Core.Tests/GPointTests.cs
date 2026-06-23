using GMap.NET;
using Xunit;

namespace GMap.NET.Core.Tests;

public class GPointTests
{
    [Fact]
    public void DefaultConstructor_CreatesEmptyPoint()
    {
        var point = new GPoint();
        Assert.Equal(0, point.X);
        Assert.Equal(0, point.Y);
        Assert.True(point.IsEmpty);
    }

    [Fact]
    public void Constructor_WithCoordinates_SetsXY()
    {
        var point = new GPoint(10, 20);
        Assert.Equal(10, point.X);
        Assert.Equal(20, point.Y);
        Assert.False(point.IsEmpty);
    }

    [Fact]
    public void Constructor_WithGSize_SetsFromWidthHeight()
    {
        var size = new GSize(30, 40);
        var point = new GPoint(size);
        Assert.Equal(30, point.X);
        Assert.Equal(40, point.Y);
    }

    [Fact]
    public void Empty_IsDefaultInstance()
    {
        Assert.True(GPoint.Empty.IsEmpty);
        Assert.Equal(0, GPoint.Empty.X);
        Assert.Equal(0, GPoint.Empty.Y);
    }

    [Fact]
    public void SetProperties_UpdatesValues()
    {
        var point = new GPoint();
        point.X = 100;
        point.Y = 200;
        Assert.Equal(100, point.X);
        Assert.Equal(200, point.Y);
        Assert.False(point.IsEmpty);
    }

    [Fact]
    public void AddOperator_AddsPointAndSize()
    {
        var point = new GPoint(10, 20);
        var size = new GSize(5, 15);
        var result = point + size;
        Assert.Equal(15, result.X);
        Assert.Equal(35, result.Y);
    }

    [Fact]
    public void SubtractOperator_SubtractsSizeFromPoint()
    {
        var point = new GPoint(10, 20);
        var size = new GSize(3, 7);
        var result = point - size;
        Assert.Equal(7, result.X);
        Assert.Equal(13, result.Y);
    }

    [Fact]
    public void EqualityOperator_TrueForSameCoordinates()
    {
        var a = new GPoint(5, 10);
        var b = new GPoint(5, 10);
        Assert.True(a == b);
        Assert.False(a != b);
    }

    [Fact]
    public void EqualityOperator_FalseForDifferentCoordinates()
    {
        var a = new GPoint(5, 10);
        var b = new GPoint(5, 11);
        Assert.False(a == b);
        Assert.True(a != b);
    }

    [Fact]
    public void Equals_WithBoxedValue_ReturnsCorrectly()
    {
        var a = new GPoint(5, 10);
        object b = new GPoint(5, 10);
        object c = new GPoint(5, 11);
        Assert.True(a.Equals(b));
        Assert.False(a.Equals(c));
    }

    [Fact]
    public void Equals_WithNonGPoint_ReturnsFalse()
    {
        var point = new GPoint(5, 10);
        Assert.False(point.Equals("not a point"));
        Assert.False(point.Equals(null));
    }

    [Fact]
    public void GetHashCode_SameForEqualPoints()
    {
        var a = new GPoint(5, 10);
        var b = new GPoint(5, 10);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void Offset_ShiftsCoordinates()
    {
        var point = new GPoint(10, 20);
        point.Offset(5, 10);
        Assert.Equal(15, point.X);
        Assert.Equal(30, point.Y);
    }

    [Fact]
    public void Offset_WithGPoint_ShiftsCoordinates()
    {
        var point = new GPoint(10, 20);
        var offset = new GPoint(3, 7);
        point.Offset(offset);
        Assert.Equal(13, point.X);
        Assert.Equal(27, point.Y);
    }

    [Fact]
    public void OffsetNegative_ShiftsCoordinatesNegatively()
    {
        var point = new GPoint(10, 20);
        var offset = new GPoint(3, 7);
        point.OffsetNegative(offset);
        Assert.Equal(7, point.X);
        Assert.Equal(13, point.Y);
    }

    [Fact]
    public void ExplicitCast_ToGSize_Converts()
    {
        var point = new GPoint(10, 20);
        var size = (GSize)point;
        Assert.Equal(10, size.Width);
        Assert.Equal(20, size.Height);
    }

    [Fact]
    public void ToString_ReturnsFormattedString()
    {
        var point = new GPoint(10, 20);
        var str = point.ToString();
        Assert.Contains("X=10", str);
        Assert.Contains("Y=20", str);
    }

    [Fact]
    public void Add_StaticMethod_ReturnsSum()
    {
        var result = GPoint.Add(new GPoint(1, 2), new GSize(3, 4));
        Assert.Equal(4, result.X);
        Assert.Equal(6, result.Y);
    }

    [Fact]
    public void Subtract_StaticMethod_ReturnsDifference()
    {
        var result = GPoint.Subtract(new GPoint(10, 20), new GSize(3, 4));
        Assert.Equal(7, result.X);
        Assert.Equal(16, result.Y);
    }

    [Fact]
    public void NegativeCoordinates_WorkCorrectly()
    {
        var point = new GPoint(-5, -10);
        Assert.Equal(-5, point.X);
        Assert.Equal(-10, point.Y);
        Assert.False(point.IsEmpty);
    }

    [Fact]
    public void LargeCoordinates_WorkCorrectly()
    {
        var point = new GPoint(long.MaxValue, long.MinValue);
        Assert.Equal(long.MaxValue, point.X);
        Assert.Equal(long.MinValue, point.Y);
    }
}
