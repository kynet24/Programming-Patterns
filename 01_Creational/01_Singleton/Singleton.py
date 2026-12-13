# --- 1. ПРОБЛЕМА (Обычный класс) ---
class BadConfig:
    def __init__(self):
        self.theme = "Light"

bad1 = BadConfig()
bad2 = BadConfig()
bad1.theme = "Dark"

# print("Без паттерна:")
# print(f"bad1.theme = {bad1.theme}")
# print(f"bad2.theme = {bad2.theme}")
# print(f"Один объект? {bad1 is bad2}")










# --- 2. РЕШЕНИЕ (Паттерн Singleton) ---
class GoodConfig:
    _instance = None

    def __new__(cls):
        if cls._instance is None:
            cls._instance = super().__new__(cls)
            cls._instance.theme = "Light"
        return cls._instance



good1 = GoodConfig()
good2 = GoodConfig()
good1.theme = "Dark"

# print("С паттерном Singleton:")
# print(f"good1.theme = {good1.theme}")
# print(f"good2.theme = {good2.theme}")
# print(f"Один объект? {good1 is good2}")