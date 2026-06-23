namespace GMap.NET.MapProviders
{
    using System;

    /// <summary>
    /// CzechTuristMap provider, http://www.mapy.cz/
    /// </summary>
    public class CzechGeographicMapProvider : CzechMapProviderBase
    {
        public static readonly CzechGeographicMapProvider Instance;

        CzechGeographicMapProvider()
        {
        }

        static CzechGeographicMapProvider()
        {
            Instance = new CzechGeographicMapProvider();
        }

        #region GMapProvider Members

        readonly Guid id = new Guid("50EC9FCC-E4D7-4F53-8700-2D1DB73A1D48");
        public override Guid Id
        {
            get
            {
                return id;
            }
        }

        readonly string name = "CzechGeographicMap";
        public override string Name
        {
            get
            {
                return name;
            }
        }

        // http://m3.mapserver.mapy.cz/zemepis-m/14-8802-5528
        protected override string TileUrlFormat
        {
            get { return "http://m{0}.mapserver.mapy.cz/zemepis-m/{1}-{2}-{3}"; }
        }

        #endregion
    }
}