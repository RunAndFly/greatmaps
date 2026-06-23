
namespace GMap.NET.MapProviders
{
   using System;

   /// <summary>
   /// ArcGIS_World_Street_Map provider, http://server.arcgisonline.com
   /// </summary>
   public class ArcGIS_World_Street_MapProvider : ArcGISMapMercatorProviderBase
   {
      public static readonly ArcGIS_World_Street_MapProvider Instance;

      ArcGIS_World_Street_MapProvider()
      {
      }

      static ArcGIS_World_Street_MapProvider()
      {
         Instance = new ArcGIS_World_Street_MapProvider();
      }

      #region GMapProvider Members

      readonly Guid id = new Guid("E1FACDF6-E535-4D69-A49F-12B623A467A9");
      public override Guid Id
      {
         get
         {
            return id;
         }
      }

      readonly string name = "ArcGIS_World_Street_Map";
      public override string Name
      {
         get
         {
            return name;
         }
      }

      // http://services.arcgisonline.com/ArcGIS/rest/services/World_Street_Map/MapServer/tile/0/0/0jpg
      protected override string TileUrlFormat
      {
         get { return "http://server.arcgisonline.com/ArcGIS/rest/services/World_Street_Map/MapServer/tile/{0}/{1}/{2}"; }
      }

      #endregion
   }
}