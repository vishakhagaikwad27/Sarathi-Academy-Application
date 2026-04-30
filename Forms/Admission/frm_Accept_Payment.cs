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

namespace Sarthi_Academy_Application.Forms.Admission
{
    public partial class frm_Accept_Payment : Form
    {
        public frm_Accept_Payment()
        {
            InitializeComponent();
        }

        void Clear_Controls()
        {
            tb_Student_ID.Clear();
            tb_Student_Name.Clear();
            tb_Mobile_No.Clear();
            cmb_Course_Name.SelectedIndex = -1;
            cmb_Subject.SelectedIndex = -1;
            cmb_Batch_Name.SelectedIndex = -1;
            cmb_Standard.SelectedIndex = -1;
            tb_Course_Fee.Clear();
            tb_Payment_ID.Clear();
            tb_Total_Fee.Clear();
            tb_Paid_Fee.Clear();
            cmb_Payment_Mode.SelectedIndex = -1;
            tb_Note.Clear();

            cmb_Subject.Items.Clear();
            cmb_Course_Name.Items.Clear();
            cmb_Batch_Name.Items.Clear();
            cmb_Standard.Items.Clear();
            cmb_Payment_Mode.Items.Clear();

            dgv_Course_Details.Rows.Clear();
        }

        int cCnt = 0;
        private void frm_Accept_Payment_Load(object sender, EventArgs e)
        {
            tb_Course_Fee.ReadOnly = true;
            tb_Total_Fee.ReadOnly = true;
            tb_Student_ID.Text = Sarathi_App_Shared_Content.Stud_ID.ToString();
            tb_Mobile_No.Text = Sarathi_App_Shared_Content.Mob_No.ToString();
            tb_Student_Name.Text = Sarathi_App_Shared_Content.Stud_Name;

            Sarathi_App_Shared_Content.Bind_Combobox(cmb_Course_Name, "Select distinct (Course_Name) from Course_Details", "Course_Name");

            tb_Payment_ID.Text = Convert.ToString(Sarathi_App_Shared_Content.Auto_Incr("Payment_Details", "Payment_Id", 1));

            Load_Batch_Name();

            if (dgv_Course_Details.Columns.Count == 0)
            {
                dgv_Course_Details.Columns.Add("CourseName", "Course Name");
                dgv_Course_Details.Columns.Add("CourseFee", "Course Fee");
                dgv_Course_Details.Columns.Add("BatchName", "Batch Name");
            }

        }

