namespace CollectionApp.Forms
{
    partial class ItemEditForm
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
            cmbType = new ComboBox();
            txtName = new TextBox();
            txtCategory = new TextBox();
            nudYear = new NumericUpDown();
            cmbCondition = new ComboBox();
            cmbRarity = new ComboBox();
            nudValue = new NumericUpDown();
            cmbStatus = new ComboBox();
            cmbLocation = new ComboBox();
            pnlExtra = new Panel();
            lblExtra1 = new Label();
            txtExtra1 = new TextBox();
            lblExtra2 = new Label();
            txtExtra2 = new TextBox();
            lblExtra3 = new Label();
            txtExtra3 = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            lblType = new Label();
            lblName = new Label();
            lblCategory = new Label();
            lblYear = new Label();
            lblCondition = new Label();
            lblRarity = new Label();
            lblValue = new Label();
            lblStatus = new Label();
            lblLocation = new Label();
            ((System.ComponentModel.ISupportInitialize)nudYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudValue).BeginInit();
            pnlExtra.SuspendLayout();
            SuspendLayout();
            // 
            // cmbType
            // 
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Items.AddRange(new object[] { "Coin", "Stamp", "Antique" });
            cmbType.Location = new Point(155, 15);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(270, 23);
            cmbType.TabIndex = 1;
            cmbType.SelectedIndexChanged += CmbType_SelectedIndexChanged;
            // 
            // txtName
            // 
            txtName.Location = new Point(155, 53);
            txtName.Name = "txtName";
            txtName.Size = new Size(270, 23);
            txtName.TabIndex = 3;
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(155, 91);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(270, 23);
            txtCategory.TabIndex = 5;
            // 
            // nudYear
            // 
            nudYear.Location = new Point(155, 129);
            nudYear.Maximum = new decimal(new int[] { 2024, 0, 0, 0 });
            nudYear.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudYear.Name = "nudYear";
            nudYear.Size = new Size(270, 23);
            nudYear.TabIndex = 7;
            nudYear.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            // 
            // cmbCondition
            // 
            cmbCondition.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCondition.Items.AddRange(new object[] { "Отличное", "Хорошее", "Удовлетворительное", "Плохое" });
            cmbCondition.Location = new Point(155, 167);
            cmbCondition.Name = "cmbCondition";
            cmbCondition.Size = new Size(270, 23);
            cmbCondition.TabIndex = 9;
            // 
            // cmbRarity
            // 
            cmbRarity.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRarity.Items.AddRange(new object[] { "Обычная", "Редкая", "Очень редкая", "Уникальная" });
            cmbRarity.Location = new Point(155, 205);
            cmbRarity.Name = "cmbRarity";
            cmbRarity.Size = new Size(270, 23);
            cmbRarity.TabIndex = 11;
            // 
            // nudValue
            // 
            nudValue.DecimalPlaces = 2;
            nudValue.Location = new Point(155, 243);
            nudValue.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudValue.Name = "nudValue";
            nudValue.Size = new Size(270, 23);
            nudValue.TabIndex = 13;
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Location = new Point(155, 281);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(270, 23);
            cmbStatus.TabIndex = 15;
            // 
            // cmbLocation
            // 
            cmbLocation.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLocation.Location = new Point(155, 319);
            cmbLocation.Name = "cmbLocation";
            cmbLocation.Size = new Size(270, 23);
            cmbLocation.TabIndex = 17;
            // 
            // pnlExtra
            // 
            pnlExtra.BackColor = Color.Transparent;
            pnlExtra.Controls.Add(lblExtra1);
            pnlExtra.Controls.Add(txtExtra1);
            pnlExtra.Controls.Add(lblExtra2);
            pnlExtra.Controls.Add(txtExtra2);
            pnlExtra.Controls.Add(lblExtra3);
            pnlExtra.Controls.Add(txtExtra3);
            pnlExtra.Location = new Point(0, 357);
            pnlExtra.Name = "pnlExtra";
            pnlExtra.Size = new Size(450, 110);
            pnlExtra.TabIndex = 18;
            // 
            // lblExtra1
            // 
            lblExtra1.Location = new Point(15, 10);
            lblExtra1.Name = "lblExtra1";
            lblExtra1.Size = new Size(130, 15);
            lblExtra1.TabIndex = 0;
            // 
            // txtExtra1
            // 
            txtExtra1.Location = new Point(155, 8);
            txtExtra1.Name = "txtExtra1";
            txtExtra1.Size = new Size(270, 23);
            txtExtra1.TabIndex = 1;
            // 
            // lblExtra2
            // 
            lblExtra2.Location = new Point(15, 42);
            lblExtra2.Name = "lblExtra2";
            lblExtra2.Size = new Size(130, 15);
            lblExtra2.TabIndex = 2;
            // 
            // txtExtra2
            // 
            txtExtra2.Location = new Point(155, 40);
            txtExtra2.Name = "txtExtra2";
            txtExtra2.Size = new Size(270, 23);
            txtExtra2.TabIndex = 3;
            // 
            // lblExtra3
            // 
            lblExtra3.Location = new Point(15, 74);
            lblExtra3.Name = "lblExtra3";
            lblExtra3.Size = new Size(130, 15);
            lblExtra3.TabIndex = 4;
            // 
            // txtExtra3
            // 
            txtExtra3.Location = new Point(155, 72);
            txtExtra3.Name = "txtExtra3";
            txtExtra3.Size = new Size(270, 23);
            txtExtra3.TabIndex = 5;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Transparent;
            btnSave.ForeColor = Color.Black;
            btnSave.Location = new Point(155, 475);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(130, 32);
            btnSave.TabIndex = 19;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.ForeColor = Color.Black;
            btnCancel.Location = new Point(295, 475);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 32);
            btnCancel.TabIndex = 20;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // lblType
            // 
            lblType.Location = new Point(15, 18);
            lblType.Name = "lblType";
            lblType.Size = new Size(130, 15);
            lblType.TabIndex = 0;
            lblType.Text = "Тип предмета:";
            // 
            // lblName
            // 
            lblName.Location = new Point(15, 56);
            lblName.Name = "lblName";
            lblName.Size = new Size(130, 15);
            lblName.TabIndex = 2;
            lblName.Text = "Название:";
            // 
            // lblCategory
            // 
            lblCategory.Location = new Point(15, 94);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(130, 15);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "Категория:";
            // 
            // lblYear
            // 
            lblYear.Location = new Point(15, 132);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(130, 15);
            lblYear.TabIndex = 6;
            lblYear.Text = "Год:";
            // 
            // lblCondition
            // 
            lblCondition.Location = new Point(15, 170);
            lblCondition.Name = "lblCondition";
            lblCondition.Size = new Size(130, 15);
            lblCondition.TabIndex = 8;
            lblCondition.Text = "Состояние:";
            // 
            // lblRarity
            // 
            lblRarity.Location = new Point(15, 208);
            lblRarity.Name = "lblRarity";
            lblRarity.Size = new Size(130, 15);
            lblRarity.TabIndex = 10;
            lblRarity.Text = "Редкость:";
            // 
            // lblValue
            // 
            lblValue.Location = new Point(15, 246);
            lblValue.Name = "lblValue";
            lblValue.Size = new Size(130, 15);
            lblValue.TabIndex = 12;
            lblValue.Text = "Стоимость (руб.):";
            // 
            // lblStatus
            // 
            lblStatus.Location = new Point(15, 284);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(130, 15);
            lblStatus.TabIndex = 14;
            lblStatus.Text = "Статус:";
            // 
            // lblLocation
            // 
            lblLocation.Location = new Point(15, 322);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(130, 15);
            lblLocation.TabIndex = 16;
            lblLocation.Text = "Место хранения:";
            // 
            // ItemEditForm
            // 
            BackColor = Color.FromArgb(245, 245, 250);
            ClientSize = new Size(444, 541);
            Controls.Add(lblType);
            Controls.Add(cmbType);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblCategory);
            Controls.Add(txtCategory);
            Controls.Add(lblYear);
            Controls.Add(nudYear);
            Controls.Add(lblCondition);
            Controls.Add(cmbCondition);
            Controls.Add(lblRarity);
            Controls.Add(cmbRarity);
            Controls.Add(lblValue);
            Controls.Add(nudValue);
            Controls.Add(lblStatus);
            Controls.Add(cmbStatus);
            Controls.Add(lblLocation);
            Controls.Add(cmbLocation);
            Controls.Add(pnlExtra);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "ItemEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавить/Редактировать предмет";
            ((System.ComponentModel.ISupportInitialize)nudYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudValue).EndInit();
            pnlExtra.ResumeLayout(false);
            pnlExtra.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtCategory;
        private System.Windows.Forms.NumericUpDown nudYear;
        private System.Windows.Forms.ComboBox cmbCondition;
        private System.Windows.Forms.ComboBox cmbRarity;
        private System.Windows.Forms.NumericUpDown nudValue;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.ComboBox cmbLocation;
        private System.Windows.Forms.Panel pnlExtra;
        private System.Windows.Forms.TextBox txtExtra1;
        private System.Windows.Forms.Label lblExtra1;
        private System.Windows.Forms.TextBox txtExtra2;
        private System.Windows.Forms.Label lblExtra2;
        private System.Windows.Forms.TextBox txtExtra3;
        private System.Windows.Forms.Label lblExtra3;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private Label lblType;
        private Label lblName;
        private Label lblCategory;
        private Label lblYear;
        private Label lblCondition;
        private Label lblRarity;
        private Label lblValue;
        private Label lblStatus;
        private Label lblLocation;
    }
}