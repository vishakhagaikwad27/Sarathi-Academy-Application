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

namespace Sarthi_Academy_Application.Forms.Enquiry
{
    public partial class frm_Add_New_Enquiry : Form
    {
        public frm_Add_New_Enquiry()
        {
            InitializeComponent();
        }

        void Clear_Controls()
        {
            tb_Enquiry_ID.Text = Convert.ToString(Sarathi_App_Shared_Content.Auto_Incr("Enquiry_Details", "Enquiry_Id", 1));
            tb_Student_Name.Clear();
            tb_Mob_No.Clear();
            cmb_School_Or_College.SelectedIndex = -1;
            cmb_School_Or_College.Text = "";
            cmb_Qualification.SelectedIndex = -1;
            cmb_Enqiry_for_Course.SelectedIndex = -1;
            tb_Note.Clear();
        }

        private void frm_Add_New_Enquiry_Load(object sender, EventArgs e)
        {
            tb_Enquiry_ID.Text = Convert.ToString(Sarathi_App_Shared_Content.Auto_Incr("Enquiry_Details", "Enquiry_ID", 1));
            Sarathi_App_Shared_Content.Bind_Combobox(cmb_Enqiry_for_Course, "Select distinct (Course_Name) from Course_Details", "Course_Name");
        }

        private void btn_Save_Enquiry_Click(object sender, EventArgs e)
        {
            Sarathi_App_Shared_Content.Con_Start();

            if(tb_Student_Name.Text != "" && dtp_Date_Of_Enquiry.Text != "" && cmb_School_Or_College.Text != "" && tb_Mob_No.Text != "" && cmb_Qualification.Text != "" && cmb_Enqiry_for_Course.Text != "" )
            {
                SqlCommand Cmd = new SqlCommand();

                Cmd.Connection = Sarathi_App_Shared_Content.Con;
                Cmd.CommandText = "INSERT Into Enquiry_Details Values(@EID, @Nm, @DEnq, @Sch_Clg, @Mob_No, @Qualification, @ECourse, @Note,@Status )";

                Cmd.Parameters.Add("EID", SqlDbType.Int).Value = tb_Enquiry_ID.Text;
                Cmd.Parameters.Add("Nm", SqlDbType.VarChar).Value = tb_Student_Name.Text;
                Cmd.Parameters.Add("DEnq", SqlDbType.Date).Value = dtp_Date_Of_Enquiry.Text;
                Cmd.Parameters.Add("Sch_Clg", SqlDbType.NVarChar).Value = cmb_School_Or_College.Text;
                Cmd.Parameters.Add("Mob_No", SqlDbType.Decimal).Value = tb_Mob_No.Text;
                Cmd.Parameters.Add("Qualification", SqlDbType.NVarChar).Value = cmb_Qualification.Text;
                Cmd.Parameters.Add("ECourse", SqlDbType.NVarChar).Value = cmb_Enqiry_for_Course.Text;
                Cmd.Parameters.Add("Note", SqlDbType.NVarChar).Value = tb_Note.Text;
                Cmd.Parameters.Add("@Status", SqlDbType.Int).Value = 1;

                Cmd.ExecuteNonQuery();
                
                    MessageBox.Show("Enquiry Added Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                Clear_Controls();
            }
            else
            {
                MessageBox.Show("Fill All Compulsary Fields..!", "Incomplete Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            Sarathi_App_Shared_Content.Con_Stop();
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            Clear_Controls();
        }

        private void Only_Numeric(object sender, KeyPressEventArgs e)
        {
            Sarathi_App_Shared_Content.Only_Numeric(e);
        }

        private void Only_Text(object sender, KeyPressEventArgs e)
        {
            Sarathi_App_Shared_Content.Only_Text(e);
        }
    }
}
