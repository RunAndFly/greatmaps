using GMap.NET;
using Xunit;

namespace GMap.NET.Core.Tests;

public class RectLatLngTests
{
    [Fact]
    public void DefaultConstructor_CreatesEmptyRect()
    {
        var rect = RectLatLng.Empty;
        Assert.True(rect.IsEmpty);
    }

    [Fact]
    public void Constructor_WithValues_SetsProperties()
    {
        var rect = new RectLatLng(51.5, -0.5, 1.0, 0.5);
        Assert.Equal(51.5, rect.Lat);
        Assert.Equal(-0.5, rect.Lng);
        Assert.Equal(1.0, rect.WidthLng);
        Assert.Equal(0.5, rect.HeightLat);
        Assert.False(rect.IsEmpty);
    }

    [Fact]
    public void Constructor_WithPointAndSize_SetsProperties()
    {
        var point = new PointLatLng(51.5, -0.5);
        var size = new SizeLatLng(0.5, 1.0);
        var rect = new RectLatLng(point, size);
        Assert.Equal(51.5, rect.Lat);
        Assert.Equal(-0.5, rect.Lng);
        Assert.Equal(1.0, rect.WidthLng);
        Assert.Equal(0.5, rect.HeightLat);
    }

    [Fact]
    public void FromLTRB_CreatesCorrectRect()
    {
        var rect = RectLatLng.FromLTRB(-10.0, 60.0, 10.0, 50.0);
        Assert.Equal(60.0, rect.Lat);
        Assert.Equal(-10.0, rect.Lng);
        Assert.Equal(20.0, rect.WidthLng);
        Assert.Equal(10.0, rect.HeightLat);
    }

    [Fact]
    public void EdgeProperties_ReturnCorrectValues()
    {
        var rect = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        Assert.Equal(-10.0, rect.Left);
        Assert.Equal(60.0, rect.Top);
        Assert.Equal(10.0, rect.Right);
        Assert.Equal(50.0, rect.Bottom);
    }

    [Fact]
    public void LocationTopLeft_GetsAndSets()
    {
        var rect = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        var topLeft = rect.LocationTopLeft;
        Assert.Equal(60.0, topLeft.Lat);
        Assert.Equal(-10.0, topLeft.Lng);

        rect.LocationTopLeft = new PointLatLng(55.0, -5.0);
        Assert.Equal(55.0, rect.Lat);
        Assert.Equal(-5.0, rect.Lng);
    }

    [Fact]
    public void LocationRightBottom_ReturnsCorrectPoint()
    {
        var rect = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        var rb = rect.LocationRightBottom;
        Assert.Equal(50.0, rb.Lat);
        Assert.Equal(10.0, rb.Lng);
    }

    [Fact]
    public void LocationMiddle_ReturnsCenter()
    {
        var rect = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        var mid = rect.LocationMiddle;
        Assert.Equal(55.0, mid.Lat);
        Assert.Equal(0.0, mid.Lng);
    }

    [Fact]
    public void Size_GetsAndSets()
    {
        var rect = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        var size = rect.Size;
        Assert.Equal(10.0, size.HeightLat);
        Assert.Equal(20.0, size.WidthLng);

        rect.Size = new SizeLatLng(5.0, 15.0);
        Assert.Equal(15.0, rect.WidthLng);
        Assert.Equal(5.0, rect.HeightLat);
    }

    [Fact]
    public void Contains_PointInside()
    {
        var rect = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        Assert.True(rect.Contains(55.0, 0.0));
        Assert.True(rect.Contains(new PointLatLng(55.0, 0.0)));
    }

    [Fact]
    public void Contains_PointOutside()
    {
        var rect = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        Assert.False(rect.Contains(65.0, 0.0));
        Assert.False(rect.Contains(55.0, 15.0));
    }

    [Fact]
    public void Contains_PointOnTopLeftBoundary()
    {
        var rect = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        Assert.True(rect.Contains(60.0, -10.0));
    }

    [Fact]
    public void Contains_RectFullyInside()
    {
        var outer = new RectLatLng(60.0, -10.0, 20.0, 20.0);
        var inner = new RectLatLng(55.0, -5.0, 5.0, 5.0);
        Assert.True(outer.Contains(inner));
    }

