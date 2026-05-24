using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sarthi_Academy_Application.Forms
{
    public partial class frm_Reports_Form_Menu : Form
    {
        public frm_Reports_Form_Menu()
        {
            InitializeComponent();
        }

        private void pb_Admission_Click(object sender, EventArgs e)
        {
            Reports.ReportForms.frm_Admission_Report obj = new Reports.ReportForms.frm_Admission_Report();
            obj.Show();
        }

        private void pb_Course_Click(object sender, EventArgs e)
        {
            Reports.ReportForms.frm_Course_Report obj = new Reports.ReportForms.frm_Course_Report();
            obj.Show();
        }

        private void pb_Batch_Click(object sender, EventArgs e)
        {
            Reports.ReportForms.frm_Batch_Report obj = new Reports.ReportForms.frm_Batch_Report();
            obj.Show();
        }

        private void pb_Staff_Click(object sender, EventArgs e)
        {
            Reports.ReportForms.frm_Staff_Report obj = new Reports.ReportForms.frm_Staff_Report();
            obj.Show();
        }

        private void pb_Expence_Click(object sender, EventArgs e)
        {
            Reports.ReportForms.frm_Expence_Report obj = new Reports.ReportForms.frm_Expence_Report();
            obj.Show();
        }

        private void pb_Fees_Click(object sender, EventArgs e)
        {
            Reports.ReportForms.frm_Fees_Report obj = new Reports.ReportForms.frm_Fees_Report();
            obj.Show();
        }

        private void pb_Monthly_Admission_Click(object sender, EventArgs e)
        {
            Reports.ReportForms.frm_Monthly_Admission_Report obj = new Reports.ReportForms.frm_Monthly_Admission_Report();
            obj.Show();
        }


        private void lbl_Batch_Click(object sender, EventArgs e)
        {
            Reports.ReportForms.frm_Batch_Report obj = new Reports.ReportForms.frm_Batch_Report();
            obj.Show();
        }
        
        private void lbl_Staff_Click(object sender, EventArgs e)
        {
            Reports.ReportForms.frm_Staff_Report obj = new Reports.ReportForms.frm_Staff_Report();
            obj.Show();
        }

        private void lbl_Expence_Click(object sender, EventArgs e)
        {
            Reports.ReportForms.frm_Expence_Report obj = new Reports.ReportForms.frm_Expence_Report();
            obj.Show();
        }

        private void lbl_Course_Click(object sender, EventArgs e)
        {
            Reports.ReportForms.frm_Course_Report obj = new Reports.ReportForms.frm_Course_Report();
            obj.Show();
        }

        private void lbl_Admission_Click(object sender, EventArgs e)
        {
            Reports.ReportForms.frm_Admission_Report obj = new Reports.ReportForms.frm_Admission_Report();
            obj.Show();
        }

        private void lbl_Fees_Click(object sender, EventArgs e)
        {
            Reports.ReportForms.frm_Fees_Report obj = new Reports.ReportForms.frm_Fees_Report();
            obj.Show();
        }

        private void lbl_Monthly_Admission_List_Click(object sender, EventArgs e)
        {
            Reports.ReportForms.frm_Monthly_Admission_Report obj = new Reports.ReportForms.frm_Monthly_Admission_Report();
            obj.Show();
        }
    }
}
