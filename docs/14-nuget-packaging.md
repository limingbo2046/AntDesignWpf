# NuGet 打包与发布

> 代号：`AntDesignWpf`　版本：`1.0.1`　目标框架：`net9.0-windows`
> 产物：`artifacts/nuget/AntDesignWpf.1.0.1.nupkg` + `AntDesignWpf.1.0.1.snupkg`

## 1. 图标

| 阶段 | 说明 |
| --- | --- |
| 原始素材 | 用户提供的黑白线稿橙子（1440×1440，WebP 实为 `.png` 扩展名，右下角带「豆包 AI 生成」水印） |
| 解码 | `ffmpeg -i icon-source.webp icon-full.png`（System.Drawing 不支持 WebP） |
| 裁切 | 取 `150,230,1120,1120` 的正方形区域，去掉水印与多余留白 |
| 输出 | `src/AntDesign.Wpf/Assets/icon.png`（256×256，包图标）、`icon.ico`（16/24/32/48/64/128/256 七档，PNG 压缩帧） |

产物位置：

- NuGet 包图标：`icon.png`（打包时置于包根目录，`<PackageIcon>icon.png</PackageIcon>`）
- 应用图标：`src/AntDesign.Wpf.Gallery/Assets/icon.ico`（Gallery `<ApplicationIcon>`，exe / 任务栏 / 标题栏图标）
- Gallery 总览页 Hero 展示：`Assets/icon.png`（68×68 圆角容器）

![图标](images/14-icon.png)

![Gallery Hero](images/14-gallery-hero.png)

重新生成图标的脚本（PowerShell + System.Drawing）：

```powershell
ffmpeg -y -loglevel error -i src\AntDesign.Wpf\Assets\icon-source.webp temp\icon-full.png
# 裁切 + 缩放 256，生成 ICO 的 7 个尺寸并组装（见 temp\make_icon.ps1）
```

## 2. 包元数据（`src/AntDesign.Wpf/AntDesign.Wpf.csproj`）

```xml
<PackageId>AntDesignWpf</PackageId>
<Version>1.0.1</Version>
<Title>Ant Design for WPF</Title>
<Authors>limin</Authors>
<Description>中英双语描述</Description>
<PackageTags>wpf;antdesign;ant-design;ui;controls;components;charts;net9.0-windows;dotnet</PackageTags>
<PackageLicenseExpression>MIT</PackageLicenseExpression>
<PackageIcon>icon.png</PackageIcon>
<PackageReadmeFile>README.md</PackageReadmeFile>
<PackageReleaseNotes>1.0.0 变更摘要</PackageReleaseNotes>
<IncludeSymbols>true</IncludeSymbols>
<SymbolPackageFormat>snupkg</SymbolPackageFormat>
<GenerateDocumentationFile>true</GenerateDocumentationFile>
```

打包资源：

```xml
<None Update="Assets\icon.png"><Pack>true</Pack><PackagePath>icon.png</PackagePath></None>
<None Include="..\..\LICENSE" Pack="true" PackagePath="" />
<None Include="..\..\nuget\README.nuget.md" Pack="true" PackagePath="README.md" />
```

> 注意：`PackagePath="\"` 在本工程会触发 `NU5046 包中不存在图标文件`，必须写成具体文件名或空串；`Update` 的 `PackagePath` 也要用元素形式（属性形式在本 SDK 下未生效）。

## 3. 打包

```powershell
dotnet pack src\AntDesign.Wpf\AntDesign.Wpf.csproj -c Release -o artifacts\nuget
```

包内容（`AntDesignWpf.1.0.1.nupkg`，约 726 KB）：

```
icon.png                                  95 KB   ← 包图标
README.md                                  4 KB   ← 包说明（nuget/README.nuget.md）
LICENSE                                    1 KB
lib/net9.0-windows7.0/AntDesign.Wpf.dll   1.6 MB
lib/net9.0-windows7.0/AntDesign.Wpf.xml  359 KB   ← 中英双语 XML 注释
AntDesign.Wpf.nuspec
```

## 4. 校验（已实测通过）

