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
    public partial class frm_Add_New_Batch : Form
    {
        public frm_Add_New_Batch()
        {
            InitializeComponent();
        }

        void Clear_Controls()
        {
            tb_Batch_ID.Text = Convert.ToString(Sarathi_App_Shared_Content.Auto_Incr("Batch_Details", "Batch_ID", 1));

            cmb_Standard.SelectedIndex = -1;
            cmb_Course.SelectedIndex = -1;
            cmb_Subject.SelectedIndex = -1;

            cmb_Subject.Items.Clear();
            cmb_Course.Items.Clear();

            tb_Batch_Name.Clear();
            tb_Duration.Clear();
            tb_Fees.Clear();
            tb_Student_Intake.Clear();
            //tb_Available_Seat.Clear();

            tb_Note.Clear();

            cmb_CoOrdinator.SelectedIndex = -1;
            dtp_Start_Date.Value = DateTime.Now;
        }

        private void frm_Add_New_Batch_Load(object sender, EventArgs e)
        {
            tb_Batch_ID.Text = Convert.ToString(Sarathi_App_Shared_Content.Auto_Incr("Batch_Details", "Batch_ID", 1));
            Sarathi_App_Shared_Content.Bind_Combobox(cmb_Standard,"select distinct(Standard) from Course_Details","Standard");
            Sarathi_App_Shared_Content.Bind_Combobox(cmb_CoOrdinator, "Select distinct (Staff_Name) from Staff_Details", "Staff_Name");
        }

        private void cmb_Course_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Fees load
            string FeeQry = "select Fees from Course_Details " + "where Course_Name = '" + cmb_Course.Text + "'";

            Sarathi_App_Shared_Content.Get_Single_Value(FeeQry, tb_Fees);

            // Create Batch Name 
            tb_Batch_Name.Text = cmb_Standard.Text + " - " + cmb_Subject.Text + " - " + cmb_Course.Text ;

            // Duration load
            if (cmb_Course.Text == "") return;

            string Qry = "select Duration from Course_Details " + "where Course_Name = '" + cmb_Course.Text + "'";

            Sarathi_App_Shared_Content.Get_Single_Value(Qry, tb_Duration);

            if (cmb_Course.Text == "") return;

            if (cmb_Standard.Text == "" || cmb_Course.Text == "")
                return;

            ///Batch Exist OR Not
            Sarathi_App_Shared_Content.Con_Start();

            SqlCommand Cmd = new SqlCommand();
            Cmd.Connection = Sarathi_App_Shared_Content.Con;

            Cmd.CommandText = "SELECT COUNT(*) FROM Batch_Details " + "WHERE Standard = @Std AND Course = @Crs AND Status = 1";

            Cmd.Parameters.Add("@Std", SqlDbType.NVarChar).Value = cmb_Standard.Text;
            Cmd.Parameters.Add("@Crs", SqlDbType.NVarChar).Value = cmb_Course.Text;

            int Count = Convert.ToInt32(Cmd.ExecuteScalar());

            Sarathi_App_Shared_Content.Con_Stop();

            if (Count > 0)
            {
                MessageBox.Show("This Course already has an active batch!",
                                "Batch Exists",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                Clear_Controls();
            }
        }

        private void btn_Host_Batch_Click(object sender, EventArgs e)
        {  
            
            if (tb_Batch_ID.Text != "" && cmb_Standard.Text != "" && cmb_Course.Text != "" && cmb_Subject.Text != "" && tb_Batch_Name.Text != "" && cmb_CoOrdinator.Text != "" && tb_Duration.Text != "" && tb_Fees.Text != "" && tb_Student_Intake.Text != "" )//&& tb_Available_Seat.Text != "")
            {
                Sarathi_App_Shared_Content.Con_Start();

                SqlCommand Cmd = new SqlCommand();
                Cmd.Connection = Sarathi_App_Shared_Content.Con;

                Cmd.CommandText = "INSERT INTO Batch_Details Values(@BId, @SDate, @Std, @Crs, @Sub, @BName, @Coord,@Intake, @Dur, @Fees, @Intake, @Status, @Note)";

                Cmd.Parameters.Add("@BId", SqlDbType.Int).Value = tb_Batch_ID.Text;
                Cmd.Parameters.Add("@SDate", SqlDbType.Date).Value = dtp_Start_Date.Value;
                Cmd.Parameters.Add("@Std", SqlDbType.NVarChar).Value = cmb_Standard.Text;
                Cmd.Parameters.Add("@Crs", SqlDbType.NVarChar).Value = cmb_Course.Text;
                Cmd.Parameters.Add("@Sub", SqlDbType.NVarChar).Value = cmb_Subject.Text;
                Cmd.Parameters.Add("@BName", SqlDbType.NVarChar).Value = tb_Batch_Name.Text;
                Cmd.Parameters.Add("@Coord", SqlDbType.NVarChar).Value = cmb_CoOrdinator.Text;
                Cmd.Parameters.Add("@Intake", SqlDbType.Int).Value = Convert.ToInt32(tb_Student_Intake.Text);
                Cmd.Parameters.Add("@Dur", SqlDbType.NVarChar).Value = tb_Duration.Text;
                Cmd.Parameters.Add("@Fees", SqlDbType.Decimal).Value = Convert.ToDecimal(tb_Fees.Text);
                //Cmd.Parameters.Add("@Seats", SqlDbType.Int).Value = Convert.ToInt32(tb_Available_Seat.Text);
                Cmd.Parameters.Add("@Status", SqlDbType.Int).Value = 1;
                Cmd.Parameters.Add("@Note", SqlDbType.NVarChar).Value = tb_Note.Text;

                if (Cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Batch Added Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                Sarathi_App_Shared_Content.Con_Stop();
                Clear_Controls();
            }
            else
            {
                MessageBox.Show("Fill All Mandatory Fields!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            Clear_Controls();
        }

        private void Only_Alphanumeric(object sender, KeyPressEventArgs e)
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

        private void cmb_Standard_SelectedIndexChanged(object sender, EventArgs e)
        {
            string Qry =
       "select distinct(Subject) from Course_Details " +"where Standard = '" + cmb_Standard.Text + "'";

        Sarathi_App_Shared_Content.Bind_Combobox(cmb_Subject, Qry, "Subject");
        }

        private void cmb_Subject_SelectedIndexChanged(object sender, EventArgs e)
        {
            string Qry =
       "select distinct(Course_Name) from Course_Details " + "where Standard = '" + cmb_Standard.Text + "' " +"AND Subject = '" + cmb_Subject.Text + "'";

            Sarathi_App_Shared_Content.Bind_Combobox(cmb_Course, Qry, "Course_Name");
        }

        
    }
}