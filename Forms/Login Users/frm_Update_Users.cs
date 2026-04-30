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
    public partial class frm_Update_Users : Form
    {
        public frm_Update_Users()
        {
            InitializeComponent();
        }

        private void frm_Update_Users_Load(object sender, EventArgs e)
        {

        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
           

                if (cmb_User_Role.Text != "" && cmb_User_Role.Text != "" && tb_Password.Text != "" && tb_Confirm_Password.Text != "")
                {
                    if (tb_Password.Text == tb_Confirm_Password.Text)
                    {
                        Sarathi_App_Shared_Content.Con_Start();

                        SqlCommand Cmd = new SqlCommand("Update Login Set Password =  '" + tb_Password.Text + "' where User_Role = '" + cmb_User_Role.Text + "' And Username = '" + cmb_User_Role.Text + "' ", Sarathi_App_Shared_Content.Con);

                        Cmd.ExecuteNonQuery();

                        MessageBox.Show("User Password Updated Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        cmb_Username.SelectedIndex = -1;
                        cmb_User_Role.SelectedIndex = -1;
                        tb_Password.Clear();
                        tb_Confirm_Password.Clear();

                        Sarathi_App_Shared_Content.Con_Stop();
                    }
                    else
                    {
                        MessageBox.Show("Password & Confirm Password Didn't Matched", "Incorrect Details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Select or Enter All Details Correctly", "Incomplte Details", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }
    }
 
