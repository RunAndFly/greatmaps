using GMap.NET;
using GMap.NET.Projections;
using Xunit;

namespace GMap.NET.Core.Tests;

public class MercatorProjectionTests
{
    private readonly MercatorProjection _projection = MercatorProjection.Instance;

    [Fact]
    public void TileSize_Is256x256()
    {
        Assert.Equal(256, _projection.TileSize.Width);
        Assert.Equal(256, _projection.TileSize.Height);
    }

    [Fact]
    public void Axis_IsWGS84SemiMajorAxis()
    {
        Assert.Equal(6378137, _projection.Axis);
    }

    [Fact]
    public void Flattening_IsWGS84Value()
    {
        Assert.Equal(1.0 / 298.257223563, _projection.Flattening, 15);
    }

    [Fact]
    public void Bounds_CoversFullExtent()
    {
        var bounds = _projection.Bounds;
        Assert.Equal(-180, bounds.Lng);
        Assert.True(bounds.Lat > 85);
        Assert.Equal(360, bounds.WidthLng);
    }

    [Fact]
    public void GetTileMatrixMinXY_ReturnsZero()
    {
        var min = _projection.GetTileMatrixMinXY(0);
        Assert.Equal(0, min.Width);
        Assert.Equal(0, min.Height);
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(1, 1, 1)]
    [InlineData(2, 3, 3)]
    [InlineData(10, 1023, 1023)]
    public void GetTileMatrixMaxXY_ReturnsCorrectValue(int zoom, long expectedX, long expectedY)
    {
        var max = _projection.GetTileMatrixMaxXY(zoom);
        Assert.Equal(expectedX, max.Width);
        Assert.Equal(expectedY, max.Height);
    }

    [Fact]
    public void GetTileMatrixSizeXY_Zoom0_Is1x1()
    {
        var size = _projection.GetTileMatrixSizeXY(0);
        Assert.Equal(1, size.Width);
        Assert.Equal(1, size.Height);
    }

    [Fact]
    public void GetTileMatrixSizeXY_Zoom1_Is2x2()
    {
        var size = _projection.GetTileMatrixSizeXY(1);
        Assert.Equal(2, size.Width);
        Assert.Equal(2, size.Height);
    }

    [Fact]
    public void GetTileMatrixSizePixel_Zoom0_Is256x256()
    {
        var size = _projection.GetTileMatrixSizePixel(0);
        Assert.Equal(256, size.Width);
        Assert.Equal(256, size.Height);
    }

    [Fact]
    public void GetTileMatrixSizePixel_Zoom1_Is512x512()
    {
        var size = _projection.GetTileMatrixSizePixel(1);
        Assert.Equal(512, size.Width);
        Assert.Equal(512, size.Height);
    }

    [Fact]
    public void GetTileMatrixItemCount_Zoom0_Is1()
    {
        Assert.Equal(1, _projection.GetTileMatrixItemCount(0));
    }

    [Fact]
    public void GetTileMatrixItemCount_Zoom1_Is4()
    {
        Assert.Equal(4, _projection.GetTileMatrixItemCount(1));
    }

    [Fact]
    public void FromLatLngToPixel_Origin_AtCenter()
    {
        var pixel = _projection.FromLatLngToPixel(0, 0, 1);
        Assert.Equal(256, pixel.X);
        Assert.Equal(256, pixel.Y);
    }

    [Fact]
    public void FromLatLngToPixel_TopLeft_AtOrigin()
    {
        var pixel = _projection.FromLatLngToPixel(85.05112878, -180, 0);
        Assert.Equal(0, pixel.X);
        Assert.Equal(0, pixel.Y);
    }

    [Fact]
    public void FromPixelToLatLng_Center_ReturnsOrigin()
    {
        var latLng = _projection.FromPixelToLatLng(128, 128, 0);
        Assert.Equal(0, latLng.Lat, 1);
        Assert.Equal(0, latLng.Lng, 1);
    }

    [Fact]
    public void FromPixelToLatLng_Origin_ReturnsMaxLatMinLng()
    {
        var latLng = _projection.FromPixelToLatLng(0, 0, 0);
        Assert.True(latLng.Lat > 85);
        Assert.Equal(-180, latLng.Lng, 1);
    }

    [Fact]
    public void RoundTrip_LatLngToPixelAndBack()
    {
        double lat = 51.5074;
        double lng = -0.1278;
        int zoom = 10;

        var pixel = _projection.FromLatLngToPixel(lat, lng, zoom);
        var result = _projection.FromPixelToLatLng(pixel.X, pixel.Y, zoom);

        Assert.Equal(lat, result.Lat, 2);
        Assert.Equal(lng, result.Lng, 2);
    }

