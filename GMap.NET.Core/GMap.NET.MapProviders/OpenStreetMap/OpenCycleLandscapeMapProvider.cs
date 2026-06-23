
namespace GMap.NET.MapProviders
{
   using System;

   /// <summary>
   /// OpenCycleMap Landscape provider - http://www.opencyclemap.org
   /// </summary>
   public class OpenCycleLandscapeMapProvider : OpenStreetMapProviderBase
   {
      public static readonly OpenCycleLandscapeMapProvider Instance;

      OpenCycleLandscapeMapProvider()
      {
         RefererUrl = "http://www.opencyclemap.org/";
      }

      static OpenCycleLandscapeMapProvider()
      {
         Instance = new OpenCycleLandscapeMapProvider();
      }

      #region GMapProvider Members

      readonly Guid id = new Guid("BDBAA939-6597-4D87-8F4F-261C49E35F56");
      public override Guid Id
      {
         get
         {
            return id;
         }
      }

      readonly string name = "OpenCycleLandscapeMap";
      public override string Name
      {
         get
         {
            return name;
         }
      }

      protected override string TileUrlFormat
      {
         get { return "http://{0}.tile3.opencyclemap.org/landscape/{1}/{2}/{3}.png"; }
      }

      #endregion
   }
}
