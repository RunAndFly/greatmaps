
namespace GMap.NET.MapProviders
{
   using System;

   /// <summary>
   /// OviSatelliteMap provider
   /// </summary>
   public class OviSatelliteMapProvider : OviMapProviderBase
   {
      public static readonly OviSatelliteMapProvider Instance;

      OviSatelliteMapProvider()
      {
      }

      static OviSatelliteMapProvider()
      {
         Instance = new OviSatelliteMapProvider();
      }

      #region GMapProvider Members

      readonly Guid id = new Guid("6696CE12-7694-4073-BC48-79EE849F2563");
      public override Guid Id
      {
         get
         {
            return id;
         }
      }

      readonly string name = "OviSatelliteMap";
      public override string Name
      {
         get
         {
            return name;
         }
      }

      // http://b.maptile.maps.svc.ovi.com/maptiler/v2/maptile/newest/satellite.day/12/2313/1275/256/png8
      protected override string TileUrlFormat
      {
         get { return "http://{0}.maptile.maps.svc.ovi.com/maptiler/v2/maptile/newest/satellite.day/{1}/{2}/{3}/256/png8"; }
      }

      #endregion
   }
}