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
    public partial class Update_Staff : Form
    {
        public Update_Staff()
        {
            InitializeComponent();
        }

        void Clear_Controls()
        {
            tb_Staff_ID.Clear();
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
            tb_Bank_Name.Clear();
            tb_IFSC_Code.Clear();
        }

        void Enable_True()
        {
            tb_Staff_Name.Enabled = true;
            cmb_Designation.Enabled = true;
            dtp_Joining_Date.Enabled = true;
            tb_Mobile_No.Enabled = true;
            tb_Alternate_Mob_No.Enabled = true;
            tb_Salary.Enabled = true;
            tb_Adhar_No.Enabled = true;
            tb_Email_ID.Enabled = true;
            tb_Note.Enabled = true;
            tb_Bank_Name.Enabled = true;
            tb_Account_No.Enabled = true;
            tb_Bank_Name.Enabled = true;
            tb_IFSC_Code.Enabled = true;
        }
        void Enable_False()
        {
            tb_Staff_Name.Enabled = false;
            cmb_Designation.Enabled = false;
            dtp_Joining_Date.Enabled = false;
            tb_Mobile_No.Enabled = false;
            tb_Alternate_Mob_No.Enabled = false;
            tb_Salary.Enabled = false;
            tb_Adhar_No.Enabled = false;
            tb_Email_ID.Enabled = false;
            tb_Note.Enabled = false;
            tb_Bank_Name.Enabled = false;
            tb_Account_No.Enabled = false;
            tb_Bank_Name.Enabled = false;
            tb_IFSC_Code.Enabled = false;
        }


        private void Update_Staff_Load(object sender, EventArgs e)
        {
            tb_Staff_ID.Focus();
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            Enable_True();
            tb_Adhar_No.Enabled = false;
            dtp_Joining_Date.Enabled = false;
            tb_Staff_Name.Enabled = false;

            Sarathi_App_Shared_Content.Con_Start();

            SqlCommand Cmd = new SqlCommand();
            Cmd.Connection = Sarathi_App_Shared_Content.Con;

            // First check Active Staff
            Cmd.CommandText = "select * from Staff_Details where Staff_Id = @Id AND Status = 1";
            Cmd.Parameters.Add("@Id", SqlDbType.Int).Value = tb_Staff_ID.Text;

            SqlDataReader Dr = Cmd.ExecuteReader();

            if (Dr.Read())
            {
                //  Active Staff Found
                tb_Staff_Name.Text = Dr["Staff_Name"].ToString();
                dtp_Joining_Date.Text = Dr["Joining_Date"].ToString();
                cmb_Designation.Text = Dr["Designation"].ToString();
                tb_Mobile_No.Text = Dr["Mob_No"].ToString();
                tb_Alternate_Mob_No.Text = Dr["Alt_Mob_No"].ToString();
                tb_Salary.Text = Dr["Salary"].ToString();
                tb_Adhar_No.Text = Dr["Adhar_No"].ToString();
                tb_Email_ID.Text = Dr["Email_Id"].ToString();
                tb_Note.Text = Dr["Note"].ToString();
                tb_Bank_Name.Text = Dr["Bank_Name"].ToString();
                tb_Account_No.Text = Dr["Account_No"].ToString();
                tb_Branch.Text = Dr["Branch_Name"].ToString();
                tb_IFSC_Code.Text = Dr["IFSC"].ToString();
            }
            else
            {
                Dr.Close();  // Reader close kar

                // Check Deactivated Staff
                SqlCommand Cmd2 = new SqlCommand();
                Cmd2.Connection = Sarathi_App_Shared_Content.Con;
                Cmd2.CommandText = "select * from Staff_Details where Staff_Id = @Id AND Status = 0";
                Cmd2.Parameters.Add("@Id", SqlDbType.Int).Value = tb_Staff_ID.Text;

                SqlDataReader Dr2 = Cmd2.ExecuteReader();

                if (Dr2.Read())
                {
                    // Deactivated
                    MessageBox.Show("Staff Is Deactivated",
                        "Deactivated",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    //  Not Found
                    MessageBox.Show("Staff Not Found",
                        "No Data",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }

                Dr2.Close();
                Enable_False();
                Clear_Controls();
                tb_Staff_ID.Focus();
            }

            Sarathi_App_Shared_Content.Con_Stop();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            Sarathi_App_Shared_Content.Con_Start();

            if (tb_Staff_ID.Text != "" && tb_Staff_Name.Text != "" && dtp_Joining_Date.Text != ""
                && tb_Mobile_No.Text != "" && tb_Adhar_No.Text != "")
            {
                SqlCommand Cmd = new SqlCommand();

                Cmd.Connection = Sarathi_App_Shared_Content.Con;
                Cmd.CommandText = "Update Staff_Details set Staff_Name =@Nm, Designation=@desgn, Mob_No=@MNo, Alt_Mob_No = @AMN, Salary = @Sal, Adhar_No = @Adhar, Email_Id=@email, Note=@Note, Bank_Name=@BankNm, Account_No=@AccNo, Branch_Name=@BranchNm, IFSC=@IFSC where Staff_Id = @Id";

                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = tb_Staff_ID.Text;
                Cmd.Parameters.Add("Nm", SqlDbType.NVarChar).Value = tb_Staff_Name.Text;
                Cmd.Parameters.Add("date", SqlDbType.Date).Value = dtp_Joining_Date.Text;
                Cmd.Parameters.Add("desgn", SqlDbType.VarChar).Value = cmb_Designation.Text;
                Cmd.Parameters.Add("MNo", SqlDbType.Decimal).Value = tb_Mobile_No.Text;
                Cmd.Parameters.Add("AMN", SqlDbType.Decimal).Value = tb_Alternate_Mob_No.Text;
                Cmd.Parameters.Add("Sal", SqlDbType.Money).Value = tb_Salary.Text;
                Cmd.Parameters.Add("Adhar", SqlDbType.Decimal).Value = tb_Adhar_No.Text;
                Cmd.Parameters.Add("email", SqlDbType.NVarChar).Value = tb_Email_ID.Text;
                Cmd.Parameters.Add("Note", SqlDbType.NVarChar).Value = tb_Note.Text;
                Cmd.Parameters.Add("BankNm", SqlDbType.VarChar).Value = tb_Bank_Name.Text;
                Cmd.Parameters.Add("AccNo", SqlDbType.Decimal).Value = tb_Account_No.Text;
                Cmd.Parameters.Add("BranchNm", SqlDbType.NVarChar).Value = tb_Branch.Text;
                Cmd.Parameters.Add("IFSC", SqlDbType.NVarChar).Value = tb_IFSC_Code.Text;

                if (Cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Data Saved Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                Clear_Controls();
            }
            else
            {
                MessageBox.Show("Fill All Fields", "Incomplet Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tb_Staff_ID.Clear();
                tb_Staff_ID.Focus();
                
            }
            Sarathi_App_Shared_Content.Con_Stop();
            tb_Staff_ID.Focus();
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            Clear_Controls();
            tb_Staff_ID.Focus();
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (tb_Staff_ID.Text != "")
            {
                DialogResult dr = MessageBox.Show(
                    "Are you sure you want to deactivate this staff?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (dr == DialogResult.Yes)
                {
                    Sarathi_App_Shared_Content.Con_Start();

                    SqlCommand Cmd = new SqlCommand();
                    Cmd.Connection = Sarathi_App_Shared_Content.Con;

                    Cmd.CommandText =
                    "UPDATE Staff_Details SET Status = 0 WHERE Staff_Id = @Id";

                    Cmd.Parameters.Add("@Id", SqlDbType.Int)
                        .Value = Convert.ToInt32(tb_Staff_ID.Text);

                    Cmd.ExecuteNonQuery();

                    MessageBox.Show("Staff Deactivated Successfully");

                    Sarathi_App_Shared_Content.Con_Stop();
                }
            }
            else
            {
                MessageBox.Show("Please Enter Staff Id First");
            }
            Clear_Controls();
            tb_Staff_ID.Focus();
        }
    }
 }
