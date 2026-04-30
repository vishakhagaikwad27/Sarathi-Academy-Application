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

namespace Sarthi_Academy_Application.Forms.Course
{
    public partial class frm_Add_New_Course : Form
    {
        public frm_Add_New_Course()
        {
            InitializeComponent();
        }

        void Clear_Controls()
        {
            tb_Course_ID.Text = Convert.ToString(Sarathi_App_Shared_Content.Auto_Incr("Course_Details", "Course_Id", 1));
            tb_Course_Name.Clear();
            cmb_Standard.SelectedIndex = -1;
            cmb_Subject.SelectedIndex = -1;
            tb_Course_Duration.Clear();
            tb_Course_Fees.Clear();
            tb_Note.Clear();
        }

        private void frm_Add_New_Course_Load(object sender, EventArgs e)
        {
            tb_Course_ID.Text = Convert.ToString(Sarathi_App_Shared_Content.Auto_Incr("Course_Details", "Course_Id", 1));
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            Sarathi_App_Shared_Content.Con_Start();

            if (tb_Course_ID.Text != "" && tb_Course_Name.Text != "" && tb_Course_Duration.Text != "" && cmb_Subject.Text != "" && tb_Course_Fees.Text != "" && cmb_Standard.Text != "")
            {
                SqlCommand Cmd = new SqlCommand();
                Cmd.Connection = Sarathi_App_Shared_Content.Con;

                Cmd.CommandText = "INSERT Into Course_Details Values(@CId,@Date,@CNm,@Duration,@Cat,@Sub,@Fee,@Note,@Status)";

                Cmd.Parameters.Add("CId", SqlDbType.Int).Value = tb_Course_ID.Text;
                Cmd.Parameters.Add("Date", SqlDbType.Date).Value = dtp_Date.Text;
                Cmd.Parameters.Add("CNm", SqlDbType.NVarChar).Value = tb_Course_Name.Text;
                Cmd.Parameters.Add("Duration", SqlDbType.NVarChar).Value = tb_Course_Duration.Text;
                Cmd.Parameters.Add("Cat", SqlDbType.NVarChar).Value = cmb_Standard.Text;
                Cmd.Parameters.Add("Sub", SqlDbType.NVarChar).Value = cmb_Subject.Text;
                Cmd.Parameters.Add("Fee", SqlDbType.Money).Value = tb_Course_Fees.Text;
                Cmd.Parameters.Add("Note", SqlDbType.NVarChar).Value = tb_Note.Text;
                Cmd.Parameters.Add("Status", SqlDbType.Bit).Value = 1;

                if (Cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Course Added Succefully", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                Clear_Controls();
            }
            else
            {
                MessageBox.Show("Fill all fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            Sarathi_App_Shared_Content.Con_Stop();
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            Clear_Controls();
        }

        private void AlphaNumeric(object sender, KeyPressEventArgs e)
        {
            Sarathi_App_Shared_Content.Only_AlphaNumeric(e);
        }

        private void Only_Numeric(object sender, KeyPressEventArgs e)
        {
            Sarathi_App_Shared_Content.Only_Numeric(e);
        }

        private void Only_Letter(object sender, KeyPressEventArgs e)
        {
            Sarathi_App_Shared_Content.Only_Text(e);
        }

        private void Only_Decimal(object sender, KeyPressEventArgs e)
        {
            Sarathi_App_Shared_Content.Only_Decimal(e);
        }

        private void tb_Course_Fees_Enter(object sender, EventArgs e)
        {
            if (tb_Course_Fees.Text == "0")
            {
                tb_Course_Fees.Clear();
            }
        }

        private void tb_Course_Fees_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_Course_Fees.Text))
            {
                tb_Course_Fees.Text = "0";
            }
        }

        private void cmb_Subject_SelectedIndexChanged(object sender, EventArgs e)
        {
            ///Course Exist OR Not
            Sarathi_App_Shared_Content.Con_Start();

            SqlCommand Cmd = new SqlCommand();
            Cmd.Connection = Sarathi_App_Shared_Content.Con;

            Cmd.CommandText = "SELECT COUNT(*) FROM Course_Details " + "WHERE Standard = @Std AND Course_Name = @CNm AND Subject =@Sub  AND Status = 1";

            Cmd.Parameters.Add("@Std", SqlDbType.NVarChar).Value = cmb_Standard.Text;
            Cmd.Parameters.Add("@CNm", SqlDbType.NVarChar).Value = tb_Course_Name.Text;
            Cmd.Parameters.Add("Sub", SqlDbType.NVarChar).Value = cmb_Subject.Text;

            int Count = Convert.ToInt32(Cmd.ExecuteScalar());

            Sarathi_App_Shared_Content.Con_Stop();

            if (Count > 0)
            {
                MessageBox.Show("This Course already has an active ", "Course Exists", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                Clear_Controls();
            }
        }
    }
}

