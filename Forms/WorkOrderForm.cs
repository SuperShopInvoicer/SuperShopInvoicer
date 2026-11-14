using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Drawing;
using Microsoft.EntityFrameworkCore;
using Indy3ShopInvoicing.Models;
using Indy3ShopInvoicing.Services;

namespace SuperShopInvoicer.Forms
{
    public partial class WorkOrderForm : Form
    {
        private bool _updatingTotals;
        private int? _workOrderId;
        private int? _customerId;
        private int? _vehicleId;
        private bool _loading;
        // Keep the original note IDs so saving does not change who wrote a note.
        private Dictionary<DataGridViewRow, int> _savedNoteIds = new Dictionary<DataGridViewRow, int>();
        private DataGridView dgvPayments = new DataGridView();
        private Label lblAmountPaid = new Label();
        private Label lblRemaining = new Label();
        private Button btnGenerateInvoice = new Button();
        private Button btnMarkCompleted = new Button();

        // This is used when the employee creates a new work order.
        public WorkOrderForm()
        {
            InitializeComponent();
            InitializeWorkOrderBehavior();
        }

        // This opens an existing work order using its database ID.
        public WorkOrderForm(int workOrderId) : this()
        {
            LoadWorkOrder(workOrderId);
        }

        // Set up the starting values, grid columns, and button events for the form.
        private void InitializeWorkOrderBehavior()
        {
            cmbStatus.SelectedIndex = 0;
            dtpStartedAt.Value = DateTime.Now;
            dtpCompletedAt.Checked = false;
            SetupGrid(dgvLabor, new[] { "LaborTitle", "LaborHours", "HourlyRate", "LaborTotal" },
                new[] { "Labor Title", "Hours", "Hourly Rate", "Labor Total" });
            SetupGrid(dgvParts, new[] { "PartNumber", "PartName", "Distributor", "Quantity", "UnitPrice", "PartTotal" },
                new[] { "Part Number", "Part Title", "Distributor", "Quantity", "Unit Cost", "Part Total" });
            SetupGrid(dgvTechnicians, new[] { "EmployeeNumber", "FirstName", "LastName" },
                new[] { "Employee Number", "First Name", "Last Name" });
            SetupGrid(dgvCustomerNotes, new[] { "CustomerNoteDate", "CustomerNoteTime", "CustomerNoteText" },
                new[] { "Date", "Time", "Customer Note" });
            SetupGrid(dgvEmployeeNotes, new[] { "EmployeeNoteDate", "EmployeeNoteTime", "EmployeeNoteText" },
                new[] { "Date", "Time", "Employee Note" });

            // Waste columns are created in WorkOrderForm.Designer.cs.
            dgvWaste.Columns["WasteCost"]!.DefaultCellStyle.Format = "N2";
            dgvLabor.Columns["LaborTotal"]!.ReadOnly = true;
            dgvParts.Columns["PartTotal"]!.ReadOnly = true;
            dgvLabor.Columns["LaborTotal"]!.DefaultCellStyle.Format = "N2";
            dgvParts.Columns["PartTotal"]!.DefaultCellStyle.Format = "N2";
            dgvLabor.CellValueChanged += (s, e) => RecalculateTotals();
            dgvParts.CellValueChanged += (s, e) => RecalculateTotals();
            dgvLabor.CellValidating += ValidateNonNegativeNumber;
            dgvParts.CellValidating += ValidateNonNegativeNumber;
            dgvLabor.DataError += GridDataError;
            dgvParts.DataError += GridDataError;
            btnRemoveLabor.Click += (s, e) => RemoveSelected(dgvLabor);
            btnRemovePart.Click += (s, e) => RemoveSelected(dgvParts);
            btnRemoveTechnician.Click += (s, e) => RemoveSelected(dgvTechnicians);
            btnSave.Click += (s, e) => SaveWorkOrder();
            btnSaveClose.Click += (s, e) =>
            {
                if (SaveWorkOrder())
                {
                    Close();
                }
            };
            btnCancel.Click += (s, e) => Close();
            btnSelectCustomer.Click += (s, e) => FindCustomer(true);
            btnSelectVehicle.Click += (s, e) => SelectVehicle();
            txtCustomerName.Leave += (s, e) => FindCustomer(false);
            txtPhone.Leave += (s, e) => FindCustomer(false);
            txtPhone.TextChanged += (s, e) => { if (!_loading) { _customerId = null; _vehicleId = null; } };
            cmbStatusPin.SelectedIndexChanged += StatusPinChanged;
            UpdateStatusPin();
            SetupPaymentsTab();
            RecalculateTotals();
        }

