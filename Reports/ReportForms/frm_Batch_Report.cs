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
    public partial class frm_Batch_Report : Form
    {
        public frm_Batch_Report()
        {
            InitializeComponent();
        }

        void Bind_Report()
        {
            Sarathi_App_Shared_Content.Con_Start();

            SqlDataAdapter sqlDat = new SqlDataAdapter("SP_Batch_List", Sarathi_App_Shared_Content.Con);

            sqlDat.SelectCommand.CommandType = CommandType.StoredProcedure;

            // Parameters Add 
            sqlDat.SelectCommand.Parameters.AddWithValue("@Year", cmb_Year.Text);
            sqlDat.SelectCommand.Parameters.AddWithValue("@Standard", cmb_Standard.Text);

            DataTable dtbl = new DataTable();
            sqlDat.Fill(dtbl);

            Sarathi_App_Shared_Content.Con_Stop();

            Reports.CrystalReports.CR_Batch_List cr_Batch = new Reports.CrystalReports.CR_Batch_List();

            cr_Batch.Database.Tables["SP_Batch_List"].SetDataSource(dtbl);

            crv_Batch_List.ReportSource = null;
            crv_Batch_List.ReportSource = cr_Batch;
        }

        void Load_Standard()
        {
            Sarathi_App_Shared_Content.Con_Start();

            SqlCommand cmd = new SqlCommand(
                "SELECT DISTINCT Standard FROM Batch_Details",
                Sarathi_App_Shared_Content.Con);

            SqlDataReader dr = cmd.ExecuteReader();

            cmb_Standard.Items.Clear();

            while (dr.Read())
            {
                cmb_Standard.Items.Add(dr["Standard"].ToString());
            }

            dr.Close();
            Sarathi_App_Shared_Content.Con_Stop();
            cmb_Standard.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            // Validation
            if (cmb_Year.SelectedIndex == -1)
            {
                MessageBox.Show("Please Select Year");
                cmb_Year.Focus();
                return;
            }

            if (cmb_Standard.SelectedIndex == -1)
            {
                MessageBox.Show("Please Select Standard");
                cmb_Standard.Focus();
                return;
            }

            try
            {
                Sarathi_App_Shared_Content.Con_Start();

                SqlDataAdapter sqlDa = new SqlDataAdapter("dbo.SP_Batch_List",
                    Sarathi_App_Shared_Content.Con);

                sqlDa.SelectCommand.CommandType = CommandType.StoredProcedure;

                // Parameters
                sqlDa.SelectCommand.Parameters.AddWithValue("@Year",
                    Convert.ToInt32(cmb_Year.Text));

                sqlDa.SelectCommand.Parameters.AddWithValue("@Standard",
                    cmb_Standard.Text.Trim());

                DataTable dtbl = new DataTable();
                sqlDa.Fill(dtbl);

                Sarathi_App_Shared_Content.Con_Stop();

                if (dtbl.Rows.Count > 0)
                {
                    Reports.CrystalReports.CR_Batch_List cr_Batch_List =
                        new Reports.CrystalReports.CR_Batch_List();

                    cr_Batch_List.Database.Tables["SP_Batch_List"].SetDataSource(dtbl);

                    crv_Batch_List.ReportSource = null;
                    crv_Batch_List.ReportSource = cr_Batch_List;
                }
                else
                {
                    MessageBox.Show("No Record Found");
                    crv_Batch_List.ReportSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                Sarathi_App_Shared_Content.Con_Stop();
            }
        }

        private void frm_Batch_Report_Load(object sender, EventArgs e)
        {
            Bind_Report();
            Load_Standard();
        }
    }
}
