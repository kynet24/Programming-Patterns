// --- 1. ПРОБЛЕМА (Обычный класс) ---
var bad1 = new BadConfig();
var bad2 = new BadConfig();
bad1.Theme = "Dark";

// Console.WriteLine("Без паттерна:");
// Console.WriteLine($"bad1.Theme = {bad1.Theme}");
// Console.WriteLine($"bad2.Theme = {bad2.Theme}");
// Console.WriteLine($"Один объект? {ReferenceEquals(bad1, bad2)}\n");










// --- 2. РЕШЕНИЕ (Паттерн Singleton) ---
var good1 = GoodConfig.Instance;
var good2 = GoodConfig.Instance;
good1.Theme = "Dark";

// Console.WriteLine("С паттерном Singleton:");
// Console.WriteLine($"good1.Theme = {good1.Theme}");
// Console.WriteLine($"good2.Theme = {good2.Theme}");
// Console.WriteLine($"Один объект? {ReferenceEquals(good1, good2)}");










// --- Описания классов внизу того же файла ---
class BadConfig
{
    public string Theme { get; set; } = "Light";
}

class GoodConfig
{
    private static GoodConfig? _instance;
    public static GoodConfig Instance => _instance ??= new GoodConfig();

    private GoodConfig() { }
    public string Theme { get; set; } = "Light";
}

