using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sarthi_Academy_Application.Forms.Expenses
{
    public partial class frm_Expence_List : Form
    {
        public frm_Expence_List()
        {
            InitializeComponent();
        }

        private void frm_Expence_List_Load(object sender, EventArgs e)
        {
            btn_Refresh.PerformClick();
        }

        private void cmb_Month_SelectedIndexChanged(object sender, EventArgs e)
        {
            int C_Month = cmb_Month.SelectedIndex + 1;
            int C_Year = Convert.ToInt32(cmb_Year.Text);

            Sarathi_App_Shared_Content.Bind_Grid(dgv_Expence_List, "Select Expence_Id,Total_Amount,Expence_Details, Expence_Date,Bill_Paid_By,Payment_Mode from Expence_Details Where Month(Expence_Date) = " + C_Month + " And Year(Expence_Date) = " + C_Year + " ");
        }

        private void cmb_Year_SelectedIndexChanged(object sender, EventArgs e)
        {
            int C_Month = cmb_Month.SelectedIndex + 1;
            int C_Year = Convert.ToInt32(cmb_Year.Text);

            Sarathi_App_Shared_Content.Bind_Grid(dgv_Expence_List, "Select Expence_Id,Total_Amount,Expence_Details, Expence_Date,Bill_Paid_By,Payment_Mode from Expence_Details Where Month(Expence_Date) = " + C_Month + " And Year(Expence_Date) = " + C_Year + " ");
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            int C_Month = System.DateTime.Today.Month;
            int C_Year = System.DateTime.Today.Year;

            cmb_Year.Text = Convert.ToString(C_Year);
            cmb_Month.SelectedIndex = C_Month - 1;

            Sarathi_App_Shared_Content.Bind_Grid(dgv_Expence_List, "Select Expence_ID, Expence_Date, Expence_Details,Total_Amount, Bill_Paid_By, Payment_Mode from Expence_Details Where Month(Expence_Date) = " + C_Month + " And Year(Expence_Date) = " + C_Year + " ");
        }
    }
}
