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
    public partial class frm_Accept_Remaining_Fee : Form
    {
        public frm_Accept_Remaining_Fee()
        {
            InitializeComponent();
        }

        void Clear_Controls()
        {
                tb_Student_ID.Clear();
                tb_Student_Name.Clear();
                tb_Mobile_No.Clear();
                tb_Total_Fee.Clear();
                tb_Paid_Fee.Clear();
                tb_Paying_Today.Clear();
                tb_Remaining_Fee.Clear();
                tb_Note.Clear();

                cmb_Payment_Mode.SelectedIndex = -1;

                dtp_Payment_Date.Value = DateTime.Now;

                tb_Student_ID.Focus();

            tb_Paying_Today.Enabled = true;
            cmb_Payment_Mode.Enabled = true;

        }

        private void frm_Accept_Remaining_Fee_Load(object sender, EventArgs e)
        {
            tb_Payment_ID.Text = Convert.ToString(Sarathi_App_Shared_Content.Auto_Incr("Payment_Details", "Payment_ID", 1));
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            Sarathi_App_Shared_Content.Con_Start();
            if (tb_Student_ID.Text != "")
            {
                SqlCommand Cmd = new SqlCommand();
                Cmd.Connection = Sarathi_App_Shared_Content.Con;
                Cmd.CommandText = "Select Student_Name,Mob_No,Paid_Fee,Total_Fee From Admission_Details Where Student_Id = @SId";

                Cmd.Parameters.Add("SId", SqlDbType.Int).Value = tb_Student_ID.Text;

                SqlDataReader DR = Cmd.ExecuteReader();

                if (DR.Read())
                {
                    tb_Student_Name.Text = DR.GetString(DR.GetOrdinal("Student_Name"));
                    tb_Mobile_No.Text = (DR["Mob_No"].ToString());
                    tb_Paid_Fee.Text = (DR["Paid_Fee"].ToString());
                    tb_Total_Fee.Text = (DR["Total_Fee"].ToString());

                    tb_Remaining_Fee.Text = Convert.ToString(Convert.ToDouble(tb_Total_Fee.Text) - Convert.ToDouble(tb_Paid_Fee.Text));

                    //////////////////////////// If-Else for Remaning Fees Completed ////////////////////
                    double remainingFee = Convert.ToDouble(tb_Remaining_Fee.Text);

                    double totalFee = Convert.ToDouble(tb_Total_Fee.Text);
                    double paidFee = Convert.ToDouble(tb_Paid_Fee.Text);
                    

                    tb_Remaining_Fee.Text = remainingFee.ToString();

                    // ---------- Fees Complete Check ----------0
                    if (totalFee > 0 && remainingFee == 0)
                    {
                        // Show MessageBox
                        DialogResult result = MessageBox.Show("Fees Complete for this Student.","Information", MessageBoxButtons.OK,MessageBoxIcon.Information);

                        // Disable payment controls
                        tb_Paying_Today.Enabled = false;
                        cmb_Payment_Mode.Enabled = false;
                        tb_Paying_Today.Text = "0";

                        ///////////////////////////////

                        tb_Student_ID.Clear();
                        tb_Student_Name.Clear();
                        tb_Mobile_No.Clear();
                        tb_Total_Fee.Clear();
                        tb_Paid_Fee.Clear();
                        tb_Paying_Today.Clear();
                        tb_Remaining_Fee.Clear();
                        tb_Note.Clear();

                        cmb_Payment_Mode.SelectedIndex = -1;

                        dtp_Payment_Date.Value = DateTime.Now;
                    }
                    else
                    {
                        // Enable for payment if remaining > 0
                        tb_Paying_Today.Enabled = true;
                        cmb_Payment_Mode.Enabled = true;
                    }

                    /////////////////////////////////////////////////////////////////////////////////////

                }
                else
                {
                    MessageBox.Show("Invalid Studnt ID", "NO DATA FOUND", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    tb_Student_ID.Clear();
                }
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

        private void btn_Save_Click(object sender, EventArgs e)
        {

            Sarathi_App_Shared_Content.Con_Start();

            if (tb_Student_ID.Text != "" && tb_Payment_ID.Text != "" &&
                tb_Total_Fee.Text != "" && tb_Paying_Today.Text != "" &&
                tb_Remaining_Fee.Text != "" && cmb_Payment_Mode.Text != "")
            {
                // Convert once
                double oldPaidFee = Convert.ToDouble(tb_Paid_Fee.Text);
                double payingToday = Convert.ToDouble(tb_Paying_Today.Text);
                double newPaidFee = oldPaidFee + payingToday;

                // ================= IF ELSE ADDED =================
                double remainingFee = Convert.ToDouble(tb_Remaining_Fee.Text);

                if (payingToday <= 0)
                {
                    MessageBox.Show("Paying amount cannot be zero or negative.","Invalid Amount", MessageBoxButtons.OK,MessageBoxIcon.Warning);

                    tb_Paying_Today.Focus();
                    Sarathi_App_Shared_Content.Con_Stop();
                    return;
                }
                else if (payingToday > remainingFee)
                {
                    MessageBox.Show("Paying amount cannot be greater than the remaining fee.","Invalid Amount",MessageBoxButtons.OK,MessageBoxIcon.Warning);

                    tb_Paying_Today.Focus();
                    Sarathi_App_Shared_Content.Con_Stop();
                    return;
                }

                // ================= Payment_Details =================
                SqlCommand Cmd = new SqlCommand();
                Cmd.Connection = Sarathi_App_Shared_Content.Con;
                Cmd.CommandText = "Update Payment_Details Set Student_Id=@SId, Student_Name=@SNm, Date_Of_Payment=@DOP, Paid_Fee=@PF, Payment_Mode=@PM, Note=@Note Where Payment_Id=@PId";

                Cmd.Parameters.Add("@SId", SqlDbType.Int).Value = Convert.ToInt32(tb_Student_ID.Text);
                Cmd.Parameters.Add("@PId", SqlDbType.Int).Value = Convert.ToInt32(tb_Payment_ID.Text);
                Cmd.Parameters.Add("@SNm", SqlDbType.VarChar).Value = tb_Student_Name.Text;
                Cmd.Parameters.Add("@DOP", SqlDbType.Date).Value = dtp_Payment_Date.Value;
                Cmd.Parameters.Add("@PF", SqlDbType.Money).Value = payingToday;   //  only today payment
                Cmd.Parameters.Add("@PM", SqlDbType.VarChar).Value = cmb_Payment_Mode.Text; //  FIX
                Cmd.Parameters.Add("@Note", SqlDbType.NVarChar).Value = tb_Note.Text;

                Cmd.ExecuteNonQuery();
                Cmd.Dispose();

                // ================= Admission_Details =================
                SqlCommand Cmd2 = new SqlCommand();
                Cmd2.Connection = Sarathi_App_Shared_Content.Con;
                Cmd2.CommandText ="Update Admission_Details Set Paid_Fee=@PF Where Student_Id=@SId";

                Cmd2.Parameters.Add("@SId", SqlDbType.Int).Value = Convert.ToInt32(tb_Student_ID.Text);
                Cmd2.Parameters.Add("@PF", SqlDbType.Money).Value = newPaidFee; //  UPDATED TOTAL

                Cmd2.ExecuteNonQuery();
                Cmd2.Dispose();

                MessageBox.Show("Fees Accepted Successfully.", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                Clear_Controls();
            }
            else
            {
                MessageBox.Show("Fill All Compulsary Fields.", "Incomplete Data",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            Sarathi_App_Shared_Content.Con_Stop();
        }
    }
}
