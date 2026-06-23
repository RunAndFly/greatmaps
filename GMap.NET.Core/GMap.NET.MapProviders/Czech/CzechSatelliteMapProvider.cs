
namespace GMap.NET.MapProviders
{
   using System;

   /// <summary>
   /// CzechSatelliteMap provider, http://www.mapy.cz/
   /// </summary>
   public class CzechSatelliteMapProvider : CzechMapProviderBase
   {
      public static readonly CzechSatelliteMapProvider Instance;

      CzechSatelliteMapProvider()
      {
      }

      static CzechSatelliteMapProvider()
      {
         Instance = new CzechSatelliteMapProvider();
      }

      #region GMapProvider Members

      readonly Guid id = new Guid("30F433DB-BBF5-463D-9AB5-76383483B605");
      public override Guid Id
      {
         get
         {
            return id;
         }
      }

      readonly string name = "CzechSatelliteMap";
      public override string Name
      {
         get
         {
            return name;
         }
      }

      // http://m3.mapserver.mapy.cz/ophoto-m/14-8802-5528
      protected override string TileUrlFormat
      {
         get { return "http://m{0}.mapserver.mapy.cz/ophoto-m/{1}-{2}-{3}"; }
      }

      #endregion
   }
}