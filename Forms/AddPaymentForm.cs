using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Indy3ShopInvoicing.Models;
using Indy3ShopInvoicing.Services;

namespace SuperShopInvoicer.Forms
{
    public partial class AddPaymentForm : Form
    {
        private readonly int _workOrderId;

        public AddPaymentForm(int workOrderId)
        {
            InitializeComponent();
            _workOrderId = workOrderId;
            Load += AddPaymentForm_Load;
            cmbPaymentType.SelectedIndexChanged += PaymentTypeChanged;
            chkCardFee.CheckedChanged += (s, e) => UpdateTotals();
            nudAmount.ValueChanged += (s, e) => UpdateTotals();
            btnSave.Click += SavePayment;
        }

        private void AddPaymentForm_Load(object? sender, EventArgs e)
        {
            try
            {
                using var db = DatabaseService.CreateContext();
                var order = db.WorkOrders.Find(_workOrderId);
                if (order == null) { Close(); return; }
                decimal paid = db.Payments.Where(p => p.WorkOrderId == _workOrderId)
                    .Sum(p => (decimal?)p.TotalCharged) ?? 0m;
                decimal balance = Math.Max(0m, order.Subtotal + order.CardFees - paid);
                lblBalance.Text = "Remaining balance: " + balance.ToString("C");
                nudAmount.Maximum = balance;
                nudAmount.Value = balance;
                cmbPaymentType.DisplayMember = "PaymentTypeName";
                cmbPaymentType.DataSource = db.PaymentTypes.OrderBy(p => p.PaymentTypeName).ToList();
                btnSave.Enabled = balance > 0 && cmbPaymentType.Items.Count > 0;
                UpdateTotals();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); Close(); }
        }

        private void PaymentTypeChanged(object? sender, EventArgs e)
        {
            PaymentType? type = cmbPaymentType.SelectedItem as PaymentType;

            if (type == null)
            {
                chkCardFee.Enabled = false;
                chkCardFee.Checked = false;
            }
            else if (type.PaymentTypeName == "Other")
            {
                // Allow the employee to decide if a card fee applies.
                chkCardFee.Enabled = true;
                chkCardFee.Checked = false;
            }
            else
            {
                chkCardFee.Enabled = type.RequiresFeeDecision &&
                                     type.DefaultCardFeeRate > 0;
                chkCardFee.Checked = type.DefaultCardFeeRate > 0;
            }

            UpdateTotals();
        }

        private decimal FeeRate()
        {
            PaymentType? type = cmbPaymentType.SelectedItem as PaymentType;

            if (type == null || !chkCardFee.Checked)
            {
                return 0m;
            }

            // Use a 3% fee for Other if no default rate is configured.
            if (type.PaymentTypeName == "Other" && type.DefaultCardFeeRate == 0)
            {
                return 0.03m;
            }

            return (decimal)type.DefaultCardFeeRate;
        }

        private void UpdateTotals()
        {
            decimal fee = Math.Round(nudAmount.Value * FeeRate(), 2, MidpointRounding.AwayFromZero);
            lblFee.Text = "Card fee: " + fee.ToString("C");
            lblTotal.Text = "Total charged: " + (nudAmount.Value + fee).ToString("C");
        }

        private void SavePayment(object? sender, EventArgs e)
        {
            if (cmbPaymentType.SelectedItem is not PaymentType type || nudAmount.Value <= 0) { MessageBox.Show("Select a payment method and enter a positive amount."); return; }
            try
            {
                using var db = DatabaseService.CreateContext();
                using var transaction = db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
                var order = db.WorkOrders.Find(_workOrderId);
                if (order == null || order.Status == "Completed" || order.Status == "Cancelled" || db.Invoices.Any(i => i.WorkOrderId == _workOrderId))
                { MessageBox.Show("This work order cannot accept payments."); return; }
                decimal paid = db.Payments.Where(p => p.WorkOrderId == _workOrderId).Sum(p => (decimal?)p.TotalCharged) ?? 0m;
                decimal amount = nudAmount.Value;
                if (amount > order.Subtotal + order.CardFees - paid) { MessageBox.Show("Payment exceeds the remaining balance."); return; }
                decimal rate = FeeRate();
                decimal fee = Math.Round(amount * rate, 2, MidpointRounding.AwayFromZero);
                Payment payment = new Payment();
                payment.WorkOrderId = _workOrderId;
                payment.PaymentTypeId = type.PaymentTypeId;
                payment.RecordedByUserId = AppSession.User.Id;
                payment.PaymentDate = DateTime.Now;
                payment.PaymentAmount = amount;
                payment.CardFeeRate = (double)rate;
                payment.CardFeeAmount = fee;
                payment.TotalCharged = amount + fee;
                payment.Remarks = txtRemarks.Text.Trim();
                db.Payments.Add(payment);
                order.CardFees += fee;
                order.TotalDue = order.Subtotal + order.CardFees;
                order.UpdatedAt = DateTime.Now;
                db.SaveChanges();
                transaction.Commit();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { MessageBox.Show("Unable to save payment: " + ex.Message); }
        }
    }
}
