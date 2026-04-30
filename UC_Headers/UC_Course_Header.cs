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
    public partial class UC_Course_Header : UserControl
    {
        public UC_Course_Header()
        {
            InitializeComponent();
        }

        private void btn_Course_Click(object sender, EventArgs e)
        {
            Forms.Course.frm_Add_New_Course Obj = new Forms.Course.frm_Add_New_Course() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }

        private void btn_Update_Course_Click(object sender, EventArgs e)
        {
            Forms.Course.frm_Update_Course Obj = new Forms.Course.frm_Update_Course() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }

        private void btn_Course_List_Click(object sender, EventArgs e)
        {
            Forms.Course.frm_Course_List Obj = new Forms.Course.frm_Course_List() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }
    }
}
