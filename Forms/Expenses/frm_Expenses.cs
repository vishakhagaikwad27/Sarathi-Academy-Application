using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Sarthi_Academy_Application.Forms.Expenses
{
    public partial class frm_Expenses : Form
    {
        public frm_Expenses()
        {
            InitializeComponent();
        }

        void Clear_Controls()
        {
            tb_Expence_Id.Text = Convert.ToString(Sarathi_App_Shared_Content.Auto_Incr("Expence_Details", "Expence_ID", 1));

            tb_Amount_Paid.Clear();
            tb_Expence_Details.Clear();
            dtp_Expence_Date.ResetText();
            pb_Bill_Image.Image = null;
            cmb_Bill_Paid_By.SelectedIndex = -1;
            cmb_Payment_Mode.SelectedIndex = -1;

            tb_Expence_Details.Focus();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            Sarathi_App_Shared_Content.Con_Start();

            if (tb_Expence_Details.Text != "" && tb_Amount_Paid.Text != "" && cmb_Bill_Paid_By.Text != "" && cmb_Payment_Mode.Text != "")
            {
                SqlCommand cmd = new SqlCommand("Insert Into Expence_Details Values (@ID, @Exp_Date, @Exp_Details, @Bill_Image, @Amount, @Paid_By, @PM ) ", Sarathi_App_Shared_Content.Con);

                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = tb_Expence_Id.Text;
                cmd.Parameters.Add("@Exp_Date", SqlDbType.Date).Value = dtp_Expence_Date.Text;
                cmd.Parameters.Add("@Exp_Details", SqlDbType.NVarChar).Value = tb_Expence_Details.Text;

                ImageConverter IC = new ImageConverter();

                byte[] imgArray = (byte[])IC.ConvertTo(pb_Bill_Image.Image, typeof(byte[]));

                cmd.Parameters.Add("@Bill_Image", SqlDbType.Image).Value = imgArray;

                cmd.Parameters.Add("@Amount", SqlDbType.Money).Value = tb_Amount_Paid.Text;
                cmd.Parameters.Add("@Paid_By", SqlDbType.NVarChar).Value = cmb_Bill_Paid_By.Text;
                cmd.Parameters.Add("@PM", SqlDbType.VarChar).Value = cmb_Payment_Mode.Text;

                cmd.ExecuteNonQuery();

                MessageBox.Show("Expence Details Saved Successfully");
                Clear_Controls();
            }
            else
            {
                MessageBox.Show("1st Fill All The Fields!!!");
            }

            Sarathi_App_Shared_Content.Con_Stop();
    }

        private void frm_Expenses_Load(object sender, EventArgs e)
        {
            Clear_Controls();
            Sarathi_App_Shared_Content.Bind_Combobox(cmb_Bill_Paid_By, "Select distinct (Staff_Name) from Staff_Details", "Staff_Name");
            tb_Expence_Details.Focus();
        }

        private void btn_Browse_Click(object sender, EventArgs e)
        {
            OpenFileDialog OFD = new OpenFileDialog();

            //OFD.Filter = "Image Files(*.jpg; *.jpeg)| *.jpg; *.jpeg";

            OFD.Filter = "Image Files(.jpg; *.jpeg; *.gif; *.bmp)|.jpg; *.jpeg; *.gif; *.bmp";

            if (OFD.ShowDialog() == DialogResult.OK)
            {
                pb_Bill_Image.Image = new Bitmap(OFD.FileName);
            }
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            DialogResult Res = System.Windows.Forms.DialogResult.Yes;

            if (tb_Expence_Details.Text != "" || tb_Amount_Paid.Text != "" || cmb_Bill_Paid_By.Text != "" || cmb_Payment_Mode.Text != "")
            {
                Res = MessageBox.Show("Are You Sure Data Entered Will Be Lost?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            }

            if (Res == System.Windows.Forms.DialogResult.Yes)
            {
                Clear_Controls();
            }

        }
    }
}
