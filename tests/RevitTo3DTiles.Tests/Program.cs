using System;
using RevitTo3DTiles.Commands;
using RevitTo3DTiles.Extraction;
using RevitTo3DTiles.Pipeline;

namespace RevitTo3DTiles.Tests
{
    /// <summary>
    /// 轻量单元测试：只验证纯逻辑（字符串/数值/参数拼装），不加载 RevitAPI，可在无 Revit 的机器上运行。
    /// 运行：tests\RevitTo3DTiles.Tests\bin\Release\RevitTo3DTiles.Tests.exe
    /// 退出码 0=全部通过，1=有失败。
    /// </summary>
    internal static class Program
    {
        private static int _passed;
        private static int _failed;

        private static void Check(string name, bool ok, string detail = null)
        {
            if (ok)
            {
                _passed++;
                Console.WriteLine("[PASS] " + name);
            }
            else
            {
                _failed++;
                Console.WriteLine("[FAIL] " + name + (detail != null ? " :: " + detail : ""));
            }
        }

        private static void Equal<T>(string name, T expected, T actual)
        {
            Check(name, Equals(expected, actual), "expected=" + expected + " actual=" + actual);
        }

        private static int Main()
        {
            // ---- Windows 参数转义 ----
            Equal("quote path with space", "\"C:\\a b\\model.glb\"",
                ConversionArguments.Quote("C:\\a b\\model.glb"));
            Equal("quote path without space", "\"C:\\a\\model.glb\"",
                ConversionArguments.Quote("C:\\a\\model.glb"));
            Equal("quote trailing backslash", "\"C:\\a b\\\\\"",
                ConversionArguments.Quote("C:\\a b\\"));
            Equal("quote embedded quote", "\"a\\\"b\"",
                ConversionArguments.Quote("a\"b"));
            Equal("quote null", "\"\"", ConversionArguments.Quote(null));

            // ---- 转换器参数拼装 ----
            string args = ConversionArguments.Build(
                "C:\\in.glb", null, "C:\\out", null, false, 10, 42.85, true, true);
            Check("args input/output", args.Contains("-i \"C:\\in.glb\"") && args.Contains("-o \"C:\\out\""), args);
            Check("args no metadata", !args.Contains("--md"), args);
            Check("args clamp off", args.Contains("--no-ctg"), args);
            Check("args split material", args.Contains("-s material"), args);
            Check("args tile size", args.Contains("--ts 10"), args);
            Check("args rotation", args.Contains("-r \"0,42.85,0\""), args);
            Check("args draco+atlas", args.Contains(" -d") && args.Contains(" --ta"), args);

            string args2 = ConversionArguments.Build(
                "C:\\in.glb", "C:\\in.metadata", "C:\\out", "1,2,3", true, null, null, false, false);
            Check("args md/lla/ctg",
                args2.Contains("--md \"C:\\in.metadata\"") && args2.Contains("--lla \"1,2,3\"") && args2.Contains("--ctg"),
                args2);
            Check("args no draco/atlas", args2.Contains("--no-d") && args2.Contains("--no-ta"), args2);

            // ---- 地理参数格式（不变文化、6 位小数） ----
            Equal("lla format", "116.432999,39.916,18.5",
                GeoLocationFormat.ToLngLatAlt(116.432999, 39.916, 18.5));

            // ---- 命名/精度段 ----
            Equal("normalize coarse", "coarse", ExportNaming.NormalizeDetailSlug("coarse"));
            Equal("normalize medium", "medium", ExportNaming.NormalizeDetailSlug("medium"));
            Equal("normalize unknown -> fine", "fine", ExportNaming.NormalizeDetailSlug("whatever"));
            Equal("tri slug", "0.50", ExportNaming.TriSlug(0.5));
            Equal("tri slug default", "default", ExportNaming.TriSlug(null));

            // ---- 贴图尺寸（2 的幂归一化） ----
            Check("pot 1", TextureSizeMath.IsPowerOfTwo(1));
            Check("pot 256", TextureSizeMath.IsPowerOfTwo(256));
            Check("pot 2048", TextureSizeMath.IsPowerOfTwo(2048));
            Check("not pot 3", !TextureSizeMath.IsPowerOfTwo(3));
            Check("not pot 0", !TextureSizeMath.IsPowerOfTwo(0));
            Equal("nearest 600", 512, TextureSizeMath.NearestPowerOfTwo(600));
            Equal("nearest 800", 1024, TextureSizeMath.NearestPowerOfTwo(800));
            Equal("nearest 219", 256, TextureSizeMath.NearestPowerOfTwo(219));
            Equal("nearest 106", 128, TextureSizeMath.NearestPowerOfTwo(106));
            Equal("nearest 1", 1, TextureSizeMath.NearestPowerOfTwo(1));

            Console.WriteLine();
            Console.WriteLine(_failed == 0
                ? string.Format("ALL PASSED ({0})", _passed)
                : string.Format("FAILED: {0} passed, {1} failed", _passed, _failed));
            return _failed == 0 ? 0 : 1;
        }
    }
}
