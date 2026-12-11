using System.Diagnostics;
using System.Reflection;

namespace CSharpCases.Core;

/// <summary>
/// 反射发现并分发所有题目类。新增题目只需在 Cases/ 下加一个文件，
/// 本类与测试代码都不用改（见 <see cref="CaseContract"/> 的约定）。
/// </summary>
public static class CaseRunner
{
    private static readonly Lazy<IReadOnlyList<CaseInfo>> _all = new(Discover);

    public static IReadOnlyList<CaseInfo> All => _all.Value;

    private static IReadOnlyList<CaseInfo> Discover()
    {
        const BindingFlags Static = BindingFlags.Public | BindingFlags.Static;
        var assembly = typeof(CaseRunner).Assembly;
        var list = new List<CaseInfo>();

        foreach (var type in assembly.GetTypes())
        {
            if (!type.IsClass || !type.IsAbstract || !type.IsSealed) continue;   // 静态类 = abstract + sealed
            if (!type.Name.StartsWith(CaseContract.TypePrefix, StringComparison.Ordinal)) continue;

            var numberProp = type.GetProperty(CaseContract.NumberMember, Static);
            var titleProp = type.GetProperty(CaseContract.TitleMember, Static);
            var runMethod = type.GetMethod(CaseContract.RunMember, Static, Type.EmptyTypes);
            if (numberProp is null || titleProp is null || runMethod is null) continue;
            if (numberProp.PropertyType != typeof(string) || titleProp.PropertyType != typeof(string)) continue;
            if (runMethod.ReturnType != typeof(string)) continue;

            var number = (string)numberProp.GetValue(null)!;
            var title = (string)titleProp.GetValue(null)!;
            list.Add(new CaseInfo(number, title, () => (string)runMethod.Invoke(null, null)!));
        }

        list.Sort((a, b) => string.CompareOrdinal(a.Number, b.Number));
        return list;
    }

    /// <summary>按编号查找，"128" / "0128" / "128" 都能命中。</summary>
    public static CaseInfo? Find(string number)
    {
        var key = number.Trim();
        if (key.Length == 0) return null;
        if (!key.All(char.IsAsciiDigit)) return null;

        // 统一补成三位再比，避免 "20"（=020）和 "0020" 混在一起
        var wanted = key.Length <= 3 ? key.PadLeft(3, '0') : key;
        return All.FirstOrDefault(c => c.Number == wanted);
    }

    /// <summary>运行单题，捕获异常并计时。</summary>
    public static (bool Ok, string Output, TimeSpan Elapsed, Exception? Error) RunOne(CaseInfo info)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            var output = info.Invoke();
            return (true, output ?? "", sw.Elapsed, null);
        }
        catch (TargetInvocationException tie) when (tie.InnerException is not null)
        {
            return (false, "", sw.Elapsed, tie.InnerException);
        }
        catch (Exception ex)
        {
            return (false, "", sw.Elapsed, ex);
        }
    }
}
