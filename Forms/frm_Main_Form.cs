using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sarthi_Academy_Application.Forms
{
    public partial class frm_Main_Form : Form
    {
        public frm_Main_Form()
        {
            InitializeComponent();
        }

        bool Flag = false;
        private void btn_Enquiry_Click(object sender, EventArgs e)
        {
            Flag = true;

            Forms.Enquiry.frm_Add_New_Enquiry Obj = new Forms.Enquiry.frm_Add_New_Enquiry() { TopLevel = false, TopMost = true };
            Obj.FormBorderStyle = FormBorderStyle.None;

            pnl_Container.Controls.Clear();
            pnl_Container.Controls.Add(Obj);
            Obj.Show();

            UC_Headers.UC_Enquiry_Header UC = new UC_Headers.UC_Enquiry_Header();

            pnl_Head.Controls.Clear();
            pnl_Head.Controls.Add(UC);
            UC.Show();
        }

        private void btn_Admission_Click(object sender, EventArgs e)
        {
            Flag = true;

            Admission.frm_Add_New_Admission Obj = new Admission.frm_Add_New_Admission() { TopLevel = false, TopMost = true };
            Obj.FormBorderStyle = FormBorderStyle.None;

            pnl_Container.Controls.Clear();
            pnl_Container.Controls.Add(Obj);
            Obj.Show();

            UC_Headers.UC_Admissions_Header UC = new UC_Headers.UC_Admissions_Header();

            pnl_Head.Controls.Clear();
            pnl_Head.Controls.Add(UC);
            UC.Show();
        }

        private void btn_Batch_Click(object sender, EventArgs e)
        {
            Flag = true;

            Forms.Batch.frm_Add_New_Batch Obj = new Forms.Batch.frm_Add_New_Batch() { TopLevel = false, TopMost = true };
            Obj.FormBorderStyle = FormBorderStyle.None;

            pnl_Container.Controls.Clear();
            pnl_Container.Controls.Add(Obj);
            Obj.Show();

            UC_Headers.UC_Batch_Header UC = new UC_Headers.UC_Batch_Header();

            pnl_Head.Controls.Clear();
            pnl_Head.Controls.Add(UC);
            UC.Show();
        }

        private void btn_Courses_Click(object sender, EventArgs e)
        {
            Flag = true;

            Forms.Course.frm_Add_New_Course Obj = new Forms.Course.frm_Add_New_Course() { TopLevel = false, TopMost = true };
            Obj.FormBorderStyle = FormBorderStyle.None;

            pnl_Container.Controls.Clear();
            pnl_Container.Controls.Add(Obj);
            Obj.Show();

            UC_Headers.UC_Course_Header UC = new UC_Headers.UC_Course_Header();

            pnl_Head.Controls.Clear();
            pnl_Head.Controls.Add(UC);
            UC.Show();
        }

        private void btn_Staff_Click(object sender, EventArgs e)
        {
            Flag = true;

            Forms.Staff.frm_Add_New_Staff Obj = new Forms.Staff.frm_Add_New_Staff() { TopLevel = false, TopMost = true };
            Obj.FormBorderStyle = FormBorderStyle.None;

            pnl_Container.Controls.Clear();
            pnl_Container.Controls.Add(Obj);
            Obj.Show();

            UC_Headers.UC_Staff_Header UC = new UC_Headers.UC_Staff_Header();

            pnl_Head.Controls.Clear();
            pnl_Head.Controls.Add(UC);
            UC.Show();
        }

        private void btn_Expences_Click(object sender, EventArgs e)
        {
            Flag = true;

            Forms.Expenses.frm_Expenses Obj = new Forms.Expenses.frm_Expenses() { TopLevel = false, TopMost = true };
            Obj.FormBorderStyle = FormBorderStyle.None;

            pnl_Container.Controls.Clear();
            pnl_Container.Controls.Add(Obj);
            Obj.Show();

            UC_Headers.UC_Expence_Header UC = new UC_Headers.UC_Expence_Header();

            pnl_Head.Controls.Clear();
            pnl_Head.Controls.Add(UC);
            UC.Show();
        }

        private void btn_User_Mgt_Click(object sender, EventArgs e)
        {
            Flag = true;

            Forms.Login_Users.frm_Add_Users Obj = new Forms.Login_Users.frm_Add_Users() { TopLevel = false, TopMost = true };
            Obj.FormBorderStyle = FormBorderStyle.None;

            pnl_Container.Controls.Clear();
            pnl_Container.Controls.Add(Obj);
            Obj.Show();

            UC_Headers.UC_User_Management UC = new UC_Headers.UC_User_Management();

            pnl_Head.Controls.Clear();
            pnl_Head.Controls.Add(UC);
            UC.Show();
        }

        private void frm_Main_Form_Load(object sender, EventArgs e)
        {
            lbl_LoggedInUser.Text = Sarathi_App_Shared_Content.LoggedInUName;

            //  First Hide All Buttons
            btn_Enquiry.Visible = false;
            btn_Admission.Visible = false;
            btn_Batch.Visible = false;
            btn_Courses.Visible = false;
            btn_Staff.Visible = false;
            btn_Expences.Visible = false;
            btn_User_Mgt.Visible = false;

            //  Role Wise Access

            if (Sarathi_App_Shared_Content.UserRole == 1) // Admin
            {
                btn_Enquiry.Visible = true;
                btn_Admission.Visible = true;
                btn_Batch.Visible = true;
                btn_Courses.Visible = true;
                btn_Staff.Visible = true;
                btn_Expences.Visible = true;
                btn_User_Mgt.Visible = true;
            }
            else if (Sarathi_App_Shared_Content.UserRole == 2) // Accountant
            {
                btn_Admission.Visible = true;
                btn_Expences.Visible = true;
            }
            else if (Sarathi_App_Shared_Content.UserRole == 3) // Management
            {
                btn_Courses.Visible = true;
                btn_Staff.Visible = true;
                btn_Admission.Visible = true;
            }
            else if (Sarathi_App_Shared_Content.UserRole == 4) // Faculty
            {
                btn_Batch.Visible = true;
                btn_Admission.Visible = true;
            }

        }

        private void btn_LogOut_Click(object sender, EventArgs e)
        {
            DialogResult Res = MessageBox.Show("Are You Sure Do You Want to Logout???", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

            if (Res == DialogResult.OK)
            {
                frm_Login obj = new frm_Login();
                obj.Show();
                this.Hide();
            }
        }

        private void btn_Reports_Click(object sender, EventArgs e)
        {
            Flag = true;

            Forms.frm_Reports_Form_Menu Obj = new Forms.frm_Reports_Form_Menu() { TopLevel = false, TopMost = true };
            Obj.FormBorderStyle = FormBorderStyle.None;

            pnl_Container.Controls.Clear();
            pnl_Container.Controls.Add(Obj);
            Obj.Show();

            UC_Headers.UC_Report_Header UC = new UC_Headers.UC_Report_Header();

            pnl_Head.Controls.Clear();
            pnl_Head.Controls.Add(UC);
            UC.Show();
        }
    }
}
