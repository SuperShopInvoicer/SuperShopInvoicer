
namespace SuperShopInvoicer.Forms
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnBack = new Button();
            lblTitle = new Label();
            lblUserName = new Label();
            lblSearchBy = new Label();
            cmbSearchBy = new ComboBox();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dgvResults = new DataGridView();
            colStatus = new DataGridViewTextBoxColumn();
            colWorkNumber = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            colCustomerName = new DataGridViewTextBoxColumn();
            colVehicleModel = new DataGridViewTextBoxColumn();
            colWorkOrderId = new DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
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
            lblTitle.Location = new Point(600, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(60, 25);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Search";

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
            // lblSearchBy
            //
            lblSearchBy.AutoSize = true;
            lblSearchBy.Location = new Point(12, 55);
            lblSearchBy.Name = "lblSearchBy";
            lblSearchBy.Size = new Size(62, 15);
            lblSearchBy.TabIndex = 3;
            lblSearchBy.Text = "Search by:";

            //
            // cmbSearchBy
            //
            cmbSearchBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSearchBy.Location = new Point(90, 51);
            cmbSearchBy.Name = "cmbSearchBy";
            cmbSearchBy.Size = new Size(160, 23);
            cmbSearchBy.TabIndex = 4;

            //
            // txtSearch
            //
            txtSearch.Location = new Point(262, 51);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(300, 23);
            txtSearch.TabIndex = 5;

            //
            // btnSearch
            //
            btnSearch.Location = new Point(574, 50);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 25);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;

            //
            // dgvResults
            //
            dgvResults.AllowUserToAddRows = false;

            dgvResults.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvResults.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            // Add all of the columns to the search results grid.
            // The work order ID column is hidden from the user.
            dgvResults.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    colStatus,
                    colWorkNumber,
                    colDate,
                    colCustomerName,
                    colVehicleModel,
                    colWorkOrderId
                });

            dgvResults.Location = new Point(12, 90);
            dgvResults.Name = "dgvResults";
            dgvResults.ReadOnly = true;
            dgvResults.RowHeadersVisible = false;

            dgvResults.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvResults.Size = new Size(1160, 440);
            dgvResults.TabIndex = 7;

            // Open the selected work order when double-clicked.
            dgvResults.CellDoubleClick += dgvResults_CellDoubleClick;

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
            // colDate
            //
            colDate.HeaderText = "Date";
            colDate.Name = "colDate";
            colDate.ReadOnly = true;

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
            // colWorkOrderId
            //

            colWorkOrderId.HeaderText = "Work Order ID";
            colWorkOrderId.Name = "colWorkOrderId";
            colWorkOrderId.ReadOnly = true;
            colWorkOrderId.Visible = false;

            //
            // SearchForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 561);

            Controls.Add(dgvResults);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(cmbSearchBy);
            Controls.Add(lblSearchBy);
            Controls.Add(lblUserName);
            Controls.Add(lblTitle);
            Controls.Add(btnBack);

            Name = "SearchForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Search";

            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBack;
        private Label lblTitle;
        private Label lblUserName;
        private Label lblSearchBy;
        private ComboBox cmbSearchBy;
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView dgvResults;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colWorkNumber;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colCustomerName;
        private DataGridViewTextBoxColumn colVehicleModel;
        private DataGridViewTextBoxColumn colWorkOrderId;
    }
}
