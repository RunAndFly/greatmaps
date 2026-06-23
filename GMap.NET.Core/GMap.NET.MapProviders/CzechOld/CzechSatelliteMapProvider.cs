
namespace GMap.NET.MapProviders
{
   using System;

   /// <summary>
   /// CzechSatelliteMap provider, http://www.mapy.cz/
   /// </summary>
   public class CzechSatelliteMapProviderOld : CzechMapProviderBaseOld
   {
      public static readonly CzechSatelliteMapProviderOld Instance;

      CzechSatelliteMapProviderOld()
      {
      }

      static CzechSatelliteMapProviderOld()
      {
         Instance = new CzechSatelliteMapProviderOld();
      }

      #region GMapProvider Members

      readonly Guid id = new Guid("7846D655-5F9C-4042-8652-60B6BF629C3C");
      public override Guid Id
      {
         get
         {
            return id;
         }
      }

      readonly string name = "CzechSatelliteOldMap";
      public override string Name
      {
         get
         {
            return name;
         }
      }

      //http://m3.mapserver.mapy.cz/ophoto/9_7a80000_7a80000
      protected override string TileUrlFormat
      {
         get { return "http://m{0}.mapserver.mapy.cz/ophoto/{1}_{2:x7}_{3:x7}"; }
      }

      #endregion
   }
}