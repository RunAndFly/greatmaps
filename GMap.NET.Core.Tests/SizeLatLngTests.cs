using GMap.NET;
using Xunit;

namespace GMap.NET.Core.Tests;

public class SizeLatLngTests
{
    [Fact]
    public void DefaultConstructor_CreatesEmptySize()
    {
        var size = SizeLatLng.Empty;
        Assert.True(size.IsEmpty);
        Assert.Equal(0, size.WidthLng);
        Assert.Equal(0, size.HeightLat);
    }

    [Fact]
    public void Constructor_WithDimensions_SetsValues()
    {
        var size = new SizeLatLng(10.5, 20.3);
        Assert.Equal(10.5, size.HeightLat);
        Assert.Equal(20.3, size.WidthLng);
        Assert.False(size.IsEmpty);
    }

    [Fact]
    public void Constructor_WithSizeLatLng_Copies()
    {
        var original = new SizeLatLng(10.5, 20.3);
        var copy = new SizeLatLng(original);
        Assert.Equal(original.HeightLat, copy.HeightLat);
        Assert.Equal(original.WidthLng, copy.WidthLng);
    }

    [Fact]
    public void Constructor_WithPointLatLng_Converts()
    {
        var point = new PointLatLng(51.5, -0.1);
        var size = new SizeLatLng(point);
        Assert.Equal(51.5, size.HeightLat);
        Assert.Equal(-0.1, size.WidthLng);
    }

    [Fact]
    public void SetProperties_UpdatesValues()
    {
        var size = new SizeLatLng();
        size.WidthLng = 30.0;
        size.HeightLat = 40.0;
        Assert.Equal(30.0, size.WidthLng);
        Assert.Equal(40.0, size.HeightLat);
    }

    [Fact]
    public void AddOperator_AddsSizes()
    {
        var a = new SizeLatLng(10.0, 20.0);
        var b = new SizeLatLng(5.0, 15.0);
        var result = a + b;
        Assert.Equal(15.0, result.HeightLat);
        Assert.Equal(35.0, result.WidthLng);
    }

    [Fact]
    public void SubtractOperator_SubtractsSizes()
    {
        var a = new SizeLatLng(10.0, 20.0);
        var b = new SizeLatLng(3.0, 7.0);
        var result = a - b;
        Assert.Equal(7.0, result.HeightLat);
        Assert.Equal(13.0, result.WidthLng);
    }

    [Fact]
    public void EqualityOperator_TrueForSameDimensions()
    {
        var a = new SizeLatLng(5.0, 10.0);
        var b = new SizeLatLng(5.0, 10.0);
        Assert.True(a == b);
        Assert.False(a != b);
    }

    [Fact]
    public void EqualityOperator_FalseForDifferentDimensions()
    {
        var a = new SizeLatLng(5.0, 10.0);
        var b = new SizeLatLng(5.0, 11.0);
        Assert.False(a == b);
        Assert.True(a != b);
    }

    [Fact]
    public void Equals_WithBoxedValue_ReturnsCorrectly()
    {
        var a = new SizeLatLng(5.0, 10.0);
        object b = new SizeLatLng(5.0, 10.0);
        object c = new SizeLatLng(5.0, 11.0);
        Assert.True(a.Equals(b));
        Assert.False(a.Equals(c));
    }

    [Fact]
    public void Equals_WithNonSizeLatLng_ReturnsFalse()
    {
        var size = new SizeLatLng(5.0, 10.0);
        Assert.False(size.Equals("not a size"));
        Assert.False(size.Equals(null));
    }

    [Fact]
    public void GetHashCode_ZeroForEmpty()
    {
        Assert.Equal(0, SizeLatLng.Empty.GetHashCode());
    }

    [Fact]
    public void GetHashCode_ConsistentForSameValues()
    {
        var a = new SizeLatLng(5.0, 10.0);
        var b = new SizeLatLng(5.0, 10.0);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void ExplicitCast_ToPointLatLng_Converts()
    {
        var size = new SizeLatLng(10.0, 20.0);
        var point = (PointLatLng)size;
        Assert.Equal(10.0, point.Lat);
        Assert.Equal(20.0, point.Lng);
    }

    [Fact]
    public void ToPointLatLng_Converts()
    {
        var size = new SizeLatLng(10.0, 20.0);
        var point = size.ToPointLatLng();
        Assert.Equal(10.0, point.Lat);
        Assert.Equal(20.0, point.Lng);
    }

    [Fact]
    public void ToString_ReturnsFormattedString()
    {
        var size = new SizeLatLng(10.5, 20.3);
        var str = size.ToString();
        Assert.Contains("WidthLng=", str);
        Assert.Contains("HeightLng=", str);
    }

    [Fact]
    public void Add_StaticMethod_ReturnsSum()
    {
        var result = SizeLatLng.Add(new SizeLatLng(1.0, 2.0), new SizeLatLng(3.0, 4.0));
        Assert.Equal(4.0, result.HeightLat);
        Assert.Equal(6.0, result.WidthLng);
    }

    [Fact]
    public void Subtract_StaticMethod_ReturnsDifference()
    {
        var result = SizeLatLng.Subtract(new SizeLatLng(10.0, 20.0), new SizeLatLng(3.0, 4.0));
        Assert.Equal(7.0, result.HeightLat);
        Assert.Equal(16.0, result.WidthLng);
    }

    [Fact]
    public void IsEmpty_OnlyWhenBothZero()
    {
        Assert.True(new SizeLatLng(0, 0).IsEmpty);
        Assert.False(new SizeLatLng(1, 0).IsEmpty);
        Assert.False(new SizeLatLng(0, 1).IsEmpty);
    }
}
