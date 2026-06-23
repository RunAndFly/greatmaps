using GMap.NET;
using Xunit;

namespace GMap.NET.Core.Tests;

public class GRectTests
{
    [Fact]
    public void DefaultConstructor_CreatesEmptyRect()
    {
        var rect = new GRect();
        Assert.True(rect.IsEmpty);
        Assert.Equal(0, rect.X);
        Assert.Equal(0, rect.Y);
        Assert.Equal(0, rect.Width);
        Assert.Equal(0, rect.Height);
    }

    [Fact]
    public void Constructor_WithValues_SetsProperties()
    {
        var rect = new GRect(10, 20, 100, 200);
        Assert.Equal(10, rect.X);
        Assert.Equal(20, rect.Y);
        Assert.Equal(100, rect.Width);
        Assert.Equal(200, rect.Height);
        Assert.False(rect.IsEmpty);
    }

    [Fact]
    public void Constructor_WithPointAndSize_SetsProperties()
    {
        var point = new GPoint(10, 20);
        var size = new GSize(100, 200);
        var rect = new GRect(point, size);
        Assert.Equal(10, rect.X);
        Assert.Equal(20, rect.Y);
        Assert.Equal(100, rect.Width);
        Assert.Equal(200, rect.Height);
    }

    [Fact]
    public void FromLTRB_CreatesCorrectRect()
    {
        var rect = GRect.FromLTRB(10, 20, 110, 220);
        Assert.Equal(10, rect.X);
        Assert.Equal(20, rect.Y);
        Assert.Equal(100, rect.Width);
        Assert.Equal(200, rect.Height);
    }

    [Fact]
    public void Location_GetsSetsXY()
    {
        var rect = new GRect(10, 20, 100, 200);
        Assert.Equal(new GPoint(10, 20), rect.Location);

        rect.Location = new GPoint(30, 40);
        Assert.Equal(30, rect.X);
        Assert.Equal(40, rect.Y);
    }

    [Fact]
    public void Size_GetsSetsDimensions()
    {
        var rect = new GRect(10, 20, 100, 200);
        Assert.Equal(new GSize(100, 200), rect.Size);

        rect.Size = new GSize(50, 75);
        Assert.Equal(50, rect.Width);
        Assert.Equal(75, rect.Height);
    }

    [Fact]
    public void CornerProperties_ReturnCorrectPoints()
    {
        var rect = new GRect(10, 20, 100, 200);
        Assert.Equal(new GPoint(110, 220), rect.RightBottom);
        Assert.Equal(new GPoint(110, 20), rect.RightTop);
        Assert.Equal(new GPoint(10, 220), rect.LeftBottom);
    }

    [Fact]
    public void EdgeProperties_ReturnCorrectValues()
    {
        var rect = new GRect(10, 20, 100, 200);
        Assert.Equal(10, rect.Left);
        Assert.Equal(20, rect.Top);
        Assert.Equal(110, rect.Right);
        Assert.Equal(220, rect.Bottom);
    }

    [Fact]
    public void Contains_Point_InsideRect()
    {
        var rect = new GRect(10, 20, 100, 200);
        Assert.True(rect.Contains(50, 100));
        Assert.True(rect.Contains(new GPoint(50, 100)));
    }

    [Fact]
    public void Contains_Point_OnBoundary()
    {
        var rect = new GRect(10, 20, 100, 200);
        Assert.True(rect.Contains(10, 20));
        Assert.False(rect.Contains(110, 220));
    }

    [Fact]
    public void Contains_Point_OutsideRect()
    {
        var rect = new GRect(10, 20, 100, 200);
        Assert.False(rect.Contains(0, 0));
        Assert.False(rect.Contains(200, 300));
    }

    [Fact]
    public void Contains_Rect_FullyInside()
    {
        var outer = new GRect(0, 0, 100, 100);
        var inner = new GRect(10, 10, 50, 50);
        Assert.True(outer.Contains(inner));
    }

    [Fact]
    public void Contains_Rect_PartiallyOutside()
    {
        var outer = new GRect(0, 0, 100, 100);
        var overlapping = new GRect(50, 50, 100, 100);
        Assert.False(outer.Contains(overlapping));
    }

    [Fact]
    public void Contains_Rect_Self()
    {
        var rect = new GRect(10, 20, 100, 200);
        Assert.True(rect.Contains(rect));
    }

    [Fact]
    public void EqualityOperator_TrueForSameValues()
    {
        var a = new GRect(10, 20, 100, 200);
        var b = new GRect(10, 20, 100, 200);
        Assert.True(a == b);
        Assert.False(a != b);
    }

    [Fact]
    public void Equals_WithDifferentType_ReturnsFalse()
    {
        var rect = new GRect(10, 20, 100, 200);
        Assert.False(rect.Equals("not a rect"));
    }

