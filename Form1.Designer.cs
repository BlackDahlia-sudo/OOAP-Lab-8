namespace EmployeeIterator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvEmployees;
        private RadioButton rbAge;
        private RadioButton rbIncome;
        private Button btnIterate;
        private Label lblSort;
        private Label lblStatus;
        private GroupBox gbSort;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvEmployees = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            rbAge = new RadioButton();
            rbIncome = new RadioButton();
            btnIterate = new Button();
            lblSort = new Label();
            lblStatus = new Label();
            gbSort = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).BeginInit();
            gbSort.SuspendLayout();
            SuspendLayout();
            // 
            // dgvEmployees
            // 
            dgvEmployees.AllowUserToAddRows = false;
            dgvEmployees.AllowUserToDeleteRows = false;
            dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployees.BackgroundColor = Color.White;
            dgvEmployees.ColumnHeadersHeight = 29;
            dgvEmployees.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4 });
            dgvEmployees.Location = new Point(12, 105);
            dgvEmployees.Name = "dgvEmployees";
            dgvEmployees.ReadOnly = true;
            dgvEmployees.RowHeadersVisible = false;
            dgvEmployees.RowHeadersWidth = 51;
            dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmployees.Size = new Size(640, 320);
            dgvEmployees.TabIndex = 3;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Ім'я";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Вік";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Тип зайнятості";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Дохід";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // rbAge
            // 
            rbAge.Checked = true;
            rbAge.Location = new Point(15, 22);
            rbAge.Name = "rbAge";
            rbAge.Size = new Size(125, 20);
            rbAge.TabIndex = 0;
            rbAge.TabStop = true;
            rbAge.Text = "За віком";
            // 
            // rbIncome
            // 
            rbIncome.Location = new Point(146, 22);
            rbIncome.Name = "rbIncome";
            rbIncome.Size = new Size(125, 20);
            rbIncome.TabIndex = 1;
            rbIncome.Text = "За доходом";
            // 
            // btnIterate
            // 
            btnIterate.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnIterate.Location = new Point(298, 27);
            btnIterate.Name = "btnIterate";
            btnIterate.Size = new Size(150, 35);
            btnIterate.TabIndex = 1;
            btnIterate.Text = "Обійти колекцію";
            btnIterate.Click += btnIterate_Click;
            // 
            // lblSort
            // 
            lblSort.Location = new Point(0, 0);
            lblSort.Name = "lblSort";
            lblSort.Size = new Size(100, 23);
            lblSort.TabIndex = 0;
            // 
            // lblStatus
            // 
            lblStatus.ForeColor = Color.DimGray;
            lblStatus.Location = new Point(12, 78);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(640, 20);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Натисніть «Обійти колекцію» для запуску ітератора.";
            // 
            // gbSort
            // 
            gbSort.Controls.Add(rbAge);
            gbSort.Controls.Add(rbIncome);
            gbSort.Location = new Point(12, 12);
            gbSort.Name = "gbSort";
            gbSort.Size = new Size(280, 55);
            gbSort.TabIndex = 0;
            gbSort.TabStop = false;
            gbSort.Text = "Сортування";
            // 
            // Form1
            // 
            ClientSize = new Size(662, 433);
            Controls.Add(gbSort);
            Controls.Add(btnIterate);
            Controls.Add(lblStatus);
            Controls.Add(dgvEmployees);
            Font = new Font("JetBrains Mono", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Працівники";
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).EndInit();
            gbSort.ResumeLayout(false);
            ResumeLayout(false);
        }
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
    }
}
