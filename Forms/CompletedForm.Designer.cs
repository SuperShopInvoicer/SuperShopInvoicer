namespace SuperShopInvoicer.Forms
{
    partial class CompletedForm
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
            btnInProgress = new Button();
            btnSearch = new Button();
            btnPowerBi = new Button();
            lblTitle = new Label();
            lblUserName = new Label();
            btnGenerateInvoice = new Button();
            dgvWorkOrders = new DataGridView();
            colStatus = new DataGridViewTextBoxColumn();
            colWorkNumber = new DataGridViewTextBoxColumn();
            colDateCompleted = new DataGridViewTextBoxColumn();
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
            // btnInProgress
            // 
            btnInProgress.Location = new Point(112, 12);
            btnInProgress.Name = "btnInProgress";
            btnInProgress.Size = new Size(94, 29);
            btnInProgress.TabIndex = 1;
            btnInProgress.Text = "In Progress";
            btnInProgress.UseVisualStyleBackColor = true;
            btnInProgress.Click += btnInProgress_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(212, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnPowerBi
            // 
            btnPowerBi.Location = new Point(312, 12);
            btnPowerBi.Name = "btnPowerBi";
            btnPowerBi.Size = new Size(94, 29);
            btnPowerBi.TabIndex = 3;
            btnPowerBi.Text = "Analytics";
            btnPowerBi.UseVisualStyleBackColor = true;
            btnPowerBi.Click += btnPowerBi_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F);
            lblTitle.Location = new Point(600, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(92, 25);
            lblTitle.TabIndex = 4;
            lblTitle.Text = "Completed";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(1040, 18);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(70, 15);
            lblUserName.TabIndex = 5;
            lblUserName.Text = "(UserName)";
            // 
            // btnGenerateInvoice
            // 
            btnGenerateInvoice.Location = new Point(12, 50);
            btnGenerateInvoice.Name = "btnGenerateInvoice";
            btnGenerateInvoice.Size = new Size(130, 29);
            btnGenerateInvoice.TabIndex = 6;
            btnGenerateInvoice.Text = "Generate Invoice";
            btnGenerateInvoice.UseVisualStyleBackColor = true;
            btnGenerateInvoice.Click += btnGenerateInvoice_Click;
            // 
            // dgvWorkOrders
            // 
            dgvWorkOrders.AllowUserToAddRows = false;
            dgvWorkOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWorkOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWorkOrders.Columns.AddRange(new DataGridViewColumn[] { colStatus, colWorkNumber, colDateCompleted, colCustomerName, colVehicleModel });
            dgvWorkOrders.Location = new Point(12, 90);
            dgvWorkOrders.Name = "dgvWorkOrders";
            dgvWorkOrders.ReadOnly = true;
            dgvWorkOrders.RowHeadersVisible = false;
            dgvWorkOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWorkOrders.Size = new Size(1160, 440);
            dgvWorkOrders.TabIndex = 7;
            dgvWorkOrders.CellDoubleClick += dgvWorkOrders_CellDoubleClick;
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
            // colDateCompleted
            // 
            colDateCompleted.HeaderText = "Date Completed";
            colDateCompleted.Name = "colDateCompleted";
            colDateCompleted.ReadOnly = true;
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
            // CompletedForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 561);
            Controls.Add(dgvWorkOrders);
            Controls.Add(btnGenerateInvoice);
            Controls.Add(lblUserName);
            Controls.Add(lblTitle);
            Controls.Add(btnPowerBi);
            Controls.Add(btnSearch);
            Controls.Add(btnInProgress);
            Controls.Add(btnBack);
            Name = "CompletedForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Completed Work Orders";
            ((System.ComponentModel.ISupportInitialize)dgvWorkOrders).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBack;
        private Button btnInProgress;
        private Button btnSearch;
        private Button btnPowerBi;
        private Label lblTitle;
        private Label lblUserName;
        private Button btnGenerateInvoice;
        private DataGridView dgvWorkOrders;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colWorkNumber;
        private DataGridViewTextBoxColumn colDateCompleted;
        private DataGridViewTextBoxColumn colCustomerName;
        private DataGridViewTextBoxColumn colVehicleModel;
    }
}