    [Fact]
    public void Contains_RectPartiallyOutside()
    {
        var outer = new RectLatLng(60.0, -10.0, 20.0, 20.0);
        var overlapping = new RectLatLng(55.0, 5.0, 20.0, 5.0);
        Assert.False(outer.Contains(overlapping));
    }

    [Fact]
    public void EqualityOperator_TrueForSameValues()
    {
        var a = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        var b = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        Assert.True(a == b);
        Assert.False(a != b);
    }

    [Fact]
    public void EqualityOperator_FalseForDifferentValues()
    {
        var a = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        var b = new RectLatLng(60.0, -10.0, 20.0, 11.0);
        Assert.False(a == b);
        Assert.True(a != b);
    }

    [Fact]
    public void Equals_WithBoxedValue()
    {
        var a = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        object b = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        Assert.True(a.Equals(b));
    }

    [Fact]
    public void Equals_WithDifferentType_ReturnsFalse()
    {
        var rect = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        Assert.False(rect.Equals("not a rect"));
    }

    [Fact]
    public void GetHashCode_ZeroForEmpty()
    {
        Assert.Equal(0, RectLatLng.Empty.GetHashCode());
    }

    [Fact]
    public void GetHashCode_ConsistentForSameValues()
    {
        var a = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        var b = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void Inflate_ExpandsRect()
    {
        var rect = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        rect.Inflate(2.0, 3.0);
        Assert.Equal(62.0, rect.Lat);
        Assert.Equal(-13.0, rect.Lng);
        Assert.Equal(26.0, rect.WidthLng);
        Assert.Equal(14.0, rect.HeightLat);
    }

    [Fact]
    public void Inflate_WithSizeLatLng_ExpandsRect()
    {
        var rect = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        rect.Inflate(new SizeLatLng(2.0, 3.0));
        Assert.Equal(62.0, rect.Lat);
        Assert.Equal(-13.0, rect.Lng);
    }

    [Fact]
    public void Inflate_Static_ReturnsNewRect()
    {
        var original = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        var inflated = RectLatLng.Inflate(original, 2.0, 3.0);
        Assert.Equal(62.0, inflated.Lat);
        Assert.Equal(60.0, original.Lat);
    }

    [Fact]
    public void IntersectsWith_OverlappingRects()
    {
        var a = new RectLatLng(60.0, -10.0, 20.0, 20.0);
        var b = new RectLatLng(55.0, 0.0, 20.0, 20.0);
        Assert.True(a.IntersectsWith(b));
    }

    [Fact]
    public void IntersectsWith_NonOverlapping()
    {
        var a = new RectLatLng(60.0, -10.0, 5.0, 5.0);
        var b = new RectLatLng(40.0, 10.0, 5.0, 5.0);
        Assert.False(a.IntersectsWith(b));
    }

    [Fact]
    public void Union_CombinesRects()
    {
        var a = new RectLatLng(60.0, -10.0, 10.0, 10.0);
        var b = new RectLatLng(55.0, 0.0, 10.0, 10.0);
        var result = RectLatLng.Union(a, b);
        Assert.Equal(60.0, result.Lat);
        Assert.Equal(-10.0, result.Lng);
        Assert.Equal(20.0, result.WidthLng);
        Assert.Equal(15.0, result.HeightLat);
    }

    [Fact]
    public void Offset_ShiftsRect()
    {
        var rect = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        rect.Offset(5.0, 3.0);
        Assert.Equal(55.0, rect.Lat);
        Assert.Equal(-7.0, rect.Lng);
    }

    [Fact]
    public void Offset_WithPointLatLng_ShiftsRect()
    {
        var rect = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        rect.Offset(new PointLatLng(5.0, 3.0));
        Assert.Equal(55.0, rect.Lat);
        Assert.Equal(-7.0, rect.Lng);
    }

    [Fact]
    public void ToString_ReturnsFormattedString()
    {
        var rect = new RectLatLng(60.0, -10.0, 20.0, 10.0);
        var str = rect.ToString();
        Assert.Contains("Lat=", str);
        Assert.Contains("Lng=", str);
        Assert.Contains("WidthLng=", str);
        Assert.Contains("HeightLat=", str);
    }
}
