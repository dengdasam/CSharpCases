using System.ComponentModel;
using System.Runtime.CompilerServices;

using static Local.Helpers;

namespace Local;

/// <summary>
/// 第 124 题 · 属性与封装
///
/// 这里放「算法 + 逐节讲解」：每个方法都带 Console 输出，按顺序调用 Run() 就是
/// 一篇带实测结果的讲义。Program.cs 里的 <c>using static Local.Case124;</c>
/// 让本类的方法可以直接当本地函数调用。
/// </summary>
public static class Case124
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();

        ShowCaptured(sb, "── 1. 自动属性 vs 字段 ──");
        var p = new Product();
        p.Name = "键盘";
        ShowCaptured(sb, $"p.Name = \"键盘\" 设值成功");
        ShowCaptured(sb, $"属性的底层是方法：{p.GetType().GetProperty(nameof(Product.Name))!.GetMethod!.Name}() 与 set_Name()");
        ShowCaptured(sb, $"反射看到的成员类型：PropertyInfo（不是 FieldInfo）");
        ShowCaptured(sb, $"字段才是 FieldInfo：{string.Join(", ", p.GetType().GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Select(f => f.Name))}（编译器生成的后备字段）");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 2. 手动属性才能做的事：校验 ──");
        var v = new ValidatedProduct();
        try
        {
            v.Price = -1;
        }
        catch (ArgumentOutOfRangeException ex)
        {
            ShowCaptured(sb, $"v.Price = -1 → {ex.GetType().Name}: {ex.Message.Split('(')[0].Trim()}");
        }
        v.Price = 99.9m;
        ShowCaptured(sb, $"v.Price = 99.9 → 成功，值 = {v.Price}");
        ShowCaptured(sb, "自动属性做不到校验，必须展开成「后备字段 + get/set 方法体」。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 3. init：构造期可写、之后只读 ──");
        var order = new Order { Id = "A001", Quantity = 3 };
        ShowCaptured(sb, $"new Order {{ Id = \"A001\", Quantity = 3 }} → {order}");
        ShowCaptured(sb, "init 属性在对象初始化器里可写，之后写会编译报错（CS8852）——");
        ShowCaptured(sb, "比「全构造参数」灵活（可选择性赋值），比「全 set」安全（不可变）。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 4. 计算属性：每次访问都重算 ──");
        var item = new LineItem { UnitPrice = 25m, Quantity = 4 };
        ShowCaptured(sb, $"UnitPrice=25, Quantity=4 → Total = {item.Total}");
        item.Quantity = 10;
        ShowCaptured(sb, $"改 Quantity=10 后再读 Total = {item.Total}（自动重算）");
        ShowCaptured(sb, "计算属性不存值，所以永远不会「过期」——这是它相对「缓存在字段里」的最大优势。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 5. 懒加载属性：只算一次 ──");
        var lazy = new HeavyObject();
        ShowCaptured(sb, $"创建对象后，Expensive 尚未计算：{lazy.ComputedTimes} 次");
        _ = lazy.Expensive;
        _ = lazy.Expensive;
        _ = lazy.Expensive;
        ShowCaptured(sb, $"访问三次后：{lazy.ComputedTimes} 次（只算了一次）");
        ShowCaptured(sb, "用 ??= 实现懒加载：private List<int>? _cache; public List<int> V => _cache ??= Build();");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 6. get / set 访问器可以不对称 ──");
        var acct = new Account(100m);
        ShowCaptured(sb, $"new Account(100m).Balance = {acct.Balance}");
        acct.Deposit(50m);
        ShowCaptured(sb, $"Deposit(50) 后 Balance = {acct.Balance}（外部只读，内部方法可改）");
        ShowCaptured(sb, "写法：public decimal Balance { get; private set; } —— 读公开、写受限。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 7. 通知属性：INotifyPropertyChanged ──");
        var vm = new ViewModel();
        vm.PropertyChanged += (_, e) =>
        ShowCaptured(sb, $"  收到通知：{e.PropertyName} → {vm.Name}");
        vm.Name = "李四";
        ShowCaptured(sb, "WPF/MAUI 双向绑定的基础就是这个接口，[CallerMemberName] 省掉了手写 \"Name\" 字符串。");

        ShowCaptured(sb);
        ShowCaptured(sb, "── 8. 属性的三个常见误解 ──");
        var myths = new (string Myth, string Truth)[]
        {
            ("属性就是字段", "属性是方法，有调用开销（虽小，但反射/序列化时行为不同）"),
            ("ref 可以传属性", "不能——属性返回的是值副本，编译报错 CS0206；需要 ref 时只能用字段"),
            ("属性等于 Python property", "Python property 可以动态增删，C# 属性在编译期固定，不能运行时注入"),
        };
        ShowCaptured(sb, string.Format("{0,-26}{1}", "误解", "事实"));
        foreach (var (m, t) in myths)
        ShowCaptured(sb, string.Format("{0,-26}{1}", m, t));

        ShowCaptured(sb);
        ShowCaptured(sb, "── 9. Python property 与 C# 属性的对照 ──");
        var cmp = new (string Dim, string Cs, string Py)[]
        {
            ("定义方式", "声明式（属性语法）", "装饰器包裹方法"),
            ("访问语法", "obj.X（无括号）", "obj.x（无括号）"),
            ("能否运行时增删", "不能", "能（setattr）"),
            ("备份字段", "编译器自动生成或手写", "约定 _x"),
            ("只读", "{ get; } 或 { get; private set; }", "@property 无 setter"),
        };
        ShowCaptured(sb, string.Format("{0,-16}{1,-26}{2}", "维度", "C#", "Python"));
        foreach (var (dim, c, py) in cmp)
        ShowCaptured(sb, string.Format("{0,-16}{1,-26}{2}", dim, c, py));
    }

    internal sealed class Product
        {
            public string Name { get; set; } = "";
            public decimal Price { get; set; }
        }

    internal sealed class ValidatedProduct
        {
            private decimal _price;

            public decimal Price
            {
                get => _price;
                set
                {
                    ArgumentOutOfRangeException.ThrowIfNegative(value);
                    _price = value;
                }
            }
        }

    internal sealed class Order
        {
            public required string Id { get; init; }
            public int Quantity { get; init; }
            public override string ToString() => $"Order {{ Id = {Id}, Quantity = {Quantity} }}";
        }

    internal sealed class LineItem
        {
            public decimal UnitPrice { get; set; }
            public int Quantity { get; set; }
            public decimal Total => UnitPrice * Quantity;
        }

    internal sealed class HeavyObject
        {
            private List<int>? _cache;
            public int ComputedTimes { get; private set; }

            public IReadOnlyList<int> Expensive
            {
                get
                {
                    if (_cache is null)
                    {
                        ComputedTimes++;
                        _cache = Enumerable.Range(1, 1000).Select(x => x * x).ToList();
                    }
                    return _cache;
                }
            }
        }

    internal sealed class Account(decimal initialBalance)
        {
            public decimal Balance { get; private set; } = initialBalance;
            public void Deposit(decimal amount) => Balance += amount;
        }

    internal sealed class ViewModel : INotifyPropertyChanged
        {
            private string _name = "张三";

            public event PropertyChangedEventHandler? PropertyChanged;

            public string Name
            {
                get => _name;
                set
                {
                    if (_name == value) return;
                    _name = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
                }
            }
        }
}
