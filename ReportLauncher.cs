using System.Diagnostics;
using System.Windows.Forms;
using Microsoft.Extensions.Configuration;
using SuperShopInvoicer.Forms;

namespace SuperShopInvoicer
{
    // Opens the Analytics dashboard.
    // If appsettings.json has Reporting:DashboardUrl (the Power BI secure embed link), the dashboard
    // is shown inside the app in AnalyticsForm. If it's blank, it falls back to opening
    // Reports\Indy3_Dashboard.pbix in Power BI Desktop.
    public static class ReportLauncher
    {
        private const string ReportFile = @"Reports\Indy3_Dashboard.pbix";

        public static void OpenDashboard()
        {
            string? url = GetDashboardUrl();
            if (!string.IsNullOrWhiteSpace(url))
            {
                using var form = new AnalyticsForm(url);
                form.ShowDialog();
                return;
            }

            OpenPbixFile();
        }

        // Reads Reporting:DashboardUrl from appsettings.json (same file as the connection string).
        private static string? GetDashboardUrl()
        {
            try
            {
                var config = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: true)
                    .Build();
                return config["Reporting:DashboardUrl"];
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static void OpenPbixFile()
        {
            string? path = FindReport();
            if (path == null)
            {
                MessageBox.Show(
                    "The analytics report could not be found.\nExpected: " + ReportFile,
                    "Analytics", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // UseShellExecute opens the file with its default app (Power BI Desktop).
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Could not open the report. Make sure Power BI Desktop is installed.",
                    "Analytics", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Looks for Reports\Indy3_Dashboard.pbix starting where the app runs from
        // (bin\Debug\...) and moving up folders until it reaches the project root.
        private static string? FindReport()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                string candidate = Path.Combine(dir.FullName, ReportFile);
                if (File.Exists(candidate)) return candidate;
                dir = dir.Parent;
            }
            return null;
        }
    }
}
