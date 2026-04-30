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
    public partial class frm_Expence_Report : Form
    {
        public frm_Expence_Report()
        {
            InitializeComponent();
        }

        void Bind_Report()
        {
            Sarathi_App_Shared_Content.Con_Start();

            SqlDataAdapter sqlDat = new SqlDataAdapter("SP_Expence_List", Sarathi_App_Shared_Content.Con);
            sqlDat.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable dtb1 = new DataTable();
            sqlDat.Fill(dtb1);

            Sarathi_App_Shared_Content.Con_Stop();

            Reports.CrystalReports.CR_Expence_List cr_Expence = new Reports.CrystalReports.CR_Expence_List();

            cr_Expence.Database.Tables["SP_Expence_List"].SetDataSource(dtb1);

            crv_Expence_List.ReportSource = null;
            crv_Expence_List.ReportSource = cr_Expence;
        }

        private void frm_Expence_Report_Load(object sender, EventArgs e)
        {
            Bind_Report();
        }
    }
}
