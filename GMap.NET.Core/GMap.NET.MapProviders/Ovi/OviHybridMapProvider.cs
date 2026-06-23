
namespace GMap.NET.MapProviders
{
   using System;

   /// <summary>
   /// OviHybridMap provider
   /// </summary>
   public class OviHybridMapProvider : OviMapProviderBase
   {
      public static readonly OviHybridMapProvider Instance;

      OviHybridMapProvider()
      {
      }

      static OviHybridMapProvider()
      {
         Instance = new OviHybridMapProvider();
      }

      #region GMapProvider Members

      readonly Guid id = new Guid("B85A8FD2-40F4-40EE-9B45-491AA45D86C1");
      public override Guid Id
      {
         get
         {
            return id;
         }
      }

      readonly string name = "OviHybridMap";
      public override string Name
      {
         get
         {
            return name;
         }
      }

      // http://c.maptile.maps.svc.ovi.com/maptiler/v2/maptile/newest/hybrid.day/12/2316/1277/256/png8
      protected override string TileUrlFormat
      {
         get { return "http://{0}.maptile.maps.svc.ovi.com/maptiler/v2/maptile/newest/hybrid.day/{1}/{2}/{3}/256/png8"; }
      }

      #endregion
   }
}