        void Load_Batch_Name()
        {
            if (cmb_Standard.Text == "" || cmb_Subject.Text == "" || cmb_Course_Name.Text == "")
                return;

            Sarathi_App_Shared_Content.Con_Start();

            SqlCommand Cmd = new SqlCommand();
            Cmd.Connection = Sarathi_App_Shared_Content.Con;

            Cmd.CommandText = "SELECT Batch_Name FROM Batch_Details WHERE Standard = @Std AND Subject = @Sub AND Course = @CNm AND Status = 1";

            Cmd.Parameters.Add("@Std", SqlDbType.NVarChar).Value = cmb_Standard.Text;
            Cmd.Parameters.Add("@Sub", SqlDbType.NVarChar).Value = cmb_Subject.Text;
            Cmd.Parameters.Add("@CNm", SqlDbType.NVarChar).Value = cmb_Course_Name.Text;

            SqlDataReader DR = Cmd.ExecuteReader();
            cmb_Batch_Name.Items.Clear();

            if (DR.Read())
            {
                cmb_Batch_Name.Items.Add(DR["Batch_Name"].ToString());
                cmb_Batch_Name.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("Batch not available for selected course", "Batch Not Available", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            DR.Close();
            Cmd.Dispose();
            Sarathi_App_Shared_Content.Con_Stop();
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            if (cmb_Course_Name.Text != "" && cmb_Batch_Name.Text != "" && tb_Course_Fee.Text != "")
            {
                bool Flag = false;

                for (int i = 0; i < dgv_Course_Details.Rows.Count; i++)
                {
                    if (cmb_Course_Name.Text == Convert.ToString(dgv_Course_Details.Rows[i].Cells[0].Value))
                    {
                        Flag = true;
                        break;
                    }
                }
                ///////////////////////////////////////////////
                ///
                Sarathi_App_Shared_Content.Con_Start();

                SqlCommand Cmd = new SqlCommand();
                Cmd.Connection = Sarathi_App_Shared_Content.Con;

                Cmd.CommandText = "INSERT INTO Admitted_Courses VALUES (@StdId,@CNm,@BNm,@CFee)";

                Cmd.Parameters.Add("@StdId", SqlDbType.Int).Value = Convert.ToInt32(tb_Student_ID.Text);
                Cmd.Parameters.Add("@CNm", SqlDbType.NVarChar).Value = cmb_Course_Name.SelectedItem;
                Cmd.Parameters.Add("@BNm", SqlDbType.NVarChar).Value = cmb_Batch_Name.SelectedItem;
                Cmd.Parameters.Add("@CFee", SqlDbType.Money).Value = tb_Course_Fee.Text;

                Sarathi_App_Shared_Content.Con_Stop();

                ////////////////////////////////////////
                if (Flag == false)
                {
                    dgv_Course_Details.Rows.Add(cmb_Course_Name.Text, tb_Course_Fee.Text, cmb_Batch_Name.Text);

                    double Total = 0;
                    for (int i = 0; i < dgv_Course_Details.Rows.Count; i++)
                    {
                        Total += Convert.ToDouble(dgv_Course_Details.Rows[i].Cells[1].Value);
                    }

                    tb_Total_Fee.Text = Total.ToString();
                }
                else
                {
                    MessageBox.Show("Course Already Added");
                }

                cmb_Subject.SelectedIndex = -1;
                cmb_Course_Name.SelectedIndex = -1;
                cmb_Batch_Name.SelectedIndex = -1;
                tb_Course_Fee.Clear();

                cmb_Course_Name.Enabled = false;
            }

        }
            private void cmb_Course_Name_SelectedIndexChanged(object sender, EventArgs e)
            {
              {
                if (cmb_Course_Name.SelectedIndex == -1)
                    return;


                if (cmb_Standard.SelectedIndex == -1 || cmb_Subject.SelectedIndex == -1)
                    return;

                Sarathi_App_Shared_Content.Con_Start();

                SqlCommand Cmd = new SqlCommand();
                Cmd.Connection = Sarathi_App_Shared_Content.Con;

                Cmd.CommandText = "Select Fees From Course_Details Where Course_Name = @CNm AND Standard = @Std AND Subject = @Sub";

                Cmd.Parameters.Add("@CNm", SqlDbType.NVarChar).Value = cmb_Course_Name.Text;
                Cmd.Parameters.Add("@Std", SqlDbType.NVarChar).Value = cmb_Standard.Text;
                Cmd.Parameters.Add("@Sub", SqlDbType.NVarChar).Value = cmb_Subject.Text;

                SqlDataReader DR = Cmd.ExecuteReader();

                if (DR.Read())
                {
                    tb_Course_Fee.Text = DR["Fees"].ToString();
                }
                
                DR.Close();
                Sarathi_App_Shared_Content.Con_Stop();

                Load_Batch_Name();

                cmb_Batch_Name.Text =
                cmb_Standard.Text + " - " +
                cmb_Subject.Text + " - " +
                cmb_Course_Name.Text;
              }
            }

            private void btn_Save_Click(object sender, EventArgs e)
            {
            if (tb_Payment_ID.Text != "" && tb_Student_ID.Text != "" &&tb_Student_Name.Text != "" && tb_Total_Fee.Text != "" &&tb_Paid_Fee.Text != "" &&cmb_Payment_Mode.Text != "")
            {
                Sarathi_App_Shared_Content.Con_Start();

                // ================= IF ELSE VALIDATION (SAME AS REMAINING PAYMENT) =================
                double totalFee = Convert.ToDouble(tb_Total_Fee.Text);
                double paidFee = Convert.ToDouble(tb_Paid_Fee.Text);

                if (paidFee <= 0)
                {
                    MessageBox.Show("Paid fee cannot be zero or negative.","Invalid Amount",MessageBoxButtons.OK,MessageBoxIcon.Warning);

                    tb_Paid_Fee.Focus();
                    Sarathi_App_Shared_Content.Con_Stop();
                    return;
                }

                else if (paidFee > totalFee)
                {
                    MessageBox.Show("Paid fee cannot be greater than total fee.","Invalid Amount",MessageBoxButtons.OK,MessageBoxIcon.Warning);

                    tb_Paid_Fee.Focus();
                    Sarathi_App_Shared_Content.Con_Stop();
                    return;
                }

                // ================================================================================


                SqlCommand Cmd = new SqlCommand();
                Cmd.Connection = Sarathi_App_Shared_Content.Con;

                Cmd.CommandText ="INSERT INTO Payment_Details VALUES (@PId, @SId, @SNm, @DOP, @TF, @PF, @PM, @Note)";

                Cmd.Parameters.Add("@PId", SqlDbType.Int).Value = Convert.ToInt32(tb_Payment_ID.Text);
                Cmd.Parameters.Add("@SId", SqlDbType.Int).Value = Convert.ToInt32(tb_Student_ID.Text);
                Cmd.Parameters.Add("@SNm", SqlDbType.VarChar).Value = tb_Student_Name.Text;
                Cmd.Parameters.Add("@DOP", SqlDbType.Date).Value = dtp_Date_Of_Payment.Value.Date;
                Cmd.Parameters.Add("@TF", SqlDbType.Money).Value = Convert.ToDecimal(tb_Total_Fee.Text);
                Cmd.Parameters.Add("@PF", SqlDbType.Money).Value = Convert.ToDecimal(tb_Paid_Fee.Text);
                Cmd.Parameters.Add("@PM", SqlDbType.VarChar).Value = cmb_Payment_Mode.Text;
                Cmd.Parameters.Add("@Note", SqlDbType.NVarChar).Value = tb_Note.Text;

                if (Cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Payment Added Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                //////////////////////////// DEBUG: Check Grid Row Count/////////////////////////////
                //MessageBox.Show("Rows in Grid = " + dgv_Course_Details.Rows.Count);


                // ================= INSERT INTO Admitted_Courses TABLE HERE =================

                for (int i = 0; i < dgv_Course_Details.Rows.Count; i++)
                {
                    SqlCommand CmdAC = new SqlCommand();
                    CmdAC.Connection = Sarathi_App_Shared_Content.Con;

                    CmdAC.CommandText = "INSERT INTO Admitted_Courses (Student_Id, Course_Name, Batch_Name, Course_Fee) VALUES (@SId, @CNm, @BNm, @CF)";

                    CmdAC.Parameters.Add("@SId", SqlDbType.Int).Value = Convert.ToInt32(tb_Student_ID.Text);
                    CmdAC.Parameters.Add("@CNm", SqlDbType.VarChar).Value = dgv_Course_Details.Rows[i].Cells[0].Value.ToString();
                    CmdAC.Parameters.Add("@CF", SqlDbType.Money).Value = Convert.ToDecimal(dgv_Course_Details.Rows[i].Cells[1].Value);
                    CmdAC.Parameters.Add("@BNm", SqlDbType.VarChar).Value = dgv_Course_Details.Rows[i].Cells[2].Value.ToString();

                    CmdAC.ExecuteNonQuery();
                    CmdAC.Dispose();
                }

                ///////// Update //////////
                SqlCommand Cmd2 = new SqlCommand();
                Cmd2.Connection = Sarathi_App_Shared_Content.Con;
                Cmd2.CommandText = "Update Admission_Details Set Total_Fee = @TF, Paid_Fee = @PF Where Student_Id = @StdId";

                Cmd2.Parameters.Add("@StdId", SqlDbType.Int).Value = tb_Student_ID.Text;
                Cmd2.Parameters.Add("@TF", SqlDbType.Money).Value = tb_Total_Fee.Text;
                Cmd2.Parameters.Add("@PF", SqlDbType.Money).Value = tb_Paid_Fee.Text;

                Cmd2.ExecuteNonQuery();
                Cmd2.Dispose();

                ///////////////////////////////////////////////
                
                
                Clear_Controls();
            }
            else
            {
                MessageBox.Show("Fill All Fields .", "Incomplete Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            Sarathi_App_Shared_Content.Con_Stop();
        }
        

        private void Only_Text(object sender, KeyPressEventArgs e)
        {
            Sarathi_App_Shared_Content.Only_Text(e);
        }

        private void Only_Numeric(object sender, KeyPressEventArgs e)
        {
            Sarathi_App_Shared_Content.Only_Numeric(e);
        }

        private void Only_Alpha_Numeric(object sender, KeyPressEventArgs e)
        {
            Sarathi_App_Shared_Content.Only_AlphaNumeric(e);
        }

        private void cmb_Standard_SelectedIndexChanged(object sender, EventArgs e)
        {
            string Qry = "select distinct(Subject) from Course_Details " + "where Standard = '" + cmb_Standard.Text + "'";

            Sarathi_App_Shared_Content.Bind_Combobox(cmb_Subject, Qry, "Subject");

            cmb_Subject.Enabled = true;
        }

        private void cmb_Subject_SelectedIndexChanged(object sender, EventArgs e)
        {
            string Qry = "select distinct(Course_Name) from Course_Details " + "where Standard = '" + cmb_Standard.Text + "' " + "AND Subject = '" + cmb_Subject.Text + "'";


            Sarathi_App_Shared_Content.Bind_Combobox(cmb_Course_Name, Qry, "Course_Name");

            cmb_Course_Name.Enabled = true;

        }

        private void tb_Paying_Fee_Enter(object sender, EventArgs e)
        {
            if (tb_Paid_Fee.Text == "0")
            {
                tb_Paid_Fee.Clear();
            }
        }

        private void tb_Paying_Fee_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_Paid_Fee.Text))
            {
                tb_Paid_Fee.Text = "0";
            }
        }

        private void frm_Accept_Payment_Shown(object sender, EventArgs e)
        {
            
        }
    }
}
  
