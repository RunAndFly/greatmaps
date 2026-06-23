using GMap.NET;
using GMap.NET.Projections;
using Xunit;

namespace GMap.NET.Core.Tests;

public class PlateCarreeProjectionTests
{
    private readonly PlateCarreeProjection _projection = PlateCarreeProjection.Instance;

    [Fact]
    public void TileSize_Is512x512()
    {
        Assert.Equal(512, _projection.TileSize.Width);
        Assert.Equal(512, _projection.TileSize.Height);
    }

    [Fact]
    public void Axis_IsWGS84()
    {
        Assert.Equal(6378137, _projection.Axis);
    }

    [Fact]
    public void Flattening_IsWGS84()
    {
        Assert.Equal(1.0 / 298.257223563, _projection.Flattening, 15);
    }

    [Fact]
    public void GetTileMatrixMinXY_ReturnsZero()
    {
        var min = _projection.GetTileMatrixMinXY(0);
        Assert.Equal(0, min.Width);
        Assert.Equal(0, min.Height);
    }

    [Fact]
    public void GetTileMatrixMaxXY_Zoom0()
    {
        var max = _projection.GetTileMatrixMaxXY(0);
        Assert.Equal(1, max.Width);
        Assert.Equal(0, max.Height);
    }

    [Fact]
    public void GetTileMatrixMaxXY_Zoom1()
    {
        var max = _projection.GetTileMatrixMaxXY(1);
        Assert.Equal(3, max.Width);
        Assert.Equal(1, max.Height);
    }

    [Fact]
    public void FromLatLngToPixel_Origin_Zoom0()
    {
        var pixel = _projection.FromLatLngToPixel(0, 0, 0);
        Assert.Equal(512, pixel.X);
        Assert.Equal(256, pixel.Y);
    }

    [Fact]
    public void FromPixelToLatLng_Origin_Zoom0()
    {
        var result = _projection.FromPixelToLatLng(512, 256, 0);
        Assert.Equal(0, result.Lat, 1);
        Assert.Equal(0, result.Lng, 1);
    }

    [Fact]
    public void RoundTrip_LatLngToPixelAndBack()
    {
        double lat = 45.0;
        double lng = 90.0;
        int zoom = 5;

        var pixel = _projection.FromLatLngToPixel(lat, lng, zoom);
        var result = _projection.FromPixelToLatLng(pixel.X, pixel.Y, zoom);

        Assert.Equal(lat, result.Lat, 1);
        Assert.Equal(lng, result.Lng, 1);
    }

    [Fact]
    public void FromLatLngToPixel_ClipsExtremeLatitude()
    {
        var p1 = _projection.FromLatLngToPixel(90, 0, 1);
        var p2 = _projection.FromLatLngToPixel(85.05112878, 0, 1);
        Assert.Equal(p1.X, p2.X);
        Assert.Equal(p1.Y, p2.Y);
    }

    [Fact]
    public void Bounds_CoversFullExtent()
    {
        var bounds = _projection.Bounds;
        Assert.Equal(-180, bounds.Lng);
        Assert.Equal(360, bounds.WidthLng);
    }

    [Fact]
    public void GetTileMatrixSizeXY_Zoom0()
    {
        var size = _projection.GetTileMatrixSizeXY(0);
        Assert.Equal(2, size.Width);
        Assert.Equal(1, size.Height);
    }
}