        // Add a Payments tab so we can see how much the customer has paid.
        private void SetupPaymentsTab()
        {
            var tab = new TabPage("Payments");
            dgvPayments.Dock = DockStyle.Top;
            dgvPayments.Height = 255;
            dgvPayments.ReadOnly = true;
            dgvPayments.AllowUserToAddRows = false;
            dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayments.Columns.Add("PaymentDate", "Date");
            dgvPayments.Columns.Add("PaymentType", "Type");
            dgvPayments.Columns.Add("PaymentAmount", "Amount");
            dgvPayments.Columns.Add("CardFee", "Card Fee");
            dgvPayments.Columns.Add("TotalCharged", "Total Charged");
            lblAmountPaid.Location = new Point(15, 275);
            lblAmountPaid.Size = new Size(260, 25);
            lblRemaining.Location = new Point(285, 275);
            lblRemaining.Size = new Size(260, 25);
            btnMarkCompleted.Text = "Mark Completed";
            btnMarkCompleted.Location = new Point(570, 275);
            btnMarkCompleted.Size = new Size(140, 30);
            btnMarkCompleted.Click += MarkCompleted;
            btnGenerateInvoice.Text = "Generate Invoice";
            btnGenerateInvoice.Location = new Point(720, 275);
            btnGenerateInvoice.Size = new Size(140, 30);
            btnGenerateInvoice.Click += GenerateInvoice;
            tab.Controls.AddRange(new Control[] { dgvPayments, lblAmountPaid, lblRemaining, btnMarkCompleted, btnGenerateInvoice });
            tabWorkOrder.TabPages.Add(tab);
            UpdatePaymentTotals(0m);
        }

        // Subtract the money paid from the total to show the balance left.
        private void UpdatePaymentTotals(decimal paid)
        {
            // Show the total amount the customer has paid.
            lblAmountPaid.Text = "Amount Paid: " + paid.ToString("C");

            // Total Due already has the payments subtracted.
            lblRemaining.Text = "Remaining: " +
                Number(txtTotalDue.Text).ToString("C");
        }

        // Get payments for this work order from SQL Server and put them in the grid.
        private void LoadPayments()
        {
            dgvPayments.Rows.Clear();
            if (!_workOrderId.HasValue) { UpdatePaymentTotals(0m); return; }
            using var db = DatabaseService.CreateContext();
            var payments = db.Payments.Include(x => x.PaymentType).Where(x => x.WorkOrderId == _workOrderId.Value).ToList();
            foreach (var payment in payments)
                dgvPayments.Rows.Add(payment.PaymentDate.ToString("MM/dd/yyyy"), payment.PaymentType.PaymentTypeName,
                    payment.PaymentAmount.ToString("C"), payment.CardFeeAmount.ToString("C"), payment.TotalCharged.ToString("C"));
            UpdatePaymentTotals(payments.Sum(x => x.PaymentAmount));
        }

        // Try to mark this work order completed. The save method checks the balance.
        private void MarkCompleted(object? sender, EventArgs e)
        {
            if (!_workOrderId.HasValue) { MessageBox.Show("Save the work order first."); return; }
            cmbStatus.Text = "Completed";
            dtpCompletedAt.Checked = true;
            dtpCompletedAt.Value = DateTime.Now;
            if (SaveWorkOrder()) { btnMarkCompleted.Enabled = false; btnGenerateInvoice.Enabled = true; }
        }

