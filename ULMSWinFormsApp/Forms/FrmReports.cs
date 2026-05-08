using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmReports : Form
    {
        public FrmReports()
        {
            InitializeComponent();
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {

            string reportType = cmbReportType.Text;
            string studentId = txtReportStudentId.Text;

            Thread.Sleep(2000); // FIX: reduced unrealistic delay

            StringBuilder report = new StringBuilder();

            report.AppendLine("===== ULMS REPORT =====");
            report.AppendLine("Report Type: " + reportType);
            report.AppendLine("Student ID Filter: " + studentId);
            report.AppendLine("Generated On: " + DateTime.Now);
            report.AppendLine();

            // FIX: proper validation
            if (string.IsNullOrEmpty(reportType))
            {
                report.AppendLine("No report type selected.");
            }
            else if (reportType == "Student Summary Report")
            {
                report.AppendLine("Student Name: John Doe");
                report.AppendLine("Programme: Software Engineering");
                report.AppendLine("Status: Active");
            }
            else if (reportType == "Marks Report")
            {
                double s1 = 78, s2 = 65, s3 = 80;

                report.AppendLine("Subject 1: " + s1);
                report.AppendLine("Subject 2: " + s2);
                report.AppendLine("Subject 3: " + s3);
                report.AppendLine("Average: " + Math.Round((s1 + s2 + s3) / 3)); // FIXED
            }
            else if (reportType == "Enrollment Report")
            {
                report.AppendLine("Course 1: Programming 1");
                report.AppendLine("Course 2: Database Systems");
                report.AppendLine("Semester: Semester 1");

            }


            txtReportOutput.Text = report.ToString();
        }
    


private void btnClearReport_Click(object sender, EventArgs e)
        {
            cmbReportType.SelectedIndex = -1;
            txtReportStudentId.Clear();
            txtReportOutput.Clear();
            txtReportStudentId.Focus();
        }

        private void btnBackReport_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtReportOutput_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
