using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sarthi_Academy_Application.Forms.Admission
{
    public partial class frm_Admission_List : Form
    {
        public frm_Admission_List()
        {
            InitializeComponent();
        }

        private void frm_Admission_List_Load(object sender, EventArgs e)
        {
            Sarathi_App_Shared_Content.Bind_Grid(dgv_Admission_List, "Select Student_Id , Student_Name , Mother_Name , Date_Of_Birth , Mob_No , Alt_Mob_No From Admission_Details ");
        }
    }
}
