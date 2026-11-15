using System;
using System.Drawing;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    public partial class HelpForm : Form
    {
        public HelpForm()
        {
            InitializeComponent();
        }

        // Return to the previous form.
        private void btnBack_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
