
namespace GMap.NET.MapProviders
{
   using System;

   /// <summary>
   /// CzechHybridMap provider, http://www.mapy.cz/
   /// </summary>
   public class CzechHybridMapProviderOld : CzechMapProviderBaseOld
   {
      public static readonly CzechHybridMapProviderOld Instance;

      CzechHybridMapProviderOld()
      {
      }

      static CzechHybridMapProviderOld()
      {
         Instance = new CzechHybridMapProviderOld();
      }

      #region GMapProvider Members

      readonly Guid id = new Guid("F785D98E-DD1D-46FD-8BC1-1AAB69604980");
      public override Guid Id
      {
         get
         {
            return id;
         }
      }

      readonly string name = "CzechHybridOldMap";
      public override string Name
      {
         get
         {
            return name;
         }
      }

      GMapProvider[] overlays;
      public override GMapProvider[] Overlays
      {
         get
         {
            if(overlays == null)
            {
               overlays = new GMapProvider[] { CzechSatelliteMapProviderOld.Instance, this };
            }
            return overlays;
         }
      }

      // http://m2.mapserver.mapy.cz/hybrid/9_7d00000_7b80000
      protected override string TileUrlFormat
      {
         get { return "http://m{0}.mapserver.mapy.cz/hybrid/{1}_{2:x7}_{3:x7}"; }
      }

      #endregion
   }
}