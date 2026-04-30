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
    public partial class UC_Expence_Header : UserControl
    {
        public UC_Expence_Header()
        {
            InitializeComponent();
        }

        private void btn_Add_Expence_Click(object sender, EventArgs e)
        {
            Forms.Expenses.frm_Expenses Obj = new Forms.Expenses.frm_Expenses() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }

        private void btn_Expence_List_Click(object sender, EventArgs e)
        {
            Forms.Expenses.frm_Expence_List Obj = new Forms.Expenses.frm_Expence_List() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }
    }
}
