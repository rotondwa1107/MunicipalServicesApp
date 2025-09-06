using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MunicipalServicesApp.Services;


namespace MunicipalServicesApp.Forms
{
    public partial class MainForm : Form
    {
        public IssueRepository Repository { get; private set; }

        public MainForm()
        {
            InitializeComponent();

            // Prepare persistent storage folder
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var appDir = Path.Combine(appData, "MunicipalServicesApp");
            Directory.CreateDirectory(appDir);

            var storage = Path.Combine(appDir, "issues.json");

            // Initialize repository with storage file
            Repository = new IssueRepository(storage);
        }

        private void btnReportIssues_Click(object sender, EventArgs e)
        {
            using (var form = new ReportIssueForm(Repository))
            {
                form.ShowDialog(this);
            }
        }
    }
}
