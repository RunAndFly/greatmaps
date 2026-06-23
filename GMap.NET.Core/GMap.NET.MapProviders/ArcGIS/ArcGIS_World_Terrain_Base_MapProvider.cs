
namespace GMap.NET.MapProviders
{
   using System;

   /// <summary>
   /// ArcGIS_World_Terrain_Base_Map provider, http://server.arcgisonline.com
   /// </summary>
   public class ArcGIS_World_Terrain_Base_MapProvider : ArcGISMapMercatorProviderBase
   {
      public static readonly ArcGIS_World_Terrain_Base_MapProvider Instance;

      ArcGIS_World_Terrain_Base_MapProvider()
      {
      }

      static ArcGIS_World_Terrain_Base_MapProvider()
      {
         Instance = new ArcGIS_World_Terrain_Base_MapProvider();
      }

      #region GMapProvider Members

      readonly Guid id = new Guid("927F175B-5200-4D95-A99B-1C87C93099DA");
      public override Guid Id
      {
         get
         {
            return id;
         }
      }

      readonly string name = "ArcGIS_World_Terrain_Base_Map";
      public override string Name
      {
         get
         {
            return name;
         }
      }

      // http://services.arcgisonline.com/ArcGIS/rest/services/World_Terrain_Base/MapServer/tile/0/0/0jpg
      protected override string TileUrlFormat
      {
         get { return "http://server.arcgisonline.com/ArcGIS/rest/services/World_Terrain_Base/MapServer/tile/{0}/{1}/{2}"; }
      }

      #endregion
   }
}