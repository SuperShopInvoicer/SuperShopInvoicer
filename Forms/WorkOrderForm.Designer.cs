
namespace SuperShopInvoicer.Forms
{
    partial class WorkOrderForm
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
            lblTitle = new Label();
            lblWorkOrderId = new Label();
            txtWorkOrderId = new TextBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            lblStartedAt = new Label();
            dtpStartedAt = new DateTimePicker();
            lblCompletedAt = new Label();
            dtpCompletedAt = new DateTimePicker();
            grpCustomer = new GroupBox();
            lblCustomerName = new Label();
            txtCustomerName = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            btnSelectCustomer = new Button();
            grpVehicle = new GroupBox();
            lblYear = new Label();
            txtYear = new TextBox();
            lblMake = new Label();
            txtMake = new TextBox();
            lblModel = new Label();
            txtModel = new TextBox();
            lblVIN = new Label();
            txtVIN = new TextBox();
            lblLicensePlate = new Label();
            txtLicensePlate = new TextBox();
            btnSelectVehicle = new Button();
            tabWorkOrder = new TabControl();
            tabLabor = new TabPage();
            dgvLabor = new DataGridView();
            btnAddLabor = new Button();
            btnRemoveLabor = new Button();
            tabParts = new TabPage();
            dgvParts = new DataGridView();
            btnAddPart = new Button();
            btnRemovePart = new Button();
            tabTechnicians = new TabPage();
            dgvTechnicians = new DataGridView();
            btnAddTechnician = new Button();
            btnRemoveTechnician = new Button();
            tabNotes = new TabPage();
            lblCustomerNotes = new Label();
            txtCustomerNotes = new TextBox();
            lblEmployeeNotes = new Label();
            txtEmployeeNotes = new TextBox();
            Description = new DataGridViewTextBoxColumn();
            Hours = new DataGridViewTextBoxColumn();
            Rate = new DataGridViewTextBoxColumn();
            Total = new DataGridViewTextBoxColumn();
            Part_Number = new DataGridViewTextBoxColumn();
            Part_Name = new DataGridViewTextBoxColumn();
            Qty = new DataGridViewTextBoxColumn();
            Unit_Price = new DataGridViewTextBoxColumn();
            Total_Parts = new DataGridViewTextBoxColumn();
            Distributor = new DataGridViewTextBoxColumn();
            Technician = new DataGridViewTextBoxColumn();
            Hours_Tech = new DataGridViewTextBoxColumn();
            Total_Tech = new DataGridViewTextBoxColumn();
            dgvNotes = new DataGridView();
            btnAddNote = new Button();
            lblSubtotal = new Label();
            txtSubtotal = new TextBox();
            lblCardFees = new Label();
            txtCardFees = new TextBox();
            lblTotalDue = new Label();
            txtTotalDue = new TextBox();
            btnSave = new Button();
            btnSaveClose = new Button();
            btnCancel = new Button();
            grpCustomer.SuspendLayout();
            grpVehicle.SuspendLayout();
            tabWorkOrder.SuspendLayout();
            tabLabor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLabor).BeginInit();
            tabParts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvParts).BeginInit();
            tabTechnicians.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTechnicians).BeginInit();
            tabNotes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNotes).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(148, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Work Order";
            // 
            // lblWorkOrderId
            // 
            lblWorkOrderId.AutoSize = true;
            lblWorkOrderId.Location = new Point(25, 65);
            lblWorkOrderId.Name = "lblWorkOrderId";
            lblWorkOrderId.Size = new Size(81, 15);
            lblWorkOrderId.TabIndex = 1;
            lblWorkOrderId.Text = "Work Order #:";
            // 
            // txtWorkOrderId
            // 
            txtWorkOrderId.Location = new Point(125, 62);
            txtWorkOrderId.Name = "txtWorkOrderId";
            txtWorkOrderId.ReadOnly = true;
            txtWorkOrderId.Size = new Size(100, 23);
            txtWorkOrderId.TabIndex = 2;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(250, 65);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(42, 15);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Status:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[] { "In Progress", "Waiting for Parts", "On Hold", "Completed", "Cancelled" });
            cmbStatus.Location = new Point(305, 62);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(150, 23);
            cmbStatus.TabIndex = 4;
            // 
            // lblStartedAt
            // 
            lblStartedAt.AutoSize = true;
            lblStartedAt.Location = new Point(490, 65);
            lblStartedAt.Name = "lblStartedAt";
            lblStartedAt.Size = new Size(74, 15);
            lblStartedAt.TabIndex = 5;
            lblStartedAt.Text = "Date Started:";
            // 
            // dtpStartedAt
            // 
            dtpStartedAt.Format = DateTimePickerFormat.Short;
            dtpStartedAt.Location = new Point(575, 62);
            dtpStartedAt.Name = "dtpStartedAt";
            dtpStartedAt.Size = new Size(120, 23);
            dtpStartedAt.TabIndex = 6;
            // 
            // lblCompletedAt
            // 
            lblCompletedAt.AutoSize = true;
            lblCompletedAt.Location = new Point(725, 65);
            lblCompletedAt.Name = "lblCompletedAt";
            lblCompletedAt.Size = new Size(96, 15);
            lblCompletedAt.TabIndex = 7;
            lblCompletedAt.Text = "Date Completed:";
            // 
            // dtpCompletedAt
            // 
            dtpCompletedAt.Format = DateTimePickerFormat.Short;
            dtpCompletedAt.Location = new Point(825, 62);
            dtpCompletedAt.Name = "dtpCompletedAt";
            dtpCompletedAt.ShowCheckBox = true;
            dtpCompletedAt.Size = new Size(120, 23);
            dtpCompletedAt.TabIndex = 8;
            // 
            // grpCustomer
            // 
            grpCustomer.Controls.Add(lblCustomerName);
            grpCustomer.Controls.Add(txtCustomerName);
            grpCustomer.Controls.Add(lblPhone);
            grpCustomer.Controls.Add(txtPhone);
            grpCustomer.Controls.Add(lblEmail);
            grpCustomer.Controls.Add(txtEmail);
            grpCustomer.Controls.Add(btnSelectCustomer);
            grpCustomer.Location = new Point(20, 105);
            grpCustomer.Name = "grpCustomer";
            grpCustomer.Size = new Size(550, 145);
            grpCustomer.TabIndex = 9;
            grpCustomer.TabStop = false;
            grpCustomer.Text = "Customer Information";
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Location = new Point(15, 30);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(97, 15);
            lblCustomerName.TabIndex = 0;
            lblCustomerName.Text = "Customer Name:";
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(125, 27);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.ReadOnly = true;
            txtCustomerName.Size = new Size(300, 23);
            txtCustomerName.TabIndex = 1;
         
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(15, 70);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(44, 15);
            lblPhone.TabIndex = 2;
            lblPhone.Text = "Phone:";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(125, 67);
            txtPhone.Name = "txtPhone";
            txtPhone.ReadOnly = true;
            txtPhone.Size = new Size(180, 23);
            txtPhone.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(15, 110);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(39, 15);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(125, 107);
            txtEmail.Name = "txtEmail";
            txtEmail.ReadOnly = true;
            txtEmail.Size = new Size(300, 23);
            txtEmail.TabIndex = 5;
            // 
            // btnSelectCustomer
            // 
            btnSelectCustomer.Location = new Point(435, 25);
            btnSelectCustomer.Name = "btnSelectCustomer";
            btnSelectCustomer.Size = new Size(100, 27);
            btnSelectCustomer.TabIndex = 6;
            btnSelectCustomer.Text = "Select";
            // 
            // grpVehicle
            // 
            grpVehicle.Controls.Add(lblYear);
            grpVehicle.Controls.Add(txtYear);
            grpVehicle.Controls.Add(lblMake);
            grpVehicle.Controls.Add(txtMake);
            grpVehicle.Controls.Add(lblModel);
            grpVehicle.Controls.Add(txtModel);
            grpVehicle.Controls.Add(lblVIN);
            grpVehicle.Controls.Add(txtVIN);
            grpVehicle.Controls.Add(lblLicensePlate);
            grpVehicle.Controls.Add(txtLicensePlate);
            grpVehicle.Controls.Add(btnSelectVehicle);
            grpVehicle.Location = new Point(590, 105);
            grpVehicle.Name = "grpVehicle";
            grpVehicle.Size = new Size(560, 145);
            grpVehicle.TabIndex = 10;
            grpVehicle.TabStop = false;
            grpVehicle.Text = "Vehicle Information";
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Location = new Point(15, 30);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(32, 15);
            lblYear.TabIndex = 0;
            lblYear.Text = "Year:";
            // 
            // txtYear
            // 
            txtYear.Location = new Point(90, 27);
            txtYear.Name = "txtYear";
            txtYear.ReadOnly = true;
            txtYear.Size = new Size(90, 23);
            txtYear.TabIndex = 1;
            // 
            // lblMake
            // 
            lblMake.AutoSize = true;
            lblMake.Location = new Point(200, 30);
            lblMake.Name = "lblMake";
            lblMake.Size = new Size(39, 15);
            lblMake.TabIndex = 2;
            lblMake.Text = "Make:";
            // 
            // txtMake
            // 
            txtMake.Location = new Point(255, 27);
            txtMake.Name = "txtMake";
            txtMake.ReadOnly = true;
            txtMake.Size = new Size(120, 23);
            txtMake.TabIndex = 3;
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.Location = new Point(390, 30);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(44, 15);
            lblModel.TabIndex = 4;
            lblModel.Text = "Model:";
            // 
            // txtModel
            // 
            txtModel.Location = new Point(445, 27);
            txtModel.Name = "txtModel";
            txtModel.ReadOnly = true;
            txtModel.Size = new Size(100, 23);
            txtModel.TabIndex = 5;
            // 
            // lblVIN
            // 
            lblVIN.AutoSize = true;
            lblVIN.Location = new Point(15, 70);
            lblVIN.Name = "lblVIN";
            lblVIN.Size = new Size(29, 15);
            lblVIN.TabIndex = 6;
            lblVIN.Text = "VIN:";
            // 
            // txtVIN
            // 
            txtVIN.Location = new Point(90, 67);
            txtVIN.Name = "txtVIN";
            txtVIN.ReadOnly = true;
            txtVIN.Size = new Size(285, 23);
            txtVIN.TabIndex = 7;
            // 
            // lblLicensePlate
            // 
            lblLicensePlate.AutoSize = true;
            lblLicensePlate.Location = new Point(15, 110);
            lblLicensePlate.Name = "lblLicensePlate";
            lblLicensePlate.Size = new Size(78, 15);
            lblLicensePlate.TabIndex = 8;
            lblLicensePlate.Text = "License Plate:";
            // 
            // txtLicensePlate
            // 
            txtLicensePlate.Location = new Point(110, 107);
            txtLicensePlate.Name = "txtLicensePlate";
            txtLicensePlate.ReadOnly = true;
            txtLicensePlate.Size = new Size(150, 23);
            txtLicensePlate.TabIndex = 9;
            // 
            // btnSelectVehicle
            // 
            btnSelectVehicle.Location = new Point(400, 105);
            btnSelectVehicle.Name = "btnSelectVehicle";
            btnSelectVehicle.Size = new Size(130, 27);
            btnSelectVehicle.TabIndex = 10;
            btnSelectVehicle.Text = "Select Vehicle";
            // 
            // tabWorkOrder
            // 
            tabWorkOrder.Controls.Add(tabLabor);
            tabWorkOrder.Controls.Add(tabParts);
            tabWorkOrder.Controls.Add(tabTechnicians);
            tabWorkOrder.Controls.Add(tabNotes);
            tabWorkOrder.Location = new Point(20, 265);
            tabWorkOrder.Name = "tabWorkOrder";
            tabWorkOrder.SelectedIndex = 0;
            tabWorkOrder.Size = new Size(1130, 300);
            tabWorkOrder.TabIndex = 11;
            // 
            // tabLabor
            // 
            tabLabor.Controls.Add(dgvLabor);
            tabLabor.Controls.Add(btnAddLabor);
            tabLabor.Controls.Add(btnRemoveLabor);
            tabLabor.Location = new Point(4, 24);
            tabLabor.Name = "tabLabor";
            tabLabor.Padding = new Padding(5);
            tabLabor.Size = new Size(1122, 272);
            tabLabor.TabIndex = 0;
            tabLabor.Text = "Labor";
            // 
            // dgvLabor
            // 
            dgvLabor.AllowUserToAddRows = false;
            dgvLabor.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLabor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLabor.Columns.AddRange(new DataGridViewColumn[] { Description, Hours, Rate, Total });
            dgvLabor.Location = new Point(10, 45);
            dgvLabor.MultiSelect = false;
            dgvLabor.Name = "dgvLabor";
            dgvLabor.RowHeadersVisible = false;
            dgvLabor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLabor.Size = new Size(1095, 205);
            dgvLabor.TabIndex = 0;
            // 
            // btnAddLabor
            // 
            btnAddLabor.Location = new Point(10, 10);
            btnAddLabor.Name = "btnAddLabor";
            btnAddLabor.Size = new Size(100, 28);
            btnAddLabor.TabIndex = 1;
            btnAddLabor.Text = "Add Labor";
            // 
            // btnRemoveLabor
            // 
            btnRemoveLabor.Location = new Point(120, 10);
            btnRemoveLabor.Name = "btnRemoveLabor";
            btnRemoveLabor.Size = new Size(110, 28);
            btnRemoveLabor.TabIndex = 2;
            btnRemoveLabor.Text = "Remove Labor";
            // 
            // tabParts
            // 
            tabParts.Controls.Add(dgvParts);
            tabParts.Controls.Add(btnAddPart);
            tabParts.Controls.Add(btnRemovePart);
            tabParts.Location = new Point(4, 24);
            tabParts.Name = "tabParts";
            tabParts.Padding = new Padding(5);
            tabParts.Size = new Size(1122, 272);
            tabParts.TabIndex = 1;
            tabParts.Text = "Parts";
            // 
            // dgvParts
            // 
            dgvParts.AllowUserToAddRows = false;
            dgvParts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvParts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvParts.Columns.AddRange(new DataGridViewColumn[] { Part_Number, Part_Name, Qty, Unit_Price, Total_Parts, Distributor });
            dgvParts.Location = new Point(10, 45);
            dgvParts.MultiSelect = false;
            dgvParts.Name = "dgvParts";
            dgvParts.RowHeadersVisible = false;
            dgvParts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvParts.Size = new Size(1095, 205);
            dgvParts.TabIndex = 0;
            // 
            // btnAddPart
            // 
            btnAddPart.Location = new Point(10, 10);
            btnAddPart.Name = "btnAddPart";
            btnAddPart.Size = new Size(100, 28);
            btnAddPart.TabIndex = 1;
            btnAddPart.Text = "Add Part";
            // 
            // btnRemovePart
            // 
            btnRemovePart.Location = new Point(120, 10);
            btnRemovePart.Name = "btnRemovePart";
            btnRemovePart.Size = new Size(110, 28);
            btnRemovePart.TabIndex = 2;
            btnRemovePart.Text = "Remove Part";
            // 
            // tabTechnicians
            // 
            tabTechnicians.Controls.Add(dgvTechnicians);
            tabTechnicians.Controls.Add(btnAddTechnician);
            tabTechnicians.Controls.Add(btnRemoveTechnician);
            tabTechnicians.Location = new Point(4, 24);
            tabTechnicians.Name = "tabTechnicians";
            tabTechnicians.Padding = new Padding(5);
            tabTechnicians.Size = new Size(1122, 272);
            tabTechnicians.TabIndex = 2;
            tabTechnicians.Text = "Technicians";
            // 
            // dgvTechnicians
            // 
            dgvTechnicians.AllowUserToAddRows = false;
            dgvTechnicians.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTechnicians.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTechnicians.Columns.AddRange(new DataGridViewColumn[] { Technician, Hours_Tech, Total_Tech });
            dgvTechnicians.Location = new Point(10, 45);
            dgvTechnicians.Name = "dgvTechnicians";
            dgvTechnicians.RowHeadersVisible = false;
            dgvTechnicians.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTechnicians.Size = new Size(1095, 205);
            dgvTechnicians.TabIndex = 0;
            // 
            // btnAddTechnician
            // 
            btnAddTechnician.Location = new Point(10, 10);
            btnAddTechnician.Name = "btnAddTechnician";
            btnAddTechnician.Size = new Size(130, 28);
            btnAddTechnician.TabIndex = 1;
            btnAddTechnician.Text = "Add Technician";
            // 
            // btnRemoveTechnician
            // 
            btnRemoveTechnician.Location = new Point(150, 10);
            btnRemoveTechnician.Name = "btnRemoveTechnician";
            btnRemoveTechnician.Size = new Size(150, 28);
            btnRemoveTechnician.TabIndex = 2;
            btnRemoveTechnician.Text = "Remove Technician";
            // 
            // tabNotes
            // 
            tabNotes.Controls.Add(lblCustomerNotes);
            tabNotes.Controls.Add(txtCustomerNotes);
            tabNotes.Controls.Add(lblEmployeeNotes);
            tabNotes.Controls.Add(txtEmployeeNotes);
            tabNotes.Location = new Point(4, 24);
            tabNotes.Name = "tabNotes";
            tabNotes.Padding = new Padding(5);
            tabNotes.Size = new Size(1122, 272);
            tabNotes.TabIndex = 3;
            tabNotes.Text = "Additional Notes";
            // 
            // lblCustomerNotes
            // 
            lblCustomerNotes.AutoSize = true;
            lblCustomerNotes.Location = new Point(15, 15);
            lblCustomerNotes.Name = "lblCustomerNotes";
            lblCustomerNotes.Size = new Size(96, 15);
            lblCustomerNotes.TabIndex = 0;
            lblCustomerNotes.Text = "Customer Notes:";
            // 
            // txtCustomerNotes
            // 
            txtCustomerNotes.Location = new Point(15, 40);
            txtCustomerNotes.Multiline = true;
            txtCustomerNotes.Name = "txtCustomerNotes";
            txtCustomerNotes.ScrollBars = ScrollBars.Vertical;
            txtCustomerNotes.Size = new Size(1070, 80);
            txtCustomerNotes.TabIndex = 1;
            // 
            // lblEmployeeNotes
            // 
            lblEmployeeNotes.AutoSize = true;
            lblEmployeeNotes.Location = new Point(15, 135);
            lblEmployeeNotes.Name = "lblEmployeeNotes";
            lblEmployeeNotes.Size = new Size(96, 15);
            lblEmployeeNotes.TabIndex = 2;
            lblEmployeeNotes.Text = "Employee Notes:";
            // 
            // txtEmployeeNotes
            // 
            txtEmployeeNotes.Location = new Point(15, 160);
            txtEmployeeNotes.Multiline = true;
            txtEmployeeNotes.Name = "txtEmployeeNotes";
            txtEmployeeNotes.ScrollBars = ScrollBars.Vertical;
            txtEmployeeNotes.Size = new Size(1070, 80);
            txtEmployeeNotes.TabIndex = 3;
            // 
            // dataGridViewTextBoxColumn1 
            // 
            Description.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            Hours.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            Rate.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            Total.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            Part_Number.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            Part_Name.Name = "dataGridViewTextBoxColumn6";
            // 
            // dataGridViewTextBoxColumn7
            // 
            Qty.Name = "dataGridViewTextBoxColumn7";
            // 
            // dataGridViewTextBoxColumn8
            // 
            Unit_Price.Name = "dataGridViewTextBoxColumn8";
            // 
            // dataGridViewTextBoxColumn9
            // 
            Total_Parts.Name = "dataGridViewTextBoxColumn9";
            // 
            // dataGridViewTextBoxColumn10
            // 
            Distributor.Name = "dataGridViewTextBoxColumn10";
            // 
            // dataGridViewTextBoxColumn11
            // 
            Technician.Name = "dataGridViewTextBoxColumn11";
            // 
            // dataGridViewTextBoxColumn12
            // 
            Hours_Tech.Name = "dataGridViewTextBoxColumn12";
            // 
            // dataGridViewTextBoxColumn13
            // 
            Total_Tech.Name = "dataGridViewTextBoxColumn13";
            // 
            // dgvNotes
            // 
            dgvNotes.Location = new Point(0, 0);
            dgvNotes.Name = "dgvNotes";
            dgvNotes.Size = new Size(240, 150);
            dgvNotes.TabIndex = 0;
            // 
            // btnAddNote
            // 
            btnAddNote.Location = new Point(0, 0);
            btnAddNote.Name = "btnAddNote";
            btnAddNote.Size = new Size(75, 23);
            btnAddNote.TabIndex = 0;
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(620, 590);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(54, 15);
            lblSubtotal.TabIndex = 12;
            lblSubtotal.Text = "Subtotal:";
            // 
            // txtSubtotal
            // 
            txtSubtotal.Location = new Point(700, 587);
            txtSubtotal.Name = "txtSubtotal";
            txtSubtotal.ReadOnly = true;
            txtSubtotal.Size = new Size(110, 23);
            txtSubtotal.TabIndex = 13;
            // 
            // lblCardFees
            // 
            lblCardFees.AutoSize = true;
            lblCardFees.Location = new Point(830, 590);
            lblCardFees.Name = "lblCardFees";
            lblCardFees.Size = new Size(61, 15);
            lblCardFees.TabIndex = 14;
            lblCardFees.Text = "Card Fees:";
            // 
            // txtCardFees
            // 
            txtCardFees.Location = new Point(910, 587);
            txtCardFees.Name = "txtCardFees";
            txtCardFees.ReadOnly = true;
            txtCardFees.Size = new Size(100, 23);
            txtCardFees.TabIndex = 15;
            // 
            // lblTotalDue
            // 
            lblTotalDue.AutoSize = true;
            lblTotalDue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotalDue.Location = new Point(620, 625);
            lblTotalDue.Name = "lblTotalDue";
            lblTotalDue.Size = new Size(80, 20);
            lblTotalDue.TabIndex = 16;
            lblTotalDue.Text = "Total Due:";
            // 
            // txtTotalDue
            // 
            txtTotalDue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtTotalDue.Location = new Point(700, 622);
            txtTotalDue.Name = "txtTotalDue";
            txtTotalDue.ReadOnly = true;
            txtTotalDue.Size = new Size(310, 27);
            txtTotalDue.TabIndex = 17;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(20, 620);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 35);
            btnSave.TabIndex = 18;
            btnSave.Text = "Save";
            // 
            // btnSaveClose
            // 
            btnSaveClose.Location = new Point(150, 620);
            btnSaveClose.Name = "btnSaveClose";
            btnSaveClose.Size = new Size(130, 35);
            btnSaveClose.TabIndex = 19;
            btnSaveClose.Text = "Save & Close";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(290, 620);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 35);
            btnCancel.TabIndex = 20;
            btnCancel.Text = "Cancel";
            // 
            // WorkOrderForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1180, 690);
            Controls.Add(lblTitle);
            Controls.Add(lblWorkOrderId);
            Controls.Add(txtWorkOrderId);
            Controls.Add(lblStatus);
            Controls.Add(cmbStatus);
            Controls.Add(lblStartedAt);
            Controls.Add(dtpStartedAt);
            Controls.Add(lblCompletedAt);
            Controls.Add(dtpCompletedAt);
            Controls.Add(grpCustomer);
            Controls.Add(grpVehicle);
            Controls.Add(tabWorkOrder);
            Controls.Add(lblSubtotal);
            Controls.Add(txtSubtotal);
            Controls.Add(lblCardFees);
            Controls.Add(txtCardFees);
            Controls.Add(lblTotalDue);
            Controls.Add(txtTotalDue);
            Controls.Add(btnSave);
            Controls.Add(btnSaveClose);
            Controls.Add(btnCancel);
            MinimumSize = new Size(1196, 729);
            Name = "WorkOrderForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Work Order";
            grpCustomer.ResumeLayout(false);
            grpCustomer.PerformLayout();
            grpVehicle.ResumeLayout(false);
            grpVehicle.PerformLayout();
            tabWorkOrder.ResumeLayout(false);
            tabLabor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLabor).EndInit();
            tabParts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvParts).EndInit();
            tabTechnicians.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTechnicians).EndInit();
            tabNotes.ResumeLayout(false);
            tabNotes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNotes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblWorkOrderId;
        private TextBox txtWorkOrderId;

        private Label lblStatus;
        private ComboBox cmbStatus;

        private Label lblStartedAt;
        private DateTimePicker dtpStartedAt;

        private Label lblCompletedAt;
        private DateTimePicker dtpCompletedAt;

        private GroupBox grpCustomer;
        private Label lblCustomerName;
        private TextBox txtCustomerName;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Button btnSelectCustomer;

        private GroupBox grpVehicle;
        private Label lblYear;
        private TextBox txtYear;
        private Label lblMake;
        private TextBox txtMake;
        private Label lblModel;
        private TextBox txtModel;
        private Label lblVIN;
        private TextBox txtVIN;
        private Label lblLicensePlate;
        private TextBox txtLicensePlate;
        private Button btnSelectVehicle;

        private TabControl tabWorkOrder;
        private TabPage tabLabor;
        private TabPage tabParts;
        private TabPage tabTechnicians;
        private TabPage tabNotes;

        private DataGridView dgvLabor;
        private DataGridView dgvParts;
        private DataGridView dgvTechnicians;
        private DataGridView dgvNotes;

        private Button btnAddLabor;
        private Button btnRemoveLabor;
        private Button btnAddPart;
        private Button btnRemovePart;
        private Button btnAddTechnician;
        private Button btnRemoveTechnician;
        private Button btnAddNote;

        private Label lblCustomerNotes;
        private TextBox txtCustomerNotes;
        private Label lblEmployeeNotes;
        private TextBox txtEmployeeNotes;

        private Label lblSubtotal;
        private TextBox txtSubtotal;
        private Label lblCardFees;
        private TextBox txtCardFees;
        private Label lblTotalDue;
        private TextBox txtTotalDue;

        private Button btnSave;
        private Button btnSaveClose;
        private Button btnCancel;
        private DataGridViewTextBoxColumn Description;
        private DataGridViewTextBoxColumn Hours;
        private DataGridViewTextBoxColumn Rate;
        private DataGridViewTextBoxColumn Total;
        private DataGridViewTextBoxColumn Part_Number;
        private DataGridViewTextBoxColumn Part_Name;
        private DataGridViewTextBoxColumn Qty;
        private DataGridViewTextBoxColumn Unit_Price;
        private DataGridViewTextBoxColumn Total_Parts;
        private DataGridViewTextBoxColumn Distributor;
        private DataGridViewTextBoxColumn Technician;
        private DataGridViewTextBoxColumn Hours_Tech;
        private DataGridViewTextBoxColumn Total_Tech;
    }
}
