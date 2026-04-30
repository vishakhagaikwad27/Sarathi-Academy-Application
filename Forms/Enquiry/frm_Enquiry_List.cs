using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sarthi_Academy_Application.Forms.Enquiry
{
    public partial class frm_Enquiry_List : Form
    {
        public frm_Enquiry_List()
        {
            InitializeComponent();
        }

        private void frm_Enquiry_List_Load(object sender, EventArgs e)
        {
            btn_Refresh.PerformClick();
            Sarathi_App_Shared_Content.Bind_Grid(dgv_Enquiry_List, "Select * From Enquiry_Details WHERE Status = 1 ");
            Sarathi_App_Shared_Content.Bind_Grid(dgv_Enquiry_List, "Select Enquiry_Id, Student_Name, Date_Of_Enquiry, School_Or_College, Mobile_No, Qualification, Enquiry_of_Course, Note From Enquiry_Details");
            Sarathi_App_Shared_Content.Bind_Combobox(cmb_Enquiry_for_Course, "Select DISTINCT Enquiry_of_Course from Enquiry_Details", "Enquiry_of_Course");
        }

        private void cmb_Enquiry_for_Course_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Sarathi_App_Shared_Content.Bind_Grid(dgv_Enquiry_List, "Select Enquiry_Id, Student_Name,Date_Of_Enquiry,School_or_College,Mobile_No,Qualification,Enquiry_of_Course,Note From Enquiry_Details where Enquiry_of_Course = '" + cmb_Enquiry_for_Course.Text + "'");

            if (Sarathi_App_Shared_Content.UserRole == 1)
            {
                Sarathi_App_Shared_Content.Bind_Grid(dgv_Enquiry_List, "Select * From Enquiry_Details WHERE Status = 1 ");
                Sarathi_App_Shared_Content.Bind_Grid(dgv_Enquiry_List,"Select Enquiry_Id, Student_Name, Date_Of_Enquiry, School_Or_College, Mobile_No, Qualification, Enquiry_of_Course, Note From Enquiry_Details where Enquiry_of_Course = '" + cmb_Enquiry_for_Course.Text + "'");
            }
            else
            {
                Sarathi_App_Shared_Content.Bind_Grid(dgv_Enquiry_List, "Select * From Enquiry_Details WHERE Status = 1 ");
                Sarathi_App_Shared_Content.Bind_Grid(dgv_Enquiry_List,"Select Enquiry_Id, Student_Name, Date_Of_Enquiry, School_Or_College, Mobile_No, Qualification, Enquiry_of_Course From Enquiry_Details where Enquiry_of_Course = '" + cmb_Enquiry_for_Course.Text + "'");
            }
        }


        private void cmb_Month_SelectedIndexChanged(object sender, EventArgs e)
        {
            int C_Month = cmb_Month.SelectedIndex + 1;
            int C_Year = Convert.ToInt32(cmb_Year.Text);

            Sarathi_App_Shared_Content.Bind_Grid(dgv_Enquiry_List, "Select * From Enquiry_Details Where Month(Date_Of_Enquiry) = " + C_Month + " And Year(Date_Of_Enquiry) = " + C_Year + " ");
        }

        private void cmb_Year_SelectedIndexChanged(object sender, EventArgs e)
        {
            int C_Month = cmb_Month.SelectedIndex + 1;
            int C_Year = Convert.ToInt32(cmb_Year.Text);

            Sarathi_App_Shared_Content.Bind_Grid(dgv_Enquiry_List, "Select * From Enquiry_Details Where Month(Date_Of_Enquiry) = " + C_Month + " And Year(Date_Of_Enquiry) = " + C_Year + " ");
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            int C_Month = System.DateTime.Today.Month;
            int C_Year = System.DateTime.Today.Year;

            cmb_Year.Text = Convert.ToString(C_Year);
            cmb_Month.SelectedIndex = C_Month - 1;

            if (Sarathi_App_Shared_Content.UserRole == 1) // Admin
            {
                Sarathi_App_Shared_Content.Bind_Grid(dgv_Enquiry_List,
                "Select Enquiry_Id, Student_Name, Date_Of_Enquiry, School_Or_College, Mobile_No, Qualification, Enquiry_of_Course, Note From Enquiry_Details");
            }
            else
            {
                Sarathi_App_Shared_Content.Bind_Grid(dgv_Enquiry_List,
                "Select Enquiry_Id, Student_Name, Date_Of_Enquiry, School_Or_College, Mobile_No, Qualification, Enquiry_of_Course From Enquiry_Details");
            }

            Sarathi_App_Shared_Content.Bind_Combobox(cmb_Enquiry_for_Course,
            "Select DISTINCT Enquiry_of_Course from Enquiry_Details", "Enquiry_of_Course");
        }
    }
}