1. **本地源安装**：`temp/nuget-test` 工程 `nuget.config` 指向 `artifacts/nuget`，`PackageReference Include="AntDesign.Wpf" Version="1.0.0"`。
2. **编译**：`dotnet build -p:RestorePackagesPath=temp\nuget-pkgs` → 成功（主题 pack URI、Tag / Progress / Alert / LineChart 全部解析）。
3. **运行**：exe 启动无异常（主题字典从包内 `Theme/AntDesignTheme.Light.xaml` 正确加载）。
4. **文档**：包内 `AntDesign.Wpf.xml` 含 `F:AntDesign.Wpf.TagColor.Processing` 等条目，验证注释随包分发。

同版本号重复打包时，消费端要清缓存或换 `RestorePackagesPath`，否则会命中 `~/.nuget/packages` 的旧包。

## 5. 发布到 nuget.org

```powershell
# 1) 在 nuget.org 生成 API Key（Scope: Push new packages and package versions）
dotnet nuget push artifacts\nuget\AntDesignWpf.1.0.1.nupkg `
  --api-key $env:NUGET_API_KEY `
  --source https://api.nuget.org/v3/index.json
```

符号包可一并推送（`.snupkg`，nuget.org 自动接收）。

包 ID 可用性已核对：`antdesignwpf` 在 nuget.org 上可用（未被占用），现已用于正式发布。

## 6. 版本迭代清单

1. 改 `Version`（语义化：修 bug 打 patch，加控件打 minor，破坏性改动打 major）。
2. 更新 `PackageReleaseNotes`。
3. `dotnet pack` → 本地源回归 → `dotnet nuget push`。
4. nuget.org 上包一旦发布不可覆盖同版本号，只能发新版本。

## 7. 发布记录与两个坑

已发布：<https://www.nuget.org/packages/AntDesignWpf>

| 版本 | 内容 | 时间 |
| --- | --- | --- |
| 1.0.0 | 首版：114 控件、25 类图表、双语 XML 注释、包图标 | 2026-12-17 |
| 1.0.1 | 修正包说明里的安装命令（原写成 `AntDesign.Wpf`） | 2026-12-17 |

**坑 1：`AntDesign.Wpf` 推不上去（409）**

```
This package ID has been reserved ... reserved prefix
```

Ant Design 官方在 nuget.org 预留了 `AntDesign.` 前缀，任何 `AntDesign.*` 形式的新包都只能由该前缀所有者发布，因此改用无点号的 `AntDesignWpf`。

**坑 2：API Key 的 Glob pattern 限定了前缀（403）**

```
The specified API key is invalid, has expired, or does not have permission to access the specified package.
```

`dotnet nuget push` 的 401 表示 Key 无效/过期，**403 表示 Key 有效但 Glob 不覆盖该包 ID**。到 nuget.org → API Keys 把 Glob pattern 改成 `*`、Scopes 勾选 *Push new packages and package versions* 后即可。

**装包验证**

```powershell
dotnet add package AntDesignWpf --version 1.0.1
```

已实测：从 nuget.org 还原 `AntDesignWpf 1.0.1` 成功，落到 `~/.nuget/packages/antdesignwpf/1.0.1/lib/net9.0-windows7.0/AntDesign.Wpf.dll`。




## 8. GitHub 仓库与代码推送

仓库：<https://github.com/limingbo2046/AntDesignWpf>（公开，MIT）

| 内容 | 说明 |
| --- | --- |
| 分支 | `main`，tag `v1.0.1` / `v1.0.2` |
| 入库范围 | 395 个文件 / 约 32 MB：`src/`（库 + Gallery）、`docs/`（14 篇文档 + 100 余张截图）、`README.md`、`LICENSE`、`nuget/`、`.gitignore` |
| 排除 | `temp/`（934 MB 校验工程与备份）、`bin/`、`obj/`、`artifacts/`、`*.nupkg` |

**这台机器 `github.com:443` 不通**（`api.github.com:443`、`github.com:22`、`ssh.github.com:443` 均通），所以 `git push` 必然失败，改为走 **Git Data API** 推送：

```text
POST /git/blobs        逐文件上传（395 次）
POST /git/trees        建树（首次用全量，后续用 base_tree 增量）
POST /git/commits      提交（parents 指向远端 HEAD）
PATCH /git/refs/heads/main   移动分支
POST /git/refs         refs/tags/vX.Y.Z
```

脚本：`temp/push_via_api.ps1`（全量）、`temp/push_delta.ps1`（增量）。

> 若以后想恢复标准 `git push`：让 `github.com:443` 可访问（代理），或给 Token 加 **Git SSH keys: Read and write** 把本机 `id_rsa.pub` 注册后走 `ssh.github.com:443`。

