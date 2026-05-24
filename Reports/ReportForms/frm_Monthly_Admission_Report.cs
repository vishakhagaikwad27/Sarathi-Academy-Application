using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Sarthi_Academy_Application.Reports.ReportForms
{
    public partial class frm_Monthly_Admission_Report : Form
    {
        public frm_Monthly_Admission_Report()
        {
            InitializeComponent();
        }

        void Bind_Report()
        {
            if (cmb_Month.SelectedIndex == -1)
            {
                MessageBox.Show("Select Month");
                return;
            }

            if (cmb_Year.SelectedIndex == -1)
            {
                MessageBox.Show("Select Year");
                return;
            }

            int Month = cmb_Month.SelectedIndex + 1;

            int Year;

            bool IsYearValid = int.TryParse(cmb_Year.Text, out Year);

            if (IsYearValid == false)
            {
                MessageBox.Show("Invalid Year");
                return;
            }

            Sarathi_App_Shared_Content.Con_Start();

            SqlCommand cmd = new SqlCommand(
                "SP_Monthly_Admission_List",
                Sarathi_App_Shared_Content.Con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Month", SqlDbType.Int).Value = Month;

            cmd.Parameters.Add("@Year", SqlDbType.Int).Value = Year;

            SqlDataAdapter sda = new SqlDataAdapter(cmd);

            DataSet ds = new DataSet();

            sda.Fill(ds);

            Reports.CrystalReports.CR_Monthly_Admission_List cr =
            new Reports.CrystalReports.CR_Monthly_Admission_List();

            cr.SetDataSource(ds.Tables[0]);

            crv_Monthly_Admission_List.ReportSource = cr;

        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            Bind_Report();
        }
    }
}
