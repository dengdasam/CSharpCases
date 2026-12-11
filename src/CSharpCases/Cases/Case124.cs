using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CSharpCases.Cases;

/// <summary>
/// 124 属性与封装：自动属性 + <c>init</c> + 计算属性（对应 Python 的 property）。
/// 教学点：C# 的属性是**方法加语法糖**——<c>public int X { get; set; }</c> 编译后是两个方法，
/// 二进制兼容性也因此和字段完全不同（字段改属性是不兼容变更，属性改实现是兼容的）。
/// 另一个重点是「自动属性」省掉的样板，和「手动属性」才能做的校验/通知/懒加载。
/// </summary>
public static class Case124
{
    public static string Number => "124";
    public static string Title => "属性与封装";

    public static string Run()
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("── 1. 自动属性 vs 字段 ──");
        var p = new Product();
        p.Name = "键盘";
        sb.AppendLine($"p.Name = \"键盘\" 设值成功");
        sb.AppendLine($"属性的底层是方法：{p.GetType().GetProperty(nameof(Product.Name))!.GetMethod!.Name}() 与 set_Name()");
        sb.AppendLine($"反射看到的成员类型：PropertyInfo（不是 FieldInfo）");
        sb.AppendLine($"字段才是 FieldInfo：{string.Join(", ", p.GetType().GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Select(f => f.Name))}（编译器生成的后备字段）");

        sb.AppendLine();
        sb.AppendLine("── 2. 手动属性才能做的事：校验 ──");
        var v = new ValidatedProduct();
        try
        {
            v.Price = -1;
        }
        catch (ArgumentOutOfRangeException ex)
        {
            sb.AppendLine($"v.Price = -1 → {ex.GetType().Name}: {ex.Message.Split('(')[0].Trim()}");
        }
        v.Price = 99.9m;
        sb.AppendLine($"v.Price = 99.9 → 成功，值 = {v.Price}");
        sb.AppendLine("自动属性做不到校验，必须展开成「后备字段 + get/set 方法体」。");

        sb.AppendLine();
        sb.AppendLine("── 3. init：构造期可写、之后只读 ──");
        var order = new Order { Id = "A001", Quantity = 3 };
        sb.AppendLine($"new Order {{ Id = \"A001\", Quantity = 3 }} → {order}");
        sb.AppendLine("init 属性在对象初始化器里可写，之后写会编译报错（CS8852）——");
        sb.AppendLine("比「全构造参数」灵活（可选择性赋值），比「全 set」安全（不可变）。");

        sb.AppendLine();
        sb.AppendLine("── 4. 计算属性：每次访问都重算 ──");
        var item = new LineItem { UnitPrice = 25m, Quantity = 4 };
        sb.AppendLine($"UnitPrice=25, Quantity=4 → Total = {item.Total}");
        item.Quantity = 10;
        sb.AppendLine($"改 Quantity=10 后再读 Total = {item.Total}（自动重算）");
        sb.AppendLine("计算属性不存值，所以永远不会「过期」——这是它相对「缓存在字段里」的最大优势。");

        sb.AppendLine();
        sb.AppendLine("── 5. 懒加载属性：只算一次 ──");
        var lazy = new HeavyObject();
        sb.AppendLine($"创建对象后，Expensive 尚未计算：{lazy.ComputedTimes} 次");
        _ = lazy.Expensive;
        _ = lazy.Expensive;
        _ = lazy.Expensive;
        sb.AppendLine($"访问三次后：{lazy.ComputedTimes} 次（只算了一次）");
        sb.AppendLine("用 ??= 实现懒加载：private List<int>? _cache; public List<int> V => _cache ??= Build();");

        sb.AppendLine();
        sb.AppendLine("── 6. get / set 访问器可以不对称 ──");
        var acct = new Account(100m);
        sb.AppendLine($"new Account(100m).Balance = {acct.Balance}");
        acct.Deposit(50m);
        sb.AppendLine($"Deposit(50) 后 Balance = {acct.Balance}（外部只读，内部方法可改）");
        sb.AppendLine("写法：public decimal Balance { get; private set; } —— 读公开、写受限。");

        sb.AppendLine();
        sb.AppendLine("── 7. 通知属性：INotifyPropertyChanged ──");
        var vm = new ViewModel();
        vm.PropertyChanged += (_, e) => sb.AppendLine($"  收到通知：{e.PropertyName} → {vm.Name}");
        vm.Name = "李四";
        sb.AppendLine("WPF/MAUI 双向绑定的基础就是这个接口，[CallerMemberName] 省掉了手写 \"Name\" 字符串。");

        sb.AppendLine();
        sb.AppendLine("── 8. 属性的三个常见误解 ──");
        var myths = new (string Myth, string Truth)[]
        {
            ("属性就是字段", "属性是方法，有调用开销（虽小，但反射/序列化时行为不同）"),
            ("ref 可以传属性", "不能——属性返回的是值副本，编译报错 CS0206；需要 ref 时只能用字段"),
            ("属性等于 Python property", "Python property 可以动态增删，C# 属性在编译期固定，不能运行时注入"),
        };
        sb.AppendLine(string.Format("{0,-26}{1}", "误解", "事实"));
        foreach (var (m, t) in myths) sb.AppendLine(string.Format("{0,-26}{1}", m, t));

        sb.AppendLine();
        sb.AppendLine("── 9. Python property 与 C# 属性的对照 ──");
        var cmp = new (string Dim, string Cs, string Py)[]
        {
            ("定义方式", "声明式（属性语法）", "装饰器包裹方法"),
            ("访问语法", "obj.X（无括号）", "obj.x（无括号）"),
            ("能否运行时增删", "不能", "能（setattr）"),
            ("备份字段", "编译器自动生成或手写", "约定 _x"),
            ("只读", "{ get; } 或 { get; private set; }", "@property 无 setter"),
        };
        sb.AppendLine(string.Format("{0,-16}{1,-26}{2}", "维度", "C#", "Python"));
        foreach (var (dim, c, py) in cmp) sb.AppendLine(string.Format("{0,-16}{1,-26}{2}", dim, c, py));

        return sb.ToString().TrimEnd();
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
