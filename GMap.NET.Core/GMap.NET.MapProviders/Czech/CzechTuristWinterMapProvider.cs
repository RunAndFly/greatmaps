
namespace GMap.NET.MapProviders
{
    using System;

    /// <summary>
    /// CzechTuristMap provider, http://www.mapy.cz/
    /// </summary>
    public class CzechTuristWinterMapProvider : CzechMapProviderBase
    {
        public static readonly CzechTuristWinterMapProvider Instance;

        CzechTuristWinterMapProvider()
        {
        }

        static CzechTuristWinterMapProvider()
        {
            Instance = new CzechTuristWinterMapProvider();
        }

        #region GMapProvider Members

        readonly Guid id = new Guid("F7B7FC9E-BDC2-4A9D-A1D3-A6BEC8FE0EB2");
        public override Guid Id
        {
            get
            {
                return id;
            }
        }

        readonly string name = "CzechTuristWinterMap";
        public override string Name
        {
            get
            {
                return name;
            }
        }

        // http://m3.mapserver.mapy.cz/wturist_winter-m/14-8802-5528
        protected override string TileUrlFormat
        {
            get { return "http://m{0}.mapserver.mapy.cz/wturist_winter-m/{1}-{2}-{3}"; }
        }

        #endregion
    }
}