        // Make an invoice from the saved work order, or open the invoice if it exists.
        private void GenerateInvoice(object? sender, EventArgs e)
        {
            if (!_workOrderId.HasValue || AppSession.User.Id <= 0) { MessageBox.Show("Save the work order and sign in first."); return; }
            try
            {
                using var db = DatabaseService.CreateContext();
                // A transaction keeps us from saving only half of a work order if something fails.
                using var transaction = db.Database.BeginTransaction();
                var order = db.WorkOrders.Include(x => x.Customer).Include(x => x.Vehicle)
                    .Include(x => x.WorkOrderLabors).Include(x => x.WorkOrderParts)
                    .Include(x => x.WorkOrderWastes).First(x => x.WorkOrderId == _workOrderId.Value);
                if (order.Status != "Completed") { MessageBox.Show("Complete the work order before generating an invoice."); return; }
                var invoice = db.Invoices.FirstOrDefault(x => x.WorkOrderId == order.WorkOrderId);
                if (invoice == null)
                {
                    decimal paid = db.Payments.Where(x => x.WorkOrderId == order.WorkOrderId).Sum(x => (decimal?)x.PaymentAmount) ?? 0m;
                    invoice = new Invoice
                    {
                        InvoiceNumber = "INV-" + order.WorkOrderId,
                        WorkOrderId = order.WorkOrderId,
                        CreatedByUserId = AppSession.User.Id,
                        InvoiceDate = DateTime.Now,
                        CustomerNameSnapshot = order.Customer.FirstName + " " + order.Customer.LastName,
                        CustomerPhoneSnapshot = order.Customer.Phone,
                        VehicleDescriptionSnapshot = $"{order.Vehicle.ModelYear} {order.Vehicle.Make} {order.Vehicle.Model}",
                        Vinsnapshot = order.Vehicle.Vin,
                        Subtotal = order.Subtotal,
                        CardFees = order.CardFees,
                        TotalDue = order.TotalDue,
                        AmountPaid = paid,
                        RemainingBalance = order.TotalDue - paid
                    };
                    db.Invoices.Add(invoice); db.SaveChanges();
                    foreach (var x in order.WorkOrderLabors)
                        db.InvoiceLineItems.Add(new InvoiceLineItem
                        {
                            InvoiceId = invoice.InvoiceId,
                            LineType = "Labor",
                            Description = x.LaborTitle,
                            Quantity = x.LaborHours,
                            UnitPrice = x.HourlyRate,
                            LineTotal = (decimal)x.LaborHours * x.HourlyRate
                        });
                    foreach (var x in order.WorkOrderParts)
                        db.InvoiceLineItems.Add(new InvoiceLineItem
                        {
                            InvoiceId = invoice.InvoiceId,
                            LineType = "Part",
                            Description = x.PartName,
                            PartNumber = x.PartNumber,
                            Quantity = x.Quantity,
                            UnitPrice = x.UnitPrice,
                            LineTotal = (decimal)x.Quantity * x.UnitPrice
                        });
                    foreach (var x in order.WorkOrderWastes)
                        db.InvoiceLineItems.Add(new InvoiceLineItem
                        {
                            InvoiceId = invoice.InvoiceId,
                            LineType = "Waste",
                            Description = x.WasteTitle,
                            Quantity = x.Quantity,
                            UnitPrice = x.UnitPrice,
                            LineTotal = (decimal)x.Quantity * x.UnitPrice
                        });
                    db.SaveChanges();
                }
                transaction.Commit();
                new InvoiceForm(invoice.InvoiceNumber, invoice.CustomerNameSnapshot ?? "", invoice.VehicleDescriptionSnapshot ?? "").ShowDialog(this);
            }
            catch (Exception ex) { MessageBox.Show("Unable to generate invoice: " + ex.Message); }
        }

        // Create the columns for a grid if the designer has not already added them.
        private static void SetupGrid(DataGridView grid, string[] names, string[] headers)
        {
            if (grid.Columns.Count != 0) return;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            for (int i = 0; i < names.Length; i++)
                grid.Columns.Add(names[i], headers[i]);
        }

        // Find a textbox or other control inside one of the Add forms.
        private static T Field<T>(Form form, string name) where T : Control
        {
            var matches = form.Controls.Find(name, true);
            if (matches.Length == 0 || !(matches[0] is T control))
                throw new InvalidOperationException("Missing control: " + name);
            return control;
        }

        // Open the labor form and add the entered labor to the work order grid.
        private void btnAddLabor_Click(object? sender, EventArgs e)
        {
            using (var form = new AddLaborForm())
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                string title = Field<TextBox>(form, "txtLaborTitle").Text.Trim();
                decimal hours = Field<NumericUpDown>(form, "numLaborHours").Value;
                decimal rate = Field<NumericUpDown>(form, "numHourlyRate").Value;
                if (title.Length == 0) { MessageBox.Show("Enter a labor title."); return; }
                dgvLabor.Rows.Add(title, hours, rate, hours * rate);
                RecalculateTotals();
            }
        }

