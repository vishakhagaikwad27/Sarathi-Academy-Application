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
    public partial class frm_Course_Report : Form
    {
        public frm_Course_Report()
        {
            InitializeComponent();
        }

        void Load_Standard()
        {
            Sarathi_App_Shared_Content.Con_Start();

            SqlCommand cmd = new SqlCommand("SELECT DISTINCT Standard FROM Course_Details", Sarathi_App_Shared_Content.Con);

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

        void Bind_Report()
        {
            Sarathi_App_Shared_Content.Con_Start();

            SqlDataAdapter sqlDat = new SqlDataAdapter("sp_Course_List", Sarathi_App_Shared_Content.Con);
            sqlDat.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable dtb1 = new DataTable();
            sqlDat.Fill(dtb1);

            Sarathi_App_Shared_Content.Con_Stop();

            Reports.CrystalReports.CR_Course_List cr_Course = new Reports.CrystalReports.CR_Course_List();

            cr_Course.Database.Tables["sp_Course_List"].SetDataSource(dtb1);

            crv_Course_List.ReportSource = null;
            crv_Course_List.ReportSource = cr_Course;
        }


        private void frm_Course_Report_Load(object sender, EventArgs e)
        {
            Load_Standard();
            Bind_Report();
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {


            if (cmb_Standard.SelectedIndex == -1)
            {
                MessageBox.Show("Please Select Standard");
                cmb_Standard.Focus();
                return;
            }

            try
            {
                Sarathi_App_Shared_Content.Con_Start();

                SqlDataAdapter sqlDa = new SqlDataAdapter("dbo.SP_Course_List", Sarathi_App_Shared_Content.Con);

                sqlDa.SelectCommand.CommandType = CommandType.StoredProcedure;

                // Parameters

                sqlDa.SelectCommand.Parameters.AddWithValue("@Standard", cmb_Standard.Text.Trim());

                DataTable dtbl = new DataTable();
                sqlDa.Fill(dtbl);

                Sarathi_App_Shared_Content.Con_Stop();

                if (dtbl.Rows.Count > 0)
                {
                    Reports.CrystalReports.CR_Course_List CR_Course_List = new Reports.CrystalReports.CR_Course_List();

                    CR_Course_List.Database.Tables["SP_Course_List"].SetDataSource(dtbl);

                    crv_Course_List.ReportSource = null;
                    crv_Course_List.ReportSource = CR_Course_List;

                }
                else
                {
                    MessageBox.Show("No Record Found");
                    crv_Course_List.ReportSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                Sarathi_App_Shared_Content.Con_Stop();
            }
        }
    }
}
