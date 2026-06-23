
namespace GMap.NET.MapProviders
{
   using System;

   /// <summary>
   /// CzechTuristMap provider, http://www.mapy.cz/
   /// </summary>
   public class CzechTuristMapProvider : CzechMapProviderBase
   {
      public static readonly CzechTuristMapProvider Instance;

      CzechTuristMapProvider()
      {
      }

      static CzechTuristMapProvider()
      {
         Instance = new CzechTuristMapProvider();
      }

      #region GMapProvider Members

      readonly Guid id = new Guid("102A54BE-3894-439B-9C1F-CA6FF2EA1FE9");
      public override Guid Id
      {
         get
         {
            return id;
         }
      }

      readonly string name = "CzechTuristMap";
      public override string Name
      {
         get
         {
            return name;
         }
      }

      // http://m3.mapserver.mapy.cz/wtourist-m/14-8802-5528
      protected override string TileUrlFormat
      {
         get { return "http://m{0}.mapserver.mapy.cz/wturist-m/{1}-{2}-{3}"; }
      }

      #endregion
   }
}