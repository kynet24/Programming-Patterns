# --- Default ---
class SimpleClass:
    theme = "Light"

bad1 = SimpleClass()
bad2 = SimpleClass()
bad1.theme = "Dark"

print(f"bad1.theme = {bad1.theme}")
print(f"bad2.theme = {bad2.theme}")
print(f"Один объект? {bad1 is bad2}")




# --- Singleton ---
class SingletonClass:
    theme = "Light"
    _instance = None

    def __new__(cls):
        if cls._instance is None:
            cls._instance = super().__new__(cls)
        return cls._instance

# --- Singleton ---
good1 = SingletonClass()
good2 = SingletonClass()
good1.theme = "Dark"

# --- Проверка ---
print(f"good1.theme = {good1.theme}")
print(f"good2.theme = {good2.theme}")
print(f"Один объект? {good1 is good2}")