namespace SuperShopInvoicer.Forms
{
    partial class InvoiceForm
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
            btnPrint = new Button();
            lblInvoiceTitle = new Label();
            lblInvoiceNumber = new Label();
            lblInvoiceDate = new Label();
            lblCustomer = new Label();
            lblPhone = new Label();
            lblVehicle = new Label();
            lblVin = new Label();
            dgvLineItems = new DataGridView();
            colType = new DataGridViewTextBoxColumn();
            colDescription = new DataGridViewTextBoxColumn();
            colQty = new DataGridViewTextBoxColumn();
            colUnitPrice = new DataGridViewTextBoxColumn();
            colLineTotal = new DataGridViewTextBoxColumn();
            lblSubtotal = new Label();
            lblCardFees = new Label();
            lblTotalDue = new Label();
            lblAmountPaid = new Label();
            lblRemaining = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvLineItems).BeginInit();
            SuspendLayout();
            //
            // btnBack
            //
            btnBack.Location = new Point(12, 12);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(80, 27);
            btnBack.TabIndex = 0;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            //
            // btnPrint
            //
            btnPrint.Location = new Point(600, 12);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(108, 27);
            btnPrint.TabIndex = 1;
            btnPrint.Text = "Print (Ctrl+P)";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            //
            // lblInvoiceTitle
            //
            lblInvoiceTitle.AutoSize = true;
            lblInvoiceTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblInvoiceTitle.Location = new Point(310, 12);
            lblInvoiceTitle.Name = "lblInvoiceTitle";
            lblInvoiceTitle.Size = new Size(109, 32);
            lblInvoiceTitle.TabIndex = 2;
            lblInvoiceTitle.Text = "INVOICE";
            //
            // lblInvoiceNumber
            //
            lblInvoiceNumber.AutoSize = true;
            lblInvoiceNumber.Location = new Point(20, 60);
            lblInvoiceNumber.Name = "lblInvoiceNumber";
            lblInvoiceNumber.Size = new Size(120, 15);
            lblInvoiceNumber.TabIndex = 3;
            lblInvoiceNumber.Text = "Invoice #: INV-1001";
            //
            // lblInvoiceDate
            //
            lblInvoiceDate.AutoSize = true;
            lblInvoiceDate.Location = new Point(20, 85);
            lblInvoiceDate.Name = "lblInvoiceDate";
            lblInvoiceDate.Size = new Size(110, 15);
            lblInvoiceDate.TabIndex = 4;
            lblInvoiceDate.Text = "Date: 2026-07-02";
            //
            // lblCustomer
            //
            lblCustomer.AutoSize = true;
            lblCustomer.Location = new Point(20, 115);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(190, 15);
            lblCustomer.TabIndex = 5;
            lblCustomer.Text = "Customer: Cristiano Ronaldo";
            //
            // lblPhone
            //
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(20, 140);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(150, 15);
            lblPhone.TabIndex = 6;
            lblPhone.Text = "Phone: (555) 010-2020";
            //
            // lblVehicle
            //
            lblVehicle.AutoSize = true;
            lblVehicle.Location = new Point(20, 165);
            lblVehicle.Name = "lblVehicle";
            lblVehicle.Size = new Size(190, 15);
            lblVehicle.TabIndex = 7;
            lblVehicle.Text = "Vehicle: 2022 Bugatti Chiron";
            //
            // lblVin
            //
            lblVin.AutoSize = true;
            lblVin.Location = new Point(20, 190);
            lblVin.Name = "lblVin";
            lblVin.Size = new Size(170, 15);
            lblVin.TabIndex = 8;
            lblVin.Text = "VIN: VF9SP3V3XNM795123";
            //
            // dgvLineItems
            //
            dgvLineItems.AllowUserToAddRows = false;
            dgvLineItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLineItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLineItems.Columns.AddRange(new DataGridViewColumn[] { colType, colDescription, colQty, colUnitPrice, colLineTotal });
            dgvLineItems.Location = new Point(20, 220);
            dgvLineItems.Name = "dgvLineItems";
            dgvLineItems.ReadOnly = true;
            dgvLineItems.RowHeadersVisible = false;
            dgvLineItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLineItems.Size = new Size(680, 270);
            dgvLineItems.TabIndex = 9;
            //
            // colType
            //
            colType.HeaderText = "Type";
            colType.Name = "colType";
            colType.ReadOnly = true;
            //
            // colDescription
            //
            colDescription.HeaderText = "Description";
            colDescription.Name = "colDescription";
            colDescription.ReadOnly = true;
            //
            // colQty
            //
            colQty.HeaderText = "Qty";
            colQty.Name = "colQty";
            colQty.ReadOnly = true;
            //
            // colUnitPrice
            //
            colUnitPrice.HeaderText = "Unit Price";
            colUnitPrice.Name = "colUnitPrice";
            colUnitPrice.ReadOnly = true;
            //
            // colLineTotal
            //
            colLineTotal.HeaderText = "Line Total";
            colLineTotal.Name = "colLineTotal";
            colLineTotal.ReadOnly = true;
            //
            // lblSubtotal
            //
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(470, 505);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(90, 15);
            lblSubtotal.TabIndex = 10;
            lblSubtotal.Text = "Subtotal:  $382.39";
            //
            // lblCardFees
            //
            lblCardFees.AutoSize = true;
            lblCardFees.Location = new Point(470, 530);
            lblCardFees.Name = "lblCardFees";
            lblCardFees.Size = new Size(90, 15);
            lblCardFees.TabIndex = 11;
            lblCardFees.Text = "Card Fees:  $7.00";
            //
            // lblTotalDue
            //
            lblTotalDue.AutoSize = true;
            lblTotalDue.Location = new Point(470, 555);
            lblTotalDue.Name = "lblTotalDue";
            lblTotalDue.Size = new Size(90, 15);
            lblTotalDue.TabIndex = 12;
            lblTotalDue.Text = "Total Due:  $389.39";
            //
            // lblAmountPaid
            //
            lblAmountPaid.AutoSize = true;
            lblAmountPaid.Location = new Point(470, 580);
            lblAmountPaid.Name = "lblAmountPaid";
            lblAmountPaid.Size = new Size(90, 15);
            lblAmountPaid.TabIndex = 13;
            lblAmountPaid.Text = "Amount Paid:  $389.39";
            //
            // lblRemaining
            //
            lblRemaining.AutoSize = true;
            lblRemaining.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRemaining.Location = new Point(470, 608);
            lblRemaining.Name = "lblRemaining";
            lblRemaining.Size = new Size(110, 15);
            lblRemaining.TabIndex = 14;
            lblRemaining.Text = "Remaining:  $0.00";
            //
            // InvoiceForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(720, 645);
            Controls.Add(lblRemaining);
            Controls.Add(lblAmountPaid);
            Controls.Add(lblTotalDue);
            Controls.Add(lblCardFees);
            Controls.Add(lblSubtotal);
            Controls.Add(dgvLineItems);
            Controls.Add(lblVin);
            Controls.Add(lblVehicle);
            Controls.Add(lblPhone);
            Controls.Add(lblCustomer);
            Controls.Add(lblInvoiceDate);
            Controls.Add(lblInvoiceNumber);
            Controls.Add(lblInvoiceTitle);
            Controls.Add(btnPrint);
            Controls.Add(btnBack);
            Name = "InvoiceForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Invoice";
            ((System.ComponentModel.ISupportInitialize)dgvLineItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBack;
        private Button btnPrint;
        private Label lblInvoiceTitle;
        private Label lblInvoiceNumber;
        private Label lblInvoiceDate;
        private Label lblCustomer;
        private Label lblPhone;
        private Label lblVehicle;
        private Label lblVin;
        private DataGridView dgvLineItems;
        private DataGridViewTextBoxColumn colType;
        private DataGridViewTextBoxColumn colDescription;
        private DataGridViewTextBoxColumn colQty;
        private DataGridViewTextBoxColumn colUnitPrice;
        private DataGridViewTextBoxColumn colLineTotal;
        private Label lblSubtotal;
        private Label lblCardFees;
        private Label lblTotalDue;
        private Label lblAmountPaid;
        private Label lblRemaining;
    }
}