    [Fact]
    public void RoundTrip_PointLatLngOverload()
    {
        var original = new PointLatLng(40.7128, -74.0060);
        int zoom = 12;

        var pixel = _projection.FromLatLngToPixel(original, zoom);
        var result = _projection.FromPixelToLatLng(pixel, zoom);

        Assert.Equal(original.Lat, result.Lat, 2);
        Assert.Equal(original.Lng, result.Lng, 2);
    }

    [Fact]
    public void FromLatLngToPixel_ClipsLatitude()
    {
        var pixel1 = _projection.FromLatLngToPixel(90, 0, 1);
        var pixel2 = _projection.FromLatLngToPixel(85.05112878, 0, 1);
        Assert.Equal(pixel1.X, pixel2.X);
        Assert.Equal(pixel1.Y, pixel2.Y);
    }

    [Fact]
    public void FromLatLngToPixel_ClipsLongitude()
    {
        var pixel1 = _projection.FromLatLngToPixel(0, 200, 1);
        var pixel2 = _projection.FromLatLngToPixel(0, 180, 1);
        Assert.Equal(pixel1.X, pixel2.X);
    }

    [Fact]
    public void FromPixelToTileXY_ConvertsCorrectly()
    {
        var pixel = new GPoint(300, 300);
        var tile = _projection.FromPixelToTileXY(pixel);
        Assert.Equal(1, tile.X);
        Assert.Equal(1, tile.Y);
    }

    [Fact]
    public void FromTileXYToPixel_ConvertsCorrectly()
    {
        var tile = new GPoint(1, 1);
        var pixel = _projection.FromTileXYToPixel(tile);
        Assert.Equal(256, pixel.X);
        Assert.Equal(256, pixel.Y);
    }

    [Fact]
    public void FromPixelToTileXY_RoundTrip()
    {
        var tile = new GPoint(3, 5);
        var pixel = _projection.FromTileXYToPixel(tile);
        var result = _projection.FromPixelToTileXY(pixel);
        Assert.Equal(tile, result);
    }

    [Fact]
    public void GetGroundResolution_Zoom0_Equator()
    {
        double resolution = _projection.GetGroundResolution(0, 0);
        Assert.True(resolution > 150000);
    }

    [Fact]
    public void GetGroundResolution_HigherZoom_SmallerResolution()
    {
        double res0 = _projection.GetGroundResolution(0, 0);
        double res10 = _projection.GetGroundResolution(10, 0);
        Assert.True(res0 > res10);
    }

    [Fact]
    public void GetGroundResolution_HigherLatitude_SmallerResolution()
    {
        double resEquator = _projection.GetGroundResolution(10, 0);
        double res60 = _projection.GetGroundResolution(10, 60);
        Assert.True(resEquator > res60);
    }

    [Fact]
    public void GetDistance_SamePoint_ReturnsZero()
    {
        var point = new PointLatLng(51.5, -0.1);
        double distance = _projection.GetDistance(point, point);
        Assert.Equal(0, distance, 5);
    }

    [Fact]
    public void GetDistance_LondonToNewYork_ApproximatelyCorrect()
    {
        var london = new PointLatLng(51.5074, -0.1278);
        var newYork = new PointLatLng(40.7128, -74.0060);
        double distance = _projection.GetDistance(london, newYork);
        Assert.InRange(distance, 5500, 5700);
    }

    [Fact]
    public void GetDistance_IsSymmetric()
    {
        var a = new PointLatLng(51.5074, -0.1278);
        var b = new PointLatLng(40.7128, -74.0060);
        double d1 = _projection.GetDistance(a, b);
        double d2 = _projection.GetDistance(b, a);
        Assert.Equal(d1, d2, 5);
    }

    [Fact]
    public void GetDistanceInPixels_ReturnsEuclideanDistance()
    {
        var p1 = new GPoint(0, 0);
        var p2 = new GPoint(3, 4);
        double distance = _projection.GetDistanceInPixels(p1, p2);
        Assert.Equal(5.0, distance, 10);
    }

    [Fact]
    public void GetBearing_DueNorth()
    {
        var p1 = new PointLatLng(0, 0);
        var p2 = new PointLatLng(10, 0);
        double bearing = _projection.GetBearing(p1, p2);
        Assert.Equal(0, bearing, 1);
    }

