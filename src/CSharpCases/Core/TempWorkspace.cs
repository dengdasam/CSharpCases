namespace CSharpCases.Core;

/// <summary>
/// 临时目录助手。097~099、151~175、193~196 这些涉及文件读写的题目都往这里写，
/// 好处有三：
/// <list type="bullet">
///   <item>不污染用户目录——全部落在 <see cref="Path.GetTempPath"/> 下的专用子目录</item>
///   <item>退出即删——<see cref="Dispose"/> 递归清理，且用 <see cref="IDisposable"/> 保证异常路径也清理</item>
///   <item>题目可重复运行——每次 <see cref="Create"/> 拿到全新空目录，避免上次残留影响断言</item>
/// </list>
/// </summary>
public sealed class TempWorkspace : IDisposable
{
    private bool _disposed;

    private TempWorkspace(string root) => Root = root;

    /// <summary>本次使用的根目录（绝对路径，已创建）。</summary>
    public string Root { get; }

    /// <summary>
    /// 在系统临时目录下新建一个隔离工作区，目录名带题目编号，便于出问题时排查。
    /// </summary>
    /// <param name="tag">用途标记，一般传题目编号，如 "097"。</param>
    public static TempWorkspace Create(string tag)
    {
        var safeTag = string.Join('_', tag.Split(Path.GetInvalidFileNameChars()));
        var root = Path.Combine(Path.GetTempPath(), "CSharpCases", $"{safeTag}_{Guid.NewGuid():N}"[..Math.Min(32, safeTag.Length + 33)]);
        Directory.CreateDirectory(root);
        return new TempWorkspace(root);
    }

    /// <summary>把相对路径拼到工作区根目录下，并确保父目录存在。</summary>
    public string Path_(string relative)
    {
        var full = System.IO.Path.Combine(Root, relative);
        var dir = System.IO.Path.GetDirectoryName(full);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        return full;
    }

    /// <summary>相对路径（用于输出展示，短一些好看）。</summary>
    public string Relative(string fullPath) => System.IO.Path.GetRelativePath(Root, fullPath);

    /// <summary>当前工作区占用的总字节数。</summary>
    public long TotalBytes()
    {
        if (!Directory.Exists(Root)) return 0;
        return Directory.EnumerateFiles(Root, "*", SearchOption.AllDirectories)
                        .Sum(f => new FileInfo(f).Length);
    }

    /// <summary>
    /// 递归删除工作区。测试里也用得上：断言完立刻清，避免 <c>%TEMP%</c> 堆垃圾。
    /// </summary>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        try
        {
            if (Directory.Exists(Root))
            {
                // 只读属性会让 Delete 失败，先去掉
                foreach (var file in Directory.EnumerateFiles(Root, "*", SearchOption.AllDirectories))
                {
                    try { File.SetAttributes(file, FileAttributes.Normal); }
                    catch (IOException) { /* 尽力而为 */ }
                    catch (UnauthorizedAccessException) { /* 尽力而为 */ }
                }

                Directory.Delete(Root, recursive: true);
            }
        }
        catch (IOException) { /* 临时目录清理失败不该让题目挂掉 */ }
        catch (UnauthorizedAccessException) { /* 同上 */ }
    }
}