        // Get the part information from the Add Part form and put it in the grid.
        private void btnAddPart_Click(object? sender, EventArgs e)
        {
            using (var form = new AddPartsForm())
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                string title = Field<TextBox>(form, "txtPartTitle").Text.Trim();
                string number = Field<TextBox>(form, "txtPartNumber").Text.Trim();
                string distributor = Field<TextBox>(form, "txtDistributor").Text.Trim();
                decimal quantity = Field<NumericUpDown>(form, "numQuantity").Value;
                decimal unitCost = Field<NumericUpDown>(form, "numUnitCost").Value;
                if (title.Length == 0) { MessageBox.Show("Enter a part title."); return; }
                dgvParts.Rows.Add(number, title, distributor, quantity, unitCost, quantity * unitCost);
                RecalculateTotals();
            }
        }

        // Add the technician information to the list for this work order.
        private void btnAddTechnician_Click(object? sender, EventArgs e)
        {
            using (var form = new AddTechnicianForm())
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                string number = Field<TextBox>(form, "txtEmployeeNumber").Text.Trim();
                string first = Field<TextBox>(form, "txtFirstName").Text.Trim();
                string last = Field<TextBox>(form, "txtLastName").Text.Trim();
                if (number.Length == 0 || first.Length == 0 || last.Length == 0)
                { MessageBox.Show("Enter the technician's employee number and name."); return; }
                dgvTechnicians.Rows.Add(number, first, last);
            }
        }

        // Add a waste or disposal charge to the work order.
        private void btnAddWaste_Click(object? sender, EventArgs e)
        {
            using (var form = new AddWasteForm())
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                string title = Field<TextBox>(form, "txtWasteTitle").Text.Trim();
                decimal cost = Field<NumericUpDown>(form, "numWasteCost").Value;
                if (title.Length == 0) { MessageBox.Show("Enter a waste title."); return; }
                dgvWaste.Rows.Add(title, cost);
                RecalculateTotals();
            }
        }

        // Remove the selected waste entry from the grid.
        private void btnRemoveWaste_Click(object? sender, EventArgs e)
        {
            RemoveSelected(dgvWaste);
        }

        // Remove whichever row is selected, then update the totals.
        private void RemoveSelected(DataGridView grid)
        {
            if (grid.CurrentRow == null || grid.CurrentRow.IsNewRow) return;
            grid.Rows.Remove(grid.CurrentRow);
            RecalculateTotals();
        }

        // Recalculate the totals when a waste value changes.
        private void dgvWaste_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) RecalculateTotals();
        }

        // Check that the waste cost is a valid number.
        private void dgvWaste_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dgvWaste.Columns[e.ColumnIndex].Name != "WasteCost") return;
            ValidateNonNegativeNumber(sender, e);
        }

        // Do not let the employee enter letters or negative numbers for prices and quantities.
        private void ValidateNonNegativeNumber(object? sender, DataGridViewCellValidatingEventArgs e)
        {
            if (sender is not DataGridView grid) return;
            string column = grid.Columns[e.ColumnIndex].Name;
            if (column != "WasteCost" && column != "LaborHours" && column != "HourlyRate" &&
                column != "Quantity" && column != "UnitPrice") return;
            if (!decimal.TryParse(Convert.ToString(e.FormattedValue), NumberStyles.Number,
                    CultureInfo.CurrentCulture, out decimal value) || value < 0m)
            {
                e.Cancel = true;
                MessageBox.Show("Enter a valid non-negative decimal value.");
            }
        }
        private void dgvWaste_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            GridDataError(sender, e);
        }
        private void GridDataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            MessageBox.Show("Invalid grid value. Enter a valid number.");
        }

        // Add up labor, parts, and waste, then update the subtotal and total due.
        private void RecalculateTotals()
        {
            if (_updatingTotals) return;
            _updatingTotals = true;
            try
            {
                decimal labor = 0m, parts = 0m, waste = 0m;
                foreach (DataGridViewRow row in dgvLabor.Rows)
                {
                    if (row.IsNewRow) continue;
                    decimal amount = Number(row.Cells["LaborHours"].Value) * Number(row.Cells["HourlyRate"].Value);
                    row.Cells["LaborTotal"].Value = amount;
                    labor += amount;
                }
                foreach (DataGridViewRow row in dgvParts.Rows)
                {
                    if (row.IsNewRow) continue;
                    decimal amount = Number(row.Cells["Quantity"].Value) * Number(row.Cells["UnitPrice"].Value);
                    row.Cells["PartTotal"].Value = amount;
                    parts += amount;
                }
                foreach (DataGridViewRow row in dgvWaste.Rows)
                    if (!row.IsNewRow) waste += Number(row.Cells["WasteCost"].Value);
                // Calculate the cost of labor, parts, and waste.
                decimal subtotal = labor + parts + waste;

                // Get the card fees.
                decimal cardFees = Number(txtCardFees.Text);

                // Get the payments already made by the customer.
                decimal amountPaid = 0m;

                if (_workOrderId.HasValue)
                {
                    using (var db = DatabaseService.CreateContext())
                    {
                        amountPaid = db.Payments
                            .Where(p => p.WorkOrderId == _workOrderId.Value)
                            .Sum(p => (decimal?)p.PaymentAmount) ?? 0m;
                    }
                }

                // Calculate how much the customer still owes.
                decimal totalDue = subtotal + cardFees - amountPaid;

                // Display the amounts.
                txtSubtotal.Text = subtotal.ToString("F2");
                txtTotalDue.Text = totalDue.ToString("F2");
            }
            finally { _updatingTotals = false; }
        }

        // My attempt to turn a textbox or grid value into a decimal number.
        private static decimal Number(object? value)
        {
            decimal.TryParse(Convert.ToString(value), NumberStyles.Number | NumberStyles.AllowCurrencySymbol,
                CultureInfo.CurrentCulture, out decimal number);
            return number;
        }

        // Add the typed customer note to the notes grid.
        private void btnAddCustomerNote_Click(object? sender, EventArgs e)
        {
            AddNote(txtCustomerNoteEntry, dgvCustomerNotes);
        }

        // Add the typed employee note to the notes grid.
        private void btnAddEmployeeNote_Click(object? sender, EventArgs e)
        {
            AddNote(txtEmployeeNoteEntry, dgvEmployeeNotes);
        }

        // Save the note text in the grid along with the current date and time.
        private static void AddNote(TextBox entry, DataGridView grid)
        {
            string note = entry.Text.Trim();
            if (note.Length == 0) { MessageBox.Show("Enter a note first."); return; }
            DateTime now = DateTime.Now;
            grid.Rows.Add(now.ToString("MM/dd/yyyy"), now.ToString("hh:mm tt"), note);
            entry.Clear();
        }

        // Clear the selected customer ID if the employee changes the name.
        private void txtCustomerName_TextChanged(object? sender, EventArgs e)
        {
            if (!_loading) { _customerId = null; _vehicleId = null; }
        }

        // Cleans up user error by removing spaces and symbols from a phone number so numbers can be compared.
        private static string Digits(string? value)
        {
            string phone = value ?? "";
            string numbers = "";

            foreach (char letter in phone)
            {
                if (char.IsDigit(letter))
                {
                    numbers += letter;
                }
            }

            return numbers;
        }

        // Looks for an existing customer by first name, last name, and phone number.
        private void FindCustomer(bool showMessages)
        {
            if (_loading || string.IsNullOrWhiteSpace(txtCustomerName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text)) return;
            string[] name = txtCustomerName.Text.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            if (name.Length != 2) { if (showMessages) MessageBox.Show("Enter the customer's first and last name."); return; }
            try
            {
                using var db = DatabaseService.CreateContext();
                string first = name[0], last = name[1];
                var candidates = db.Customers.Where(c => c.FirstName == first && c.LastName == last).ToList();
                var matches = candidates.Where(c => Digits(c.Phone) == Digits(txtPhone.Text)).ToList();
                if (matches.Count > 1) { MessageBox.Show("Multiple matching customers were found. Contact an administrator."); return; }
                _customerId = matches.Count == 1 ? matches[0].CustomerId : null;
                _vehicleId = null;
                if (_customerId.HasValue)
                {
                    _loading = true;
                    txtEmail.Text = matches[0].Email ?? "";
                    _loading = false;
                    SelectVehicle();
                }
                else if (showMessages) MessageBox.Show("No existing customer found. A new customer will be created when you save.");
            }
            catch (Exception ex) { MessageBox.Show("Customer lookup failed: " + ex.Message); }
            finally { _loading = false; }
        }

        // Find motorcycles for the selected customer and let the employee choose one.
        private void SelectVehicle()
        {
            if (!_customerId.HasValue) return;
            try
            {
                using var db = DatabaseService.CreateContext();
                var vehicles = db.Vehicles.Where(v => v.CustomerId == _customerId.Value).ToList();
                if (vehicles.Count == 0) return;
                Vehicle? selected = vehicles.Count == 1 ? vehicles[0] : null;
                if (selected == null)
                {
                    using var picker = new Form { Text = "Select Motorcycle", Width = 560, Height = 340, StartPosition = FormStartPosition.CenterParent };
                    var list = new ListBox { Dock = DockStyle.Fill, DisplayMember = "Text" };
                    foreach (var v in vehicles) list.Items.Add(new VehicleChoice(v));
                    var choose = new Button { Text = "Select", Dock = DockStyle.Bottom, Height = 40, DialogResult = DialogResult.OK };
                    picker.Controls.Add(list); picker.Controls.Add(choose); picker.AcceptButton = choose;
                    if (picker.ShowDialog(this) != DialogResult.OK || list.SelectedItem is not VehicleChoice choice) return;
                    selected = choice.Vehicle;
                }
                _vehicleId = selected.VehicleId;
                txtYear.Text = selected.ModelYear?.ToString() ?? "";
                txtMake.Text = selected.Make ?? "";
                txtModel.Text = selected.Model ?? "";
                txtVIN.Text = selected.Vin ?? "";
                txtLicensePlate.Text = selected.LicensePlate ?? "";
            }
            catch (Exception ex) { MessageBox.Show("Vehicle lookup failed: " + ex.Message); }
        }

        private sealed class VehicleChoice
        {
            public Vehicle Vehicle { get; }
            public string Text => $"{Vehicle.ModelYear} {Vehicle.Make} {Vehicle.Model} - {Vehicle.Vin}";
            public VehicleChoice(Vehicle vehicle) { Vehicle = vehicle; }
            public override string ToString() => Text;
        }

        // Update the color dot when the employee changes the status pin.
        private void StatusPinChanged(object? sender, EventArgs e)
        {
            UpdateStatusPin();
        }

        // Show the emoji color that matches the selected status pin.
        private void UpdateStatusPin()
        {
            // The status pin is independent of the work order's Completed status.
            // The status pin dropdown is added in the Designer file.
            string pin = cmbStatusPin.Text;

            if (pin == "Waiting on Part")
            {
                lblStatusPinColor.Text = "🟡";
            }
            else if (pin == "Quote")
            {
                lblStatusPinColor.Text = "🟣";
            }
            else if (pin == "Waiting for Pickup")
            {
                lblStatusPinColor.Text = "🟢";
            }
            else if (pin == "Pinned")
            {
                lblStatusPinColor.Text = "🔴";
            }
            else
            {
                lblStatusPinColor.Text = "🔵";
            }
        }

        // Fill in the form with the saved customer, vehicle, and work order information.
        private void LoadWorkOrder(int id)
        {
            try
            {
                using var db = DatabaseService.CreateContext();
                var order = db.WorkOrders.Include(w => w.Customer).Include(w => w.Vehicle)
                    .Include(w => w.WorkOrderLabors).Include(w => w.WorkOrderParts).ThenInclude(p => p.Distributor)
                    .Include(w => w.WorkOrderWastes).Include(w => w.WorkOrderTechnicians).ThenInclude(t => t.Technician)
                    .Include(w => w.WorkOrderNotes).FirstOrDefault(w => w.WorkOrderId == id);
                if (order == null) { MessageBox.Show("Work order not found."); return; }
                _loading = true; _workOrderId = id; _customerId = order.CustomerId; _vehicleId = order.VehicleId;
                txtWorkOrderId.Text = id.ToString();
                txtCustomerName.Text = order.Customer.FirstName + " " + order.Customer.LastName;
                txtPhone.Text = order.Customer.Phone ?? ""; txtEmail.Text = order.Customer.Email ?? "";
                txtYear.Text = order.Vehicle.ModelYear?.ToString() ?? ""; txtMake.Text = order.Vehicle.Make ?? "";
                txtModel.Text = order.Vehicle.Model ?? ""; txtVIN.Text = order.Vehicle.Vin ?? "";
                txtLicensePlate.Text = order.Vehicle.LicensePlate ?? "";
                cmbStatus.Text = order.Status; cmbStatusPin.Text = order.StatusPin ?? "In Progress";
                dtpStartedAt.Value = order.StartedAt; dtpCompletedAt.Checked = order.CompletedAt.HasValue;
                if (order.CompletedAt.HasValue) dtpCompletedAt.Value = order.CompletedAt.Value;
                dgvLabor.Rows.Clear(); dgvParts.Rows.Clear(); dgvWaste.Rows.Clear(); dgvTechnicians.Rows.Clear();
                dgvCustomerNotes.Rows.Clear();
                dgvEmployeeNotes.Rows.Clear();
                _savedNoteIds.Clear();
                foreach (var x in order.WorkOrderLabors) dgvLabor.Rows.Add(x.LaborTitle, x.LaborHours, x.HourlyRate, (decimal)x.LaborHours * x.HourlyRate);
                foreach (var x in order.WorkOrderParts) dgvParts.Rows.Add(x.PartNumber, x.PartName, x.Distributor?.DistributorName ?? "", x.Quantity, x.UnitPrice, (decimal)x.Quantity * x.UnitPrice);
                foreach (var x in order.WorkOrderWastes) dgvWaste.Rows.Add(x.WasteTitle, (decimal)x.Quantity * x.UnitPrice);
                foreach (var x in order.WorkOrderTechnicians) dgvTechnicians.Rows.Add(x.Technician.EmployeeNumber, x.Technician.FirstName, x.Technician.LastName);
                foreach (var x in order.WorkOrderNotes)
                {
                    var grid = x.NoteType == "Customer" ? dgvCustomerNotes : dgvEmployeeNotes;
                    int noteRow = grid.Rows.Add(x.CreatedAt.ToString("MM/dd/yyyy"),
                        x.CreatedAt.ToString("hh:mm tt"), x.NoteText);
                    _savedNoteIds[grid.Rows[noteRow]] = x.NoteId;
                }
                txtCardFees.Text = order.CardFees.ToString("F2");
                _loading = false; UpdateStatusPin(); RecalculateTotals(); LoadPayments();
                btnMarkCompleted.Enabled = order.Status != "Completed";
                btnGenerateInvoice.Enabled = order.Status == "Completed";
                bool canEdit = order.Status != "Completed" || AppSession.User.IsAdmin;
                foreach (var b in new[] { btnAddLabor, btnRemoveLabor, btnAddPart, btnRemovePart, btnAddWaste, btnRemoveWaste, btnAddTechnician, btnRemoveTechnician, btnSave, btnSaveClose }) b.Enabled = canEdit;
            }
            catch (Exception ex) { _loading = false; MessageBox.Show("Unable to load work order: " + ex.Message); }
        }

        // Check the information and save the work order and its items to the database.
        private bool SaveWorkOrder()
        {
            if (AppSession.User.Id <= 0) { MessageBox.Show("Please sign in with a database account before saving."); return false; }
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
            { MessageBox.Show("Enter a customer name and phone number."); return false; }
            var name = txtCustomerName.Text.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            if (name.Length != 2) { MessageBox.Show("Enter a first and last name."); return false; }
            if (!int.TryParse(txtYear.Text, out int year)) { MessageBox.Show("Enter a valid motorcycle year."); return false; }
            try
            {
                dgvLabor.EndEdit(); dgvParts.EndEdit(); dgvWaste.EndEdit(); RecalculateTotals();
                using var db = DatabaseService.CreateContext();
                using var transaction = db.Database.BeginTransaction();
                Customer? customer = _customerId.HasValue ? db.Customers.Find(_customerId.Value) : null;
                if (customer == null)
                {
                    customer = new Customer { FirstName = name[0], LastName = name[1], Phone = txtPhone.Text.Trim(), CreatedAt = DateTime.Now };
                    db.Customers.Add(customer);
                }
                customer.Email = txtEmail.Text.Trim(); db.SaveChanges();
                Vehicle? vehicle = _vehicleId.HasValue ? db.Vehicles.Find(_vehicleId.Value) : null;
                if (vehicle == null)
                {
                    vehicle = new Vehicle { CustomerId = customer.CustomerId, CreatedAt = DateTime.Now };
                    db.Vehicles.Add(vehicle);
                }
                vehicle.ModelYear = year; vehicle.Make = txtMake.Text.Trim(); vehicle.Model = txtModel.Text.Trim();
                vehicle.Vin = string.IsNullOrWhiteSpace(txtVIN.Text) ? null : txtVIN.Text.Trim();
                vehicle.LicensePlate = txtLicensePlate.Text.Trim(); db.SaveChanges();
                WorkOrder? order = _workOrderId.HasValue ? db.WorkOrders.Find(_workOrderId.Value) : null;
                if (order == null)
                {
                    order = new WorkOrder { CreatedByUserId = AppSession.User.Id, CreatedAt = DateTime.Now };
                    db.WorkOrders.Add(order);
                }
                order.CustomerId = customer.CustomerId; order.VehicleId = vehicle.VehicleId;
                order.Status = cmbStatus.Text; order.StatusPin = cmbStatusPin.Text;
                order.StartedAt = dtpStartedAt.Value; order.CompletedAt = dtpCompletedAt.Checked ? dtpCompletedAt.Value : null;
                order.Subtotal = Number(txtSubtotal.Text); order.CardFees = Number(txtCardFees.Text);
                order.TotalDue = Number(txtTotalDue.Text) + Number(txtCardFees.Text); order.UpdatedAt = DateTime.Now;
                if (order.Status == "Completed")
                {
                    decimal paid = _workOrderId.HasValue ? db.Payments.Where(p => p.WorkOrderId == _workOrderId.Value).Sum(p => (decimal?)p.PaymentAmount) ?? 0m : 0m;
                    if (paid < order.TotalDue) { MessageBox.Show("Cannot complete this order until its remaining balance is zero."); return false; }
                    order.CompletedAt ??= DateTime.Now;
                }
                db.SaveChanges();
                if (_workOrderId.HasValue)
                {
                    // Replaces the old line items with what is currently shown in the grids.
                    db.WorkOrderLabors.RemoveRange(db.WorkOrderLabors.Where(x => x.WorkOrderId == order.WorkOrderId));
                    db.WorkOrderParts.RemoveRange(db.WorkOrderParts.Where(x => x.WorkOrderId == order.WorkOrderId));
                    db.WorkOrderWastes.RemoveRange(db.WorkOrderWastes.Where(x => x.WorkOrderId == order.WorkOrderId));
                    db.WorkOrderTechnicians.RemoveRange(db.WorkOrderTechnicians.Where(x => x.WorkOrderId == order.WorkOrderId));
                    // Existing notes are updated below, so their original authors are essentially maintained
                    db.SaveChanges();
                }
                foreach (DataGridViewRow row in dgvLabor.Rows) if (!row.IsNewRow)
                    db.WorkOrderLabors.Add(new WorkOrderLabor { WorkOrderId = order.WorkOrderId, LaborTitle = Convert.ToString(row.Cells["LaborTitle"].Value) ?? "", LaborHours = (double)Number(row.Cells["LaborHours"].Value), HourlyRate = Number(row.Cells["HourlyRate"].Value), CreatedAt = DateTime.Now });
                foreach (DataGridViewRow row in dgvParts.Rows) if (!row.IsNewRow)
                {
                    string distributorName = Convert.ToString(row.Cells["Distributor"].Value)?.Trim() ?? "";
                    int? distributorId = null;
                    if (distributorName.Length > 0)
                    {
                        var distributor = db.Distributors.FirstOrDefault(d => d.DistributorName == distributorName);
                        if (distributor == null) { distributor = new Distributor { DistributorName = distributorName }; db.Distributors.Add(distributor); db.SaveChanges(); }
                        distributorId = distributor.DistributorId;
                    }
                    db.WorkOrderParts.Add(new WorkOrderPart
                    {
                        WorkOrderId = order.WorkOrderId,
                        DistributorId = distributorId,
                        PartName = Convert.ToString(row.Cells["PartName"].Value) ?? "",
                        PartNumber = Convert.ToString(row.Cells["PartNumber"].Value),
                        Quantity = (double)Number(row.Cells["Quantity"].Value),
                        UnitPrice = Number(row.Cells["UnitPrice"].Value),
                        CreatedAt = DateTime.Now
                    });
                }
                foreach (DataGridViewRow row in dgvWaste.Rows) if (!row.IsNewRow)
                    db.WorkOrderWastes.Add(new WorkOrderWaste { WorkOrderId = order.WorkOrderId, WasteTitle = Convert.ToString(row.Cells["WasteTitle"].Value) ?? "", Quantity = 1, UnitPrice = Number(row.Cells["WasteCost"].Value), CreatedAt = DateTime.Now });
                foreach (DataGridViewRow row in dgvTechnicians.Rows) if (!row.IsNewRow)
                {
                    string number = Convert.ToString(row.Cells["EmployeeNumber"].Value) ?? "";
                    var technician = db.Technicians.FirstOrDefault(t => t.EmployeeNumber == number && t.IsActive);
                    if (technician == null) { MessageBox.Show("Technician " + number + " was not found or is inactive."); return false; }
                    db.WorkOrderTechnicians.Add(new WorkOrderTechnician { WorkOrderId = order.WorkOrderId, TechnicianId = technician.TechnicianId });
                }
                // This is to save customer notes and employee notes separately.
                SaveNotes(db, dgvCustomerNotes, "Customer", order.WorkOrderId);
                SaveNotes(db, dgvEmployeeNotes, "Employee", order.WorkOrderId);
                db.SaveChanges(); transaction.Commit();
                _workOrderId = order.WorkOrderId; _customerId = customer.CustomerId; _vehicleId = vehicle.VehicleId;
                txtWorkOrderId.Text = order.WorkOrderId.ToString();
                LoadWorkOrder(order.WorkOrderId);
                MessageBox.Show("Work order #" + order.WorkOrderId + " saved.");
                return true;
            }
            catch (Exception ex) { MessageBox.Show("Unable to save work order: " + ex.Message); return false; }
        }
        // Keep old note records so their original author and date are like maintained.
        private void SaveNotes(Indy3ShopInvoicing.Data.Indy3ShopInvoicingContext db,
            DataGridView grid, string noteType, int workOrderId)
        {
            string prefix = noteType == "Customer" ? "CustomerNote" : "EmployeeNote";
            List<int> noteIdsToKeep = new List<int>();

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                string noteText = Convert.ToString(row.Cells[prefix + "Text"].Value) ?? "";
                if (string.IsNullOrWhiteSpace(noteText))
                {
                    continue;
                }

                int savedId;
                if (_savedNoteIds.TryGetValue(row, out savedId))
                {
                    WorkOrderNote? oldNote = db.WorkOrderNotes.Find(savedId);
                    if (oldNote != null && oldNote.WorkOrderId == workOrderId)
                    {
                        oldNote.NoteText = noteText;
                        oldNote.UpdatedAt = DateTime.Now;
                        noteIdsToKeep.Add(savedId);
                    }
                }
                else
                {
                    DateTime noteDate;
                    string dateText = Convert.ToString(row.Cells[prefix + "Date"].Value) ?? "";
                    string timeText = Convert.ToString(row.Cells[prefix + "Time"].Value) ?? "";
                    if (!DateTime.TryParse(dateText + " " + timeText, out noteDate))
                    {
                        noteDate = DateTime.Now;
                    }

                    WorkOrderNote newNote = new WorkOrderNote();
                    newNote.WorkOrderId = workOrderId;
                    newNote.UserId = AppSession.User.Id;
                    newNote.NoteType = noteType;
                    newNote.NoteText = noteText;
                    newNote.CreatedAt = noteDate;
                    db.WorkOrderNotes.Add(newNote);
                }
            }

            // Delete only notes that the employee removed from the grid.
            var oldNotes = db.WorkOrderNotes.Where(n =>
                n.WorkOrderId == workOrderId && n.NoteType == noteType).ToList();

            foreach (WorkOrderNote oldNote in oldNotes)
            {
                if (!noteIdsToKeep.Contains(oldNote.NoteId))
                {
                    db.WorkOrderNotes.Remove(oldNote);
                }
            }
        }
    }
}
