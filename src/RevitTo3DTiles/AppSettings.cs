using System;
using System.IO;
using Newtonsoft.Json;

namespace RevitTo3DTiles
{
    /// <summary>
    /// 插件级持久化设置：跨 Revit 会话保存导出配置（输出目录、范围、精度、格式、元数据、贴图分离、3D Tiles 转换项），
    /// 存到 %APPDATA%\revitTo3DTiles\settings.json，下次打开导出弹窗时自动回填上次的选择。
    /// </summary>
    public static class AppSettings
    {
        private static readonly string SettingsFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "revitTo3DTiles", "settings.json");

        /// <summary>导出配置。</summary>
        public class Settings
        {
            public string LastOutputDirectory { get; set; }
            public int Scope { get; set; } = 1;                 // 0=全模型 1=视图可见 2=选中构件
            public string DetailLevel { get; set; } = "fine";   // coarse / medium / fine
            public bool UseCustomTriangulate { get; set; }      // 勾选 = 用自定义三角化精度
            public double TriangulateLod { get; set; } = 1.0;   // 0~1
            public bool Binary { get; set; }                    // true = .glb
            public bool ExportMetadata { get; set; }
            public bool SeparateTextures { get; set; } = true;
            public bool NormalizeTextures { get; set; } = true;  // 非 2 的幂 PNG/JPEG 重采样到最近 2 的幂
            public bool DracoEnabled { get; set; }                // glTF 输出 Draco 几何压缩（需查看器支持解码）

            // —— 3D Tiles 导出专属（与 glTF 弹窗互不干扰）——
            public string TilesLastOutputDirectory { get; set; }   // 输出路径（基础目录，最终目录 = 路径\目录名）
            public bool TilesExportMetadata { get; set; } = true;   // BIM 属性写入瓦片属性表（--md）
            public bool TilesUseGeolocation { get; set; } = true;   // 使用项目地理位置（-lla）
            public double TilesLongitude { get; set; }              // 手改后持久化的覆盖值（度）
            public double TilesLatitude { get; set; }
            public double TilesAltitude { get; set; }               // 米
            public bool TilesClampToGround { get; set; } = false;   // 自动贴地（--ctg）
            public bool TilesRotateToNorth { get; set; } = true;    // 旋转到正北（-r，项目正北角自动读取）
            public double TilesTileSizeMb { get; set; } = 10;       // 单瓦片容量 MB（--ts）
            public bool TilesDracoCompression { get; set; } = true; // Draco 几何压缩（-d）
            public bool TilesTextureAtlas { get; set; } = true;     // 纹理图集合并（--ta）
        }

        private static Settings _cached;

        /// <summary>读取上次的导出配置；无记录或读取失败时返回默认配置。</summary>
        public static Settings Load()
        {
            if (_cached != null)
                return _cached;

            var settings = new Settings();
            try
            {
                if (File.Exists(SettingsFile))
                {
                    var data = JsonConvert.DeserializeObject<Settings>(File.ReadAllText(SettingsFile));
                    if (data != null)
                        settings = data;
                }
            }
            catch
            {
                settings = new Settings();
            }
            _cached = settings;
            return settings;
        }

        /// <summary>保存导出配置（失败不影响导出主流程）。</summary>
        public static void Save(Settings settings)
        {
            if (settings == null)
                return;

            _cached = settings;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile));
                // 原子写：先写临时文件再替换，避免进程中断留下半截 JSON（Load 会回退默认值）
                string tempFile = SettingsFile + ".tmp";
                File.WriteAllText(tempFile,
                    JsonConvert.SerializeObject(settings, Formatting.Indented));
                if (File.Exists(SettingsFile))
                    File.Replace(tempFile, SettingsFile, null);
                else
                    File.Move(tempFile, SettingsFile);
            }
            catch
            {
                // 忽略：设置文件写入失败不应阻断导出。
            }
        }
    }
}
