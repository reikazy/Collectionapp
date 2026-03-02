using CollectionApp.Models;
using CollectionApp.Services;

namespace CollectionApp.Forms
{
    // Форма для добавления или редактирования предмета коллекции
    public partial class ItemEditForm : Form
    {
        // Если null - добавляем новый, если не null - редактируем существующий
        private readonly CollectionItem existingItem;

        // Конструктор принимает предмет для редактирования (или null)
        public ItemEditForm(CollectionItem item)
        {
            existingItem = item;
            InitializeComponent();
            LoadLists();  // Загружаем справочники

            if (item != null)
            {
                FillForm(item);  // Заполняем поля данными
            }

            UpdateExtraFields();  // Настраиваем дополнительные поля
        }

        // Загрузка справочников в выпадающие списки
        private void LoadLists()
        {
            // Статусы
            cmbStatus.Items.Add(new ComboBoxItem("(нет)", 0));
            foreach (var status in DataService.GetStatuses())
            {
                cmbStatus.Items.Add(new ComboBoxItem(status.StatusName, status.Id));
            }
            cmbStatus.SelectedIndex = 0;

            // Места хранения
            cmbLocation.Items.Add(new ComboBoxItem("(нет)", 0));
            foreach (var location in DataService.GetLocations())
            {
                cmbLocation.Items.Add(new ComboBoxItem(location.ToString(), location.Id));
            }
            cmbLocation.SelectedIndex = 0;
        }

        // Заполнение формы данными существующего предмета
        private void FillForm(CollectionItem item)
        {
            cmbType.Text = item.ItemType;
            txtName.Text = item.Name;
            txtCategory.Text = item.Category;
            nudYear.Value = item.Year ?? 2000;
            cmbCondition.Text = item.Condition;
            cmbRarity.Text = item.Rarity;
            nudValue.Value = item.EstimatedValue;

            // Выбираем статус и место по ID
            SelectById(cmbStatus, item.StatusId ?? 0);
            SelectById(cmbLocation, item.StorageLocationId ?? 0);

            // Заполняем специфичные поля в зависимости от типа
            if (item is Coin coin)
            {
                txtExtra1.Text = coin.Metal;
                txtExtra2.Text = coin.Denomination;
                txtExtra3.Text = coin.Country;
            }
            else if (item is Stamp stamp)
            {
                txtExtra1.Text = stamp.Series;
                txtExtra2.Text = stamp.Perforation;
                txtExtra3.Text = stamp.IssuingCountry;
            }
            else if (item is Antique antique)
            {
                txtExtra1.Text = antique.Author;
                txtExtra2.Text = antique.Material;
                txtExtra3.Text = antique.Period;
            }
        }

        // Выбор элемента в ComboBox по ID
        private void SelectById(ComboBox combo, int id)
        {
            foreach (var item in combo.Items)
            {
                if (item is ComboBoxItem cbItem && cbItem.Value is int itemId && itemId == id)
                {
                    combo.SelectedItem = item;
                    return;
                }
            }
        }

        // Когда меняется тип предмета - меняются подписи доп. полей
        private void CmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateExtraFields();
        }

        // Обновление подписей дополнительных полей
        private void UpdateExtraFields()
        {
            string type = cmbType.Text;

            if (type == "Coin")
            {
                lblExtra1.Text = "Металл:";
                lblExtra2.Text = "Номинал:";
                lblExtra3.Text = "Страна:";
            }
            else if (type == "Stamp")
            {
                lblExtra1.Text = "Серия:";
                lblExtra2.Text = "Перфорация:";
                lblExtra3.Text = "Страна выпуска:";
            }
            else  // Antique
            {
                lblExtra1.Text = "Автор/Мастер:";
                lblExtra2.Text = "Материал:";
                lblExtra3.Text = "Период:";
            }
        }

        // КНОПКА: Сохранить
        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название!");
                return;
            }

            // Получаем выбранные значения из списков
            int? statusId = GetSelectedId(cmbStatus);
            int? locationId = GetSelectedId(cmbLocation);

            // Создаем или обновляем предмет нужного типа
            CollectionItem item;
            if (cmbType.Text == "Coin")
            {
                item = existingItem as Coin ?? new Coin();
                var coin = (Coin)item;
                coin.Metal = txtExtra1.Text;
                coin.Denomination = txtExtra2.Text;
                coin.Country = txtExtra3.Text;
            }
            else if (cmbType.Text == "Stamp")
            {
                item = existingItem as Stamp ?? new Stamp();
                var stamp = (Stamp)item;
                stamp.Series = txtExtra1.Text;
                stamp.Perforation = txtExtra2.Text;
                stamp.IssuingCountry = txtExtra3.Text;
            }
            else
            {
                item = existingItem as Antique ?? new Antique();
                var antique = (Antique)item;
                antique.Author = txtExtra1.Text;
                antique.Material = txtExtra2.Text;
                antique.Period = txtExtra3.Text;
            }

            // Заполняем общие поля
            item.Name = txtName.Text.Trim();
            item.Category = txtCategory.Text.Trim();
            item.Year = (int)nudYear.Value;
            item.Condition = cmbCondition.Text;
            item.Rarity = cmbRarity.Text;
            item.EstimatedValue = nudValue.Value;
            item.StatusId = statusId;
            item.StorageLocationId = locationId;

            // Сохраняем
            if (existingItem == null)
            {
                DataService.AddItem(item);  // Новый
            }
            else
            {
                DataService.UpdateItem(item);  // Существующий
            }

            DialogResult = DialogResult.OK;  // Сообщаем что все ок
            Close();
        }

        // Получение ID из выбранного элемента ComboBox
        private int? GetSelectedId(ComboBox combo)
        {
            var selected = combo.SelectedItem as ComboBoxItem;
            if (selected != null && selected.Value is int id && id > 0)
            {
                return id;
            }
            return null;
        }

        // КНОПКА: Отмена
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}