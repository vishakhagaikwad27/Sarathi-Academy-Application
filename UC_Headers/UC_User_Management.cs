using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sarthi_Academy_Application.UC_Headers
{
    public partial class UC_User_Management : UserControl
    {
        public UC_User_Management()
        {
            InitializeComponent();
        }

        private void btn_Add_User_Click(object sender, EventArgs e)
        {
            Forms.Login_Users.frm_Add_Users Obj = new Forms.Login_Users.frm_Add_Users() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }

        private void btn_Update_User_Click(object sender, EventArgs e)
        {
            Forms.Login_Users.frm_Update_Users Obj = new Forms.Login_Users.frm_Update_Users() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }

        private void btn_Delete_User_Click(object sender, EventArgs e)
        {
            Forms.Login_Users.frm_Delete_Users Obj = new Forms.Login_Users.frm_Delete_Users() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }
    }
}
