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
    public partial class UC_Admissions_Header : UserControl
    {
        public UC_Admissions_Header()
        {
            InitializeComponent();
        }

        private void btn_Admission_Click(object sender, EventArgs e)
        {
            Sarathi_App_Shared_Content.UAFlag = false;
            Forms.Admission.frm_Add_New_Admission Obj = new Forms.Admission.frm_Add_New_Admission() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }

        private void btn_Admission_List_Click(object sender, EventArgs e)
        {
            Forms.Admission.frm_Admission_List Obj = new Forms.Admission.frm_Admission_List() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }

        private void btn_Remaining_Payment_Click(object sender, EventArgs e)
        {
            Forms.Admission.frm_Accept_Remaining_Fee Obj = new Forms.Admission.frm_Accept_Remaining_Fee() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }

        private void btn_Update_Admission_Click(object sender, EventArgs e)
        {
            Sarathi_App_Shared_Content.UAFlag = true;
            Forms.Admission.frm_Add_New_Admission Obj = new Forms.Admission.frm_Add_New_Admission() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }
    }
}
