// --- 1. ПРОБЛЕМА (Обычный класс) ---
var bad1 = new BadClass();
var bad2 = new BadClass();
bad1.Theme = "Dark";

// Console.WriteLine("Без паттерна:");
// Console.WriteLine($"bad1.Theme = {bad1.Theme}");
// Console.WriteLine($"bad2.Theme = {bad2.Theme}");
// Console.WriteLine($"Один объект? {ReferenceEquals(bad1, bad2)}\n");










// --- 2. РЕШЕНИЕ (Паттерн Singleton) ---
var good1 = GoodClass.Instance;
var good2 = GoodClass.Instance;
good1.Theme = "Dark";

// Console.WriteLine("С паттерном Singleton:");
// Console.WriteLine($"good1.Theme = {good1.Theme}");
// Console.WriteLine($"good2.Theme = {good2.Theme}");
// Console.WriteLine($"Один объект? {ReferenceEquals(good1, good2)}");










// --- Описания классов внизу того же файла ---
class BadClass
{
    public string Theme { get; set; } = "Light";
}

class GoodClass
{
    private static GoodClass? _instance;
    public static GoodClass Instance => _instance ??= new GoodClass();

    private GoodClass() { }
    public string Theme { get; set; } = "Light";
}

