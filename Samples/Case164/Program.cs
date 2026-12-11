// ── 164 通讯录管理 ─────────────────────────────────────────────
//
// 第 164 题 · 独立可运行的示例页
//   运行：dotnet run --project Samples/Case164
//
// Algorithms.cs 里是「算法 + 逐节讲解 + 实测输出」，本文件只做两件事：
// 把控制台设成 UTF-8，然后把 Run() 跑一遍——就像一份可以按 F5 的讲义。
//
// 两个 using static：
//   Local.Helpers   -> Show(...) / Write(...) 这些控制台小工具
//   Local.Case164 -> 本题的算法方法，直接当本地函数调用

using System.Text;
using static Local.Helpers;
using static Local.Case164;

Console.OutputEncoding = Encoding.UTF8;

Run();
