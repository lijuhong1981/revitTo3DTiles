using System;

namespace RevitTo3DTiles.Extraction
{
    /// <summary>贴图尺寸 → 最近 2 的幂的纯数学逻辑（便于单测，不依赖 Revit）。</summary>
    internal static class TextureSizeMath
    {
        internal static bool IsPowerOfTwo(int n)
        {
            return n > 0 && (n & (n - 1)) == 0;
        }

        /// <summary>最近的 2 次幂（≥1），如 600→512、800→1024</summary>
        internal static int NearestPowerOfTwo(int n)
        {
            return (int)Math.Max(1, Math.Pow(2, Math.Round(Math.Log(n, 2))));
        }
    }
}