    [Fact]
    public void GetBearing_DueEast()
    {
        var p1 = new PointLatLng(0, 0);
        var p2 = new PointLatLng(0, 10);
        double bearing = _projection.GetBearing(p1, p2);
        Assert.Equal(90, bearing, 1);
    }

    [Fact]
    public void GetBearing_DueSouth()
    {
        var p1 = new PointLatLng(10, 0);
        var p2 = new PointLatLng(0, 0);
        double bearing = _projection.GetBearing(p1, p2);
        Assert.Equal(180, bearing, 1);
    }

    [Fact]
    public void GetBearing_DueWest()
    {
        var p1 = new PointLatLng(0, 0);
        var p2 = new PointLatLng(0, -10);
        double bearing = _projection.GetBearing(p1, p2);
        Assert.Equal(270, bearing, 1);
    }

    [Fact]
    public void DegreesToRadians_Converts()
    {
        double rad = PureProjection.DegreesToRadians(180);
        Assert.Equal(Math.PI, rad, 10);
    }

    [Fact]
    public void RadiansToDegrees_Converts()
    {
        double deg = PureProjection.RadiansToDegrees(Math.PI);
        Assert.Equal(180, deg, 10);
    }

    [Fact]
    public void DegreesRadians_RoundTrip()
    {
        double original = 45.0;
        double result = PureProjection.RadiansToDegrees(PureProjection.DegreesToRadians(original));
        Assert.Equal(original, result, 10);
    }

    [Fact]
    public void FromGeodeticToCartesian_Origin()
    {
        _projection.FromGeodeticToCartesian(0, 0, 0, out double x, out double y, out double z);
        Assert.Equal(_projection.Axis, x, 0);
        Assert.Equal(0, y, 0);
        Assert.Equal(0, z, 0);
    }

    [Fact]
    public void FromCartesianToGeodetic_RoundTrip()
    {
        double lat = 51.5;
        double lng = -0.1;

        _projection.FromGeodeticToCartesian(lat, lng, 0, out double x, out double y, out double z);
        _projection.FromCartesianTGeodetic(x, y, z, out double latResult, out double lngResult);

        Assert.Equal(lat, latResult, 2);
        Assert.Equal(lng, lngResult, 2);
    }

    [Fact]
    public void GetAreaTileList_ReturnsNonEmptyList()
    {
        var rect = new RectLatLng(51.6, -0.3, 0.5, 0.3);
        var tiles = _projection.GetAreaTileList(rect, 10, 0);
        Assert.NotEmpty(tiles);
    }

    [Fact]
    public void GetAreaTileList_WithPadding_ReturnsMoreTiles()
    {
        var rect = new RectLatLng(51.6, -0.3, 0.5, 0.3);
        var tilesNoPad = _projection.GetAreaTileList(rect, 10, 0);
        var tilesPadded = _projection.GetAreaTileList(rect, 10, 1);
        Assert.True(tilesPadded.Count >= tilesNoPad.Count);
    }

    [Fact]
    public void GetAreaTileList_AllTilesNonNegative()
    {
        var rect = new RectLatLng(51.6, -0.3, 0.5, 0.3);
        var tiles = _projection.GetAreaTileList(rect, 10, 0);
        foreach (var tile in tiles)
        {
            Assert.True(tile.X >= 0);
            Assert.True(tile.Y >= 0);
        }
    }

    [Fact]
    public void FromLatLngToPixel_WithCache_ReturnsSameResult()
    {
        var point = new PointLatLng(51.5074, -0.1278);
        int zoom = 10;

        var withoutCache = _projection.FromLatLngToPixel(point, zoom, false);
        var withCache = _projection.FromLatLngToPixel(point, zoom, true);
        var withCacheAgain = _projection.FromLatLngToPixel(point, zoom, true);

        Assert.Equal(withoutCache, withCache);
        Assert.Equal(withCache, withCacheAgain);
    }

    [Fact]
    public void FromPixelToLatLng_WithCache_ReturnsSameResult()
    {
        var pixel = new GPoint(128, 128);
        int zoom = 0;

        var withoutCache = _projection.FromPixelToLatLng(pixel, zoom, false);
        var withCache = _projection.FromPixelToLatLng(pixel, zoom, true);

        Assert.Equal(withoutCache.Lat, withCache.Lat, 10);
        Assert.Equal(withoutCache.Lng, withCache.Lng, 10);
    }
}
