using System.Runtime.CompilerServices;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 120 题 · 异常处理
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case120;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case120
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "── 1. 基本结构与 finally ──");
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
        ShowCaptured(sb, $"轨迹：{string.Join(" → ", trace)}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 捕获顺序：派生类必须在基类前面 ──");
        ShowCaptured(sb, "catch (ArgumentException)  // 必须先写");
        ShowCaptured(sb, "catch (SystemException)    // 再写更宽的");
        ShowCaptured(sb, "顺序反了编译器直接报 CS0160「上一个 catch 已经处理了该类型」。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. when 过滤器：在栈展开前做判断 ──");
        foreach (var code in new[] { 404, 500, -1 })
        {
            var result = HttpDemo(code);
            ShowCaptured(sb, $"  HttpDemo({code,4}) → {result}");
        }
        ShowCaptured(sb, "关键差异：when 判断为 false 时，这个 catch **完全不算捕获**，");
        ShowCaptured(sb, "异常继续往上传，原始堆栈保留完整——比 catch 里再 if 判断更干净。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 包装异常：InnerException 保留根因 ──");
        try
        {
            LoadConfig();
        }
        catch (ConfigurationException ex)
        {
            ShowCaptured(sb, $"捕获 {ex.GetType().Name}: {ex.Message}");
            ShowCaptured(sb, $"InnerException: {ex.InnerException?.GetType().Name}: {ex.InnerException?.Message}");
            ShowCaptured(sb, "重建堆栈的两种写法对比：");
            ShowCaptured(sb, "  throw ex;                          ← 错误！堆栈被截断到这一行");
            ShowCaptured(sb, "  throw;                             ← 正确，保留原始堆栈");
            ShowCaptured(sb, "  throw new XxxException(msg, ex);   ← 包装一层，ex 作为 InnerException");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 异常筛选器链的真实执行顺序 ──");
        ShowCaptured(sb, $"ClassifyException(新 IOException) → {ClassifyException(new IOException("磁盘满"))}");
        ShowCaptured(sb, $"ClassifyException(新 TimeoutException) → {ClassifyException(new TimeoutException("超时"))}");
        ShowCaptured(sb, $"ClassifyException(新 ArgumentNullException) → {ClassifyException(new ArgumentNullException("x"))}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. 自定义异常的正确写法 ──");
        ShowCaptured(sb, "三条必备要素：");
        ShowCaptured(sb, "  ① 继承 Exception（不是 ApplicationException，后者已不推荐）");
        ShowCaptured(sb, "  ② 三个标准构造函数（无参、message、message+inner）");
        ShowCaptured(sb, "  ③ [Serializable]（如果会跨 AppDomain/远程传输，NetCore 后基本不需要了）");
        ShowCaptured(sb, $"本例的 ConfigurationException 有三个构造：{string.Join(" / ", typeof(ConfigurationException).GetConstructors().Select(c => c.GetParameters().Length + " 参"))}");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 用异常做流程控制的代价 ──");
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

        ShowCaptured(sb, $"TryParse 10 万次：{tTry:F2} ms（成功 {okCount} 次）");
        ShowCaptured(sb, $"Parse+捕获 10 万次：{tThrow:F2} ms（捕获 {caught} 次）");
        ShowCaptured(sb, $"抛异常贵了约 {tThrow / Math.Max(tTry, 0.001):F0} 倍——所以「预期内的失败」必须用 TryXxx 模式。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 全局兜底 ──");
        ShowCaptured(sb, "  AppDomain.CurrentDomain.UnhandledException   // 不可恢复，只能记日志后退出");
        ShowCaptured(sb, "  TaskScheduler.UnobservedTaskException        // 未被 await 的 Task 里的异常");
        ShowCaptured(sb, "  try { await app.RunAsync(); } catch { }      // ASP.NET Core 顶层兜底");
        ShowCaptured(sb, "注意：UnhandledException 里不能再「恢复」，进程一定会终止。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. 不要 catch 的两类东西 ──");
        ShowCaptured(sb, "  catch (Exception) { }            // 静默吞掉一切，排障时完全没线索");
        ShowCaptured(sb, "  catch { }                        // 连 StackOverflowException 都吞（实际吞不掉，但意图就很危险）");
        ShowCaptured(sb, "例外：进程边界的兜底日志可以用，但必须记录 + 重新抛或明确降级。");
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
}