    [Fact]
    public void GetHashCode_ZeroForEmpty()
    {
        Assert.Equal(0, GRect.Empty.GetHashCode());
    }

    [Fact]
    public void GetHashCode_ConsistentForSameValues()
    {
        var a = new GRect(10, 20, 100, 200);
        var b = new GRect(10, 20, 100, 200);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void Inflate_ExpandsRect()
    {
        var rect = new GRect(10, 20, 100, 200);
        rect.Inflate(5, 10);
        Assert.Equal(5, rect.X);
        Assert.Equal(10, rect.Y);
        Assert.Equal(110, rect.Width);
        Assert.Equal(220, rect.Height);
    }

    [Fact]
    public void Inflate_WithGSize_ExpandsRect()
    {
        var rect = new GRect(10, 20, 100, 200);
        rect.Inflate(new GSize(5, 10));
        Assert.Equal(5, rect.X);
        Assert.Equal(10, rect.Y);
        Assert.Equal(110, rect.Width);
        Assert.Equal(220, rect.Height);
    }

    [Fact]
    public void Inflate_Static_ReturnsNewRect()
    {
        var original = new GRect(10, 20, 100, 200);
        var inflated = GRect.Inflate(original, 5, 10);
        Assert.Equal(5, inflated.X);
        Assert.Equal(10, inflated.Y);
        Assert.Equal(110, inflated.Width);
        Assert.Equal(220, inflated.Height);
        Assert.Equal(10, original.X);
    }

    [Fact]
    public void Intersect_OverlappingRects()
    {
        var a = new GRect(0, 0, 100, 100);
        var b = new GRect(50, 50, 100, 100);
        var result = GRect.Intersect(a, b);
        Assert.Equal(50, result.X);
        Assert.Equal(50, result.Y);
        Assert.Equal(50, result.Width);
        Assert.Equal(50, result.Height);
    }

    [Fact]
    public void Intersect_NonOverlappingRects_ReturnsEmpty()
    {
        var a = new GRect(0, 0, 10, 10);
        var b = new GRect(20, 20, 10, 10);
        var result = GRect.Intersect(a, b);
        Assert.True(result.IsEmpty);
    }

    [Fact]
    public void Intersect_Instance_ModifiesRect()
    {
        var rect = new GRect(0, 0, 100, 100);
        rect.Intersect(new GRect(50, 50, 100, 100));
        Assert.Equal(50, rect.X);
        Assert.Equal(50, rect.Y);
        Assert.Equal(50, rect.Width);
        Assert.Equal(50, rect.Height);
    }

    [Fact]
    public void IntersectsWith_OverlappingRects_ReturnsTrue()
    {
        var a = new GRect(0, 0, 100, 100);
        var b = new GRect(50, 50, 100, 100);
        Assert.True(a.IntersectsWith(b));
    }

    [Fact]
    public void IntersectsWith_NonOverlapping_ReturnsFalse()
    {
        var a = new GRect(0, 0, 10, 10);
        var b = new GRect(20, 20, 10, 10);
        Assert.False(a.IntersectsWith(b));
    }

    [Fact]
    public void Union_CombinesRects()
    {
        var a = new GRect(0, 0, 50, 50);
        var b = new GRect(30, 30, 50, 50);
        var result = GRect.Union(a, b);
        Assert.Equal(0, result.X);
        Assert.Equal(0, result.Y);
        Assert.Equal(80, result.Width);
        Assert.Equal(80, result.Height);
    }

    [Fact]
    public void Offset_ShiftsRect()
    {
        var rect = new GRect(10, 20, 100, 200);
        rect.Offset(5, 10);
        Assert.Equal(15, rect.X);
        Assert.Equal(30, rect.Y);
        Assert.Equal(100, rect.Width);
        Assert.Equal(200, rect.Height);
    }

    [Fact]
    public void Offset_WithGPoint_ShiftsRect()
    {
        var rect = new GRect(10, 20, 100, 200);
        rect.Offset(new GPoint(5, 10));
        Assert.Equal(15, rect.X);
        Assert.Equal(30, rect.Y);
    }

    [Fact]
    public void OffsetNegative_WithGPoint_ShiftsRectBack()
    {
        var rect = new GRect(10, 20, 100, 200);
        rect.OffsetNegative(new GPoint(5, 10));
        Assert.Equal(5, rect.X);
        Assert.Equal(10, rect.Y);
    }

    [Fact]
    public void ToString_ReturnsFormattedString()
    {
        var rect = new GRect(10, 20, 100, 200);
        var str = rect.ToString();
        Assert.Contains("X=10", str);
        Assert.Contains("Y=20", str);
        Assert.Contains("Width=100", str);
        Assert.Contains("Height=200", str);
    }
}
