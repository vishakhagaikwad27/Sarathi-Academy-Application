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
    public partial class UC_Staff_Header : UserControl
    {
        public UC_Staff_Header()
        {
            InitializeComponent();
        }

        private void btn_Staff_Click(object sender, EventArgs e)
        {
            Forms.Staff.frm_Add_New_Staff Obj = new Forms.Staff.frm_Add_New_Staff() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }

        private void btn_Update_Staff_Click(object sender, EventArgs e)
        {
            Forms.Staff.Update_Staff Obj = new Forms.Staff.Update_Staff() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }

        private void btn_Staff_List_Click(object sender, EventArgs e)
        {
            Forms.Staff.frm_Staff_List Obj = new Forms.Staff.frm_Staff_List() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }
    }
}
