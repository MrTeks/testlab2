using System;
using System.Collections.Generic;

namespace stp2_1
{
    // 1. ФАБРИЧНЫЙ МЕТОД

    // Базовый абстрактный класс для специй
    public abstract class AbstractSpice
    {
        protected double cost_per_gram;
        protected int grams_per_kg;

        public abstract double CalculateCost();
        public abstract void Display();
        public abstract void Read();

        public double CostPerGram
        {
            get { return cost_per_gram; }
            set { cost_per_gram = value; }
        }

        public int GramsPerKg
        {
            get { return grams_per_kg; }
            set { grams_per_kg = value; }
        }
    }

    // Конкретные классы специй
    public class SpiceA : AbstractSpice
    {
        public SpiceA() { }

        public SpiceA(double cost, int grams)
        {
            cost_per_gram = cost;
            grams_per_kg = grams;
        }

        public override double CalculateCost()
        {
            return cost_per_gram * grams_per_kg;
        }

        public override void Display()
        {
            Console.WriteLine($"Специя А: {cost_per_gram:F2} руб/гр, {grams_per_kg} гр/кг");
        }

        public override void Read()
        {
            Console.Write("  Стоимость 1 грамма (Специя А): ");
            cost_per_gram = double.Parse(Console.ReadLine());
            Console.Write("  Грамм на 1 кг (Специя А): ");
            grams_per_kg = int.Parse(Console.ReadLine());
        }
    }

    public class SpiceB : AbstractSpice
    {
        private string origin;

        public SpiceB() { }

        public SpiceB(double cost, int grams, string originCountry)
        {
            cost_per_gram = cost;
            grams_per_kg = grams;
            origin = originCountry;
        }

        public override double CalculateCost()
        {
            // Для специи B добавляем 10% наценку за импорт
            return cost_per_gram * grams_per_kg * 1.1;
        }

        public override void Display()
        {
            Console.WriteLine($"Специя B (из {origin}): {cost_per_gram:F2} руб/гр, {grams_per_kg} гр/кг");
        }

        public override void Read()
        {
            Console.Write("  Стоимость 1 грамма (Специя B): ");
            cost_per_gram = double.Parse(Console.ReadLine());
            Console.Write("  Грамм на 1 кг (Специя B): ");
            grams_per_kg = int.Parse(Console.ReadLine());
            Console.Write("  Страна происхождения: ");
            origin = Console.ReadLine();
        }

        public string Origin
        {
            get { return origin; }
            set { origin = value; }
        }
    }

    // Фабричный метод
    public abstract class SpiceFactory
    {
        public abstract AbstractSpice CreateSpice();
    }

    public class SpiceAFactory : SpiceFactory
    {
        public override AbstractSpice CreateSpice()
        {
            return new SpiceA();
        }
    }

    public class SpiceBFactory : SpiceFactory
    {
        public override AbstractSpice CreateSpice()
        {
            return new SpiceB();
        }
    }

    // 2. ОДИНОЧКА (Singleton)

    public sealed class RecipeBook
    {
        private static RecipeBook instance;
        private static readonly object lockObject = new object();

        private List<string> recipes;
        private List<AbstractSpice> availableSpices;

        private RecipeBook()
        {
            recipes = new List<string>();
            availableSpices = new List<AbstractSpice>();
            Console.WriteLine("\n[Singleton] Создан единственный экземпляр книги рецептов");
        }

        public static RecipeBook Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObject)
                    {
                        if (instance == null)
                        {
                            instance = new RecipeBook();
                        }
                    }
                }
                return instance;
            }
        }

        public void AddRecipe(string recipe)
        {
            recipes.Add(recipe);
            Console.WriteLine($"[Singleton] Добавлен рецепт: {recipe}");
        }

        public void AddSpice(AbstractSpice spice)
        {
            availableSpices.Add(spice);
            Console.WriteLine($"[Singleton] Добавлена специя в общий список");
        }

        public void DisplayAll()
        {
            Console.WriteLine("\n=== КНИГА РЕЦЕПТОВ (Singleton) ===");
            Console.WriteLine($"Всего рецептов: {recipes.Count}");
            Console.WriteLine($"Всего специй: {availableSpices.Count}");

            if (recipes.Count > 0)
            {
                Console.WriteLine("Список рецептов:");
                for (int i = 0; i < recipes.Count; i++)
                {
                    Console.WriteLine($"  {i + 1}. {recipes[i]}");
                }
            }

            if (availableSpices.Count > 0)
            {
                Console.WriteLine("\nДоступные специи:");
                foreach (var spice in availableSpices)
                {
                    spice.Display();
                }
            }
        }

        public int RecipeCount => recipes.Count;
    }

    class Program1
    {
        static void Main(string[] args)
        {
            // 1. Демонстрация Фабричного метода
            Console.WriteLine("1. СОЗДАНИЕ СПЕЦИЙ ЧЕРЕЗ ФАБРИЧНЫЙ МЕТОД:");

            SpiceFactory factoryA = new SpiceAFactory();
            SpiceFactory factoryB = new SpiceBFactory();

            // Создаем специи через фабрики
            AbstractSpice spice1 = factoryA.CreateSpice();
            spice1.CostPerGram = 0.5;
            spice1.GramsPerKg = 50;

            AbstractSpice spice2 = factoryB.CreateSpice();
            if (spice2 is SpiceB spiceB)
            {
                spiceB.CostPerGram = 1.2;
                spiceB.GramsPerKg = 30;
                spiceB.Origin = "Индия";
            }

            Console.WriteLine("\nСозданные специи:");
            spice1.Display();
            Console.WriteLine($"  Стоимость: {spice1.CalculateCost():F2} руб");

            spice2.Display();
            Console.WriteLine($"  Стоимость: {spice2.CalculateCost():F2} руб");

            // 2. Демонстрация Одиночки
            Console.WriteLine("\n\n2. РАБОТА С ОДИНОЧКОЙ (Singleton):");

            // Получаем экземпляр Singleton
            RecipeBook book1 = RecipeBook.Instance;
            book1.AddRecipe("Плов с бараниной");
            book1.AddRecipe("Салат Цезарь");
            book1.AddSpice(spice1);

            // Пробуем получить "второй" экземпляр
            RecipeBook book2 = RecipeBook.Instance;
            book2.AddRecipe("Тирамису");
            book2.AddSpice(spice2);

            // Показываем, что это один и тот же объект
            Console.WriteLine($"\nПроверка, что это один объект:");
            Console.WriteLine($"  book1 == book2: {book1 == book2}");

            // Показываем все данные
            book1.DisplayAll();

            Console.ReadKey();
        }
    }
}
