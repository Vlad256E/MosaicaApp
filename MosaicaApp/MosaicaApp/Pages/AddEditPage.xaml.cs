using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Microsoft.Win32;
using MosaicaApp;

namespace MosaicaApp.Pages
{
    public partial class AddEditPage : Page
    {
        private Materials _currentMaterial = new Materials();

        public AddEditPage(Materials selectedMaterial)
        {
            InitializeComponent();

            // Если передан материал — это режим редактирования, иначе — добавления
            if (selectedMaterial != null)
                _currentMaterial = selectedMaterial;

            LoadData();
        }

        // Загрузка начальных данных на форму
        private void LoadData()
        {
            using (var db = new MosaicaDBEntities())
            {
                CmbType.ItemsSource = db.MaterialTypes.ToList();
            }

            // Заполнение полей значениями из объекта
            TxtName.Text = _currentMaterial.MaterialName;
            TxtUnit.Text = _currentMaterial.Unit;
            TxtStock.Text = _currentMaterial.StockQuantity.ToString();
            TxtCountInPack.Text = _currentMaterial.CountInPack.ToString();
            TxtMinQty.Text = _currentMaterial.MinQuantity.ToString();
            TxtCost.Text = _currentMaterial.Cost.ToString("F2"); // Формат с двумя знаками после запятой
            TxtImage.Text = _currentMaterial.Image;

            UpdateImagePreview();

            // Установка выбранного типа в выпадающем списке
            if (_currentMaterial.MaterialTypeID > 0)
            {
                CmbType.SelectedValuePath = "MaterialTypeID";
                CmbType.SelectedValue = _currentMaterial.MaterialTypeID;
            }
        }

        // Обновление превью картинки, если путь корректен
        private void UpdateImagePreview()
        {
            if (!string.IsNullOrEmpty(TxtImage.Text))
            {
                try
                {
                    ImgPreview.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(TxtImage.Text));
                }
                catch
                {
                    ImgPreview.Source = null;
                }
            }
        }

        // Обработчик кнопки "Обзор" для выбора файла
        private void BtnSelectImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Изображения|*.png;*.jpeg;*.jpg|Все файлы|*.*";

            if (dlg.ShowDialog() == true)
            {
                TxtImage.Text = dlg.FileName;
                UpdateImagePreview();
            }
        }

        // Сохранение данных в БД
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            // Проверка на заполненность обязательных полей
            if (string.IsNullOrWhiteSpace(TxtName.Text)) errors.AppendLine("Введите наименование!");
            if (CmbType.SelectedValue == null) errors.AppendLine("Выберите тип материала!");

            // Проверка числовых полей на корректность и положительные значения
            if (!decimal.TryParse(TxtCost.Text, out decimal cost) || cost < 0)
                errors.AppendLine("Стоимость должна быть положительным числом!");
            if (!double.TryParse(TxtStock.Text, out double stock))
                errors.AppendLine("Некорректное количество на складе!");
            if (!int.TryParse(TxtCountInPack.Text, out int pack) || pack <= 0)
                errors.AppendLine("Количество в упаковке должно быть больше 0!");
            if (!double.TryParse(TxtMinQty.Text, out double minQty) || minQty < 0)
                errors.AppendLine("Минимальное количество не может быть отрицательным!");

            // Если есть ошибки, выводим их и прерываем сохранение
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = new MosaicaDBEntities())
                {
                    // Определяем, создаём новый объект или редактируем старый
                    var material = _currentMaterial.MaterialID == 0
                        ? new Materials()
                        : db.Materials.Find(_currentMaterial.MaterialID);

                    // Запись значений из полей формы в объект
                    material.MaterialName = TxtName.Text;
                    material.MaterialTypeID = (int)CmbType.SelectedValue;
                    material.Unit = TxtUnit.Text;
                    material.StockQuantity = stock;
                    material.CountInPack = pack;
                    material.MinQuantity = minQty;
                    material.Cost = cost;
                    material.Image = TxtImage.Text;

                    // Если это новый материал, добавляем его в таблицу
                    if (_currentMaterial.MaterialID == 0)
                        db.Materials.Add(material);

                    db.SaveChanges(); // Фиксация изменений в БД
                    MessageBox.Show("Данные успешно сохранены!");
                    NavigationService.GoBack();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при работе с БД: " + ex.Message);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}