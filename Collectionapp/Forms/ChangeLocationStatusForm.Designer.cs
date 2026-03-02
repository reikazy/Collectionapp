namespace CollectionApp.Forms
{
    partial class ChangeLocationStatusForm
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
            cmbStatus = new ComboBox();
            cmbLocation = new ComboBox();
            btnSave = new Button();
            btnCancel = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Location = new Point(150, 22);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(220, 23);
            cmbStatus.TabIndex = 1;
            // 
            // cmbLocation
            // 
            cmbLocation.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLocation.Location = new Point(150, 62);
            cmbLocation.Name = "cmbLocation";
            cmbLocation.Size = new Size(220, 23);
            cmbLocation.TabIndex = 3;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Transparent;
            btnSave.ForeColor = Color.Black;
            btnSave.Location = new Point(150, 112);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 32);
            btnSave.TabIndex = 4;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Transparent;
            btnCancel.Location = new Point(280, 112);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 32);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // label1
            // 
            label1.Location = new Point(15, 25);
            label1.Name = "label1";
            label1.Size = new Size(120, 15);
            label1.TabIndex = 0;
            label1.Text = "Новый статус:";
            // 
            // label2
            // 
            label2.Location = new Point(15, 65);
            label2.Name = "label2";
            label2.Size = new Size(120, 15);
            label2.TabIndex = 2;
            label2.Text = "Место хранения:";
            // 
            // ChangeLocationStatusForm
            // 
            BackColor = Color.FromArgb(245, 245, 250);
            ClientSize = new Size(384, 171);
            Controls.Add(label1);
            Controls.Add(cmbStatus);
            Controls.Add(label2);
            Controls.Add(cmbLocation);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "ChangeLocationStatusForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Изменить место / статус";
            ResumeLayout(false);
        }

        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.ComboBox cmbLocation;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}