using System;
using System.Drawing;
using System.Windows.Forms;

// 复现 revitTo3DTiles 3D Tiles 弹窗底部区块（正北行→按钮）的精确布局，
// 用不同字号模拟高 DPI 下 AutoSize 控件的实际行高，DrawToBitmap 检查遮挡。
// v2：转换优化勾选框改 AutoSize=false + 显式宽高（同弹窗单选按钮的确定性方案）。
static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        float fontPt = float.Parse(args[0]);   // 模拟 DPI：9pt=100% 13.5pt=150% 18pt=200% 22pt=250%
        string outPng = args[1];

        var form = new Form();
        form.Text = "导出 3D Tiles 设置";
        form.ClientSize = new Size(1100, 906);
        form.FormBorderStyle = FormBorderStyle.FixedDialog;
        form.Font = new Font("Microsoft YaHei UI", fontPt, FontStyle.Regular);
        form.AutoScaleMode = AutoScaleMode.None;

        // ---- 正北行（502，AutoSize——与弹窗其余勾选行一致） ----
        var northCheck = new CheckBox
        {
            Text = "旋转到正北（项目正北角 15.3°，自动读取）",
            Left = 12, Top = 502, AutoSize = true,
            BackColor = Color.Transparent
        };

        // ---- 单瓦片容量行（546/552，Box 显式 Height=32） ----
        var tileSizeLabel = new Label { Text = "单瓦片容量(MB):", Left = 12, Top = 552, Width = 132, Height = 30 };
        var tileSizeBox = new TextBox { Left = 152, Top = 546, Width = 80, Height = 32, Text = "10" };
        var tileSizeHint = new Label { Text = "默认 10；调大 = 瓦片更少更整，调小 = 加载粒度更细", Left = 250, Top = 552, Width = 760, Height = 30 };

        // ---- 转换优化行（606/612，勾选框显式 32 高，面板 40 高） ----
        var convertLabel = new Label { Text = "转换优化:", Left = 12, Top = 612, Width = 120, Height = 30 };
        var dracoCheck = new CheckBox { Text = "Draco 几何压缩（体积更小）", AutoSize = false, Width = 360, Height = 32, BackColor = Color.Transparent };
        var atlasCheck = new CheckBox { Text = "纹理图集（合并贴图，减少 draw call）", AutoSize = false, Width = 520, Height = 32, BackColor = Color.Transparent };
        var convertPanel = new FlowLayoutPanel
        {
            Left = 140, Top = 606, Width = 940, Height = 40,
            FlowDirection = FlowDirection.LeftToRight, WrapContents = false
        };
        convertPanel.Controls.Add(dracoCheck);
        convertPanel.Controls.Add(atlasCheck);

        // ---- 贴地（656） ----
        var clampCheck = new CheckBox
        {
            Text = "自动贴地（忽略海拔，模型底面落在地表）",
            Left = 12, Top = 656, Width = 880, AutoSize = true,
            BackColor = Color.Transparent
        };

        // ---- 输出路径（700/728） ----
        var dirLabel = new Label { Text = "输出路径:", Left = 12, Top = 700, Width = 160, Height = 30 };
        var dirBox = new TextBox { Left = 12, Top = 728, Width = 920, Height = 32, Text = @"C:\Users\demo\Desktop", ReadOnly = true };
        var browseButton = new Button { Text = "浏览...", Left = 948, Top = 726, Width = 140, Height = 38 };

        // ---- 输出目录名（772/800） ----
        var folderNameLabel = new Label { Text = "输出目录名:", Left = 12, Top = 772, Width = 160, Height = 30 };
        var folderNameBox = new TextBox { Left = 12, Top = 800, Width = 920, Height = 32, Text = "项目_fine_1.00_3dtiles" };

        var okButton = new Button { Text = "导出", Left = 828, Top = 852, Width = 120, Height = 42 };
        var cancelButton = new Button { Text = "取消", Left = 960, Top = 852, Width = 120, Height = 42 };

        // 与真实代码相同的添加顺序（决定 z-order）
        form.Controls.Add(northCheck);
        form.Controls.Add(tileSizeLabel);
        form.Controls.Add(tileSizeBox);
        form.Controls.Add(tileSizeHint);
        form.Controls.Add(convertLabel);
        form.Controls.Add(convertPanel);
        form.Controls.Add(clampCheck);
        form.Controls.Add(dirLabel);
        form.Controls.Add(dirBox);
        form.Controls.Add(browseButton);
        form.Controls.Add(folderNameLabel);
        form.Controls.Add(folderNameBox);
        form.Controls.Add(okButton);
        form.Controls.Add(cancelButton);

        // 诊断输出：各控件实际渲染边界
        form.PerformLayout();
        Console.WriteLine("fontPt=" + fontPt);
        Console.WriteLine("northCheck:      502 -> " + (northCheck.Top + northCheck.Height) + " (h=" + northCheck.Height + ")");
        Console.WriteLine("tileSizeBox:     546 -> " + (tileSizeBox.Top + tileSizeBox.Height) + " (h=" + tileSizeBox.Height + ")");
        Console.WriteLine("tileSizeHint:    552 -> " + (tileSizeHint.Top + tileSizeHint.Height) + " (h=" + tileSizeHint.Height + ")");
        Console.WriteLine("convertPanel:    606 -> " + (convertPanel.Top + convertPanel.Height) + " (h=" + convertPanel.Height + ")");
        Console.WriteLine("  dracoCheck:  h=" + dracoCheck.Height + " atlasCheck: h=" + atlasCheck.Height);
        Console.WriteLine("clampCheck:      656 -> " + (clampCheck.Top + clampCheck.Height) + " (h=" + clampCheck.Height + ")");
        Console.WriteLine("dirBox:          728 -> " + (dirBox.Top + dirBox.Height));
        Console.WriteLine("folderNameBox:   800 -> " + (folderNameBox.Top + folderNameBox.Height));

        using (var bmp = new Bitmap(1100, 906))
        {
            form.DrawToBitmap(bmp, new Rectangle(0, 0, 1100, 906));
            bmp.Save(outPng, System.Drawing.Imaging.ImageFormat.Png);
        }
        Console.WriteLine("saved " + outPng);
    }
}
