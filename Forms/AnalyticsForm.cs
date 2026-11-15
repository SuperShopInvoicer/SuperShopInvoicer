using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace SuperShopInvoicer.Forms
{
    // Shows the published Power BI dashboard inside the app (SRS goal 6, SDD 4.1.5 / 5.2.1).
    // Uses a WebView2 control (Edge engine) to load the report's secure embed link from appsettings.json.
    // The first time, a Microsoft sign-in appears inside the window; WebView2 remembers it after that.
    public partial class AnalyticsForm : Form
    {
        private readonly WebView2 webView = new WebView2 { Dock = DockStyle.Fill };
        private readonly string dashboardUrl;

        public AnalyticsForm(string dashboardUrl)
        {
            InitializeComponent();
            this.dashboardUrl = dashboardUrl;
            lblUserName.Text = AppSession.User.Name;

            // Fill the space under the header panel. BringToFront makes the Fill
            // control dock last, so it doesn't slide underneath the header.
            Controls.Add(webView);
            webView.BringToFront();

            Load += AnalyticsForm_Load;
        }

        private async void AnalyticsForm_Load(object? sender, EventArgs e)
        {
            try
            {
                await webView.EnsureCoreWebView2Async();
                webView.CoreWebView2.Navigate(dashboardUrl);
            }
            catch (WebView2RuntimeNotFoundException)
            {
                MessageBox.Show(
                    "The Microsoft Edge WebView2 Runtime is required to show Analytics.",
                    "Analytics", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Analytics could not be loaded. Check your internet connection and try again.",
                    "Analytics", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
