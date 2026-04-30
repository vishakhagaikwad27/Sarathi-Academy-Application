using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sarthi_Academy_Application.Forms.Course
{
    public partial class frm_Course_List : Form
    {
        public frm_Course_List()
        {
            InitializeComponent();
        }

        private void frm_Course_List_Load(object sender, EventArgs e)
        {
                if (Sarathi_App_Shared_Content.UserRole == 1) // Admin
                {
                    Sarathi_App_Shared_Content.Bind_Grid(dgv_Course_List,
                    "Select Course_Id,Date,Course_Name,Duration,Standard,Subject,Fees,Note,Status From Course_Details");
                }
                else
                {
                    Sarathi_App_Shared_Content.Bind_Grid(dgv_Course_List,
                    "Select Course_Id,Date,Course_Name,Duration,Standard,Subject,Status From Course_Details");
                }

                Sarathi_App_Shared_Content.Bind_Combobox(cmb_Standard,
                "Select DISTINCT Standard from Course_Details", "Standard");
           
            //Sarathi_App_Shared_Content.Bind_Grid(dgv_Course_List, "Select Course_Id,Date,Course_Name,Duration,Standard,Subject,Fees,Note,Status From Course_Details ");
            //Sarathi_App_Shared_Content.Bind_Combobox(cmb_Standard,"Select DISTINCT Standard from Course_Details","Standard");
        }

        private void cmb_Standard_SelectedIndexChanged(object sender, EventArgs e)
        {
                if (Sarathi_App_Shared_Content.UserRole == 1)
                {
                    Sarathi_App_Shared_Content.Bind_Grid(dgv_Course_List,
                    "Select Course_Id,Date,Course_Name,Duration,Standard,Subject,Fees,Note,Status From Course_Details where Standard = '" + cmb_Standard.Text + "'");
                }
                else
                {
                    Sarathi_App_Shared_Content.Bind_Grid(dgv_Course_List,
                    "Select Course_Id,Date,Course_Name,Duration,Standard,Subject,Status From Course_Details where Standard = '" + cmb_Standard.Text + "'");
                }

            //Sarathi_App_Shared_Content.Bind_Grid(dgv_Course_List, "Select Course_Id,Date,Course_Name,Duration,Standard,Subject,Fees,Note,Status From Course_Details where Standard = '" + cmb_Standard.Text + "' ");
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            Sarathi_App_Shared_Content.Bind_Grid(dgv_Course_List, "Select Course_Id,Date,Course_Name,Duration,Standard,Subject,Fees,Note,Status From Course_Details ");
            Sarathi_App_Shared_Content.Bind_Combobox(cmb_Standard, "Select DISTINCT Standard from Course_Details", "Standard");
        }
    }
}
