using CollectionApp.Models;
using CollectionApp.Services;

namespace CollectionApp.Forms
{
    // Форма для быстрого изменения статуса и места хранения
    public partial class ChangeLocationStatusForm : Form
    {
        private readonly int itemId;  // ID предмета который редактируем

        public ChangeLocationStatusForm(int id)
        {
            itemId = id;
            InitializeComponent();
            LoadLists();
        }

        // Загрузка справочников
        private void LoadLists()
        {
            // Добавляем пункт "без изменений" для каждого списка
            cmbStatus.Items.Add(new ComboBoxItem("(без изменений)", 0));
            foreach (var status in DataService.GetStatuses())
            {
                cmbStatus.Items.Add(new ComboBoxItem(status.StatusName, status.Id));
            }
            cmbStatus.SelectedIndex = 0;

            cmbLocation.Items.Add(new ComboBoxItem("(без изменений)", 0));
            foreach (var location in DataService.GetLocations())
            {
                cmbLocation.Items.Add(new ComboBoxItem(location.ToString(), location.Id));
            }
            cmbLocation.SelectedIndex = 0;
        }

        // КНОПКА: Сохранить
        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Получаем выбранные значения (null если выбрано "без изменений")
            int? statusId = GetSelectedId(cmbStatus);
            int? locationId = GetSelectedId(cmbLocation);

            // Обновляем в базе
            DataService.UpdateLocationAndStatus(itemId, locationId, statusId);

            DialogResult = DialogResult.OK;
            Close();
        }

        // Получение ID из ComboBox (null если 0)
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