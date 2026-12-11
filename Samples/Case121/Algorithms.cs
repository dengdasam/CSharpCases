using System.Diagnostics;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 121 题 · 断言与调试
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case121;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case121
{
        public static void Run()
        {
            var sb = new System.Text.StringBuilder();

            ShowCaptured(sb, "── 1. Debug.Assert：失败时弹对话框或写 Trace ──");
            ShowCaptured(sb, "Debug.Assert(cond, msg) 在条件为 false 时：Debug 编译下写 Trace 输出 + 可选弹断言对话框，");
            ShowCaptured(sb, "Release 编译下整条语句（含参数求值）被移除。");
            ShowCaptured(sb, $"  本机 Debugger.IsAttached = {Debugger.IsAttached}，DefaultTraceListener 存在 = {Trace.Listeners.OfType<DefaultTraceListener>().Any()}");
            ShowCaptured(sb, "⚠ 因此本例**故意不真的触发** Debug.Assert(false) ——");
            ShowCaptured(sb, "  在 xUnit 或无 UI 的环境里它可能弹出模态对话框把测试进程挂死。");
            ShowCaptured(sb, "  生产环境若想避免弹窗，在 app.config / runtimeconfig 里设 assertuienabled = false。");

            ShowCaptured(sb);
            ShowCaptured(sb, "手动模拟一遍 Assert 的语义（不碰 Trace，安全）：");
            ShowCaptured(sb, $"  AssertDemo(1 + 1 == 2) → {AssertDemo(1 + 1 == 2)}");
            ShowCaptured(sb, $"  AssertDemo(1 + 1 == 3) → {AssertDemo(1 + 1 == 3)}");

            ShowCaptured(sb);
            ShowCaptured(sb, "── 2. [Conditional] 的威力：调用点被整个删掉 ──");
            var callCount = 0;
            ConditionalLog("进入方法", () => callCount++);
            ShowCaptured(sb, $"[Conditional(\"DEBUG\")] 方法被调用一次后，计数器 = {callCount}");
            ShowCaptured(sb, "说明：标了 [Conditional] 的方法本身还在 IL 里，但**所有调用点**在未定义该符号时被移除。");
            ShowCaptured(sb, "这意味着方法体不会执行，连参数求值都不会发生。");

            ShowCaptured(sb);
            ShowCaptured(sb, "── 3. 这正是断言零开销的原理 ──");
            ShowCaptured(sb, "Debug.Assert 的签名带 [Conditional(\"DEBUG\")]：");
            ShowCaptured(sb, "  [Conditional(\"DEBUG\")] public static void Assert(bool condition, string? message);");
            ShowCaptured(sb, "所以 Release 下 Debug.Assert(ExpensiveCheck(), \"x\") 连 ExpensiveCheck() 都不会被调用。");

            ShowCaptured(sb);
            ShowCaptured(sb, "── 4. 现在跑的是 Debug 还是 Release？ ──");
    #if DEBUG
            ShowCaptured(sb, "当前编译配置：DEBUG（Debug.Assert / Debug.WriteLine 都生效）");
    #else
            ShowCaptured(sb, "当前编译配置：RELEASE（Debug.Assert 被整条移除）");
    #endif
            ShowCaptured(sb, $"IsAttached（是否挂了调试器）→ {Debugger.IsAttached}");
            ShowCaptured(sb, $"程序集是否优化编译 → {IsOptimized()}");

            ShowCaptured(sb);
            ShowCaptured(sb, "── 5. Trace vs Debug：区别只有一个编译符号 ──");
            ShowCaptured(sb, "  Debug.Write*  → 只有 DEBUG 符号存在时才进 IL");
            ShowCaptured(sb, "  Trace.Write*  → TRACE 符号存在时进 IL（Release 默认也定义 TRACE）");
            ShowCaptured(sb, "所以「上线后还要留的日志」用 Trace，「只在开发时看的」用 Debug。");

            ShowCaptured(sb);
            ShowCaptured(sb, "── 6. Contract：更强的元编程式断言 ──");
            ShowCaptured(sb, "System.Diagnostics.Contracts 提供 Requires / Ensures / Invariant，可以做静态分析，");
            ShowCaptured(sb, "但工具链支持在 .NET Core 后基本停滞，实际项目更推荐：");
            ShowCaptured(sb, "  · ArgumentNullException.ThrowIfNull(x)      （.NET 6+ 内建）");
            ShowCaptured(sb, "  · ArgumentOutOfRangeException.ThrowIfNegative(n)");
            ShowCaptured(sb, "  · Debug.Assert 用于「不该发生」的内部不变量");
            ShowCaptured(sb, $"实测 ThrowIfNull(null) → 抛 {CatchName(() => ArgumentNullException.ThrowIfNull((object?)null))}");
            ShowCaptured(sb, $"实测 ThrowIfNegative(-1) → 抛 {CatchName(() => ArgumentOutOfRangeException.ThrowIfNegative(-1))}");

            ShowCaptured(sb);
            ShowCaptured(sb, "── 7. 断言的正确用途 ──");
            var guide = new (string Use, string Example, string Verdict)[]
            {
                ("检查内部不变量", "循环结束时 size == 0", "✔ 断言"),
                ("检查调用方违规参数", "参数为 null", "✘ 用 ArgumentNullException"),
                ("检查外部数据合法性", "用户填的邮箱格式", "✘ 用校验 + 返回错误"),
                ("检查算法中间结果", "二分查找的左右边界", "✔ 断言"),
                ("检查文件是否存在", "读配置前判断", "✘ 用 if + 抛业务异常"),
            };
            ShowCaptured(sb, string.Format("{0,-22}{1,-26}{2}", "用途", "例子", "结论"));
            foreach (var (use, example, verdict) in guide)
                ShowCaptured(sb, string.Format("{0,-22}{1,-26}{2}", use, example, verdict));
            ShowCaptured(sb, "原则：断言失败 = 代码有 bug（该修代码），不是用户犯错（该给错误提示）。");

            ShowCaptured(sb);
            ShowCaptured(sb, "── 8. 调试小技巧 ──");
            var tips = new[]
            {
                "[DebuggerDisplay(\"Name={Name}, Age={Age}\")] 让调试器窗口显示自定义文本",
                "[DebuggerStepThrough] 让单步调试直接跳过（适合属性 getter 和转发方法）",
                "Debugger.Break() 在代码里打断点，比反复 F9 可靠",
                "条件断点里可写 LINQ 表达式，例如 list.Any(x => x.Id == 42)",
            };
            foreach (var t in tips)
            ShowCaptured(sb, $"  · {t}");
        }

    [Conditional("DEBUG")]
        private static void ConditionalLog(string message, Action? sideEffect = null)
        {
            sideEffect?.Invoke();
            _ = message;
        }

    private static bool IsOptimized()
        {
            var method = typeof(Case121).GetMethod(nameof(Run))!;
            var attr = (DebuggableAttribute?)Attribute.GetCustomAttribute(
                method.Module.Assembly, typeof(DebuggableAttribute));
            return attr?.IsJITOptimizerDisabled == false;
        }

    private static string CatchName(Action action)
        {
            try
            {
                action();
                return "(未抛出)";
            }
            catch (Exception ex)
            {
                return ex.GetType().Name;
            }
        }

    /// <summary>模拟 Debug.Assert 的语义，不触碰 Trace 基础设施。</summary>
        internal static string AssertDemo(bool condition, string message = "断言失败") =>
            condition ? "通过（无输出）" : $"失败：{message} + 调用栈（Debug 下会写 Trace）";
}
