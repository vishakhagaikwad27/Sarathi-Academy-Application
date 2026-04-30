using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sarthi_Academy_Application.Forms.Batch
{
    public partial class frm_Batch_List : Form
    {
        public frm_Batch_List()
        {
            InitializeComponent();
        }

        private void frm_Batch_List_Load(object sender, EventArgs e)
        {
            
                if (Sarathi_App_Shared_Content.UserRole == 1) // Admin
                {
                    Sarathi_App_Shared_Content.Bind_Grid(dgv_Batch_List,
                    "Select * From Batch_Details");
                }
                else
                {
                    Sarathi_App_Shared_Content.Bind_Grid(dgv_Batch_List,
                    "Select Batch_Id,Start_Date,Standard,Course,Subject,Batch_Name,Duration,Available_Seat,Status From Batch_Details");
                }

                Sarathi_App_Shared_Content.Bind_Combobox(cmb_Standard,
                "Select DISTINCT Standard from Batch_Details", "Standard");

            //Sarathi_App_Shared_Content.Bind_Grid(dgv_Batch_List, "Select Batch_Id,Start_Date,Standard,Course,Subject,Batch_Name,CoOrdinator,Student_Intake,Duration,Fees,Available_Seat,Status,Note From Batch_Details");
            //Sarathi_App_Shared_Content.Bind_Combobox(cmb_Standard,"Select DISTINCT Standard from Batch_Details","Standard");
        }

        private void cmb_Standard_SelectedIndexChanged(object sender, EventArgs e)
        {
                if (Sarathi_App_Shared_Content.UserRole == 1)
                {
                    Sarathi_App_Shared_Content.Bind_Grid(dgv_Batch_List,
                    "Select * From Batch_Details where Standard = '" + cmb_Standard.Text + "'");
                }
                else
                {
                    Sarathi_App_Shared_Content.Bind_Grid(dgv_Batch_List,
                    "Select Batch_Id,Start_Date,Standard,Course,Subject,Batch_Name,Duration,Available_Seat,Status From Batch_Details where Standard = '" + cmb_Standard.Text + "'");
                }
            
            //Sarathi_App_Shared_Content.Bind_Grid(dgv_Batch_List,"Select Batch_Id,Start_Date,Standard,Course,Subject,Batch_Name,CoOrdinator,Student_Intake,Duration,Fees,Available_Seat,Status,Note From Batch_Details where Standard = '" + cmb_Standard.Text + "'");    
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            Sarathi_App_Shared_Content.Bind_Grid(dgv_Batch_List, "Select Batch_Id,Start_Date,Standard,Course,Subject,Batch_Name,CoOrdinator,Student_Intake,Duration,Fees,Available_Seat,Status,Note From Batch_Details");
            Sarathi_App_Shared_Content.Bind_Combobox(cmb_Standard, "Select DISTINCT Standard from Batch_Details", "Standard");
        }
    }
}

