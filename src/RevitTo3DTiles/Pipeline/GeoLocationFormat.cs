using System.Globalization;

namespace RevitTo3DTiles.Pipeline
{
    /// <summary>地理坐标参数格式化（纯逻辑，便于单测）。</summary>
    internal static class GeoLocationFormat
    {
        /// <summary>格式化为 -lla 参数值（不变文化，6 位小数足够米级精度）</summary>
        internal static string ToLngLatAlt(double longitude, double latitude, double altitude)
        {
            return string.Format(CultureInfo.InvariantCulture,
                "{0:0.######},{1:0.######},{2:0.##}",
                longitude, latitude, altitude);
        }
    }
}
