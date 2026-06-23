
namespace GMap.NET.MapProviders
{
   using System;

   /// <summary>
   /// ArcGIS_World_Physical_Map provider, http://server.arcgisonline.com
   /// </summary>
   public class ArcGIS_World_Physical_MapProvider : ArcGISMapMercatorProviderBase
   {
      public static readonly ArcGIS_World_Physical_MapProvider Instance;

      ArcGIS_World_Physical_MapProvider()
      {
      }

      static ArcGIS_World_Physical_MapProvider()
      {
         Instance = new ArcGIS_World_Physical_MapProvider();
      }

      #region GMapProvider Members

      readonly Guid id = new Guid("0C0E73E3-5EA6-4F08-901C-AE85BCB1BFC8");
      public override Guid Id
      {
         get
         {
            return id;
         }
      }

      readonly string name = "ArcGIS_World_Physical_Map";
      public override string Name
      {
         get
         {
            return name;
         }
      }

      // http://services.arcgisonline.com/ArcGIS/rest/services/World_Physical_Map/MapServer/tile/2/0/2.jpg
      protected override string TileUrlFormat
      {
         get { return "http://server.arcgisonline.com/ArcGIS/rest/services/World_Physical_Map/MapServer/tile/{0}/{1}/{2}"; }
      }

      #endregion
   }
}