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

namespace Sarthi_Academy_Application.Forms.Login_Users
{
    public partial class frm_Add_Users : Form
    {
        public frm_Add_Users()
        {
            InitializeComponent();
        }
        void Clear_Controls()
        {
            cmb_User_Role.SelectedIndex = -1;
            tb_UserName.Clear();
            tb_Password.Clear();
            tb_Confirm_Password.Clear();
        }
        private void frm_Add_Users_Load(object sender, EventArgs e)
        {

        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
                if (tb_UserName.Text != "" && tb_Password.Text != "" && tb_Confirm_Password.Text != "" && cmb_User_Role.Text != "")
                {
                    Sarathi_App_Shared_Content.Con_Start();

                    SqlCommand Cmd = new SqlCommand();

                    Cmd.CommandText = "Select Count(*) from Login_Details where User_Name = '" + tb_UserName.Text + "' ";
                    Cmd.Connection = Sarathi_App_Shared_Content.Con;

                    int Cnt = Convert.ToInt32(Cmd.ExecuteScalar());

                    Cmd.Dispose();

                    if (Cnt == 0)
                    {
                        if (tb_Password.Text == tb_Confirm_Password.Text)
                        {
                            Sarathi_App_Shared_Content.Con_Start();

                            Cmd.CommandText = "Insert Into Login_Details Values ( @UserRole, @Username, @Password,@Status ) ";
                            Cmd.Connection = Sarathi_App_Shared_Content.Con;
                            

                            Cmd.Parameters.Add("@UserRole", SqlDbType.NVarChar).Value = cmb_User_Role.Text;
                            Cmd.Parameters.Add("@Username", SqlDbType.NVarChar).Value = tb_UserName.Text;
                            Cmd.Parameters.Add("@Password", SqlDbType.NVarChar).Value = tb_Confirm_Password.Text;
                            Cmd.Parameters.Add("@Status", SqlDbType.Bit).Value = 1;

                            Cmd.ExecuteNonQuery();

                            MessageBox.Show("User Added Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            Sarathi_App_Shared_Content.Con_Stop();

                            cmb_User_Role.SelectedIndex = -1;
                            tb_UserName.Clear();
                            tb_Password.Clear();
                            tb_Confirm_Password.Clear();
                        }
                        else
                        {
                            MessageBox.Show("Password Didn't Matched", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Username Already Exists, Can't Use This Username!!!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        cmb_User_Role.SelectedIndex = -1;
                        tb_UserName.Clear();
                        tb_Password.Clear();
                        tb_Confirm_Password.Clear();
                    }
                }
                else
                {
                    MessageBox.Show("Select All Options", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            private void btn_Refresh_Click(object sender, EventArgs e)
            {
                Clear_Controls();
            }

        }
    }

