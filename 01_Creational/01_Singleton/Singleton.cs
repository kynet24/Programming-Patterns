// --- Default ---
var bad1 = new SimpleClass();
var bad2 = new SimpleClass();
bad1.Theme = "Dark";

Console.WriteLine($"bad1.Theme = {bad1.Theme}");
Console.WriteLine($"bad2.Theme = {bad2.Theme}");
Console.WriteLine($"Один объект? {ReferenceEquals(bad1, bad2)}\n");




// --- Singleton ---
var good1 = SingletonClass.Instance;
var good2 = SingletonClass.Instance;
good1.Theme = "Dark";

Console.WriteLine($"good1.Theme = {good1.Theme}");
Console.WriteLine($"good2.Theme = {good2.Theme}");
Console.WriteLine($"Один объект? {ReferenceEquals(good1, good2)}");





class SimpleClass
{
    public string Theme = "Light";
}

class SingletonClass
{
    private SingletonClass() { }
    private static SingletonClass? _instance;
    public static SingletonClass Instance => _instance ??= new SingletonClass();

    public string Theme = "Light";
}