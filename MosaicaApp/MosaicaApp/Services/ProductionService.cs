using System;

namespace MosaicaApp.Services
{
    public class ProductionService
    {
        // Метод расчёта количества продукции, которое можно получить из заданного сырья
        public int GetProductCount(int productTypeID, int materialTypeID, int materialCount, double param1, double param2)
        {
            // Проверка на корректность входных данных (исключаем отрицательные числа)
            if (productTypeID <= 0 || materialTypeID <= 0 || materialCount <= 0 || param1 <= 0 || param2 <= 0)
                return -1;

            try
            {
                // Получение коэффициента типа продукции (в реальности данные берутся из БД)
                double productCoefficient = GetProductCoefficient(productTypeID);

                // Получение процента брака для материала
                double defectRate = GetMaterialDefectRate(materialTypeID);

                // Расчёт количества сырья на одну единицу продукции (Параметры * Коэффициент)
                double materialPerUnit = param1 * param2 * productCoefficient;

                // Увеличение необходимого сырья с учётом возможных потерь (брака)
                double materialPerUnitWithLoss = materialPerUnit * (1 + defectRate);

                // Итоговый расчёт количества продукции (округление вниз до целого числа)
                int result = (int)(materialCount / materialPerUnitWithLoss);

                return result;
            }
            catch
            {
                return -1;
            }
        }

        // Вспомогательный метод для получения коэффициента продукции
        private double GetProductCoefficient(int id)
        {
            if (id == 1) return 1.25;
            return 1.0;
        }

        // Вспомогательный метод для получения процента брака
        private double GetMaterialDefectRate(int id)
        {
            if (id == 1) return 0.01; // 1% брака
            return 0.005; // 0.5% брака
        }
    }
}