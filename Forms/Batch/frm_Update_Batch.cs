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

namespace Sarthi_Academy_Application.Forms.Batch
{
    public partial class frm_Update_Batch : Form
    {
        public frm_Update_Batch()
        {
            InitializeComponent();
        }

        void Clear_Controls()
        {
            tb_Batch_ID.Clear();

            tb_Batch_Name.Text = "";
            tb_Duration.Text = "";
            tb_Fees.Text = "";
            tb_Student_Intake.Text = "";
            tb_Available_Seat.Text = "";
            tb_Note.Text = "";

            cmb_Standard.Text = "";
            cmb_Subject.Text = "";
            cmb_Course.Text = "";
            cmb_CoOrdinator.Text = "";

            cmb_Standard.SelectedIndex = -1;
            cmb_Subject.SelectedIndex = -1;
            cmb_Course.SelectedIndex = -1;
            cmb_CoOrdinator.SelectedIndex = -1;

            cmb_Status.SelectedIndex = -1;
            dtp_Start_Date.Value = DateTime.Now;
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            if (tb_Batch_ID.Text == "")
            {
                MessageBox.Show("Please enter Batch ID first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Sarathi_App_Shared_Content.Con_Start();

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = Sarathi_App_Shared_Content.Con;

            cmd.CommandText = "SELECT * FROM Batch_Details WHERE Batch_Id = @BatchId";
            cmd.Parameters.Add("@BatchId", SqlDbType.Int).Value = tb_Batch_ID.Text;

            SqlDataReader dr = cmd.ExecuteReader();
            
            if (dr.Read())
            {
                dtp_Start_Date.Value = Convert.ToDateTime(dr["Start_Date"]);
                cmb_Standard.Text = dr["Standard"].ToString();
                cmb_Course.Text = dr["Course"].ToString();
                cmb_Subject.Text = dr["Subject"].ToString();
                tb_Batch_Name.Text = dr["Batch_Name"].ToString();
                cmb_CoOrdinator.Text = dr["CoOrdinator"].ToString();
                tb_Student_Intake.Text = dr["Student_Intake"].ToString();
                tb_Duration.Text = dr["Duration"].ToString();
                tb_Fees.Text = dr["Fees"].ToString();
                tb_Available_Seat.Text = dr["Available_Seat"].ToString();
                tb_Note.Text = dr["Note"].ToString();

                int status = Convert.ToInt32(dr["Status"]);

                if (status == 1)
                    cmb_Status.Text = "Open";
                else
                    cmb_Status.Text = "Close";
            }
            else
            {
                MessageBox.Show("Invalid Batch ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            dr.Close();
            Sarathi_App_Shared_Content.Con_Stop();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            Sarathi_App_Shared_Content.Con_Start();

            if (tb_Batch_ID.Text != "")
            {
                SqlCommand Cmd = new SqlCommand();
                Cmd.Connection = Sarathi_App_Shared_Content.Con;

                Cmd.CommandText = "UPDATE Batch_Details SET Start_Date = @SDate, Standard = @Std, Course = @Course, Subject = @Subject, Batch_Name = @BName, CoOrdinator = @Coord, Student_Intake = @Intake, Duration = @Duration, Fees = @Fees, Available_Seat = @Seats,Status = @Status, Note = @Notes WHERE Batch_ID = @BID";

                Cmd.Parameters.Add("@BID", SqlDbType.Int).Value = tb_Batch_ID.Text;
                Cmd.Parameters.Add("@SDate", SqlDbType.Date).Value = dtp_Start_Date.Text;
                Cmd.Parameters.Add("@Std", SqlDbType.NVarChar).Value = cmb_Standard.Text;
                Cmd.Parameters.Add("@Course", SqlDbType.NVarChar).Value = cmb_Course.Text;
                Cmd.Parameters.Add("@Subject", SqlDbType.NVarChar).Value = cmb_Subject.Text;
                Cmd.Parameters.Add("@BName", SqlDbType.NVarChar).Value = tb_Batch_Name.Text;
                Cmd.Parameters.Add("@Coord", SqlDbType.NVarChar).Value = cmb_CoOrdinator.Text;
                Cmd.Parameters.Add("@Duration", SqlDbType.NVarChar).Value = tb_Duration.Text;
                Cmd.Parameters.Add("@Intake", SqlDbType.Int).Value = tb_Student_Intake.Text;
                Cmd.Parameters.Add("@Seats", SqlDbType.Int).Value = Convert.ToInt32(tb_Available_Seat.Text);
                Cmd.Parameters.Add("@Fees", SqlDbType.Money).Value = tb_Fees.Text;
                Cmd.Parameters.Add("@Notes", SqlDbType.NVarChar).Value = tb_Note.Text;

                int Status_Value = 0;

                if (cmb_Status.Text == "Open")
                    Status_Value = 1;
                else
                    Status_Value = 0;

                Cmd.Parameters.Add("@Status", SqlDbType.Int).Value = Status_Value;

                if (Cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Batch Updated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Clear_Controls();
                }
                else
                {
                    MessageBox.Show("Update Failed! Invalid Batch ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Enter Batch ID to Update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            Sarathi_App_Shared_Content.Con_Stop();

        }

        private void AlphaNumeric(object sender, KeyPressEventArgs e)
        {
            Sarathi_App_Shared_Content.Only_AlphaNumeric(e);
        }

        private void Only_Numeric(object sender, KeyPressEventArgs e)
        {
            Sarathi_App_Shared_Content.Only_Numeric(e);
        }

        private void Only_Decimal(object sender, KeyPressEventArgs e)
        {
            Sarathi_App_Shared_Content.Only_Decimal(e);
        }

        private void frm_Update_Batch_Load(object sender, EventArgs e)
        {
            Sarathi_App_Shared_Content.Bind_Combobox(cmb_Course, "Select distinct (Course_Name) from Course_Details", "Course_Name");
            Sarathi_App_Shared_Content.Bind_Combobox(cmb_CoOrdinator, "Select distinct (Staff_Name) from Staff_Details", "Staff_Name");

                cmb_Status.Items.Clear();
                cmb_Status.Items.Add("Open");
                cmb_Status.Items.Add("Close");
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            Clear_Controls();
            tb_Batch_ID.Focus();
        }

        private void tb_Fees_Enter(object sender, EventArgs e)
        {
            if (tb_Fees.Text == "0")
            {
                tb_Fees.Clear();
            }
        }

        private void tb_Fees_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_Fees.Text))
            {
                tb_Fees.Text = "0";
            }
        }

        private void cmb_Status_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmb_Course_SelectedIndexChanged(object sender, EventArgs e)
        {
    
                
        }
        
    }
}
