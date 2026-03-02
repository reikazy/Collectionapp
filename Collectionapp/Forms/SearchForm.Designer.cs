namespace CollectionApp.Forms
{
    partial class SearchForm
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
            gbSearch = new GroupBox();
            lblType = new Label();
            cmbType = new ComboBox();
            lblName = new Label();
            txtName = new TextBox();
            lblCategory = new Label();
            txtCategory = new TextBox();
            lblMin = new Label();
            nudMin = new NumericUpDown();
            lblMax = new Label();
            nudMax = new NumericUpDown();
            btnSearch = new Button();
            lblCount = new Label();
            dgvResults = new DataGridView();
            gbSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMax).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            SuspendLayout();
            // 
            // gbSearch
            // 
            gbSearch.Controls.Add(lblType);
            gbSearch.Controls.Add(cmbType);
            gbSearch.Controls.Add(lblName);
            gbSearch.Controls.Add(txtName);
            gbSearch.Controls.Add(lblCategory);
            gbSearch.Controls.Add(txtCategory);
            gbSearch.Controls.Add(lblMin);
            gbSearch.Controls.Add(nudMin);
            gbSearch.Controls.Add(lblMax);
            gbSearch.Controls.Add(nudMax);
            gbSearch.Location = new Point(10, 10);
            gbSearch.Name = "gbSearch";
            gbSearch.Size = new Size(860, 80);
            gbSearch.TabIndex = 0;
            gbSearch.TabStop = false;
            gbSearch.Text = "Параметры поиска";
            // 
            // lblType
            // 
            lblType.Location = new Point(5, 27);
            lblType.Name = "lblType";
            lblType.Size = new Size(35, 15);
            lblType.TabIndex = 0;
            lblType.Text = "Тип:";
            // 
            // cmbType
            // 
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Location = new Point(45, 22);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(130, 23);
            cmbType.TabIndex = 1;
            // 
            // lblName
            // 
            lblName.Location = new Point(195, 27);
            lblName.Name = "lblName";
            lblName.Size = new Size(65, 15);
            lblName.TabIndex = 2;
            lblName.Text = "Название:";
            // 
            // txtName
            // 
            txtName.Location = new Point(265, 22);
            txtName.Name = "txtName";
            txtName.Size = new Size(130, 23);
            txtName.TabIndex = 3;
            // 
            // lblCategory
            // 
            lblCategory.Location = new Point(410, 27);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(70, 15);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "Категория:";
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(480, 22);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(100, 23);
            txtCategory.TabIndex = 5;
            // 
            // lblMin
            // 
            lblMin.Location = new Point(607, 27);
            lblMin.Name = "lblMin";
            lblMin.Size = new Size(40, 15);
            lblMin.TabIndex = 6;
            lblMin.Text = "Цена от:";
            // 
            // nudMin
            // 
            nudMin.DecimalPlaces = 2;
            nudMin.Location = new Point(648, 22);
            nudMin.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudMin.Name = "nudMin";
            nudMin.Size = new Size(80, 23);
            nudMin.TabIndex = 7;
            // 
            // lblMax
            // 
            lblMax.Location = new Point(735, 27);
            lblMax.Name = "lblMax";
            lblMax.Size = new Size(22, 15);
            lblMax.TabIndex = 8;
            lblMax.Text = "до:";
            // 
            // nudMax
            // 
            nudMax.DecimalPlaces = 2;
            nudMax.Location = new Point(757, 22);
            nudMax.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudMax.Name = "nudMax";
            nudMax.Size = new Size(97, 23);
            nudMax.TabIndex = 9;
            nudMax.Value = new decimal(new int[] { 10000000, 0, 0, 0 });
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.Transparent;
            btnSearch.ForeColor = Color.Black;
            btnSearch.Location = new Point(10, 100);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 32);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Найти";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += BtnSearch_Click;
            // 
            // lblCount
            // 
            lblCount.Location = new Point(120, 105);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(200, 15);
            lblCount.TabIndex = 2;
            // 
            // dgvResults
            // 
            dgvResults.AllowUserToAddRows = false;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResults.BackgroundColor = Color.White;
            dgvResults.Location = new Point(10, 142);
            dgvResults.Name = "dgvResults";
            dgvResults.ReadOnly = true;
            dgvResults.RowHeadersVisible = false;
            dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResults.Size = new Size(860, 360);
            dgvResults.TabIndex = 3;
            // 
            // SearchForm
            // 
            BackColor = Color.FromArgb(245, 245, 250);
            ClientSize = new Size(884, 521);
            Controls.Add(gbSearch);
            Controls.Add(btnSearch);
            Controls.Add(lblCount);
            Controls.Add(dgvResults);
            Name = "SearchForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Поиск предметов";
            gbSearch.ResumeLayout(false);
            gbSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMin).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMax).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox gbSearch;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtCategory;
        private System.Windows.Forms.NumericUpDown nudMin;
        private System.Windows.Forms.NumericUpDown nudMax;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView dgvResults;
        private Label lblType;
        private Label lblName;
        private Label lblCategory;
        private Label lblMin;
        private Label lblMax;
    }
}