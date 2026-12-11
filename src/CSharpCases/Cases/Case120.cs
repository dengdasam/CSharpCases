using System.Runtime.CompilerServices;

namespace CSharpCases.Cases;

/// <summary>
/// 120 异常处理：<c>try/catch/finally</c> + <c>when</c> 过滤 + <see cref="Exception.InnerException"/>。
/// 教学点：C# 的异常比 Python 贵得多（每次抛出都要走 SEH），所以「用异常做流程控制」在 C# 里
/// 成本远高于 Python。另一条主线是 <c>when</c> 过滤器——它能在**栈还没展开时**做判断，
/// 这是 catch 内部再 if 判断做不到的（后者已经丢失了原始调用栈的部分信息）。
/// </summary>
public static class Case120
{
    public static string Number => "120";
    public static string Title => "异常处理";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("── 1. 基本结构与 finally ──");
        var trace = new List<string>();
        try
        {
            trace.Add("try");
            throw new InvalidOperationException("故意抛一个");
        }
        catch (InvalidOperationException ex)
        {
            trace.Add($"catch({ex.GetType().Name})");
        }
        finally
        {
            trace.Add("finally");
        }
        sb.AppendLine($"轨迹：{string.Join(" → ", trace)}");

        sb.AppendLine();
        sb.AppendLine("── 2. 捕获顺序：派生类必须在基类前面 ──");
        sb.AppendLine("catch (ArgumentException)  // 必须先写");
        sb.AppendLine("catch (SystemException)    // 再写更宽的");
        sb.AppendLine("顺序反了编译器直接报 CS0160「上一个 catch 已经处理了该类型」。");

        sb.AppendLine();
        sb.AppendLine("── 3. when 过滤器：在栈展开前做判断 ──");
        foreach (var code in new[] { 404, 500, -1 })
        {
            var result = HttpDemo(code);
            sb.AppendLine($"  HttpDemo({code,4}) → {result}");
        }
        sb.AppendLine("关键差异：when 判断为 false 时，这个 catch **完全不算捕获**，");
        sb.AppendLine("异常继续往上传，原始堆栈保留完整——比 catch 里再 if 判断更干净。");

        sb.AppendLine();
        sb.AppendLine("── 4. 包装异常：InnerException 保留根因 ──");
        try
        {
            LoadConfig();
        }
        catch (ConfigurationException ex)
        {
            sb.AppendLine($"捕获 {ex.GetType().Name}: {ex.Message}");
            sb.AppendLine($"InnerException: {ex.InnerException?.GetType().Name}: {ex.InnerException?.Message}");
            sb.AppendLine("重建堆栈的两种写法对比：");
            sb.AppendLine("  throw ex;                          ← 错误！堆栈被截断到这一行");
            sb.AppendLine("  throw;                             ← 正确，保留原始堆栈");
            sb.AppendLine("  throw new XxxException(msg, ex);   ← 包装一层，ex 作为 InnerException");
        }

        sb.AppendLine();
        sb.AppendLine("── 5. 异常筛选器链的真实执行顺序 ──");
        sb.AppendLine($"ClassifyException(新 IOException) → {ClassifyException(new IOException("磁盘满"))}");
        sb.AppendLine($"ClassifyException(新 TimeoutException) → {ClassifyException(new TimeoutException("超时"))}");
        sb.AppendLine($"ClassifyException(新 ArgumentNullException) → {ClassifyException(new ArgumentNullException("x"))}");

        sb.AppendLine();
        sb.AppendLine("── 6. 自定义异常的正确写法 ──");
        sb.AppendLine("三条必备要素：");
        sb.AppendLine("  ① 继承 Exception（不是 ApplicationException，后者已不推荐）");
        sb.AppendLine("  ② 三个标准构造函数（无参、message、message+inner）");
        sb.AppendLine("  ③ [Serializable]（如果会跨 AppDomain/远程传输，NetCore 后基本不需要了）");
        sb.AppendLine($"本例的 ConfigurationException 有三个构造：{string.Join(" / ", typeof(ConfigurationException).GetConstructors().Select(c => c.GetParameters().Length + " 参"))}");

        sb.AppendLine();
        sb.AppendLine("── 7. 用异常做流程控制的代价 ──");
        const int N = 100_000;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var okCount = 0;
        for (var i = 0; i < N; i++)
            if (int.TryParse("12345", out _)) okCount++;
        var tTry = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        var caught = 0;
        for (var i = 0; i < N; i++)
        {
            try { _ = int.Parse("abc"); }
            catch (FormatException) { caught++; }
        }
        var tThrow = sw.Elapsed.TotalMilliseconds;

        sb.AppendLine($"TryParse 10 万次：{tTry:F2} ms（成功 {okCount} 次）");
        sb.AppendLine($"Parse+捕获 10 万次：{tThrow:F2} ms（捕获 {caught} 次）");
        sb.AppendLine($"抛异常贵了约 {tThrow / Math.Max(tTry, 0.001):F0} 倍——所以「预期内的失败」必须用 TryXxx 模式。");

        sb.AppendLine();
        sb.AppendLine("── 8. 全局兜底 ──");
        sb.AppendLine("  AppDomain.CurrentDomain.UnhandledException   // 不可恢复，只能记日志后退出");
        sb.AppendLine("  TaskScheduler.UnobservedTaskException        // 未被 await 的 Task 里的异常");
        sb.AppendLine("  try { await app.RunAsync(); } catch { }      // ASP.NET Core 顶层兜底");
        sb.AppendLine("注意：UnhandledException 里不能再「恢复」，进程一定会终止。");

        sb.AppendLine();
        sb.AppendLine("── 9. 不要 catch 的两类东西 ──");
        sb.AppendLine("  catch (Exception) { }            // 静默吞掉一切，排障时完全没线索");
        sb.AppendLine("  catch { }                        // 连 StackOverflowException 都吞（实际吞不掉，但意图就很危险）");
        sb.AppendLine("例外：进程边界的兜底日志可以用，但必须记录 + 重新抛或明确降级。");

        return sb.ToString().TrimEnd();
    }

    internal static string HttpDemo(int statusCode)
    {
        try
        {
            throw new HttpRequestException($"服务端返回 {statusCode}");
        }
        catch (HttpRequestException ex) when (ex.Message.Contains("404"))
        {
            return "404：资源不存在，走降级流程";
        }
        catch (HttpRequestException ex) when (statusCode >= 500)
        {
            return "5xx：服务端故障，触发重试";
        }
        catch (HttpRequestException)
        {
            return "其他错误，直接上抛（演示用：这里返回说明已被兜底）";
        }
    }

    private static void LoadConfig()
    {
        try
        {
            throw new FileNotFoundException("找不到 appsettings.json");
        }
        catch (FileNotFoundException ex)
        {
            throw new ConfigurationException("配置加载失败", ex);
        }
    }

    internal static string ClassifyException(Exception ex) => ex switch
    {
        // 用模式匹配代替 catch 链，适合「只分类不处理」的场景
        IOException io when io.Message.Contains("磁盘") => "磁盘类 IO 错误",
        IOException => "普通 IO 错误",
        TimeoutException { InnerException: not null } => "带内因的超时",
        TimeoutException => "超时",
        ArgumentException => "参数错误",
        _ => "未知",
    };

    internal sealed class ConfigurationException : Exception
    {
        public ConfigurationException() { }
        public ConfigurationException(string message) : base(message) { }
        public ConfigurationException(string message, Exception inner) : base(message, inner) { }
    }

    // 让 HttpRequestException 可被本文件使用（System.Net.Http 已随 ImplicitUsings 引入）
}
