using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sarthi_Academy_Application.Forms.Staff
{
    public partial class frm_Staff_List : Form
    {
        public frm_Staff_List()
        {
            InitializeComponent();
        }

        private void frm_Staff_List_Load(object sender, EventArgs e)
        {
            if (Sarathi_App_Shared_Content.UserRole == 1) // Admin
            {
                Sarathi_App_Shared_Content.Bind_Grid(dgv_Staff_List, "Select * From Staff_Details WHERE Status = 1 ");
                Sarathi_App_Shared_Content.Bind_Combobox(cmb_Designation, "Select DISTINCT Designation from Staff_Details", "Designation");
            }
            else
            {
                Sarathi_App_Shared_Content.Bind_Grid(dgv_Staff_List, "Select * From Staff_Details WHERE Status = 1 ");
                Sarathi_App_Shared_Content.Bind_Grid(dgv_Staff_List, "Select Staff_Id,Staff_Name,Joining_Date,Designation,Mob_No,Alt_Mob_No,Email_Id From Staff_Details");
            }

            Sarathi_App_Shared_Content.Bind_Combobox(cmb_Designation, "Select DISTINCT Designation from Staff_Details", "Designation");

            //Sarathi_App_Shared_Content.Bind_Grid(dgv_Staff_List, "Select Staff_Id,Staff_Name,Joining_Date,Designation,Mob_No,Alt_Mob_No,Salary,Adhar_No,Email_Id,Note,Bank_Name,Account_No,Branch_Name,IFSC From Staff_Details");
            //Sarathi_App_Shared_Content.Bind_Combobox(cmb_Designation, "Select DISTINCT Designation from Staff_Details", "Designation");
        }

        private void cmb_Designation_SelectedIndexChanged(object sender, EventArgs e)
        {
            Sarathi_App_Shared_Content.Bind_Grid(dgv_Staff_List, "Select Staff_Id,Staff_Name,Joining_Date,Designation,Mob_No,Alt_Mob_No,Salary,Adhar_No,Email_Id,Note,Bank_Name,IFSC,Account_No,Branch_Name From Staff_Details where Status = 1 AND Designation = '" + cmb_Designation.Text + "'");

        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            Sarathi_App_Shared_Content.Bind_Grid(dgv_Staff_List, "Select Staff_Id,Staff_Name,Joining_Date,Designation,Mob_No,Alt_Mob_No,Salary,Adhar_No,Email_Id,Note,Bank_Name,IFSC,Account_No,Branch_Name From Staff_Details");
            Sarathi_App_Shared_Content.Bind_Combobox(cmb_Designation, "Select DISTINCT Designation from Staff_Details", "Designation");
            Sarathi_App_Shared_Content.Bind_Grid(dgv_Staff_List, "Select * From Staff_Details WHERE Status = 1 ");
        }
    }
}
