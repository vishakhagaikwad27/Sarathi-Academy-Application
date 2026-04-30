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
    public partial class frm_Staff_Report : Form
    {
        public frm_Staff_Report()
        {
            InitializeComponent();
        }

        void Bind_Report()
        {
            Sarathi_App_Shared_Content.Con_Start();

            SqlDataAdapter sqlDat = new SqlDataAdapter("SP_Staff_List", Sarathi_App_Shared_Content.Con);
            sqlDat.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable dtb1 = new DataTable();
            sqlDat.Fill(dtb1);

            Sarathi_App_Shared_Content.Con_Stop();

            Reports.CrystalReports.CR_Staff_List cr_Staff = new Reports.CrystalReports.CR_Staff_List();

            cr_Staff.Database.Tables["SP_Staff_List"].SetDataSource(dtb1);

            crv_Staff_List.ReportSource = null;
            crv_Staff_List.ReportSource = cr_Staff;
        }

        private void frm_Staff_Report_Load(object sender, EventArgs e)
        {
            Bind_Report();
        }
    }
}
