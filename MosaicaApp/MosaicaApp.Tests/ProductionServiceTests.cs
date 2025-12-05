using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MosaicaApp.Services;

namespace MosaicaApp.Tests
{
    [TestClass]
    public class ProductionServiceTests
    {
        // Позитивные тесты 

        [TestMethod]
        public void Test1()
        {
            // Проверка стандартного расчёта без коэффициентов
            var service = new ProductionService();
            // Вход: Тип 3 (коэф 1.0), Материал 3 (брак 0.5%), Сырьё 1000
            int result = service.GetProductCount(3, 3, 1000, 10, 10);

            // Ожидается: 1000 / (100 * 1.005) = 9
            Assert.AreEqual(9, result);
        }

        [TestMethod]
        public void Test2()
        {
            // Проверка расчёта с учётом коэффициента продукции
            var service = new ProductionService();
            // Вход: Тип 1 (коэф 1.25), Материал 1 (брак 1%), Сырьё 5000
            int result = service.GetProductCount(1, 1, 5000, 5, 4);

            // Ожидается: 5000 / (20 * 1.25 * 1.01) = 198
            Assert.AreEqual(198, result);
        }

        [TestMethod]
        public void Test3()
        {
            // Проверка корректности работы с большими объёмами данных
            var service = new ProductionService();
            int result = service.GetProductCount(3, 3, 1000000, 1, 1);

            Assert.AreEqual(995024, result);
        }


        // Негативные тесты 

        [TestMethod]
        public void Test4()
        {
            // Проверка обработки отрицательного количества сырья
            var service = new ProductionService();
            int result = service.GetProductCount(1, 1, -100, 10, 10);

            Assert.AreEqual(-1, result);
        }

        [TestMethod]
        public void Test5()
        {
            // Проверка защиты от деления на ноль при нулевых размерах
            var service = new ProductionService();
            int result = service.GetProductCount(1, 1, 100, 0, 0);

            Assert.AreEqual(-1, result);
        }

        [TestMethod]
        public void Test6()
        {
            // Проверка обработки некорректного ID типа продукции
            var service = new ProductionService();
            int result = service.GetProductCount(-5, 1, 100, 10, 10);

            Assert.AreEqual(-1, result);
        }

        [TestMethod]
        public void Test7()
        {
            // Мы передаем отрицательную длину (-10). Метод вернет -1 (ошибку)
            // Ждём результат 100

            var service = new ProductionService();
            int result = service.GetProductCount(1, 1, 100, -10, 20);

            Assert.AreEqual(100, result, "Тест провален: ожидали 100, а пришло -1");
        }

        [TestMethod]
        public void Test8()
        {
            // Мы передаем отрицательную ширину (-5). Метод вернет -1
            // Ждём 50

            var service = new ProductionService();
            int result = service.GetProductCount(1, 1, 100, 10, -5);

            Assert.AreEqual(50, result, "Тест провален: ожидали 50, а пришло -1");
        }


    }
}