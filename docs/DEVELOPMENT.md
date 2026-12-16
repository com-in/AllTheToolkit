# Tool development / 工具开发

## Catalog / 工具目录

The Windows shell exposes 600 cards: 48 purpose-built WinUI pages and 552 data-driven utilities. One workflow is one entry. Directions, units, presets and alternate IDs do not count separately. See the [runtime-generated index](TOOLS.md).

Windows 主界面包含 600 个入口，其中 48 个使用专用 WinUI 页面，552 个由工具定义驱动。同一任务的转换方向、单位、预设和历史 ID 不另计数。[完整目录](TOOLS.md)来自实际运行的应用。

- `AllTheToolkit.Core/Tools/Catalog/Modules.cs` registers domain modules explicitly. No reflection or file scanning is required.
  `Modules.cs` 显式注册各领域模块，不需要反射或扫描目录。
- `ToolSet.cs` owns template construction, argument counts and input/output limits. `Values.cs` centralizes finite numbers, integer ranges, invariant decimal parsing and bilingual validation errors.
  `ToolSet.cs` 负责界面模板、参数数量与输入输出限制；`Values.cs` 统一有限数、整数范围、小数点解析及双语校验错误。
- `DynamicToolCatalog.Converters.cs` assembles the existing builders and new modules, rejecting duplicate IDs and incomplete delegates. `ToolRegistry.cs` adds native pages and indexes both languages for search.
  `DynamicToolCatalog.Converters.cs` 汇总既有工具和新模块，拒绝重复 ID 或缺失的处理函数；`ToolRegistry.cs` 再加入原生页面并建立双语搜索索引。
- `ToolIds.cs` maps former IDs to live entries. Existing favorites and recents normalize on load without writing settings until the user next changes them.
  `ToolIds.cs` 记录历史 ID 与当前入口的映射。收藏和最近使用记录加载时在内存中归并，用户下次修改设置时才写回。
- `ToolJsonContext.cs` supplies compile-time metadata for JSON shapes used in trimmed builds. Use `JsonNode` or a registered shape rather than relying on reflection.
  `ToolJsonContext.cs` 提供裁剪发布所需的编译期 JSON 元数据。优先使用已注册类型或 `JsonNode`，避免依赖运行时反射。

## Add an operation / 新增工具

1. Select an existing subject in `AllTheToolkit.Core/Tools/Catalog/` or add a domain class and register it in `Modules.Register`. Keep the ID stable, lowercase and hyphenated. If a preset or reverse direction is sufficient, extend the existing card instead.
   选择现有领域模块，或新建领域类并在 `Modules.Register` 注册。使用稳定的小写短横线 ID；若只是新预设或反向转换，请扩展原有入口。
2. Choose `Text`, `Pair`, `Codec` or `Formula`. Supply both names and descriptions, units, constraints and a runnable example. Formula argument order matches the visible field order. The following is an excerpt, not another entry to register.
   从上述模板中选择一种，提供中英文名称和说明、单位、输入约束及可执行示例。公式形参顺序与界面字段顺序一致。下面摘自现有工具，不要重复注册。

```csharp
tools.Formula("audio-latency", "Buffer latency", "声卡缓冲延迟",
    "One buffer, round trip and audio callbacks per second",
    "不含驱动附加时间的单程、往返延迟和每秒回调数",
    Whole("Buffer frames", "缓冲帧数", 256),
    Pos("Sample rate (Hz)", "采样率 (Hz)", 48000),
    (n, rate) => Report(
        ("One-way / 单程 (ms)", 1000 * n / rate),
        ("Round trip / 往返 (ms)", 2000 * n / rate),
        ("Callbacks/s / 每秒回调", rate / n)));
```

3. Keep computation local and deterministic where possible. Text handlers recalculate on every edit. Check dimensions and expansion cost before allocating buffers. The new templates cap each text input at 65,536 UTF-16 code units and generated text at 524,288. Individual tools may impose tighter bounds.
   尽量让计算保持本地、可重复。文本框每次编辑都会重新计算，分配内存前先检查数据规模及膨胀成本。新模板每个输入框上限为 65,536 个 UTF-16 编码单元，输出上限为 524,288；具体算法可另设更小的上限。
4. Use a native page for media handling, file selection or multi-step UI. Add its route in `AllTheToolkit.WinUI/Services/ToolRegistry.cs` and translations in `Localization/Strings.cs`. A new category also needs a matching navigation tag in `MainPage.xaml`.
   音视频、文件选择和多步操作宜使用原生页面。请同时添加路由和双语资源；新增类别还需在 `MainPage.xaml` 注册对应导航标签。
5. Add an independent expected value and a failure case to `AllTheToolkit.Tests/CatalogRegression.cs`. Only update the two count assertions when a distinct workflow is genuinely added or removed. Regenerate the index after the WinUI check.
   在 `CatalogRegression.cs` 添加独立的预期结果及异常输入测试。只有真实增减工作流时才调整两处数量断言。完成界面自检后重新生成目录。

## Verify on Windows / Windows 验证

Use the .NET 10 SDK (or a compatible newer SDK), Windows SDK and WinUI tooling. The first restore may need NuGet. Run these commands at the checkout root in PowerShell.

需安装 .NET 10 SDK（或兼容的新版本）、Windows SDK 和 WinUI 开发工具。首次还原可能需要访问 NuGet。请在项目根目录的 PowerShell 中运行：

```powershell
dotnet restore AllTheToolkit.slnx -p:Platform=x64
dotnet run --project AllTheToolkit.Tests
dotnet build AllTheToolkit.slnx -c Debug -p:Platform=x64
dotnet build AllTheToolkit.slnx -c Release -p:Platform=x64
$bin = ".\AllTheToolkit.WinUI\bin\x64\Debug\net10.0-windows10.0.26100.0\win-x64"
$check = Start-Process "$bin\AllTheToolkit.WinUI.exe" -ArgumentList "--verify-tools" -WindowStyle Hidden -PassThru -Wait
Get-Content "$bin\verify-tools.log" -Encoding UTF8
if ($check.ExitCode -ne 0 -or (Get-Content "$bin\verify-tools.log" -Tail 1) -ne "PASS") { throw "WinUI verification failed" }
Copy-Item "$bin\tool-catalog.md" ".\docs\TOOLS.md"
```

The test executable runs every dynamic example plus independent checks; it returns a non-zero status on failure. The Debug-only `--verify-tools` mode drives the actual compiled shell and frame in Chinese and English. It checks pagination, categories, both search languages, old aliases, every dynamic result control and the custom-radix editor. It also opens 47 native pages without pressing file, network, clipboard or media-operation buttons. The network-info route is validated without collecting host adapter details. The report and catalog are written beside the Debug executable, not to the user's settings.

控制台测试执行全部动态工具示例及独立断言，失败时返回非零退出码。仅 Debug 支持 `--verify-tools`；它使用编译后的主界面和 Frame，分别在中英文环境检查分页、分类、搜索、历史别名、所有动态结果控件和自定义进制编辑器。同时尝试打开 47 个原生页面，不点击涉及文件、网络、剪贴板或音视频处理的按钮。网络信息页只验证路由，不读取本机网卡信息。测试报告和目录输出在调试程序旁，不写入用户设置。
