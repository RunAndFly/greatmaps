using GMap.NET;
using Xunit;

namespace GMap.NET.Core.Tests;

public class PointLatLngTests
{
    [Fact]
    public void DefaultConstructor_CreatesEmptyPoint()
    {
        var point = new PointLatLng();
        Assert.True(point.IsEmpty);
        Assert.Equal(0, point.Lat);
        Assert.Equal(0, point.Lng);
    }

    [Fact]
    public void Constructor_WithCoordinates_SetsLatLng()
    {
        var point = new PointLatLng(51.5074, -0.1278);
        Assert.Equal(51.5074, point.Lat);
        Assert.Equal(-0.1278, point.Lng);
        Assert.False(point.IsEmpty);
    }

    [Fact]
    public void Empty_IsEmptyInstance()
    {
        Assert.True(PointLatLng.Empty.IsEmpty);
    }

    [Fact]
    public void SetLat_MarksAsNotEmpty()
    {
        var point = new PointLatLng();
        Assert.True(point.IsEmpty);
        point.Lat = 45.0;
        Assert.False(point.IsEmpty);
    }

    [Fact]
    public void SetLng_MarksAsNotEmpty()
    {
        var point = new PointLatLng();
        Assert.True(point.IsEmpty);
        point.Lng = 90.0;
        Assert.False(point.IsEmpty);
    }

    [Fact]
    public void AddOperator_WithSizeLatLng()
    {
        var point = new PointLatLng(50.0, 10.0);
        var size = new SizeLatLng(5.0, 3.0);
        var result = point + size;
        Assert.Equal(45.0, result.Lat);
        Assert.Equal(13.0, result.Lng);
    }

    [Fact]
    public void SubtractOperator_WithSizeLatLng()
    {
        var point = new PointLatLng(50.0, 10.0);
        var size = new SizeLatLng(5.0, 3.0);
        var result = point - size;
        Assert.Equal(55.0, result.Lat);
        Assert.Equal(7.0, result.Lng);
    }

    [Fact]
    public void SubtractOperator_TwoPoints_ReturnsSizeLatLng()
    {
        var p1 = new PointLatLng(50.0, 10.0);
        var p2 = new PointLatLng(45.0, 15.0);
        var result = p1 - p2;
        Assert.Equal(5.0, result.HeightLat);
        Assert.Equal(5.0, result.WidthLng);
    }

    [Fact]
    public void EqualityOperator_TrueForSameCoordinates()
    {
        var a = new PointLatLng(51.5, -0.1);
        var b = new PointLatLng(51.5, -0.1);
        Assert.True(a == b);
        Assert.False(a != b);
    }

    [Fact]
    public void EqualityOperator_FalseForDifferentCoordinates()
    {
        var a = new PointLatLng(51.5, -0.1);
        var b = new PointLatLng(51.5, -0.2);
        Assert.False(a == b);
        Assert.True(a != b);
    }

    [Fact]
    public void Equals_WithBoxedValue_ReturnsCorrectly()
    {
        var a = new PointLatLng(51.5, -0.1);
        object b = new PointLatLng(51.5, -0.1);
        object c = new PointLatLng(51.5, -0.2);
        Assert.True(a.Equals(b));
        Assert.False(a.Equals(c));
    }

    [Fact]
    public void Equals_WithNonPointLatLng_ReturnsFalse()
    {
        var point = new PointLatLng(51.5, -0.1);
        Assert.False(point.Equals("not a point"));
        Assert.False(point.Equals(null));
    }

    [Fact]
    public void GetHashCode_ConsistentForSameValues()
    {
        var a = new PointLatLng(51.5, -0.1);
        var b = new PointLatLng(51.5, -0.1);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void Offset_ShiftsCoordinates()
    {
        var point = new PointLatLng(50.0, 10.0);
        point.Offset(5.0, 3.0);
        Assert.Equal(45.0, point.Lat);
        Assert.Equal(13.0, point.Lng);
    }

    [Fact]
    public void Offset_WithPointLatLng_ShiftsCoordinates()
    {
        var point = new PointLatLng(50.0, 10.0);
        var offset = new PointLatLng(5.0, 3.0);
        point.Offset(offset);
        Assert.Equal(45.0, point.Lat);
        Assert.Equal(13.0, point.Lng);
    }

    [Fact]
    public void ToString_ReturnsFormattedString()
    {
        var point = new PointLatLng(51.5074, -0.1278);
        var str = point.ToString();
        Assert.Contains("Lat=", str);
        Assert.Contains("Lng=", str);
    }

    [Fact]
    public void Add_StaticMethod_SubtractsHeightAddsWidth()
    {
        var point = new PointLatLng(50.0, 10.0);
        var size = new SizeLatLng(2.0, 3.0);
        var result = PointLatLng.Add(point, size);
        Assert.Equal(48.0, result.Lat);
        Assert.Equal(13.0, result.Lng);
    }

    [Fact]
    public void Subtract_StaticMethod_AddsHeightSubtractsWidth()
    {
        var point = new PointLatLng(50.0, 10.0);
        var size = new SizeLatLng(2.0, 3.0);
        var result = PointLatLng.Subtract(point, size);
        Assert.Equal(52.0, result.Lat);
        Assert.Equal(7.0, result.Lng);
    }

    [Fact]
    public void KnownCities_HaveExpectedCoordinates()
    {
        var london = new PointLatLng(51.5074, -0.1278);
        var newYork = new PointLatLng(40.7128, -74.0060);
        Assert.False(london == newYork);
        Assert.True(london.Lat > newYork.Lat);
    }
}
