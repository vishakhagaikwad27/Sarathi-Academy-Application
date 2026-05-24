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
    public partial class frm_Fees_Report : Form
    {
        public frm_Fees_Report()
        {
            InitializeComponent();
        }

        void Bind_Report()
        {
            Sarathi_App_Shared_Content.Con_Start();

            SqlDataAdapter sqlDat = new SqlDataAdapter("SP_Fees_List", Sarathi_App_Shared_Content.Con);

            sqlDat.SelectCommand.CommandType = CommandType.StoredProcedure;

            // Parameters Add 
            // sqlDat.SelectCommand.Parameters.AddWithValue("@Standard", cmb_Standard.Text);

            DataTable dtbl = new DataTable();
            sqlDat.Fill(dtbl);

            Sarathi_App_Shared_Content.Con_Stop();

            Reports.CrystalReports.CR_Fees_List cR_Fees = new Reports.CrystalReports.CR_Fees_List();

            cR_Fees.Database.Tables["SP_Fees_List"].SetDataSource(dtbl);

            crv_Fees_List.ReportSource = null;
            crv_Fees_List.ReportSource = cR_Fees;
        }

        private void frm_Fees_Report_Load(object sender, EventArgs e)
        {
            Bind_Report();
        }
    }
}
