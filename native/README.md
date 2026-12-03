# DracoWrapper.dll

`revitTo3DTiles` 的 Draco 编码原生包装（C++），由 `src/RevitTo3DTiles/Native/DracoEncoder.cs`
通过 P/Invoke 调用，为 glTF 的 `KHR_draco_mesh_compression` 生成 `.drc` 字节流。

## 文件

| 文件 | 说明 |
|---|---|
| `DracoWrapper.cpp` | 唯一导出函数 `DracoEncodeMesh` |
| `CMakeLists.txt` | 构建脚本：静态链接 draco、静态 CRT（/MT）、x64 |
| `DracoWrapper.dll` | 已提交的 x64 构建产物（部署用） |
| `test-wrapper.ps1` | 冒烟测试（编码一个 2 三角形网格并检查 magic） |

## 构建

Draco 源码不随仓库提供（`.gitignore` 忽略 `native/draco`、`native/build`）。
建议固定一个 Draco tag，检出到 `native/draco` 后再构建：

```bash
git clone --depth 1 --branch <draco-tag> https://github.com/google/draco native/draco
cmake -S native -B native/build -G "Visual Studio 16 2019" -A x64
cmake --build native/build --config Release --target DracoWrapper
powershell -File native/test-wrapper.ps1 -DllPath native/build/Release/DracoWrapper.dll
```

产物路径：`native/build/Release/DracoWrapper.dll`，复制回 `native/DracoWrapper.dll` 即可。

## 已提交产物

| 属性 | 值 |
|---|---|
| 大小 | 487,936 字节 |
| SHA-256 | `12895BC3A83CEE5B9ABFB31E3F8ACDDFB3489BCADBF24B6A0B672013A25F6250` |
| 构建时间 | 2026-09-30 |

> 修改 `DracoWrapper.cpp` 或更换 Draco 版本后，请重建 DLL 并同步更新上表，
> 避免二进制与源码漂移。部署时把 DLL 放在 `RevitTo3DTiles.dll` 同目录。

## 量化参数

位置 16bit、法线 10bit、UV 14bit、压缩等级 7（见 `DracoEncoder.cs` 注释），
与 modelTo3DTiles 的实践保持一致。
