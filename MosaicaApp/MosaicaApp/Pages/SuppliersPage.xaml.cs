using System.Linq;
using System.Windows.Controls;
using MosaicaApp;

namespace MosaicaApp.Pages
{
    public partial class SuppliersPage : Page
    {
        private int _materialId;

        public SuppliersPage(int materialId)
        {
            InitializeComponent();
            _materialId = materialId;
            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            using (var db = new MosaicaDBEntities())
            {
                // Находим название материала для заголовка
                var material = db.Materials.Find(_materialId);
                if (material != null)
                    TxtTitle.Text = $"Поставщики для: {material.MaterialName}";

                // Запрос на получение поставщиков через таблицу поставок (MaterialSupplies)
                // Объединяем таблицы Suppliers и MaterialSupplies по ID поставщика
                var data = (from s in db.Suppliers
                            join ms in db.MaterialSupplies on s.SupplierID equals ms.SupplierID
                            where ms.MaterialID == _materialId
                            select new
                            {
                                s.Name,
                                ms.Date
                            }).ToList();

                // Группируем результаты по имени поставщика, чтобы не было дублей
                // Для каждого поставщика берём самую раннюю дату поставки как дату начала работы
                var result = data.GroupBy(x => x.Name)
                                 .Select(g => new
                                 {
                                     SupplierName = g.Key,
                                     Rating = 10, // Заглушка, так как поле рейтинга отсутствует в таблице Suppliers
                                     StartDate = g.Min(x => x.Date)
                                 }).ToList();

                GridSuppliers.ItemsSource = result;
            }
        }
    }
}