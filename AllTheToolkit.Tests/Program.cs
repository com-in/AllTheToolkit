using System.Globalization;
using AllTheToolkit.Core.Tools;

// Keep this runner offline: each example exercises the same delegate the UI calls.
// 此测试无需在线服务；示例通过界面使用的同一委托运行。
var specs = DynamicToolCatalog.All;
Console.WriteLine($"{specs.Count} dynamic tools; {specs.DistinctBy(x => x.Id).Count()} distinct IDs.");
foreach (var category in specs.GroupBy(t => t.Category))
    Console.WriteLine($"{category.Key}: {category.Count()}");
var problems = new List<string>();
foreach (var spec in specs)
{
    try
    {
        string sample = spec.Kind switch
        {
            DynamicToolKind.TextTransform or DynamicToolKind.BidirectionalText => spec.TextFunc!(spec.DefaultInput),
            DynamicToolKind.TwoTextInput => spec.TwoTextFunc!(spec.DefaultInput, spec.DefaultInput2),
            DynamicToolKind.FormulaCalculator => spec.FormulaFunc!(spec.Fields!.Select(f => f.DefaultValue).ToArray()),
            DynamicToolKind.NumericConverter => spec.ForwardNumFunc!(double.Parse(spec.DefaultInput, CultureInfo.InvariantCulture)).ToString(CultureInfo.InvariantCulture),
            DynamicToolKind.Generator => spec.GenerateFunc!(),
            _ => throw new InvalidOperationException($"Unknown template: {spec.Kind}")
        };
        if (string.IsNullOrWhiteSpace(sample))
            problems.Add($"{spec.Id}: empty result");
        if (args.Contains("--list"))
            Console.WriteLine($"{spec.Id}: {spec.NameZh} / {spec.NameEn} = {sample.Split('\n')[0][..Math.Min(sample.Split('\n')[0].Length, 80)]}");
    }
    catch (Exception ex) { problems.Add($"{spec.Id}: {ex.Message}"); }
}
var assertions = CatalogRegression.Run(specs, problems);
Console.WriteLine($"{specs.Count} examples; {assertions} additional checks; {problems.Count} failures.");
foreach (var problem in problems) Console.Error.WriteLine(problem);
return problems.Count == 0 ? 0 : 1;
