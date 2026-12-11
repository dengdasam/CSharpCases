using System.Numerics;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 025 题 · 阶乘求和
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case025;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case025
{
    private const int N = 20;

    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "n      n!                        累计 1!+...+n!");
        BigInteger fact = 1, sum = 0;
        for (var i = 1; i <= N; i++)
        {
            fact *= i;
            sum += fact;
            if (i <= 5 || i % 5 == 0)
                ShowCaptured(sb, $"{i,2}   {fact,-26} {sum}");
        }

        ShowCaptured(sb);
        ShowCaptured(sb, $"结果 1!+2!+...+{N}! = {sum}");
        ShowCaptured(sb, $"long.MaxValue = {long.MaxValue}");
        ShowCaptured(sb, $"20! = {fact}，超出 long 上限 {fact > long.MaxValue}");

        ShowCaptured(sb);
        // 逐项独立求阶乘的写法，复杂度 O(n²)，对比用
        BigInteger slow = 0;
        for (var i = 1; i <= N; i++) slow += Factorial(i);
        ShowCaptured(sb, $"逐项独立求阶乘的结果：{slow}");
        ShowCaptured(sb, $"两种写法一致：{slow == sum}");
    }

    internal static BigInteger Factorial(int n)
        {
            BigInteger r = 1;
            for (var i = 2; i <= n; i++) r *= i;
            return r;
        }
}
