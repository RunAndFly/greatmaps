
namespace GMap.NET.MapProviders
{
   using System;

   /// <summary>
   /// LithuaniaOrtoFotoNewMap, from 2010 data, provider
   /// </summary>
   public class LithuaniaOrtoFotoOldMapProvider : LithuaniaMapProviderBase
   {
      public static readonly LithuaniaOrtoFotoOldMapProvider Instance;

      LithuaniaOrtoFotoOldMapProvider()
      {
      }

      static LithuaniaOrtoFotoOldMapProvider()
      {
         Instance = new LithuaniaOrtoFotoOldMapProvider();
      }

      #region GMapProvider Members

      readonly Guid id = new Guid("C37A148E-0A7D-4123-BE4E-D0D3603BE46B");
      public override Guid Id
      {
         get
         {
            return id;
         }
      }

      readonly string name = "LithuaniaOrtoFotoMapOld";
      public override string Name
      {
         get
         {
            return name;
         }
      }

      // http://dc1.maps.lt/cache/mapslt_ortofoto_2010/map/_alllayers/L09/R000016b1/C000020e2.jpg
      protected override string TileUrlFormat
      {
         get { return "http://dc1.maps.lt/cache/mapslt_ortofoto_2010/map/_alllayers/L{0:00}/R{1:x8}/C{2:x8}.jpg"; }
      }

      #endregion
   }
}