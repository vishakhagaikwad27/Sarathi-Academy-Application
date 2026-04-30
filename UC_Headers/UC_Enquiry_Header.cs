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
    public partial class UC_Enquiry_Header : UserControl
    {
        public UC_Enquiry_Header()
        {
            InitializeComponent();
        }

        private void btn_Enquiry_Click(object sender, EventArgs e)
        {
            Forms.Enquiry.frm_Add_New_Enquiry Obj = new Forms.Enquiry.frm_Add_New_Enquiry() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }

        private void btn_Enquiry_List_Click(object sender, EventArgs e)
        {
            Forms.Enquiry.frm_Enquiry_List Obj = new Forms.Enquiry.frm_Enquiry_List() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }
    }
}
