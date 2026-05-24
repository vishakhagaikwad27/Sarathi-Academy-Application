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
    public partial class frm_Admission_Report : Form
    {
        public frm_Admission_Report()
        {
            InitializeComponent();
        }

        void Bind_Report()
        {
            Sarathi_App_Shared_Content.Con_Start();

            SqlDataAdapter sqlDat = new SqlDataAdapter("SP_Admission_List", Sarathi_App_Shared_Content.Con);

            sqlDat.SelectCommand.CommandType = CommandType.StoredProcedure;

            // Parameters Add 
            // sqlDat.SelectCommand.Parameters.AddWithValue("@Standard", cmb_Standard.Text);

            DataTable dtbl = new DataTable();
            sqlDat.Fill(dtbl);

            Sarathi_App_Shared_Content.Con_Stop();

            Reports.CrystalReports.CR_Admission_List cR_Admission = new Reports.CrystalReports.CR_Admission_List();

            cR_Admission.Database.Tables["SP_Admission_List"].SetDataSource(dtbl);

            crv_Admission_List.ReportSource = null;
            crv_Admission_List.ReportSource = cR_Admission;
        }

        private void frm_Admission_Report_Load(object sender, EventArgs e)
        {
            Bind_Report();
        }
    }
}
