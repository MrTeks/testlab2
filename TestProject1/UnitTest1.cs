using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using stp2_1;

namespace lab2_test
{
    [TestClass]
    public class UnitTest1
    {
        // Проверяем, что фабрика создает специю А
        [TestMethod]
        public void Test_SpiceAFactory_Creates_SpiceA()
        {
            SpiceFactory factory = new SpiceAFactory();

            AbstractSpice spice = factory.CreateSpice();

            Assert.IsNotNull(spice);

            bool isSpiceA = spice is SpiceA;
            Assert.IsTrue(isSpiceA);
        }

        //  Проверяем, что фабрика создает специю B
        [TestMethod]
        public void Test_SpiceBFactory_Creates_SpiceB()
        {
            SpiceFactory factory = new SpiceBFactory();

            AbstractSpice spice = factory.CreateSpice();

            Assert.IsNotNull(spice);

            bool isSpiceB = spice is SpiceB;
            Assert.IsTrue(isSpiceB);
        }

        // Проверяем формулу расчета стоимости для специи А
        [TestMethod]
        public void Test_SpiceA_CalculateCost()
        {
            SpiceA spice = new SpiceA(0.5, 100);

            double expected = 50.0;

            double actual = spice.CalculateCost();

            Assert.AreEqual(expected, actual);
        }

        // Проверяем формулу расчета для специи B (с наценкой)
        [TestMethod]
        public void Test_SpiceB_CalculateCost_WithExtraCharge()
        {
            SpiceB spice = new SpiceB(1.0, 100, "Индия");

            double expected = 110.0;

            double actual = spice.CalculateCost();

            Assert.AreEqual(expected, actual, 0.0001);
        }

        // Проверяем, что Singleton всегда возвращает один объект
        [TestMethod]
        public void Test_Singleton_ReturnsSameInstance()
        {

            RecipeBook book1 = RecipeBook.Instance;

            RecipeBook book2 = RecipeBook.Instance;

            bool areSame = (book1 == book2);
            Assert.IsTrue(areSame);
        }

        // Проверяем, что рецепты добавляются в книгу
        [TestMethod]
        public void Test_RecipeBook_AddRecipe()
        {
            RecipeBook book = RecipeBook.Instance;

            int oldCount = book.RecipeCount;

            book.AddRecipe("Борщ");

            int newCount = book.RecipeCount;
            Assert.AreEqual(oldCount + 1, newCount);
        }

        // Проверяем чтение данных из консоли для специи А
        [TestMethod]
        public void Test_SpiceA_ReadFromConsole()
        {

            SpiceA spice = new SpiceA();

            // Подменяем ввод с клавиатуры числами
            string Input = "15,5\n200\n";
            StringReader reader = new StringReader(Input);
            Console.SetIn(reader);

            spice.Read();

            Assert.AreEqual(15.5, spice.CostPerGram);
            Assert.AreEqual(200, spice.GramsPerKg);

            StreamReader standardInput = new StreamReader(Console.OpenStandardInput());
            Console.SetIn(standardInput);
        }

        // Проверяем свойство Origin у специи B
        [TestMethod]
        public void Test_SpiceB_OriginProperty()
        {
            SpiceB spice = new SpiceB();

            spice.Origin = "Вьетнам";

            Assert.AreEqual("Вьетнам", spice.Origin);
        }

        // Проверяем конструктор специи А
        [TestMethod]
        public void Test_SpiceA_Constructor()
        {

            SpiceA spice = new SpiceA(3.5, 80);

            Assert.AreEqual(3.5, spice.CostPerGram);
            Assert.AreEqual(80, spice.GramsPerKg);
        }

        // Проверяем, что метод Display не вызывает ошибок
        [TestMethod]
        public void Test_SpiceA_Display()
        {
            SpiceA spice = new SpiceA(2.0, 50);

            spice.Display();

            Assert.IsTrue(true);
        }
    }
}