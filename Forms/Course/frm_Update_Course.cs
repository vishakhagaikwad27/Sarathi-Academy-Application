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
    public partial class frm_Update_Course : Form
    {
        public frm_Update_Course()
        {
            InitializeComponent();
        }

        void Clear_Controls()
        {
            tb_Course_ID.Clear();
            tb_Course_Name.Clear();
            cmb_Standard.SelectedIndex = -1;
            cmb_Status.SelectedIndex = -1;
            tb_Course_Duration.Clear();
            tb_Course_Fees.Clear();
            tb_Note.Clear();
            cmb_Subject.SelectedIndex = -1;
        }

        private void frm_Update_Course_Load(object sender, EventArgs e)
        {
            tb_Course_ID.Focus();

            cmb_Status.Items.Clear();
            cmb_Status.Items.Add("Open");
            cmb_Status.Items.Add("Close");
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            Sarathi_App_Shared_Content.Con_Start();
            if (tb_Course_ID.Text != "")
            {

                SqlCommand Cmd = new SqlCommand();

                Cmd.Connection = Sarathi_App_Shared_Content.Con;
                Cmd.CommandText = "select * from Course_Details where Course_Id = @Id";

                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = tb_Course_ID.Text;

                SqlDataReader Dr = Cmd.ExecuteReader();

                if (Dr.Read())
                {
                    tb_Course_Name.Text = Dr.GetString(Dr.GetOrdinal("Course_Name"));
                    dtp_Date.Text = (Dr["Date"].ToString());
                    tb_Course_Duration.Text = (Dr["Duration"].ToString());
                    cmb_Standard.Text = Dr.GetString(Dr.GetOrdinal("Standard"));
                    cmb_Subject.Text = Dr.GetString(Dr.GetOrdinal("Subject"));
                    tb_Course_Fees.Text = (Dr["Fees"].ToString());
                    tb_Note.Text = Dr.GetString(Dr.GetOrdinal("Note"));

                    int status = Convert.ToInt32(Dr["Status"]);

                    if (status == 1)
                        cmb_Status.Text = "Open";
                    else
                        cmb_Status.Text = "Close";
                }
                else
                {
                    MessageBox.Show("Invalid Course_Id", "No Data Found", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    tb_Course_ID.Clear();
                }

            }
            Sarathi_App_Shared_Content.Con_Stop();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            Sarathi_App_Shared_Content.Con_Start();

            if (tb_Course_ID.Text != "" && tb_Course_Name.Text != "" && tb_Course_Duration.Text != "" && cmb_Subject.Text != "" && tb_Course_Fees.Text != "" && cmb_Status.Text != "")
            {
                SqlCommand Cmd = new SqlCommand();
                Cmd.Connection = Sarathi_App_Shared_Content.Con;

                Cmd.CommandText = "update Course_Details set Date=@Date, Course_Name=@CNm, Duration=@Duration, Standard=@Std, Subject=@Sub, Fees=@Fee, Note=@Note, Status=@Status where Course_Id = @Id";

                Cmd.Parameters.Add("Id", SqlDbType.Int).Value = tb_Course_ID.Text;
                Cmd.Parameters.Add("Date", SqlDbType.Date).Value = dtp_Date.Text;
                Cmd.Parameters.Add("CNm", SqlDbType.NVarChar).Value = tb_Course_Name.Text;
                Cmd.Parameters.Add("Duration", SqlDbType.NVarChar).Value = tb_Course_Duration.Text;
                Cmd.Parameters.Add("Std", SqlDbType.NVarChar).Value = cmb_Standard.Text;
                Cmd.Parameters.Add("Sub", SqlDbType.NVarChar).Value = cmb_Subject.Text;
                Cmd.Parameters.Add("Fee", SqlDbType.Money).Value = tb_Course_Fees.Text;
                Cmd.Parameters.Add("Note", SqlDbType.NVarChar).Value = tb_Note.Text;
                Cmd.Parameters.Add("Status", SqlDbType.Bit).Value = 1;

                if (Cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Course Updated Succefully", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Clear_Controls();
                }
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
            tb_Course_ID.Focus();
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
    }
}
