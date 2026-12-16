#if DEBUG
using AllTheToolkit.Core.Tools;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Pages.Converters;
using AllTheToolkit.WinUI.Pages.Dynamic;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit
{
    public partial class App
    {
        // Generate the human-readable index from the same rows the app actually navigates.
        // 工具索引直接取自应用的实际导航记录，避免另外维护一份计数来源。
        private static void ExportCatalog()
        {
            static string Cell(string text) => text.Replace("|", @"\|").ReplaceLineEndings(" ");
            var tools = ToolRegistry.All;
            using var writer = File.CreateText(Path.Combine(AppContext.BaseDirectory, "tool-catalog.md"));
            writer.NewLine = "\n";
            writer.WriteLine($"# AllTheToolkit · {tools.Count} tools / 工具索引");
            writer.WriteLine();
            writer.WriteLine("Generated from the Windows catalog. Search by ID or either title; aliases do not add entries.");
            writer.WriteLine("从 Windows 应用工具目录生成。可按 ID 或中英文名称搜索；旧名称和别名不重复计数。");
            foreach (var group in tools.GroupBy(x => x.Category).OrderBy(g => g.Key, StringComparer.Ordinal))
            {
                writer.WriteLine();
                var category = Strings.Table["Nav." + group.Key];
                writer.WriteLine($"## {category.En} / {category.Zh} ({group.Count()})");
                writer.WriteLine();
                writer.WriteLine("| ID | English | 中文 | UI / 界面 |");
                writer.WriteLine("|---|---|---|---|");
                foreach (var t in group.OrderBy(t => t.Id, StringComparer.Ordinal))
                {
                    var name = Strings.Table.GetValueOrDefault($"Tool.{t.Id}.Name");
                    string en = t.Spec?.NameEn ?? name.En;
                    string zh = t.Spec?.NameZh ?? name.Zh;
                    writer.WriteLine($"| {t.Id} | {Cell(en)} | {Cell(zh)} | {t.Spec?.Kind.ToString() ?? "Native"} |");
                }
            }
        }

        // A framework-hosted smoke test exercises the compiled XAML and actual Frame.
        // 通过应用自身的运行时测试已编译的 XAML 和真正的 Frame 导航。
        private async void VerifyTools()
        {
            try
            {
                using var log = File.CreateText(Path.Combine(AppContext.BaseDirectory, "verify-tools.log"));
                log.AutoFlush = true;
                try
                {
                    foreach (var language in new[] { Loc.Chinese, Loc.English })
                    {
                        Loc.Initialize(language);
                        log.WriteLine(language);
                        await new MainPage().VerifyShell(log);
                    }
                    ExportCatalog();
                    log.WriteLine("PASS");
                    Environment.ExitCode = 0;
                }
                catch (Exception ex)
                {
                    log.WriteLine(ex);
                    Environment.ExitCode = 1;
                }
            }
            finally
            {
                Exit();
            }
        }
    }

    public sealed partial class MainPage
    {
        private static void Check(bool condition, string reason)
        {
            if (!condition) throw new InvalidOperationException(reason);
        }

        internal async Task VerifyShell(TextWriter log)
        {
            var all = ToolRegistry.All;
            Check(all.Count == 600 && all.DistinctBy(t => t.Id).Count() == all.Count, "Catalog size / IDs");
            Check(all.DistinctBy(t => t.Name).Count() == all.Count, "Duplicate display name");
            var categories = RootNavigation.MenuItems.OfType<NavigationViewItem>().Select(x => x.Tag).OfType<string>().ToHashSet();
            ShowSection("Home");
            Check(_currentTools.Count == all.Count && _shownCount == PageSize, "Home page");
            while (_shownCount < _currentTools.Count)
                LoadMore_Click(LoadMoreButton, null!);
            Check(ToolsGrid.Items.Count == all.Count, "Home pagination");
            foreach (var group in all.GroupBy(t => t.Category))
            {
                Check(categories.Contains(group.Key), $"Unreachable category: {group.Key}");
                ShowSection(group.Key);
                Check(_currentTools.SequenceEqual(group), $"Category filter: {group.Key}");
                Check(Loc.Get("Nav." + group.Key) != "Nav." + group.Key, $"Category label: {group.Key}");
            }

            int rendered = 0, nativePages = 0;
            List<string> pageErrors = [];
            foreach (var tool in all)
            {
                Check(tool.PageType != null && !tool.PageType.IsAbstract && typeof(Page).IsAssignableFrom(tool.PageType), tool.Id);
                Check(!string.IsNullOrWhiteSpace(tool.Name) && !string.IsNullOrWhiteSpace(tool.Description)
                    && !tool.Name.StartsWith("Tool.") && !tool.Description.StartsWith("Tool."), "Localization: " + tool.Id);
                Check(ToolRegistry.Find(tool.Id) == tool && ToolRegistry.Search(tool.Name).Contains(tool), "Lookup: " + tool.Id);
                foreach (var alias in ToolIds.Aliases(tool.Id))
                    Check(ToolRegistry.Find(alias) == tool && ToolRegistry.Search(alias).Contains(tool), "Alias: " + alias);

                // NetworkInfo reads host adapters on construction, so validate its route only.
                // 网络信息页在构造时即读取本机网卡，因此只验证其路由，不收集设备信息。
                if (tool.Spec == null)
                {
                    if (tool.Id == "net-info") continue;
                    try
                    {
                        ShowInFrame(tool.PageType!);
                        Check(ToolFrame.Content?.GetType() == tool.PageType, "Page construction: " + tool.Id);
                        var page = (Page)ToolFrame.Content!;
                        if (tool.Id is "env-json" or "csv-json")
                            Check(page.FindName("OutputBox") is TextBox { Text.Length: > 0 }, "Native JSON output: " + tool.Id);
                        if (tool.Id == "color")
                            Check(page.FindName("HexInput") is TextBox { Text: "#0078D4" }, "Default RGB value");
                        nativePages++;
                    }
                    catch (Exception ex)
                    {
                        pageErrors.Add($"{tool.Id}: {ex.Message}");
                        log.WriteLine($"Page failure {tool.Id}: {ex}");
                    }
                    continue;
                }
                try
                {
                    ShowInFrame(tool.PageType!, tool.Spec);
                    if (ToolFrame.Content is not DynamicToolPage page)
                        throw new InvalidOperationException("Unexpected dynamic page");
                    page.VerifyOutput(tool);
                    Check(ToolFrame.BackStackDepth == 0, "Unexpected frame history");
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException("Failed: " + tool.Id, ex);
                }
                if (++rendered % 32 == 0)
                {
                    log.WriteLine($"Rendered {rendered} / {DynamicToolCatalog.All.Count}");
                    await Task.Delay(1);
                }
            }

            if (pageErrors.Count > 0)
                throw new InvalidOperationException(string.Join(Environment.NewLine, pageErrors));
            ShowSearchResults("math-base-any");
            Check(_currentTools.Any(x => x.Id == "number-base"), "Old base-converter search");
            ShowInFrame(typeof(NumberBasePage));
            if (ToolFrame.Content is not NumberBasePage converter)
                throw new InvalidOperationException("Missing base converter");
            converter.VerifyBaseChanges();
            log.WriteLine($"Registered: {all.Count}; dynamic examples: {rendered}; native routes: {all.Count-rendered}; native pages opened: {nativePages}; base conversion: PASS");
        }
    }
}

