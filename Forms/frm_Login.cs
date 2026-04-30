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

namespace Sarthi_Academy_Application
{
    public partial class frm_Login : Form
    {
        public frm_Login()
        {
            InitializeComponent();
        }

        private void frm_Login_Load(object sender, EventArgs e)
        {
            cmb_User_Role.SelectedIndex = 0;
            tb_Password.Focus();
        }

        private void cmb_User_Role_SelectedIndexChanged(object sender, EventArgs e)
        {
            Sarathi_App_Shared_Content.Bind_Combobox(cmb_Username,"Select User_Name from Login_Details where User_Role = '"+ cmb_User_Role.Text + "' AND Status = 1","User_Name");
        }

        private void btn_Submit_Click(object sender, EventArgs e)
        {
            Sarathi_App_Shared_Content.Con_Start();

            SqlCommand Cmd = new SqlCommand(
                "Select Count(*) from Login_Details " +
                "where User_Role = '" + cmb_User_Role.Text + "' " +
                "And User_Name = '" + cmb_Username.Text + "' " +
                "And Password = '" + tb_Password.Text + "' " +
                "And Status = 1",
                Sarathi_App_Shared_Content.Con);

            int Cnt = Convert.ToInt32(Cmd.ExecuteScalar());

            if (Cnt > 0)
            {
                MessageBox.Show("Login Successful!","Welcome",MessageBoxButtons.OK,MessageBoxIcon.Information);

                // Role Set
                if (cmb_User_Role.SelectedIndex == 0)
                    Sarathi_App_Shared_Content.UserRole = 1;
                else if (cmb_User_Role.SelectedIndex == 1)
                    Sarathi_App_Shared_Content.UserRole = 2;
                else if (cmb_User_Role.SelectedIndex == 2)
                    Sarathi_App_Shared_Content.UserRole = 3;
                else if (cmb_User_Role.SelectedIndex == 3)
                    Sarathi_App_Shared_Content.UserRole = 4;

                //Sarathi_App_Shared_Content.UserRole = cmb_User_Role.SelectedIndex + 1;

                Sarathi_App_Shared_Content.LoggedInUName = cmb_Username.Text;

                Forms.frm_Main_Form Obj = new Forms.frm_Main_Form();
                Obj.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Incorrect User Credentials!","Login Failed",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }

            cmb_Username.SelectedIndex = -1;
            tb_Password.Clear();
            cmb_User_Role.SelectedIndex = 0;
            cmb_User_Role.Focus();

            Sarathi_App_Shared_Content.Con_Stop();
        }
    }
}
