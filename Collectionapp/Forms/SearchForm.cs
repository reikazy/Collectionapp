using CollectionApp.Models;
using CollectionApp.Services;

namespace CollectionApp.Forms
{
    // Форма поиска предметов по разным критериям
    public partial class SearchForm : Form
    {
        public SearchForm()
        {
            InitializeComponent();
            LoadTypes();
        }

        // Загрузка типов предметов
        private void LoadTypes()
        {
            cmbType.Items.Add(new ComboBoxItem("Все", ""));
            cmbType.Items.Add(new ComboBoxItem("Монеты", "Coin"));
            cmbType.Items.Add(new ComboBoxItem("Марки", "Stamp"));
            cmbType.Items.Add(new ComboBoxItem("Антиквариат", "Antique"));
            cmbType.SelectedIndex = 0;
        }

        // КНОПКА: Найти
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            // Получаем параметры поиска из полей формы
            string type = (cmbType.SelectedItem as ComboBoxItem)?.Value as string;
            string name = txtName.Text.Trim();        // Название - из txtName
            string category = txtCategory.Text.Trim(); // Категория - из txtCategory
            decimal minPrice = nudMin.Value;
            decimal maxPrice = nudMax.Value;

            // Проверка: если цены некорректные - меняем местами
            if (minPrice > maxPrice)
            {
                decimal temp = minPrice;
                minPrice = maxPrice;
                maxPrice = temp;
            }

            // Ищем через сервис
            var results = DataService.Search(type, category, name, minPrice, maxPrice);

            // Показываем результаты
            ShowResults(results);
        }

        // Отображение результатов в таблице
        private void ShowResults(List<CollectionItem> items)
        {
            var display = items.Select(item => new
            {
                item.Id,
                Тип = TranslateType(item.ItemType),
                Название = item.Name,
                Категория = item.Category ?? "-",
                Год = item.Year?.ToString() ?? "-",
                Состояние = item.Condition ?? "-",
                Стоимость = item.EstimatedValue,
                Статус = item.Status?.StatusName ?? "-",
                МестоХранения = item.StorageLocation?.ToString() ?? "-"
            }).ToList();

            dgvResults.DataSource = display;

            if (dgvResults.Columns["Id"] != null)
            {
                dgvResults.Columns["Id"].Visible = false;
            }

            lblCount.Text = $"Найдено: {items.Count}";

        }

        // Перевод типа на русский
        private string TranslateType(string type)
        {
            switch (type)
            {
                case "Coin": return "Монета";
                case "Stamp": return "Марка";
                case "Antique": return "Антиквариат";
                default: return type;
            }
        }

    }
}