namespace AllTheToolkit.WinUI.Pages.Dynamic
{
    public sealed partial class DynamicToolPage
    {
        internal void VerifyOutput(ToolInfo tool)
        {
            var output = _spec?.Kind switch
            {
                DynamicToolKind.NumericConverter => NumToBox.Text,
                DynamicToolKind.FormulaCalculator => FormulaResultText.Text,
                DynamicToolKind.Generator => GenOutputBox.Text,
                DynamicToolKind.TwoTextInput => TwoOutputBox.Text,
                _ => TextOutputBox.Text
            };
            if (_spec != tool.Spec || TitleText.Text != tool.Name || DescText.Text != tool.Description
                || ErrorBar.IsOpen || string.IsNullOrWhiteSpace(output))
                throw new InvalidOperationException($"Unrendered result: {tool.Id} {ErrorBar.Message}");
        }
    }
}

namespace AllTheToolkit.WinUI.Pages.Converters
{
    public sealed partial class NumberBasePage
    {
        internal void VerifyBaseChanges()
        {
            DecBox.Text = "255";
            Synchronize(DecBox, 10);
            if (HexBox.Text != "FF" || BinBox.Text != "11111111" || CustomA.Text != "73")
                throw new InvalidOperationException("Binary/hex/base36 sync");
            RadixB.Value = 3;
            if (CustomB.Text != "100110" || ErrorBar.IsOpen)
                throw new InvalidOperationException("Custom base change");
            CustomB.Text = "-102";
            Synchronize(CustomB, 3);
            if (DecBox.Text != "-11" || HexBox.Text != "-B" || ErrorBar.IsOpen)
                throw new InvalidOperationException("Reverse custom base");
        }
    }
}
#endif
