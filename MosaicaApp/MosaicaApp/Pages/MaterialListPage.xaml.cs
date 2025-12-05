using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;
using MosaicaApp;

namespace MosaicaApp.Pages
{
    public partial class MaterialListPage : Page
    {
        // Локальный список для хранения загруженных данных (чтобы фильтровать без повторных запросов к БД)
        private List<MaterialDisplay> _allMaterials = new List<MaterialDisplay>();

        public MaterialListPage()
        {
            InitializeComponent();

            // Подписываемся на событие загрузки, чтобы обновлять список при возврате на страницу
            this.Loaded += MaterialListPage_Loaded;
        }

        private void MaterialListPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadFilters();
            LoadData();
            UpdateUIByRole();
        }

        // Скрытие элементов интерфейса в зависимости от роли пользователя
        private void UpdateUIByRole()
        {
            // Если роль 0 (Гость), скрываем кнопку добавления
            if (App.CurrentUserRole == 0)
                BtnAdd.Visibility = Visibility.Collapsed;
            else
                BtnAdd.Visibility = Visibility.Visible;
        }

        // Загрузка списка типов материалов в фильтр
        private void LoadFilters()
        {
            CmbFilter.Items.Clear();
            CmbFilter.Items.Add("Все типы");

            using (var db = new MosaicaDBEntities())
            {
                var types = db.MaterialTypes.ToList();
                foreach (var t in types)
                    CmbFilter.Items.Add(t.TypeName);
            }
            CmbFilter.SelectedIndex = 0;
        }

        // Основной метод получения данных из БД и выполнения расчётов
        private void LoadData()
        {
            using (var db = new MosaicaDBEntities())
            {
                var materialsData = db.Materials.ToList();
                _allMaterials.Clear();

                foreach (var m in materialsData)
                {
                    // Создаём объект для отображения в списке
                    var item = new MaterialDisplay
                    {
                        MaterialID = m.MaterialID,
                        MaterialTypeAndName = $"{m.MaterialTypes.TypeName} | {m.MaterialName}",
                        TypeName = m.MaterialTypes.TypeName,
                        MinQtyStr = $"Минимальное количество: {m.MinQuantity} {m.Unit}",
                        StockQtyStr = $"Остаток: {m.StockQuantity} {m.Unit}",
                        PriceStr = $"Цена: {m.Cost:N2} р. / {m.Unit}",
                        CostValue = m.Cost,
                        StockValue = m.StockQuantity
                    };

                    // Устанавливаем картинку или заглушку, если путь пустой
                    item.ImagePath = string.IsNullOrEmpty(m.Image) ? "/Resources/picture.png" : m.Image;

                    // --- Алгоритм Модуля 2: Расчёт стоимости необходимой партии ---
                    // Считаем только если текущего количества меньше минимума
                    if (m.StockQuantity < m.MinQuantity)
                    {
                        // Сколько единиц не хватает до нормы
                        double needed = m.MinQuantity - m.StockQuantity;

                        // Сколько полных упаковок нужно докупить (округляем вверх)
                        int packs = (int)Math.Ceiling(needed / (double)m.CountInPack);

                        // Итоговая стоимость закупки
                        decimal cost = packs * m.CountInPack * m.Cost;

                        item.BatchCostStr = $"Стоимость партии: {cost:N2} р.";
                        // Можно выделить цветом, если требуется
                        item.BackgroundColor = Brushes.White;
                    }
                    else
                    {
                        item.BatchCostStr = "Стоимость партии: 0,00 р.";
                        item.BackgroundColor = Brushes.White;
                    }

                    _allMaterials.Add(item);
                }
            }

            // Применяем текущие фильтры к загруженным данным
            ApplyFiltersAndSort();
        }

        // Логика фильтрации, поиска и сортировки
        private void ApplyFiltersAndSort()
        {
            var filtered = _allMaterials.AsEnumerable();

            // Поиск по наименованию (без учёта регистра)
            if (!string.IsNullOrWhiteSpace(TxtSearch.Text))
                filtered = filtered.Where(x => x.MaterialTypeAndName.ToLower().Contains(TxtSearch.Text.ToLower()));

            // Фильтрация по выбранному типу
            if (CmbFilter.SelectedIndex > 0)
                filtered = filtered.Where(x => x.TypeName == CmbFilter.SelectedItem.ToString());

            // Сортировка по выбранному критерию
            switch (CmbSort.SelectedIndex)
            {
                case 1: filtered = filtered.OrderBy(x => x.CostValue); break; // Цена возр.
                case 2: filtered = filtered.OrderByDescending(x => x.CostValue); break; // Цена убыв.
                case 3: filtered = filtered.OrderBy(x => x.StockValue); break; // Остаток возр.
                case 4: filtered = filtered.OrderByDescending(x => x.StockValue); break; // Остаток убыв.
            }

            LViewMaterials.ItemsSource = filtered.ToList();
        }

        // Обработчики изменений в полях фильтрации
        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) => ApplyFiltersAndSort();
        private void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFiltersAndSort();
        private void CmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFiltersAndSort();

        // Переход к списку поставщиков (Модуль 4)
        private void BtnSuppliers_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            NavigationService.Navigate(new SuppliersPage(id));
        }

        // Двойной клик для редактирования материала (Модуль 3)
        private void LViewMaterials_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (App.CurrentUserRole == 0) return; // Гостям запрещено

            var selected = LViewMaterials.SelectedItem as MaterialDisplay;
            if (selected != null)
            {
                using (var db = new MosaicaDBEntities())
                {
                    // Находим актуальный объект в БД и передаём его на форму редактирования
                    var material = db.Materials.Find(selected.MaterialID);
                    NavigationService.Navigate(new AddEditPage(material));
                }
            }
        }

        // Переход к созданию нового материала
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditPage(null));
        }
    }

    // Класс-модель для привязки данных в XAML
    public class MaterialDisplay
    {
        public int MaterialID { get; set; }
        public string MaterialTypeAndName { get; set; }
        public string TypeName { get; set; }
        public string MinQtyStr { get; set; }
        public string StockQtyStr { get; set; }
        public string PriceStr { get; set; }
        public string BatchCostStr { get; set; }
        public string ImagePath { get; set; }
        public Brush BackgroundColor { get; set; }

        // Поля для правильной числовой сортировки
        public decimal CostValue { get; set; }
        public double StockValue { get; set; }
    }
}