## 9. 包版本与仓库对应

| 包版本 | 变更 | 备注 |
| --- | --- | --- |
| 1.0.0 | 首版 | 包说明里安装命令写错成 `AntDesign.Wpf` |
| 1.0.1 | 修正安装命令 | tag `v1.0.1` |
| 1.0.2 | 加 `RepositoryUrl`、包内 5 张截图 | 截图用相对路径，页面不显示 |
| 1.0.4 | 截图改用白名单域 `cdn.jsdelivr.net` | 页面 6 张图正常渲染 |
| 1.0.5 | 截图下补 5 条直链 | tag `v1.0.5` |
| 1.0.6 | 加 `PackageProjectUrl`；修正图标数（996）与类型数（165 类 / 1298 属性） | 双向关联建立 |
| 1.0.7 | 包说明加 NuGet 版本 / 下载量 / 源码 / 许可徽章 | tag `v1.0.7`，GitHub Release 附 nupkg |
| 1.1.0 | Roadmap 四项落地：虚拟化 Table、RTL/紧凑模式、无障碍 peer、面量地图；控件 115、公共类 168、属性 1315 | tag `v1.1.0`，GitHub Release 附 nupkg |
| 1.1.1 | 虚拟化表格改为按行滚动（ScrollUnit=Item）；补充十万行实测数据与用法文档 | tag `v1.1.1`，Release id 486254870 |

## 10. 坑：NuGet 页面图片只认白名单域

nuget.org 出于安全/隐私，只渲染**白名单域名**的图片，其他域名（含相对路径）会被渲染成 `<img src="">`，即空图占位——包说明看起来「有图但显示不出来」。允许的域名见 Microsoft Learn《Package readme on NuGet.org》，常用的有：

`cdn.jsdelivr.net`、`raw.githubusercontent.com`、`media.githubusercontent.com`、`user-images.githubusercontent.com`、`camo.githubusercontent.com`、`img.shields.io`、`badgen.net`、`dev.azure.com`、`codecov.io`

所以包内截图不要用相对路径（`docs/images/x.png`），也不要用 `gcore.jsdelivr.net`（不是白名单），统一写成：

```text
https://cdn.jsdelivr.net/gh/<user>/<repo>@main/docs/images/<file>.png
```

另外两个相关事实：

- 本机 `raw.githubusercontent.com` 与 `cdn.jsdelivr.net` 的 TLS 握手会被拦（`gcore.jsdelivr.net` 可通），但**页面渲染由 NuGet 服务端决定**、图片由读者浏览器加载，因此不影响 nuget.org 上的显示。
- 用 `dotnet nuget delete` 下架旧版本需要 API key 具备 *Unlist* 权限；本项目 key 只有 Push，返回 403。要下架旧版本只能在 nuget.org 网页端手动 Unlist。

## 11. GitHub 与 NuGet 的双向关联

nuget.org 页面的右侧信息栏由 nuspec 元数据驱动，仓库页面的链接由 README 徽章与 Releases 提供：

| 方向 | 载体 | 值 |
| --- | --- | --- |
| NuGet → GitHub（源码） | `RepositoryUrl` + `RepositoryType` | `https://github.com/limingbo2046/AntDesignWpf`，页面显示「Source repository」 |
| NuGet → GitHub（项目主页） | `PackageProjectUrl` | 同上，页面显示「Project website」 |
| NuGet 页面 → 代码示例 | 包说明 `README.md` 的 Samples 段 | GitHub 链接 + 5 张截图 + 图片直链 |
| GitHub → NuGet（版本/下载量） | `img.shields.io/nuget/v` / `nuget/dt` 徽章 | 仓库 README 与包说明均带 |
| GitHub → NuGet（可下载包） | Release `v1.0.x` 附件 | `AntDesignWpf.1.0.x.nupkg` 直接挂在 Release 上 |

GitHub Release 通过 Git Data API + `uploads.github.com` 创建（本机 `github.com:443` 不通，但 `api.github.com`、`uploads.github.com` 通，附件上传可用）：`temp/create_release.ps1`。

> 仓库描述 / 主页 / Topics 属于仓库设置，需要 Token 具备 **Administration** 权限；当前 Token 只有 Contents，`PATCH /repos/{owner}/{repo}` 返回 403，这三项在网页端设置。




