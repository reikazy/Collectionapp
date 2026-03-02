namespace CollectionApp.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvItems = new DataGridView();
            gbFilters = new GroupBox();
            label1 = new Label();
            cmbStatus = new ComboBox();
            label2 = new Label();
            cmbType = new ComboBox();
            label3 = new Label();
            nudMinValue = new NumericUpDown();
            label4 = new Label();
            nudMaxValue = new NumericUpDown();
            btnFilter = new Button();
            btnClearFilter = new Button();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnChangeLocationStatus = new Button();
            btnSearch = new Button();
            btnSeedData = new Button();
            statusStrip1 = new StatusStrip();
            tsslInfo = new ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            gbFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMinValue).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxValue).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.BackgroundColor = Color.White;
            dgvItems.Location = new Point(10, 100);
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersVisible = false;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Size = new Size(1065, 510);
            dgvItems.TabIndex = 0;
            // 
            // gbFilters
            // 
            gbFilters.Controls.Add(label1);
            gbFilters.Controls.Add(cmbStatus);
            gbFilters.Controls.Add(label2);
            gbFilters.Controls.Add(cmbType);
            gbFilters.Controls.Add(label3);
            gbFilters.Controls.Add(nudMinValue);
            gbFilters.Controls.Add(label4);
            gbFilters.Controls.Add(nudMaxValue);
            gbFilters.Controls.Add(btnFilter);
            gbFilters.Controls.Add(btnClearFilter);
            gbFilters.Location = new Point(10, 10);
            gbFilters.Name = "gbFilters";
            gbFilters.Size = new Size(1065, 80);
            gbFilters.TabIndex = 1;
            gbFilters.TabStop = false;
            gbFilters.Text = "Фильтры";
            // 
            // label1
            // 
            label1.Location = new Point(10, 25);
            label1.Name = "label1";
            label1.Size = new Size(46, 15);
            label1.TabIndex = 0;
            label1.Text = "Статус:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Location = new Point(70, 22);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(150, 23);
            cmbStatus.TabIndex = 1;
            // 
            // label2
            // 
            label2.Location = new Point(240, 25);
            label2.Name = "label2";
            label2.Size = new Size(30, 15);
            label2.TabIndex = 2;
            label2.Text = "Тип:";
            // 
            // cmbType
            // 
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Location = new Point(278, 22);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(130, 23);
            cmbType.TabIndex = 3;
            // 
            // label3
            // 
            label3.Location = new Point(430, 25);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 4;
            label3.Text = "Цена от:";
            // 
            // nudMinValue
            // 
            nudMinValue.DecimalPlaces = 2;
            nudMinValue.Location = new Point(488, 22);
            nudMinValue.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudMinValue.Name = "nudMinValue";
            nudMinValue.Size = new Size(100, 23);
            nudMinValue.TabIndex = 5;
            // 
            // label4
            // 
            label4.Location = new Point(594, 25);
            label4.Name = "label4";
            label4.Size = new Size(27, 15);
            label4.TabIndex = 6;
            label4.Text = "до:";
            // 
            // nudMaxValue
            // 
            nudMaxValue.DecimalPlaces = 2;
            nudMaxValue.Location = new Point(627, 22);
            nudMaxValue.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudMaxValue.Name = "nudMaxValue";
            nudMaxValue.Size = new Size(100, 23);
            nudMaxValue.TabIndex = 7;
            nudMaxValue.Value = new decimal(new int[] { 10000000, 0, 0, 0 });
            // 
            // btnFilter
            // 
            btnFilter.BackColor = Color.White;
            btnFilter.ForeColor = Color.Black;
            btnFilter.Location = new Point(740, 20);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(100, 28);
            btnFilter.TabIndex = 8;
            btnFilter.Text = "Применить";
            btnFilter.UseVisualStyleBackColor = false;
            btnFilter.Click += BtnFilter_Click;
            // 
            // btnClearFilter
            // 
            btnClearFilter.BackColor = Color.Transparent;
            btnClearFilter.ForeColor = Color.Black;
            btnClearFilter.Location = new Point(850, 20);
            btnClearFilter.Name = "btnClearFilter";
            btnClearFilter.Size = new Size(90, 28);
            btnClearFilter.TabIndex = 9;
            btnClearFilter.Text = "Сбросить";
            btnClearFilter.UseVisualStyleBackColor = false;
            btnClearFilter.Click += BtnClearFilter_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Transparent;
            btnAdd.ForeColor = Color.Black;
            btnAdd.Location = new Point(1083, 100);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(200, 36);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Добавить предмет";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += BtnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.White;
            btnEdit.ForeColor = Color.Black;
            btnEdit.Location = new Point(1083, 150);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(200, 36);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Редактировать";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += BtnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Transparent;
            btnDelete.ForeColor = Color.Black;
            btnDelete.Location = new Point(1083, 200);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(200, 36);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += BtnDelete_Click;
            // 
            // btnChangeLocationStatus
            // 
            btnChangeLocationStatus.BackColor = Color.Transparent;
            btnChangeLocationStatus.ForeColor = Color.Black;
            btnChangeLocationStatus.Location = new Point(1083, 260);
            btnChangeLocationStatus.Name = "btnChangeLocationStatus";
            btnChangeLocationStatus.Size = new Size(200, 36);
            btnChangeLocationStatus.TabIndex = 5;
            btnChangeLocationStatus.Text = "Место / Статус";
            btnChangeLocationStatus.UseVisualStyleBackColor = false;
            btnChangeLocationStatus.Click += BtnChangeLocationStatus_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.Transparent;
            btnSearch.ForeColor = Color.Black;
            btnSearch.Location = new Point(1083, 320);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(200, 36);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Поиск...";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += BtnSearch_Click;
            // 
            // btnSeedData
            // 
            btnSeedData.BackColor = Color.Transparent;
            btnSeedData.ForeColor = Color.Black;
            btnSeedData.Location = new Point(1083, 390);
            btnSeedData.Name = "btnSeedData";
            btnSeedData.Size = new Size(200, 36);
            btnSeedData.TabIndex = 7;
            btnSeedData.Text = "Загрузить тест. данные";
            btnSeedData.UseVisualStyleBackColor = false;
            btnSeedData.Click += BtnSeedData_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { tsslInfo });
            statusStrip1.Location = new Point(0, 619);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1289, 22);
            statusStrip1.TabIndex = 8;
            // 
            // tsslInfo
            // 
            tsslInfo.Name = "tsslInfo";
            tsslInfo.Size = new Size(38, 17);
            tsslInfo.Text = "Готов";
            // 
            // MainForm
            // 
            BackColor = Color.FromArgb(245, 245, 250);
            ClientSize = new Size(1289, 641);
            Controls.Add(dgvItems);
            Controls.Add(gbFilters);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnChangeLocationStatus);
            Controls.Add(btnSearch);
            Controls.Add(btnSeedData);
            Controls.Add(statusStrip1);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Управление коллекцией";
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            gbFilters.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudMinValue).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxValue).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.GroupBox gbFilters;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.NumericUpDown nudMinValue;
        private System.Windows.Forms.NumericUpDown nudMaxValue;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnClearFilter;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnChangeLocationStatus;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnSeedData;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tsslInfo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}