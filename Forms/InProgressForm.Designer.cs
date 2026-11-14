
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
            btnSearch = new Button();
            btnPowerBi = new Button();
            lblTitle = new Label();
            lblUserName = new Label();
            btnAdd = new Button();
            btnRemove = new Button();
            btnOpen = new Button();
            dgvWorkOrders = new DataGridView();
            colStatus = new DataGridViewTextBoxColumn();
            colWorkNumber = new DataGridViewTextBoxColumn();
            colDateStart = new DataGridViewTextBoxColumn();
            colCustomerName = new DataGridViewTextBoxColumn();
            colVehicleModel = new DataGridViewTextBoxColumn();
            colCustomerPhone = new DataGridViewTextBoxColumn();
            colModelYear = new DataGridViewTextBoxColumn();
            colWorkOrderId = new DataGridViewTextBoxColumn();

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
            btnCompleted.Click += btnCompleted_Click;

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
            lblTitle.Size = new Size(106, 25);
            lblTitle.TabIndex = 4;
            lblTitle.Text = "In Progress";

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
            // btnAdd
            //
            btnAdd.Location = new Point(12, 50);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            //
            // btnRemove
            //
            btnRemove.Location = new Point(112, 50);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(94, 29);
            btnRemove.TabIndex = 8;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;

            //
            // btnOpen
            //
            btnOpen.Location = new Point(212, 50);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(94, 29);
            btnOpen.TabIndex = 9;
            btnOpen.Text = "Open";
            btnOpen.UseVisualStyleBackColor = true;
            btnOpen.Click += btnOpen_Click;

            //
            // dgvWorkOrders
            //
            dgvWorkOrders.AllowUserToAddRows = false;
            dgvWorkOrders.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvWorkOrders.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            dgvWorkOrders.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    colStatus,
                    colWorkNumber,
                    colDateStart,
                    colCustomerName,
                    colCustomerPhone,
                    colVehicleModel,
                    colModelYear,
                    colWorkOrderId
                });

            dgvWorkOrders.Location = new Point(12, 90);
            dgvWorkOrders.Name = "dgvWorkOrders";
            dgvWorkOrders.ReadOnly = true;
            dgvWorkOrders.RowHeadersVisible = false;
            dgvWorkOrders.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvWorkOrders.Size = new Size(1160, 440);
            dgvWorkOrders.TabIndex = 10;

            dgvWorkOrders.CellDoubleClick +=
                dgvWorkOrders_CellDoubleClick;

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
            // colCustomerPhone
            //
            colCustomerPhone.HeaderText = "Phone Number";
            colCustomerPhone.Name = "colCustomerPhone";
            colCustomerPhone.ReadOnly = true;

            //
            // colVehicleModel
            //
            colVehicleModel.HeaderText = "Vehicle Model";
            colVehicleModel.Name = "colVehicleModel";
            colVehicleModel.ReadOnly = true;

            //
            // colModelYear
            //
            colModelYear.HeaderText = "Model Year";
            colModelYear.Name = "colModelYear";
            colModelYear.ReadOnly = true;

            //
            // colWorkOrderId
            //
            // Keep this hidden because it is only used by the program.
            colWorkOrderId.Name = "colWorkOrderId";
            colWorkOrderId.Visible = false;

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
            Controls.Add(lblUserName);
            Controls.Add(lblTitle);
            Controls.Add(btnPowerBi);
            Controls.Add(btnSearch);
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
        private Button btnSearch;
        private Button btnPowerBi;
        private Label lblTitle;
        private Label lblUserName;
        private Button btnAdd;
        private Button btnRemove;
        private Button btnOpen;
        private DataGridView dgvWorkOrders;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colWorkNumber;
        private DataGridViewTextBoxColumn colDateStart;
        private DataGridViewTextBoxColumn colCustomerName;
        private DataGridViewTextBoxColumn colVehicleModel;
        private DataGridViewTextBoxColumn colCustomerPhone;
        private DataGridViewTextBoxColumn colModelYear;
        private DataGridViewTextBoxColumn colWorkOrderId;
    }
}
