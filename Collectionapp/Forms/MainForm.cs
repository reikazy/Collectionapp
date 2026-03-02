using CollectionApp.Models;
using CollectionApp.Services;

namespace CollectionApp.Forms
{
    // Главная форма программы - здесь вся логика работы
    public partial class MainForm : Form
    {
        // Конструктор - вызывается при создании формы
        public MainForm()
        {
            InitializeComponent();  // Создает все кнопки и поля (из .Designer.cs)
            LoadData();             // Загружаем данные в списки
            RefreshTable();         // Показываем все предметы в таблице
        }

        // Загружаем справочники в выпадающие списки
        private void LoadData()
        {
            // Список статусов
            cmbStatus.Items.Add(new ComboBoxItem("Все", 0));
            foreach (var status in DataService.GetStatuses())
            {
                cmbStatus.Items.Add(new ComboBoxItem(status.StatusName, status.Id));
            }
            cmbStatus.SelectedIndex = 0;  // Выбираем первый элемент

            // Список типов предметов
            cmbType.Items.Add(new ComboBoxItem("Все", ""));
            cmbType.Items.Add(new ComboBoxItem("Монеты", "Coin"));
            cmbType.Items.Add(new ComboBoxItem("Марки", "Stamp"));
            cmbType.Items.Add(new ComboBoxItem("Антиквариат", "Antique"));
            cmbType.SelectedIndex = 0;
        }

        // Обновление таблицы с данными
        private void RefreshTable(List<CollectionItem> items = null)
        {
            // Если список не передан - берем все предметы
            if (items == null)
            {
                items = DataService.GetAllItems();
            }

            // Преобразуем данные для отображения (переводим типы, заменяем null на "-")
            var displayData = items.Select(item => new
            {
                item.Id,  // ID скрыт, но нужен для работы
                Тип = TranslateType(item.ItemType),
                Название = item.Name,
                Категория = item.Category ?? "-",
                Год = item.Year?.ToString() ?? "-",
                Состояние = item.Condition ?? "-",
                Редкость = item.Rarity ?? "-",
                Стоимость = item.EstimatedValue,
                Статус = item.Status?.StatusName ?? "-",
                МестоХранения = item.StorageLocation?.ToString() ?? "-"
            }).ToList();

            // Привязываем данные к таблице
            dgvItems.DataSource = displayData;

            // Скрываем колонку ID (она нужна только программе)
            if (dgvItems.Columns["Id"] != null)
            {
                dgvItems.Columns["Id"].Visible = false;
            }

            // Показываем количество в статусной строке
            tsslInfo.Text = $"Всего предметов: {items.Count}";
        }

        // Перевод типа с английского на русский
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

        // КНОПКА: Применить фильтр
        private void BtnFilter_Click(object sender, EventArgs e)
        {
            // Получаем все предметы
            var items = DataService.GetAllItems();

            // Фильтр по статусу
            var selectedStatus = cmbStatus.SelectedItem as ComboBoxItem;
            if (selectedStatus != null && selectedStatus.Value is int statusId && statusId > 0)
            {
                items = items.Where(i => i.StatusId == statusId).ToList();
            }

            // Фильтр по типу
            var selectedType = cmbType.SelectedItem as ComboBoxItem;
            if (selectedType != null && selectedType.Value is string type && !string.IsNullOrEmpty(type))
            {
                items = items.Where(i => i.ItemType == type).ToList();
            }

            // Фильтр по цене
            items = items.Where(i =>
                i.EstimatedValue >= nudMinValue.Value &&
                i.EstimatedValue <= nudMaxValue.Value
            ).ToList();

            // Показываем отфильтрованные
            RefreshTable(items);
        }

        // КНОПКА: Сбросить фильтр
        private void BtnClearFilter_Click(object sender, EventArgs e)
        {
            cmbStatus.SelectedIndex = 0;
            cmbType.SelectedIndex = 0;
            nudMinValue.Value = 0;
            nudMaxValue.Value = 10000000;
            RefreshTable();
        }

        // КНОПКА: Добавить новый предмет
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            // Открываем форму редактирования (null = новый предмет)
            var editForm = new ItemEditForm(null);

            // Если пользователь нажал "Сохранить"
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadData();      // Обновляем списки (могли добавиться статусы)
                RefreshTable();  // Обновляем таблицу
            }
        }

        // КНОПКА: Редактировать выбранный предмет
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            // Проверяем, выбрана ли строка в таблице
            if (dgvItems.CurrentRow == null)
            {
                MessageBox.Show("Выберите предмет для редактирования!");
                return;
            }

            // Получаем ID из выбранной строки
            int id = (int)dgvItems.CurrentRow.Cells["Id"].Value;

            // Находим предмет в базе
            var item = DataService.GetAllItems().FirstOrDefault(i => i.Id == id);
            if (item == null) return;

            // Открываем форму редактирования с этим предметом
            var editForm = new ItemEditForm(item);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                RefreshTable();
            }
        }

        // КНОПКА: Удалить выбранный предмет
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null)
            {
                MessageBox.Show("Выберите предмет для удаления!");
                return;
            }

            int id = (int)dgvItems.CurrentRow.Cells["Id"].Value;

            // Спрашиваем подтверждение
            var result = MessageBox.Show(
                "Удалить выбранный предмет?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                DataService.DeleteItem(id);
                RefreshTable();
            }
        }

        // КНОПКА: Изменить место хранения и статус
        private void BtnChangeLocationStatus_Click(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null)
            {
                MessageBox.Show("Выберите предмет в таблице!");
                return;
            }

            int id = (int)dgvItems.CurrentRow.Cells["Id"].Value;

            var form = new ChangeLocationStatusForm(id);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
                RefreshTable();
            }
        }

        // КНОПКА: Открыть окно поиска
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            var searchForm = new SearchForm();
            searchForm.ShowDialog();  // Модальное окно (блокирует главную форму)
        }

        // КНОПКА: Загрузить тестовые данные
        private void BtnSeedData_Click(object sender, EventArgs e)
        {
            DataService.SeedFakeData();
            LoadData();
            RefreshTable();
            MessageBox.Show("Тестовые данные загружены!");
        }
    }
}