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
    public partial class UC_Batch_Header : UserControl
    {
        public UC_Batch_Header()
        {
            InitializeComponent();
        }

        private void btn_Batch_Click(object sender, EventArgs e)
        {
            Forms.Batch.frm_Add_New_Batch Obj = new Forms.Batch.frm_Add_New_Batch() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }

        private void btn_Update_Batch_Click(object sender, EventArgs e)
        {
            Forms.Batch.frm_Update_Batch Obj = new Forms.Batch.frm_Update_Batch() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }

        private void btn_Batch_List_Click(object sender, EventArgs e)
        {
            Forms.Batch.frm_Batch_List Obj = new Forms.Batch.frm_Batch_List() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }
    }
}
