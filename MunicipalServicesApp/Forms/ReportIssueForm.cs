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
using MunicipalServicesApp.Models;
using MunicipalServicesApp.Services;

namespace MunicipalServicesApp.Forms
{
    public partial class ReportIssueForm: Form
    {
        public ReportIssueForm()
        {
            InitializeComponent();
        }
    }
}


namespace MunicipalServicesApp.Forms
{
    public partial class ReportIssueForm : Form
    {
        private readonly IssueRepository _repo;
        private readonly string[] _tips = new[] {
                "Thanks for helping improve your community!",
                "Attach a clear photo if possible to speed up resolution.",
                "Accurate locations help crews respond faster.",
                "Keep reports respectful and concise.",
                "You're almost done—great job!"
            };

        // Fix: Correctly define the controls with their appropriate types
        private ComboBox cmbCategory;
        private RichTextBox rtbDescription;
        private TextBox txtAttachment;

        public ReportIssueForm(IssueRepository repo)
        {
            InitializeComponent();
            _repo = repo;

            // Ensure cmbCategory is properly initialized before accessing SelectedIndex
            cmbCategory.SelectedIndex = 0;
            UpdateProgressAndTip();
        }

        private void UpdateProgressAndTip()
        {
            throw new NotImplementedException();
        }

        // Other methods remain unchanged
    }
}
