namespace SuperShopInvoicer.Forms
{
    partial class InProgressForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnBack = new Button();
            btnCompleted = new Button();
            btnEditUsers = new Button();
            btnPowerBi = new Button();
            btnSearch = new Button();
            lblTitle = new Label();
            lblUserName = new Label();
            btnEdit = new Button();
            btnAdd = new Button();
            btnRemove = new Button();
            btnOpen = new Button();
            dgvWorkOrders = new DataGridView();
            colStatus = new DataGridViewTextBoxColumn();
            colWorkNumber = new DataGridViewTextBoxColumn();
            colDateStart = new DataGridViewTextBoxColumn();
            colCustomerName = new DataGridViewTextBoxColumn();
            colVehicleModel = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvWorkOrders).BeginInit();
            SuspendLayout();
            // 
            // btnBack
            // 
            btnBack.Location = new Point(12, 12);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 0;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnCompleted
            // 
            btnCompleted.Location = new Point(112, 12);
            btnCompleted.Name = "btnCompleted";
            btnCompleted.Size = new Size(94, 29);
            btnCompleted.TabIndex = 1;
            btnCompleted.Text = "Completed";
            btnCompleted.UseVisualStyleBackColor = true;
            // 
            // btnEditUsers
            // 
            btnEditUsers.Location = new Point(212, 12);
            btnEditUsers.Name = "btnEditUsers";
            btnEditUsers.Size = new Size(94, 29);
            btnEditUsers.TabIndex = 2;
            btnEditUsers.Text = "Edit Users";
            btnEditUsers.UseVisualStyleBackColor = true;
            // 
            // btnPowerBi
            // 
            btnPowerBi.Location = new Point(312, 12);
            btnPowerBi.Name = "btnPowerBi";
            btnPowerBi.Size = new Size(94, 29);
            btnPowerBi.TabIndex = 3;
            btnPowerBi.Text = "Power Bi";
            btnPowerBi.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(412, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F);
            lblTitle.Location = new Point(600, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(106, 25);
            lblTitle.TabIndex = 5;
            lblTitle.Text = "In Progress";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(1040, 18);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(70, 15);
            lblUserName.TabIndex = 6;
            lblUserName.Text = "(UserName)";
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(12, 50);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 7;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(112, 50);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(212, 50);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(94, 29);
            btnRemove.TabIndex = 9;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            // 
            // btnOpen
            // 
            btnOpen.Location = new Point(312, 50);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(94, 29);
            btnOpen.TabIndex = 10;
            btnOpen.Text = "Open";
            btnOpen.UseVisualStyleBackColor = true;
            // 
            // dgvWorkOrders
            // 
            dgvWorkOrders.AllowUserToAddRows = false;
            dgvWorkOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWorkOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWorkOrders.Columns.AddRange(new DataGridViewColumn[] { colStatus, colWorkNumber, colDateStart, colCustomerName, colVehicleModel });
            dgvWorkOrders.Location = new Point(12, 90);
            dgvWorkOrders.Name = "dgvWorkOrders";
            dgvWorkOrders.ReadOnly = true;
            dgvWorkOrders.RowHeadersVisible = false;
            dgvWorkOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWorkOrders.Size = new Size(1160, 440);
            dgvWorkOrders.TabIndex = 11;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colWorkNumber
            // 
            colWorkNumber.HeaderText = "Work #";
            colWorkNumber.Name = "colWorkNumber";
            colWorkNumber.ReadOnly = true;
            // 
            // colDateStart
            // 
            colDateStart.HeaderText = "Date Start";
            colDateStart.Name = "colDateStart";
            colDateStart.ReadOnly = true;
            // 
            // colCustomerName
            // 
            colCustomerName.HeaderText = "Customer Name";
            colCustomerName.Name = "colCustomerName";
            colCustomerName.ReadOnly = true;
            // 
            // colVehicleModel
            // 
            colVehicleModel.HeaderText = "Vehicle Model";
            colVehicleModel.Name = "colVehicleModel";
            colVehicleModel.ReadOnly = true;
            // 
            // InProgressForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 561);
            Controls.Add(dgvWorkOrders);
            Controls.Add(btnOpen);
            Controls.Add(btnRemove);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(lblUserName);
            Controls.Add(lblTitle);
            Controls.Add(btnSearch);
            Controls.Add(btnPowerBi);
            Controls.Add(btnEditUsers);
            Controls.Add(btnCompleted);
            Controls.Add(btnBack);
            Name = "InProgressForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "In Progress";
            ((System.ComponentModel.ISupportInitialize)dgvWorkOrders).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBack;
        private Button btnCompleted;
        private Button btnEditUsers;
        private Button btnPowerBi;
        private Button btnSearch;
        private Label lblTitle;
        private Label lblUserName;
        private Button btnEdit;
        private Button btnAdd;
        private Button btnRemove;
        private Button btnOpen;
        private DataGridView dgvWorkOrders;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colWorkNumber;
        private DataGridViewTextBoxColumn colDateStart;
        private DataGridViewTextBoxColumn colCustomerName;
        private DataGridViewTextBoxColumn colVehicleModel;
    }
}