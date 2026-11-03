namespace SuperShopInvoicer.Forms
{
    partial class WorkOrderFormOld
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
            lblTitle = new Label();
            lblUserName = new Label();
            lblCustomer = new Label();
            lblVehicle = new Label();
            lblStatus = new Label();
            lblStarted = new Label();
            tabDetails = new TabControl();
            tabParts = new TabPage();
            dgvParts = new DataGridView();
            tabLabor = new TabPage();
            dgvLabor = new DataGridView();
            tabWaste = new TabPage();
            dgvWaste = new DataGridView();
            tabPayments = new TabPage();
            dgvPayments = new DataGridView();
            btnAddItem = new Button();
            btnEditItem = new Button();
            btnRemoveItem = new Button();
            lblSummary = new Label();
            lblSubtotal = new Label();
            lblCardFees = new Label();
            lblTotalDue = new Label();
            lblAmountPaid = new Label();
            lblRemaining = new Label();
            btnMarkCompleted = new Button();
            btnGenerateInvoice = new Button();
            tabDetails.SuspendLayout();
            tabParts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvParts).BeginInit();
            tabLabor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLabor).BeginInit();
            tabWaste.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWaste).BeginInit();
            tabPayments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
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
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F);
            lblTitle.Location = new Point(500, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(180, 25);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Work Order #1001";
            //
            // lblUserName
            //
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(1040, 18);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(70, 15);
            lblUserName.TabIndex = 2;
            lblUserName.Text = "(UserName)";
            //
            // lblCustomer
            //
            lblCustomer.AutoSize = true;
            lblCustomer.Location = new Point(12, 52);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(120, 15);
            lblCustomer.TabIndex = 3;
            lblCustomer.Text = "Customer: ---";
            //
            // lblVehicle
            //
            lblVehicle.AutoSize = true;
            lblVehicle.Location = new Point(320, 52);
            lblVehicle.Name = "lblVehicle";
            lblVehicle.Size = new Size(110, 15);
            lblVehicle.TabIndex = 4;
            lblVehicle.Text = "Vehicle: ---";
            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(640, 52);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(90, 15);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Status: ---";
            //
            // lblStarted
            //
            lblStarted.AutoSize = true;
            lblStarted.Location = new Point(860, 52);
            lblStarted.Name = "lblStarted";
            lblStarted.Size = new Size(100, 15);
            lblStarted.TabIndex = 6;
            lblStarted.Text = "Started: ---";
            //
            // tabDetails
            //
            tabDetails.Controls.Add(tabParts);
            tabDetails.Controls.Add(tabLabor);
            tabDetails.Controls.Add(tabWaste);
            tabDetails.Controls.Add(tabPayments);
            tabDetails.Location = new Point(12, 85);
            tabDetails.Name = "tabDetails";
            tabDetails.SelectedIndex = 0;
            tabDetails.Size = new Size(820, 395);
            tabDetails.TabIndex = 7;
            //
            // tabParts
            //
            tabParts.Controls.Add(dgvParts);
            tabParts.Location = new Point(4, 24);
            tabParts.Name = "tabParts";
            tabParts.Padding = new Padding(3);
            tabParts.Size = new Size(812, 367);
            tabParts.TabIndex = 0;
            tabParts.Text = "Parts";
            tabParts.UseVisualStyleBackColor = true;
            //
            // dgvParts
            //
            dgvParts.AllowUserToAddRows = false;
            dgvParts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvParts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvParts.Dock = DockStyle.Fill;
            dgvParts.Location = new Point(3, 3);
            dgvParts.Name = "dgvParts";
            dgvParts.ReadOnly = true;
            dgvParts.RowHeadersVisible = false;
            dgvParts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvParts.Size = new Size(806, 361);
            dgvParts.TabIndex = 0;
            //
            // tabLabor
            //
            tabLabor.Controls.Add(dgvLabor);
            tabLabor.Location = new Point(4, 24);
            tabLabor.Name = "tabLabor";
            tabLabor.Padding = new Padding(3);
            tabLabor.Size = new Size(812, 367);
            tabLabor.TabIndex = 1;
            tabLabor.Text = "Labor";
            tabLabor.UseVisualStyleBackColor = true;
            //
            // dgvLabor
            //
            dgvLabor.AllowUserToAddRows = false;
            dgvLabor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLabor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLabor.Dock = DockStyle.Fill;
            dgvLabor.Location = new Point(3, 3);
            dgvLabor.Name = "dgvLabor";
            dgvLabor.ReadOnly = true;
            dgvLabor.RowHeadersVisible = false;
            dgvLabor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLabor.Size = new Size(806, 361);
            dgvLabor.TabIndex = 0;
            //
            // tabWaste
            //
            tabWaste.Controls.Add(dgvWaste);
            tabWaste.Location = new Point(4, 24);
            tabWaste.Name = "tabWaste";
            tabWaste.Padding = new Padding(3);
            tabWaste.Size = new Size(812, 367);
            tabWaste.TabIndex = 2;
            tabWaste.Text = "Waste";
            tabWaste.UseVisualStyleBackColor = true;
            //
            // dgvWaste
            //
            dgvWaste.AllowUserToAddRows = false;
            dgvWaste.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWaste.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWaste.Dock = DockStyle.Fill;
            dgvWaste.Location = new Point(3, 3);
            dgvWaste.Name = "dgvWaste";
            dgvWaste.ReadOnly = true;
            dgvWaste.RowHeadersVisible = false;
            dgvWaste.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWaste.Size = new Size(806, 361);
            dgvWaste.TabIndex = 0;
            //
            // tabPayments
            //
            tabPayments.Controls.Add(dgvPayments);
            tabPayments.Location = new Point(4, 24);
            tabPayments.Name = "tabPayments";
            tabPayments.Padding = new Padding(3);
            tabPayments.Size = new Size(812, 367);
            tabPayments.TabIndex = 3;
            tabPayments.Text = "Payments";
            tabPayments.UseVisualStyleBackColor = true;
            //
            // dgvPayments
            //
            dgvPayments.AllowUserToAddRows = false;
            dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPayments.Dock = DockStyle.Fill;
            dgvPayments.Location = new Point(3, 3);
            dgvPayments.Name = "dgvPayments";
            dgvPayments.ReadOnly = true;
            dgvPayments.RowHeadersVisible = false;
            dgvPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPayments.Size = new Size(806, 361);
            dgvPayments.TabIndex = 0;
            //
            // btnAddItem
            //
            btnAddItem.Location = new Point(850, 88);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(120, 29);
            btnAddItem.TabIndex = 8;
            btnAddItem.Text = "Add Item";
            btnAddItem.UseVisualStyleBackColor = true;
            btnAddItem.Click += btnAddItem_Click;
            //
            // btnEditItem
            //
            btnEditItem.Location = new Point(850, 123);
            btnEditItem.Name = "btnEditItem";
            btnEditItem.Size = new Size(120, 29);
            btnEditItem.TabIndex = 9;
            btnEditItem.Text = "Edit Item";
            btnEditItem.UseVisualStyleBackColor = true;
            btnEditItem.Click += btnEditItem_Click;
            //
            // btnRemoveItem
            //
            btnRemoveItem.Location = new Point(850, 158);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(120, 29);
            btnRemoveItem.TabIndex = 10;
            btnRemoveItem.Text = "Remove Item";
            btnRemoveItem.UseVisualStyleBackColor = true;
            btnRemoveItem.Click += btnRemoveItem_Click;
            //
            // lblSummary
            //
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSummary.Location = new Point(850, 210);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(70, 20);
            lblSummary.TabIndex = 11;
            lblSummary.Text = "Summary";
            //
            // lblSubtotal
            //
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(850, 245);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(90, 15);
            lblSubtotal.TabIndex = 12;
            lblSubtotal.Text = "Subtotal:  $0.00";
            //
            // lblCardFees
            //
            lblCardFees.AutoSize = true;
            lblCardFees.Location = new Point(850, 270);
            lblCardFees.Name = "lblCardFees";
            lblCardFees.Size = new Size(90, 15);
            lblCardFees.TabIndex = 13;
            lblCardFees.Text = "Card Fees:  $0.00";
            //
            // lblTotalDue
            //
            lblTotalDue.AutoSize = true;
            lblTotalDue.Location = new Point(850, 295);
            lblTotalDue.Name = "lblTotalDue";
            lblTotalDue.Size = new Size(90, 15);
            lblTotalDue.TabIndex = 14;
            lblTotalDue.Text = "Total Due:  $0.00";
            //
            // lblAmountPaid
            //
            lblAmountPaid.AutoSize = true;
            lblAmountPaid.Location = new Point(850, 320);
            lblAmountPaid.Name = "lblAmountPaid";
            lblAmountPaid.Size = new Size(90, 15);
            lblAmountPaid.TabIndex = 15;
            lblAmountPaid.Text = "Amount Paid:  $0.00";
            //
            // lblRemaining
            //
            lblRemaining.AutoSize = true;
            lblRemaining.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRemaining.Location = new Point(850, 348);
            lblRemaining.Name = "lblRemaining";
            lblRemaining.Size = new Size(130, 15);
            lblRemaining.TabIndex = 16;
            lblRemaining.Text = "Remaining:  $0.00";
            //
            // btnMarkCompleted
            //
            btnMarkCompleted.Location = new Point(850, 410);
            btnMarkCompleted.Name = "btnMarkCompleted";
            btnMarkCompleted.Size = new Size(150, 32);
            btnMarkCompleted.TabIndex = 17;
            btnMarkCompleted.Text = "Mark Completed";
            btnMarkCompleted.UseVisualStyleBackColor = true;
            btnMarkCompleted.Click += btnMarkCompleted_Click;
            //
            // btnGenerateInvoice
            //
            btnGenerateInvoice.Location = new Point(850, 448);
            btnGenerateInvoice.Name = "btnGenerateInvoice";
            btnGenerateInvoice.Size = new Size(150, 32);
            btnGenerateInvoice.TabIndex = 18;
            btnGenerateInvoice.Text = "Generate Invoice";
            btnGenerateInvoice.UseVisualStyleBackColor = true;
            btnGenerateInvoice.Click += btnGenerateInvoice_Click;
            //
            // WorkOrderForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 561);
            Controls.Add(btnGenerateInvoice);
            Controls.Add(btnMarkCompleted);
            Controls.Add(lblRemaining);
            Controls.Add(lblAmountPaid);
            Controls.Add(lblTotalDue);
            Controls.Add(lblCardFees);
            Controls.Add(lblSubtotal);
            Controls.Add(lblSummary);
            Controls.Add(btnRemoveItem);
            Controls.Add(btnEditItem);
            Controls.Add(btnAddItem);
            Controls.Add(tabDetails);
            Controls.Add(lblStarted);
            Controls.Add(lblStatus);
            Controls.Add(lblVehicle);
            Controls.Add(lblCustomer);
            Controls.Add(lblUserName);
            Controls.Add(lblTitle);
            Controls.Add(btnBack);
            Name = "WorkOrderFormOld";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Work Order";
            tabDetails.ResumeLayout(false);
            tabParts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvParts).EndInit();
            tabLabor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLabor).EndInit();
            tabWaste.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvWaste).EndInit();
            tabPayments.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBack;
        private Label lblTitle;
        private Label lblUserName;
        private Label lblCustomer;
        private Label lblVehicle;
        private Label lblStatus;
        private Label lblStarted;
        private TabControl tabDetails;
        private TabPage tabParts;
        private DataGridView dgvParts;
        private TabPage tabLabor;
        private DataGridView dgvLabor;
        private TabPage tabWaste;
        private DataGridView dgvWaste;
        private TabPage tabPayments;
        private DataGridView dgvPayments;
        private Button btnAddItem;
        private Button btnEditItem;
        private Button btnRemoveItem;
        private Label lblSummary;
        private Label lblSubtotal;
        private Label lblCardFees;
        private Label lblTotalDue;
        private Label lblAmountPaid;
        private Label lblRemaining;
        private Button btnMarkCompleted;
        private Button btnGenerateInvoice;
    }
}
