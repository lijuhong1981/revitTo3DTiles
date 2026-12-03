using System.Globalization;

namespace RevitTo3DTiles.Commands
{
    /// <summary>导出文件名/显示文本的纯格式化逻辑（便于单测，不依赖 Revit）。</summary>
    internal static class ExportNaming
    {
        /// <summary>三角化精度文件名/显示段（null=default）</summary>
        internal static string TriSlug(double? triangulateLod)
        {
            return triangulateLod.HasValue
                ? triangulateLod.Value.ToString("0.00", CultureInfo.InvariantCulture)
                : "default";
        }

        /// <summary>持久化字符串 → 规范 detail 段（非法值回退 fine）</summary>
        internal static string NormalizeDetailSlug(string slug)
        {
            if (slug == "coarse") return "coarse";
            if (slug == "medium") return "medium";
            return "fine";
        }
    }
}
