using System.Globalization;
using System.Text;

namespace RevitTo3DTiles.Pipeline
{
    /// <summary>
    /// modelTo3DTiles 命令行参数拼装（纯字符串逻辑，不依赖 Revit，便于单元测试）。
    /// 注意：yargs 只对单字符别名接受单横线（-i/-o/-s/-r），多字符别名必须双横线
    ///（单横线 -lla/-md 会被当作短旗标簇解析而静默落回默认值，已在转换器侧实测）。
    /// </summary>
    internal static class ConversionArguments
    {
        internal static string Build(string inputPath, string metadataPath, string outputDirectory,
            string lngLatAlt, bool clampToGround, double? tileSizeMb, double? northRotationDegrees,
            bool dracoCompression, bool textureAtlas)
        {
            var arguments = new StringBuilder();
            arguments.Append("-i ").Append(Quote(inputPath));
            arguments.Append(" -o ").Append(Quote(outputDirectory));
            if (!string.IsNullOrEmpty(metadataPath))
                arguments.Append(" --md ").Append(Quote(metadataPath));
            if (!string.IsNullOrEmpty(lngLatAlt))
                arguments.Append(" --lla ").Append(Quote(lngLatAlt));
            arguments.Append(" --cc");
            arguments.Append(clampToGround ? " --ctg" : " --no-ctg");
            arguments.Append(" -s material");
            if (tileSizeMb.HasValue)
                arguments.AppendFormat(CultureInfo.InvariantCulture, " --ts {0:0.##}", tileSizeMb.Value);
            if (northRotationDegrees.HasValue)
                arguments.Append(" -r ").Append(Quote(string.Format(
                    CultureInfo.InvariantCulture, "0,{0:0.######},0", northRotationDegrees.Value)));
            arguments.Append(dracoCompression ? " -d" : " --no-d");
            arguments.Append(textureAtlas ? " --ta" : " --no-ta");
            return arguments.ToString();
        }

        /// <summary>
        /// 按 Windows 命令行解析规则给单个参数加引号：处理空格、内嵌引号，
        /// 并把结尾反斜杠加倍以免转义收尾引号（经典 argv 陷阱）。
        /// </summary>
        internal static string Quote(string value)
        {
            if (value == null)
                return "\"\"";
            var sb = new StringBuilder("\"");
            int backslashes = 0;
            foreach (char c in value)
            {
                if (c == '\\')
                {
                    backslashes++;
                    continue;
                }
                if (c == '"')
                {
                    sb.Append('\\', backslashes * 2 + 1);
                    sb.Append('"');
                    backslashes = 0;
                    continue;
                }
                if (backslashes > 0)
                {
                    sb.Append('\\', backslashes);
                    backslashes = 0;
                }
                sb.Append(c);
            }
            sb.Append('\\', backslashes * 2);
            sb.Append('"');
            return sb.ToString();
        }
    }
}
