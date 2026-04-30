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

namespace Sarthi_Academy_Application.Forms.Staff
{
    public partial class frm_Add_New_Staff : Form
    {
        public frm_Add_New_Staff()
        {
            InitializeComponent();
        }

            void Clear_Controls()
            {
                tb_Staff_ID.Text = Convert.ToString(Sarathi_App_Shared_Content.Auto_Incr("Staff_Details", "Staff_Id", 1));
                tb_Staff_Name.Clear();
                cmb_Designation.SelectedIndex = -1;
                tb_Mobile_No.Clear();
                tb_Alternate_Mob_No.Clear();
                tb_Salary.Clear();
                tb_Adhar_No.Clear();
                tb_Email_ID.Clear();
                tb_Note.Clear();
                tb_Bank_Name.Clear();
                tb_Account_No.Clear();
                tb_Branch.Clear();
                tb_IFSC_Code.Clear();
            }

        private void frm_Add_New_Staff_Load(object sender, EventArgs e)
        {
            tb_Staff_ID.Text = Convert.ToString(Sarathi_App_Shared_Content.Auto_Incr("Staff_Details", "Staff_Id", 1));
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            Sarathi_App_Shared_Content.Con_Start();

            if (tb_Staff_ID.Text != "" && tb_Staff_Name.Text != "" && cmb_Designation.Text != "" && tb_Mobile_No.Text != "" && tb_Alternate_Mob_No.Text != "" && tb_Salary.Text != ""
                && tb_Adhar_No.Text != "" && tb_Email_ID.Text != "" && tb_Bank_Name.Text != "" && tb_Account_No.Text != "" && tb_Branch.Text != "" && tb_IFSC_Code.Text != "")
            {
                SqlCommand Cmd = new SqlCommand();

                Cmd.Connection = Sarathi_App_Shared_Content.Con;
                Cmd.CommandText = "INSERT Into Staff_Details Values(@Id,@Nm,@JDate,@Desgn,@MobNo,@AltMobNo,@Salary,@Adhar,@Email,@Note,@BankNm,@AccNo,@BranchNm,@IFSC,@Status)";

                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = tb_Staff_ID.Text;
                Cmd.Parameters.Add("Nm", SqlDbType.NVarChar).Value = tb_Staff_Name.Text;
                Cmd.Parameters.Add("JDate", SqlDbType.Date).Value = dtp_Joining_Date.Text;
                Cmd.Parameters.Add("Desgn", SqlDbType.VarChar).Value = cmb_Designation.Text;
                Cmd.Parameters.Add("MobNo", SqlDbType.Decimal).Value = tb_Mobile_No.Text;
                Cmd.Parameters.Add("AltMobNo", SqlDbType.Decimal).Value = tb_Alternate_Mob_No.Text;
                Cmd.Parameters.Add("Salary", SqlDbType.Money).Value = tb_Salary.Text;
                Cmd.Parameters.Add("Adhar", SqlDbType.Decimal).Value = tb_Adhar_No.Text;
                Cmd.Parameters.Add("Email", SqlDbType.NVarChar).Value = tb_Email_ID.Text;
                Cmd.Parameters.Add("Note", SqlDbType.NVarChar).Value = tb_Note.Text;
                Cmd.Parameters.Add("BankNm", SqlDbType.VarChar).Value = tb_Bank_Name.Text;
                Cmd.Parameters.Add("AccNo", SqlDbType.Decimal).Value = tb_Account_No.Text;
                Cmd.Parameters.Add("BranchNm", SqlDbType.NVarChar).Value = tb_Branch.Text;
                Cmd.Parameters.Add("IFSC", SqlDbType.NVarChar).Value = tb_IFSC_Code.Text;
                Cmd.Parameters.Add("@Status", SqlDbType.Int).Value = 1;

                if (Cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Staff Added Succefully", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                Clear_Controls();
            }
            else
            {
                MessageBox.Show("Fill all fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            Sarathi_App_Shared_Content.Con_Stop();
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            Clear_Controls();
        }

        private void Only_Letter(object sender, KeyPressEventArgs e)
        {
            Sarathi_App_Shared_Content.Only_Text(e);
        }

        private void Only_Numeric(object sender, KeyPressEventArgs e)
        {
            Sarathi_App_Shared_Content.Only_Numeric(e);
        }

        private void Only_AlphaNumeric(object sender, KeyPressEventArgs e)
        {
            Sarathi_App_Shared_Content.Only_AlphaNumeric(e);
        }

    }
}
