using System;
#nullable enable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    partial class WorkOrderForm : Form
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblWorkOrderId = new Label();
            txtWorkOrderId = new TextBox();
            lblStatus = new Label();
            cmbStatusPin = new ComboBox();
            lblStatusPinColor = new Label();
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
            tabWaste = new TabPage();
            dgvWaste = new DataGridView();
            btnAddWaste = new Button();
            btnRemoveWaste = new Button();
            tabTechnicians = new TabPage();
            dgvTechnicians = new DataGridView();
            btnAddTechnician = new Button();
            btnRemoveTechnician = new Button();
            tabNotes = new TabPage();
            grpCustomerNotes = new GroupBox();
            txtCustomerNoteEntry = new TextBox();
            btnAddCustomerNote = new Button();
            dgvCustomerNotes = new DataGridView();
            grpEmployeeNotes = new GroupBox();
            txtEmployeeNoteEntry = new TextBox();
            btnAddEmployeeNote = new Button();
            dgvEmployeeNotes = new DataGridView();
            lblSubtotal = new Label();
            txtSubtotal = new TextBox();
            lblCardFees = new Label();
            txtCardFees = new TextBox();
            lblTotalDue = new Label();
            txtTotalDue = new TextBox();
            btnSave = new Button();
            btnSaveClose = new Button();
            btnCancel = new Button();
            btnAddPayment = new Button();
            grpCustomer.SuspendLayout();
            grpVehicle.SuspendLayout();
            tabWorkOrder.SuspendLayout();
            tabLabor.SuspendLayout();
            ((ISupportInitialize)dgvLabor).BeginInit();
            tabParts.SuspendLayout();
            ((ISupportInitialize)dgvParts).BeginInit();
            tabWaste.SuspendLayout();
            ((ISupportInitialize)dgvWaste).BeginInit();
            tabTechnicians.SuspendLayout();
            ((ISupportInitialize)dgvTechnicians).BeginInit();
            tabNotes.SuspendLayout();
            grpCustomerNotes.SuspendLayout();
            ((ISupportInitialize)dgvCustomerNotes).BeginInit();
            grpEmployeeNotes.SuspendLayout();
            ((ISupportInitialize)dgvEmployeeNotes).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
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
            // Work order status pin
            cmbStatusPin.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusPin.Name = "cmbStatusPin";
            cmbStatusPin.Items.AddRange(new object[] { "In Progress", "Waiting on Part", "Quote", "Waiting for Pickup" });
            cmbStatusPin.Location = new Point(940, 62);
            cmbStatusPin.Size = new Size(155, 23);
            cmbStatusPin.SelectedIndex = 0;
            lblStatusPinColor.Name = "lblStatusPinColor";
            lblStatusPinColor.Location = new Point(1100, 62);
            lblStatusPinColor.Size = new Size(40, 25);
            lblStatusPinColor.Text = "";
            // lblStartedAt
            // 
            lblStartedAt.AutoSize = true;
            lblStartedAt.Location = new Point(480, 65);
            lblStartedAt.Name = "lblStartedAt";
            lblStartedAt.Size = new Size(74, 15);
            lblStartedAt.TabIndex = 5;
            lblStartedAt.Text = "Date Started:";
            // 
            // dtpStartedAt
            // 
            dtpStartedAt.Format = DateTimePickerFormat.Short;
            dtpStartedAt.Location = new Point(565, 62);
            dtpStartedAt.Name = "dtpStartedAt";
            dtpStartedAt.Size = new Size(120, 23);
            dtpStartedAt.TabIndex = 6;
            // 
            // lblCompletedAt
            // 
            lblCompletedAt.AutoSize = true;
            lblCompletedAt.Location = new Point(705, 65);
            lblCompletedAt.Name = "lblCompletedAt";
            lblCompletedAt.Size = new Size(96, 15);
            lblCompletedAt.TabIndex = 7;
            lblCompletedAt.Text = "Date Completed:";
            // 
            // dtpCompletedAt
            // 
            dtpCompletedAt.Format = DateTimePickerFormat.Short;
            dtpCompletedAt.Location = new Point(805, 62);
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
            txtCustomerName.Size = new Size(300, 23);
            txtCustomerName.TabIndex = 1;
            txtCustomerName.TextChanged += txtCustomerName_TextChanged;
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
            tabWorkOrder.Controls.Add(tabWaste);
            tabWorkOrder.Controls.Add(tabTechnicians);
            tabWorkOrder.Controls.Add(tabNotes);
            tabWorkOrder.Location = new Point(20, 265);
            tabWorkOrder.Name = "tabWorkOrder";
            tabWorkOrder.SelectedIndex = 0;
            tabWorkOrder.Size = new Size(1130, 400);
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
            tabLabor.Size = new Size(1122, 372);
            tabLabor.TabIndex = 0;
            tabLabor.Text = "Labor";
            // 
            // dgvLabor
            // 
            dgvLabor.Location = new Point(10, 45);
            dgvLabor.Name = "dgvLabor";
            dgvLabor.Size = new Size(1095, 305);
            dgvLabor.TabIndex = 0;
            // 
            // btnAddLabor
            // 
            btnAddLabor.Location = new Point(10, 10);
            btnAddLabor.Name = "btnAddLabor";
            btnAddLabor.Size = new Size(100, 28);
            btnAddLabor.TabIndex = 1;
            btnAddLabor.Text = "Add Labor";
            btnAddLabor.Click += btnAddLabor_Click;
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
            tabParts.Size = new Size(1122, 372);
            tabParts.TabIndex = 1;
            tabParts.Text = "Parts";
            // 
            // dgvParts
            // 
            dgvParts.Location = new Point(10, 45);
            dgvParts.Name = "dgvParts";
            dgvParts.Size = new Size(1095, 305);
            dgvParts.TabIndex = 0;
            // 
            // btnAddPart
            // 
            btnAddPart.Location = new Point(10, 10);
            btnAddPart.Name = "btnAddPart";
            btnAddPart.Size = new Size(100, 28);
            btnAddPart.TabIndex = 1;
            btnAddPart.Text = "Add Part";
            btnAddPart.Click += btnAddPart_Click;
            // 
            // btnRemovePart
            // 
            btnRemovePart.Location = new Point(120, 10);
            btnRemovePart.Name = "btnRemovePart";
            btnRemovePart.Size = new Size(110, 28);
            btnRemovePart.TabIndex = 2;
            btnRemovePart.Text = "Remove Part";
            // 
            // tabWaste
            //
            tabWaste.Controls.Add(dgvWaste);
            tabWaste.Controls.Add(btnAddWaste);
            tabWaste.Controls.Add(btnRemoveWaste);
            tabWaste.Location = new Point(4, 24);
            tabWaste.Name = "tabWaste";
            tabWaste.Padding = new Padding(5);
            tabWaste.Size = new Size(1122, 372);
            tabWaste.TabIndex = 2;
            tabWaste.Text = "Waste";
            //
            // dgvWaste
            //
            dgvWaste.Location = new Point(10, 45);
            dgvWaste.Name = "dgvWaste";
            dgvWaste.Size = new Size(1095, 305);
            dgvWaste.TabIndex = 0;
            ConfigureGrid(dgvWaste, "dgvWaste", new DataGridViewColumn[]
            {
                TextColumn("WasteTitle", "Waste Title", 350),
                TextColumn("WasteCost", "Waste Cost", 150)
            });
            dgvWaste.Columns["WasteCost"]!.ValueType = typeof(decimal);
            dgvWaste.CellValueChanged += dgvWaste_CellValueChanged;
            dgvWaste.CellValidating += dgvWaste_CellValidating;
            dgvWaste.DataError += dgvWaste_DataError;
            //
            // btnAddWaste
            //
            btnAddWaste.Location = new Point(10, 10);
            btnAddWaste.Name = "btnAddWaste";
            btnAddWaste.Size = new Size(110, 28);
            btnAddWaste.TabIndex = 1;
            btnAddWaste.Text = "Add Waste";
            btnAddWaste.Click += btnAddWaste_Click;
            //
            // btnRemoveWaste
            //
            btnRemoveWaste.Location = new Point(130, 10);
            btnRemoveWaste.Name = "btnRemoveWaste";
            btnRemoveWaste.Size = new Size(125, 28);
            btnRemoveWaste.TabIndex = 2;
            btnRemoveWaste.Text = "Remove Waste";
            btnRemoveWaste.Click += btnRemoveWaste_Click;
            //
            // tabTechnicians
            // 
            tabTechnicians.Controls.Add(dgvTechnicians);
            tabTechnicians.Controls.Add(btnAddTechnician);
            tabTechnicians.Controls.Add(btnRemoveTechnician);
            tabTechnicians.Location = new Point(4, 24);
            tabTechnicians.Name = "tabTechnicians";
            tabTechnicians.Padding = new Padding(5);
            tabTechnicians.Size = new Size(1122, 372);
            tabTechnicians.TabIndex = 3;
            tabTechnicians.Text = "Technicians";
            // 
            // dgvTechnicians
            // 
            dgvTechnicians.Location = new Point(10, 45);
            dgvTechnicians.Name = "dgvTechnicians";
            dgvTechnicians.Size = new Size(1095, 305);
            dgvTechnicians.TabIndex = 0;
            // 
            // btnAddTechnician
            // 
            btnAddTechnician.Location = new Point(10, 10);
            btnAddTechnician.Name = "btnAddTechnician";
            btnAddTechnician.Size = new Size(130, 28);
            btnAddTechnician.TabIndex = 1;
            btnAddTechnician.Text = "Add Technician";
            btnAddTechnician.Click += btnAddTechnician_Click;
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
            tabNotes.Controls.Add(grpCustomerNotes);
            tabNotes.Controls.Add(grpEmployeeNotes);
            tabNotes.Location = new Point(4, 24);
            tabNotes.Name = "tabNotes";
            tabNotes.Padding = new Padding(5);
            tabNotes.Size = new Size(1122, 372);
            tabNotes.TabIndex = 4;
            tabNotes.Text = "Additional Notes";
            // 
            // grpCustomerNotes
            // 
            grpCustomerNotes.Controls.Add(txtCustomerNoteEntry);
            grpCustomerNotes.Controls.Add(btnAddCustomerNote);
            grpCustomerNotes.Controls.Add(dgvCustomerNotes);
            grpCustomerNotes.Location = new Point(10, 8);
            grpCustomerNotes.Name = "grpCustomerNotes";
            grpCustomerNotes.Size = new Size(1095, 165);
            grpCustomerNotes.TabIndex = 0;
            grpCustomerNotes.TabStop = false;
            grpCustomerNotes.Text = "Customer Notes";
            // 
            // txtCustomerNoteEntry
            // 
            txtCustomerNoteEntry.Location = new Point(12, 22);
            txtCustomerNoteEntry.Multiline = true;
            txtCustomerNoteEntry.Name = "txtCustomerNoteEntry";
            txtCustomerNoteEntry.ScrollBars = ScrollBars.Vertical;
            txtCustomerNoteEntry.Size = new Size(900, 42);
            txtCustomerNoteEntry.TabIndex = 0;
            // 
            // btnAddCustomerNote
            // 
            btnAddCustomerNote.Location = new Point(925, 27);
            btnAddCustomerNote.Name = "btnAddCustomerNote";
            btnAddCustomerNote.Size = new Size(150, 30);
            btnAddCustomerNote.TabIndex = 1;
            btnAddCustomerNote.Text = "Add Customer Note";
            btnAddCustomerNote.Click += btnAddCustomerNote_Click;
            // 
            // dgvCustomerNotes
            // 
            dgvCustomerNotes.Location = new Point(12, 72);
            dgvCustomerNotes.Name = "dgvCustomerNotes";
            dgvCustomerNotes.Size = new Size(1065, 82);
            dgvCustomerNotes.TabIndex = 2;
            // 
            // grpEmployeeNotes
            // 
            grpEmployeeNotes.Controls.Add(txtEmployeeNoteEntry);
            grpEmployeeNotes.Controls.Add(btnAddEmployeeNote);
            grpEmployeeNotes.Controls.Add(dgvEmployeeNotes);
            grpEmployeeNotes.Location = new Point(10, 180);
            grpEmployeeNotes.Name = "grpEmployeeNotes";
            grpEmployeeNotes.Size = new Size(1095, 165);
            grpEmployeeNotes.TabIndex = 1;
            grpEmployeeNotes.TabStop = false;
            grpEmployeeNotes.Text = "Employee Notes";
            // 
            // txtEmployeeNoteEntry
            // 
            txtEmployeeNoteEntry.Location = new Point(12, 22);
            txtEmployeeNoteEntry.Multiline = true;
            txtEmployeeNoteEntry.Name = "txtEmployeeNoteEntry";
            txtEmployeeNoteEntry.ScrollBars = ScrollBars.Vertical;
            txtEmployeeNoteEntry.Size = new Size(900, 42);
            txtEmployeeNoteEntry.TabIndex = 0;
            // 
            // btnAddEmployeeNote
            // 
            btnAddEmployeeNote.Location = new Point(925, 27);
            btnAddEmployeeNote.Name = "btnAddEmployeeNote";
            btnAddEmployeeNote.Size = new Size(150, 30);
            btnAddEmployeeNote.TabIndex = 1;
            btnAddEmployeeNote.Text = "Add Employee Note";
            btnAddEmployeeNote.Click += btnAddEmployeeNote_Click;
            // 
            // dgvEmployeeNotes
            // 
            dgvEmployeeNotes.Location = new Point(12, 72);
            dgvEmployeeNotes.Name = "dgvEmployeeNotes";
            dgvEmployeeNotes.Size = new Size(1065, 82);
            dgvEmployeeNotes.TabIndex = 2;
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(620, 685);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(54, 15);
            lblSubtotal.TabIndex = 12;
            lblSubtotal.Text = "Subtotal:";
            // 
            // txtSubtotal
            // 
            txtSubtotal.Location = new Point(700, 682);
            txtSubtotal.Name = "txtSubtotal";
            txtSubtotal.ReadOnly = true;
            txtSubtotal.TextAlign = HorizontalAlignment.Right;
            txtSubtotal.Size = new Size(110, 23);
            txtSubtotal.TabIndex = 13;
            // 
            // lblCardFees
            // 
            lblCardFees.AutoSize = true;
            lblCardFees.Location = new Point(830, 685);
            lblCardFees.Name = "lblCardFees";
            lblCardFees.Size = new Size(61, 15);
            lblCardFees.TabIndex = 14;
            lblCardFees.Text = "Card Fees:";
            // 
            // txtCardFees
            // 
            txtCardFees.Location = new Point(910, 682);
            txtCardFees.Name = "txtCardFees";
            txtCardFees.ReadOnly = true;
            txtCardFees.TextAlign = HorizontalAlignment.Right;
            txtCardFees.Size = new Size(100, 23);
            txtCardFees.TabIndex = 15;
            // 
            // lblTotalDue
            // 
            lblTotalDue.AutoSize = true;
            lblTotalDue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblTotalDue.Location = new Point(620, 720);
            lblTotalDue.Name = "lblTotalDue";
            lblTotalDue.Size = new Size(80, 20);
            lblTotalDue.TabIndex = 16;
            lblTotalDue.Text = "Total Due:";
            // 
            // txtTotalDue
            // 
            txtTotalDue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            txtTotalDue.Location = new Point(735, 717);
            txtTotalDue.Name = "txtTotalDue";
            txtTotalDue.ReadOnly = true;
            txtTotalDue.Size = new Size(275, 27);
            txtTotalDue.TextAlign = HorizontalAlignment.Right;
            txtTotalDue.TabIndex = 17;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(20, 720);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 35);
            btnSave.TabIndex = 18;
            btnSave.Text = "Save";
            // 
            // btnSaveClose
            // 
            btnSaveClose.Location = new Point(150, 720);
            btnSaveClose.Name = "btnSaveClose";
            btnSaveClose.Size = new Size(130, 35);
            btnSaveClose.TabIndex = 19;
            btnSaveClose.Text = "Save & Close";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(290, 720);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 35);
            btnCancel.TabIndex = 20;
            btnCancel.Text = "Cancel";
            // 
            // btnAddPayment
            btnAddPayment.Location = new Point(430, 720);
            btnAddPayment.Name = "btnAddPayment";
            btnAddPayment.Size = new Size(140, 35);
            btnAddPayment.Text = "Add Payment";
            btnAddPayment.UseVisualStyleBackColor = true;
            // WorkOrderForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1180, 785);
            Controls.Add(lblTitle);
            Controls.Add(lblWorkOrderId);
            Controls.Add(txtWorkOrderId);
            Controls.Add(lblStatus);
            Controls.Add(cmbStatusPin);
            Controls.Add(lblStatusPinColor);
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
            Controls.Add(btnAddPayment);
            MinimumSize = new Size(1196, 824);
            Name = "WorkOrderForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Work Order";
            grpCustomer.ResumeLayout(false);
            grpCustomer.PerformLayout();
            grpVehicle.ResumeLayout(false);
            grpVehicle.PerformLayout();
            tabWorkOrder.ResumeLayout(false);
            tabLabor.ResumeLayout(false);
            ((ISupportInitialize)dgvLabor).EndInit();
            tabParts.ResumeLayout(false);
            ((ISupportInitialize)dgvParts).EndInit();
            tabWaste.ResumeLayout(false);
            ((ISupportInitialize)dgvWaste).EndInit();
            tabTechnicians.ResumeLayout(false);
            ((ISupportInitialize)dgvTechnicians).EndInit();
            tabNotes.ResumeLayout(false);
            grpCustomerNotes.ResumeLayout(false);
            grpCustomerNotes.PerformLayout();
            ((ISupportInitialize)dgvCustomerNotes).EndInit();
            grpEmployeeNotes.ResumeLayout(false);
            grpEmployeeNotes.PerformLayout();
            ((ISupportInitialize)dgvEmployeeNotes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private static DataGridViewTextBoxColumn TextColumn(
            string name, string header, int minimumWidth, bool readOnly = false)
        {
            return new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                MinimumWidth = minimumWidth,
                ReadOnly = readOnly,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
        }

        private static void ConfigureGrid(
            DataGridView grid, string name, DataGridViewColumn[] columns)
        {
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                          AnchorStyles.Left | AnchorStyles.Right;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.Columns.AddRange(columns);
            grid.MultiSelect = false;
            grid.Name = name;
            grid.ReadOnly = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private Label lblTitle;
        private Label lblWorkOrderId;
        private TextBox txtWorkOrderId;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private ComboBox cmbStatusPin;
        private Label lblStatusPinColor;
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
        private TabPage tabWaste;
        private TabPage tabTechnicians;
        private TabPage tabNotes;

        private DataGridView dgvLabor;
        private DataGridView dgvParts;
        private DataGridView dgvWaste;
        private DataGridView dgvTechnicians;
        private DataGridView dgvCustomerNotes;
        private DataGridView dgvEmployeeNotes;

        private Button btnAddLabor;
        private Button btnRemoveLabor;
        private Button btnAddPart;
        private Button btnRemovePart;
        private Button btnAddWaste;
        private Button btnRemoveWaste;
        private Button btnAddTechnician;
        private Button btnRemoveTechnician;

        private GroupBox grpCustomerNotes;
        private TextBox txtCustomerNoteEntry;
        private Button btnAddCustomerNote;
        private GroupBox grpEmployeeNotes;
        private TextBox txtEmployeeNoteEntry;
        private Button btnAddEmployeeNote;

        private Label lblSubtotal;
        private TextBox txtSubtotal;
        private Label lblCardFees;
        private TextBox txtCardFees;
        private Label lblTotalDue;
        private TextBox txtTotalDue;

        private Button btnSave;
        private Button btnSaveClose;
        private Button btnCancel;
        private Button btnAddPayment;
        #endregion
    }
}
